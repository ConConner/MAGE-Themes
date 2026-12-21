using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace mage.Stamps;

/// <summary>
/// The blocks of a stamp in the form they are stored in project and stamp files
/// </summary>
internal class StampDto
{
    [JsonPropertyName("w")] public int Width { get; set; }
    [JsonPropertyName("h")] public int Height { get; set; }
    // one value per block, row by row
    [JsonPropertyName("bg0")] public ushort[] BG0 { get; set; } = Array.Empty<ushort>();
    [JsonPropertyName("bg1")] public ushort[] BG1 { get; set; } = Array.Empty<ushort>();
    [JsonPropertyName("bg2")] public ushort[] BG2 { get; set; } = Array.Empty<ushort>();
    [JsonPropertyName("clp")] public ushort[] CLP { get; set; } = Array.Empty<ushort>();

    public static T From<T>(Stamp s) where T : StampDto, new()
    {
        int n = s.Width * s.Height;
        T dto = new()
        {
            Width = s.Width,
            Height = s.Height,
            BG0 = new ushort[n],
            BG1 = new ushort[n],
            BG2 = new ushort[n],
            CLP = new ushort[n],
        };
        for (int y = 0; y < s.Height; y++)
        {
            for (int x = 0; x < s.Width; x++)
            {
                Block b = s.Blocks[x, y];
                int i = y * s.Width + x;
                dto.BG0[i] = b.BG0;
                dto.BG1[i] = b.BG1;
                dto.BG2[i] = b.BG2;
                dto.CLP[i] = b.CLP;
            }
        }
        return dto;
    }

    /// <summary>
    /// Returns the stamp, or null if the data is invalid
    /// </summary>
    public Stamp? ToStamp()
    {
        if (Width < 0 || Height < 0 || !Stamp.IsValidSize(Width, Height)) return null;
        int n = Width * Height;
        if (BG0 == null || BG1 == null || BG2 == null || CLP == null) return null;
        if (BG0.Length < n || BG1.Length < n || BG2.Length < n || CLP.Length < n) return null;

        Block[,] blocks = new Block[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int i = y * Width + x;
                blocks[x, y] = new Block { BG0 = BG0[i], BG1 = BG1[i], BG2 = BG2[i], CLP = CLP[i] };
            }
        }
        return new Stamp(blocks);
    }
}

/// <summary>
/// Stamp files for sharing stamps between projects.
/// A stamp file (<see cref="StampExtension"/>) is a JSON file holding one stamp.
/// A collection file (<see cref="CollectionExtension"/>) is a zip archive of stamp files plus a manifest with their order,
/// so single stamps can also be extracted from it and imported on their own.
/// </summary>
public static class StampFile
{
    public const string StampExtension = ".mgs";
    public const string CollectionExtension = ".mgsc";

    public const string CollectionImportFilter = "MAGE stamp collections (*.mgsc)|*.mgsc|MAGE stamps (*.mgs)|*.mgs|All files (*.*)|*.*";
    public const string StampImportFilter = "MAGE stamps (*.mgs)|*.mgs|MAGE stamp collections (*.mgsc)|*.mgsc|All files (*.*)|*.*";
    public const string StampFilter = "MAGE stamp (*.mgs)|*.mgs";
    public const string CollectionFilter = "MAGE stamp collection (*.mgsc)|*.mgsc";

    private const string StampFormat = "mage-stamp";
    private const string CollectionFormat = "mage-stamp-collection";
    private const int FormatVersion = 1;
    private const string ManifestName = "collection.json";

    // limits for reading files made by other people
    private const long MaxEntrySize = 4 * 1024 * 1024;
    private const int MaxStamps = 4096;

    private class StampFileDto : StampDto
    {
        [JsonPropertyName("format")] public string Format { get; set; } = "";
        [JsonPropertyName("version")] public int Version { get; set; }
        // the tileset the stamp was made for, only informative
        [JsonPropertyName("tileset")] public int Tileset { get; set; }
    }

    private class ManifestDto
    {
        [JsonPropertyName("format")] public string Format { get; set; } = "";
        [JsonPropertyName("version")] public int Version { get; set; }
        [JsonPropertyName("tileset")] public int Tileset { get; set; }
        [JsonPropertyName("stamps")] public List<string> Stamps { get; set; } = new();
    }

    /// <summary>
    /// True if <paramref name="path"/> holds a whole collection, decided by the extension.
    /// Unknown extensions are checked for the zip signature.
    /// </summary>
    public static bool IsCollectionFile(string path)
    {
        string ext = Path.GetExtension(path);
        if (ext.Equals(CollectionExtension, StringComparison.OrdinalIgnoreCase)) return true;
        if (ext.Equals(StampExtension, StringComparison.OrdinalIgnoreCase)) return false;

        using FileStream fs = File.OpenRead(path);
        return fs.ReadByte() == 'P' && fs.ReadByte() == 'K';
    }

    #region writing

    private static string StampToJson(Stamp stamp, byte tilesetID)
    {
        StampFileDto dto = StampDto.From<StampFileDto>(stamp);
        dto.Format = StampFormat;
        dto.Version = FormatVersion;
        dto.Tileset = tilesetID;
        return JsonSerializer.Serialize(dto);
    }

    public static void ExportStamp(string path, Stamp stamp, byte tilesetID)
    {
        File.WriteAllText(path, StampToJson(stamp, tilesetID));
    }

    /// <summary>
    /// Writes all non empty <paramref name="stamps"/> into a collection file
    /// </summary>
    public static void ExportCollection(string path, IEnumerable<Stamp> stamps, byte tilesetID)
    {
        ManifestDto manifest = new() { Format = CollectionFormat, Version = FormatVersion, Tileset = tilesetID };

        // write to memory first so a failed export doesn't leave half a file behind
        using MemoryStream ms = new();
        using (ZipArchive zip = new(ms, ZipArchiveMode.Create, true))
        {
            int i = 0;
            foreach (Stamp stamp in stamps.Where(s => !s.IsEmpty))
            {
                string name = $"stamp_{i++:D3}{StampExtension}";
                WriteEntry(zip, name, StampToJson(stamp, tilesetID));
                manifest.Stamps.Add(name);
            }
            WriteEntry(zip, ManifestName, JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
        }
        File.WriteAllBytes(path, ms.ToArray());
    }

    private static void WriteEntry(ZipArchive zip, string name, string text)
    {
        ZipArchiveEntry entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using Stream s = entry.Open();
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        s.Write(bytes, 0, bytes.Length);
    }

    #endregion

    #region reading

    private static Stamp StampFromJson(string json)
    {
        StampFileDto? dto = JsonSerializer.Deserialize<StampFileDto>(json);
        if (dto == null) throw new InvalidDataException("The file is empty.");
        if (dto.Format != StampFormat) throw new InvalidDataException("This is not a MAGE stamp.");
        if (dto.Version > FormatVersion) throw new InvalidDataException("The stamp was made with a newer version of MAGE.");

        Stamp? stamp = dto.ToStamp();
        if (stamp == null) throw new InvalidDataException("The stamp data is invalid or bigger than a room.");
        return stamp;
    }

    /// <summary>
    /// Reads a single stamp file. Throws if the file isn't a valid stamp.
    /// </summary>
    public static Stamp ImportStamp(string path)
    {
        if (new FileInfo(path).Length > MaxEntrySize) throw new InvalidDataException("The file is too big to be a stamp.");
        return StampFromJson(File.ReadAllText(path));
    }

    /// <summary>
    /// Reads all stamps of a collection file in their saved order. Throws if the file isn't a valid collection.
    /// </summary>
    public static List<Stamp> ImportCollection(string path)
    {
        ZipArchive zip;
        try
        {
            zip = ZipFile.OpenRead(path);
        }
        catch (InvalidDataException)
        {
            throw new InvalidDataException("This is not a MAGE stamp collection.");
        }

        using (zip)
        {
            List<string> names;
            ZipArchiveEntry? manifestEntry = zip.GetEntry(ManifestName);
            if (manifestEntry != null)
            {
                ManifestDto? manifest = JsonSerializer.Deserialize<ManifestDto>(ReadEntry(manifestEntry));
                if (manifest == null || manifest.Format != CollectionFormat) throw new InvalidDataException("This is not a MAGE stamp collection.");
                if (manifest.Version > FormatVersion) throw new InvalidDataException("The collection was made with a newer version of MAGE.");
                names = manifest.Stamps ?? new();
            }
            else
            {
                // no manifest, e.g. an archive someone zipped by hand
                names = zip.Entries
                    .Where(e => e.FullName.EndsWith(StampExtension, StringComparison.OrdinalIgnoreCase))
                    .Select(e => e.FullName)
                    .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            if (names.Count > MaxStamps) throw new InvalidDataException("The collection contains too many stamps.");

            List<Stamp> stamps = new();
            foreach (string name in names)
            {
                ZipArchiveEntry entry = zip.GetEntry(name) ?? throw new InvalidDataException($"The stamp \"{name}\" is missing from the collection.");
                try
                {
                    stamps.Add(StampFromJson(ReadEntry(entry)));
                }
                catch (Exception ex) when (ex is InvalidDataException or JsonException)
                {
                    throw new InvalidDataException($"\"{name}\": {ex.Message}", ex);
                }
            }
            return stamps;
        }
    }

    private static string ReadEntry(ZipArchiveEntry entry)
    {
        if (entry.Length > MaxEntrySize) throw new InvalidDataException($"\"{entry.FullName}\" is too big.");
        using Stream s = entry.Open();
        using StreamReader reader = new(s, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    #endregion
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace mage.Stamps;

/// <summary>
/// The stamps of one tileset. Stamps only make sense with the tiles they were built with, so every collection is bound to a tileset.
/// </summary>
public class StampCollection
{
    public byte TilesetID { get; }
    public List<Stamp> Stamps { get; } = new();

    public StampCollection(byte tilesetID)
    {
        TilesetID = tilesetID;
    }

    public StampCollection Clone()
    {
        StampCollection copy = new(TilesetID);
        foreach (Stamp s in Stamps) copy.Stamps.Add(s.Clone());
        return copy;
    }
}

/// <summary>
/// Holds the stamp collections of the opened project. They are stored in the project file.
/// </summary>
public static class StampManager
{
    private static readonly Dictionary<byte, StampCollection> collections = new();

    /// <summary>
    /// True if stamps were changed since the project was last saved
    /// </summary>
    public static bool Edited { get; set; }

    /// <summary>
    /// Raised whenever a collection was created or replaced
    /// </summary>
    public static event EventHandler<byte>? CollectionChanged;

    public static bool HasAnyStamps => collections.Values.Any(c => c.Stamps.Count > 0);

    public static StampCollection? Get(byte tilesetID)
    {
        return collections.TryGetValue(tilesetID, out StampCollection? c) ? c : null;
    }

    public static StampCollection CreateCollection(byte tilesetID)
    {
        if (collections.TryGetValue(tilesetID, out StampCollection? existing)) return existing;

        StampCollection c = new(tilesetID);
        collections[tilesetID] = c;
        Edited = true;
        Version.UpdateProject();
        CollectionChanged?.Invoke(null, tilesetID);
        return c;
    }

    /// <summary>
    /// Replaces the collection of the collection's tileset with a copy of <paramref name="collection"/>
    /// </summary>
    public static void Apply(StampCollection collection)
    {
        collections[collection.TilesetID] = collection.Clone();
        Edited = true;
        Version.UpdateProject();
        CollectionChanged?.Invoke(null, collection.TilesetID);
    }

    public static void Clear()
    {
        collections.Clear();
        Edited = false;
    }

    #region serialization

    private class StampDto
    {
        [JsonPropertyName("w")] public int Width { get; set; }
        [JsonPropertyName("h")] public int Height { get; set; }
        // one value per block, row by row
        [JsonPropertyName("bg0")] public ushort[] BG0 { get; set; } = Array.Empty<ushort>();
        [JsonPropertyName("bg1")] public ushort[] BG1 { get; set; } = Array.Empty<ushort>();
        [JsonPropertyName("bg2")] public ushort[] BG2 { get; set; } = Array.Empty<ushort>();
        [JsonPropertyName("clp")] public ushort[] CLP { get; set; } = Array.Empty<ushort>();
    }

    private class CollectionDto
    {
        [JsonPropertyName("tileset")] public byte Tileset { get; set; }
        [JsonPropertyName("stamps")] public List<StampDto> Stamps { get; set; } = new();
    }

    /// <summary>
    /// Serializes all collections that contain at least one stamp
    /// </summary>
    public static string Serialize()
    {
        List<CollectionDto> list = new();
        foreach (StampCollection c in collections.Values.OrderBy(c => c.TilesetID))
        {
            CollectionDto dto = new() { Tileset = c.TilesetID };
            foreach (Stamp s in c.Stamps)
            {
                int n = s.Width * s.Height;
                StampDto sd = new()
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
                        sd.BG0[i] = b.BG0;
                        sd.BG1[i] = b.BG1;
                        sd.BG2[i] = b.BG2;
                        sd.CLP[i] = b.CLP;
                    }
                }
                dto.Stamps.Add(sd);
            }
            if (dto.Stamps.Count > 0) list.Add(dto);
        }
        return JsonSerializer.Serialize(list);
    }

    /// <summary>
    /// Replaces all collections with the ones in <paramref name="json"/>
    /// </summary>
    public static void Deserialize(string json)
    {
        Clear();
        List<CollectionDto>? list = JsonSerializer.Deserialize<List<CollectionDto>>(json);
        if (list == null) return;

        foreach (CollectionDto dto in list)
        {
            StampCollection c = new(dto.Tileset);
            foreach (StampDto sd in dto.Stamps)
            {
                int n = sd.Width * sd.Height;
                if (sd.Width < 0 || sd.Height < 0 || sd.BG0.Length < n || sd.BG1.Length < n
                    || sd.BG2.Length < n || sd.CLP.Length < n) continue;

                Block[,] blocks = new Block[sd.Width, sd.Height];
                for (int y = 0; y < sd.Height; y++)
                {
                    for (int x = 0; x < sd.Width; x++)
                    {
                        int i = y * sd.Width + x;
                        blocks[x, y] = new Block { BG0 = sd.BG0[i], BG1 = sd.BG1[i], BG2 = sd.BG2[i], CLP = sd.CLP[i] };
                    }
                }
                c.Stamps.Add(new Stamp(blocks));
            }
            collections[c.TilesetID] = c;
        }
    }

    #endregion
}

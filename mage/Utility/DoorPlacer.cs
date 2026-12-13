using System.Drawing;

namespace mage.Utility;

/// <summary>
/// Builds the blocks of a horizontal door for the room editor's door placing tool.
/// A door is 2x4 blocks: a column of door transition blocks and a column of hatch blocks.
/// The tiles are the common tiles every tileset starts with, which are laid out the same in both games:
/// transition columns 0x01 (left facing) and 0x02 (right facing), then one left/right facing column pair
/// per hatch type starting at 0x06. Each row of a column is 0x10 further.
/// </summary>
public static class DoorPlacer
{
    public const int Width = 2;
    public const int Height = 4;
    public const int HatchCount = 5;
    public const int SlotCount = 6;

    private const ushort TransitionClipdata = 0x20;
    private const ushort TransitionTileLeftFacing = 0x01;
    private const ushort TransitionTileRightFacing = 0x02;
    private const ushort FirstHatchTile = 0x06;

    // hatch types in tileset column order
    private static readonly string[] namesZM = { "Locked hatch", "Regular hatch", "Missile hatch", "Super missile hatch", "Power bomb hatch" };
    private static readonly string[] namesMF = { "Gray hatch [Lv.0]", "Blue hatch [Lv.1]", "Green hatch [Lv.2]", "Yellow hatch [Lv.3]", "Red hatch [Lv.4]" };
    private static readonly ushort[] clipdataZM = { 0x30, 0x36, 0x40, 0x46, 0x4C };
    private static readonly ushort[] clipdataMF = { 0x30, 0x36, 0x40, 0x46, 0x3C };

    public static string GetHatchName(int hatch, bool isMF) => (isMF ? namesMF : namesZM)[hatch];

    public static Bitmap GetHatchIcon(int hatch, bool isMF)
    {
        Bitmap[] icons = isMF
            ? new[] { Properties.Resources.shortcut_hatch_gray, Properties.Resources.shortcut_hatch_blue, Properties.Resources.shortcut_hatch_green,
                Properties.Resources.shortcut_hatch_yellow, Properties.Resources.shortcut_hatch_red }
            : new[] { Properties.Resources.shortcut_hatch_gray, Properties.Resources.shortcut_hatch_blue, Properties.Resources.shortcut_hatch_red,
                Properties.Resources.shortcut_hatch_green, Properties.Resources.shortcut_hatch_yellow };
        return icons[hatch];
    }

    /// <summary>
    /// Clipdata of a hatch. <paramref name="slot"/> (0-5) is only used by Fusion, where every hatch type has one value per door slot.
    /// </summary>
    public static ushort GetHatchClipdata(int hatch, int slot, bool isMF)
    {
        if (!isMF) return clipdataZM[hatch];

        // red hatches are split: slots 1-3 are 0x3C-0x3E (0x3F is the locked hatch), slots 4-6 are 0x4C-0x4E
        if (hatch == HatchCount - 1 && slot >= 3) return (ushort)(0x4C + slot - 3);
        return (ushort)(clipdataMF[hatch] + slot);
    }

    /// <summary>
    /// Doors on the left half of a screen (or the left border of the room) face right, doors on the right half
    /// (or the right border) face left. <paramref name="x"/> is the left column of the door.
    /// </summary>
    public static bool FacesRight(int x, int roomWidth)
    {
        if (x < 2) return true;
        if (x >= roomWidth - 2) return false;
        // screens are 15 blocks wide and start after the 2 block border
        return (x - 2) % 15 < 7;
    }

    /// <summary>
    /// Creates the 2x4 blocks of a door. Only BG1 and clipdata are set.
    /// </summary>
    public static Block[,] Create(int hatch, int slot, bool facesRight, bool isMF)
    {
        int hatchX = facesRight ? 1 : 0;
        int transitionX = 1 - hatchX;
        ushort hatchTile = (ushort)(FirstHatchTile + hatch * 2 + (facesRight ? 1 : 0));
        ushort transitionTile = facesRight ? TransitionTileRightFacing : TransitionTileLeftFacing;
        ushort hatchClip = GetHatchClipdata(hatch, slot, isMF);

        Block[,] blocks = new Block[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            blocks[hatchX, y] = new Block { BG1 = (ushort)(hatchTile + y * 0x10), CLP = hatchClip };
            blocks[transitionX, y] = new Block { BG1 = (ushort)(transitionTile + y * 0x10), CLP = TransitionClipdata };
        }
        return blocks;
    }
}

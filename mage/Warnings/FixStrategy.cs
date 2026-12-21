using mage.Actions.RoomEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace mage.Warnings;

public sealed class FixStrategy
{
    /// <param name="createAction">
    /// Builds the action from the room as it is when the fix is applied.
    /// Return null if the fix no longer applies; nothing happens then.
    /// </param>
    public FixStrategy(string description, Func<Room, RoomAction?> createAction)
    {
        Description = description;
        CreateAction = createAction;
    }

    public string Description { get; }
    public Func<Room, RoomAction?> CreateAction { get; }

    /// <summary>
    /// A fix that sets the clipdata of a single tile, leaving the BG layers untouched.
    /// </summary>
    /// <param name="actionText">Text shown for the action in the undo/redo history.</param>
    public static FixStrategy SetClipdata(string description, int x, int y, ushort clipdata, string actionText) =>
        SetClipdata(description, new Rectangle(x, y, 1, 1), clipdata, actionText);

    /// <summary>
    /// A fix that sets the clipdata of every tile in <paramref name="area"/> (tile units),
    /// leaving the BG layers untouched. Does nothing if the area isn't fully inside the room.
    /// </summary>
    public static FixStrategy SetClipdata(string description, Rectangle area, ushort clipdata, string actionText) =>
        new(description, room =>
        {
            if (!new Rectangle(0, 0, room.Width, room.Height).Contains(area)) return null;
            // EditBlocks only uses the block array as a size template when an explicit
            // clip value is given, so an empty array is enough. bgNum -1 = no BG layer.
            return new EditBlocks(room.backgrounds, new Block[area.Width, area.Height],
                area.Location, -1, clipdata, false, actionText);
        });
}

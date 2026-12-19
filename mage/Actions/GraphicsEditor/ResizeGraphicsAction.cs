using System;
using System.Drawing;

namespace mage.Actions.GraphicsEditor;

/// <summary>
/// Changes the number of tiles in a <see cref="GFX"/>. New tiles are filled with palette index 0.
/// Keeps the full previous data so shrinking can be undone without losing pixels.
/// </summary>
public class ResizeGraphicsAction : GenericEditorAction
{
    private GFX _gfx;
    private byte[] _data; // Data to swap in on the next Do / Undo

    public ResizeGraphicsAction(GFX gfx, int newTileCount)
    {
        _gfx = gfx;
        _data = new byte[newTileCount * 0x20];
        Array.Copy(gfx.data, _data, Math.Min(gfx.data.Length, _data.Length));
    }

    public override Rectangle AffectedRegion => new Rectangle(0, 0, _gfx.width * 8, _gfx.height * 8);

    public override string ActionText => "Resize";

    public override void Do()
    {
        byte[] old = _gfx.data;
        _gfx.SetData(_data);
        _data = old;
    }

    public override void Undo() => Do();
}

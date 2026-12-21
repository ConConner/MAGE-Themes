using System.Collections.Generic;
using System.Drawing;

namespace mage.Warnings;

/// <summary>
/// A single warning produced by a rule.
/// </summary>
public abstract class RuleError
{
    public IRule Rule { get; }
    public string Message { get; }

    /// <summary>
    /// Area the warning refers to, in tile units. Used for highlighting in the room view.
    /// </summary>
    public Rectangle Area { get; }

    public int X => Area.X;
    public int Y => Area.Y;

    /// <summary>Text shown in the "Position" column of the warning list.</summary>
    public virtual string PositionText => $"({Hex.ToString(X)}, {Hex.ToString(Y)})";

    public IReadOnlyList<FixStrategy> Fixes { get; init; } = [];

    protected RuleError(Rectangle area, IRule rule, string message)
    {
        Area = area;
        Rule = rule;
        Message = message;
    }
}

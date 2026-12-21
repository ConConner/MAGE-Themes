namespace mage.Warnings;

/// <summary>
/// A rule that is evaluated once per clipdata tile.
/// </summary>
public interface IClipdataRule : IRule
{
    /// <summary>
    /// How many tiles around the checked tile this rule needs to see
    /// </summary>
    int NeighborhoodRadius { get; }

    ClipdataError? Check(TileContext ctx);
}

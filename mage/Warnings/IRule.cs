namespace mage.Warnings;

/// <summary>
/// Common metadata shared by every warning rule, regardless of what it checks.
/// Don't implement this directly; implement <see cref="IClipdataRule"/> or
/// <see cref="IRoomObjectRule"/> (usually via <see cref="RoomObjectRule{T}"/>).
/// </summary>
public interface IRule
{
    string Name { get; }
    string Description { get; }

    bool MfExclusive { get; }
    bool ZmExclusive { get; }

    /// <summary>
    /// Stable key used to persist the enabled/disabled state in the config.
    /// </summary>
    string RuleKey => GetType().Name;
}

public static class RuleExtensions
{
    /// <summary>
    /// Whether the rule applies to the game of the currently loaded ROM.
    /// </summary>
    public static bool AppliesToCurrentGame(this IRule rule)
    {
        if (rule.ZmExclusive && rule.MfExclusive)
            throw new System.Exception($"Rule {rule.RuleKey} cannot be both ZM and MF exclusive");
        if (rule.ZmExclusive && Version.IsMF) return false;
        if (rule.MfExclusive && !Version.IsMF) return false;
        return true;
    }

    /// <summary>
    /// Whether the rule should run: enabled in the config and valid for the current game.
    /// </summary>
    public static bool IsActive(this IRule rule)
        => Program.Config.IsRuleEnabled(rule.RuleKey) && rule.AppliesToCurrentGame();
}

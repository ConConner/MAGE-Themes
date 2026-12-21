namespace mage.Warnings;

/// <summary>
/// A rule that is evaluated once per room object (door, scroll or sprite).
/// Object rules are cheap to run (rooms only have a handful of objects), so the
/// validator re-runs all of them whenever any object or any clipdata changes.
/// That means a rule may freely look at the clipdata or at other objects.
/// </summary>
public interface IRoomObjectRule : IRule
{
    RoomObjectError? Check(RoomObjectContext ctx);
}

/// <summary>
/// Convenience base class for object rules that only care about one kind of object.
/// Use <see cref="RoomObject"/> as <typeparamref name="T"/> to check every object.
/// </summary>
public abstract class RoomObjectRule<T> : IRoomObjectRule where T : RoomObject
{
    public abstract string Name { get; }
    public abstract string Description { get; }

    public virtual bool MfExclusive => false;
    public virtual bool ZmExclusive => false;

    public RoomObjectError? Check(RoomObjectContext ctx)
        => ctx.Object is T obj ? Check(obj, ctx) : null;

    protected abstract RoomObjectError? Check(T obj, RoomObjectContext ctx);

    /// <summary>Creates an error for the checked object, defaulting to the rule's description.</summary>
    protected RoomObjectError Error(RoomObjectContext ctx, string? message = null)
        => new(ctx.Object, ctx.Index, this, message ?? Description);
}

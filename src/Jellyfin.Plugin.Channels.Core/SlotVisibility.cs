namespace Jellyfin.Plugin.Channels;

/// <summary>What <c>NowPlaying</c> tells one caller.</summary>
public enum NowPlayingKind
{
    /// <summary>Nothing this caller can play: a gap, or an item they may not see.</summary>
    OffAir,

    /// <summary>The slot is airing; join it at its offset.</summary>
    Airing,

    /// <summary>A break; the slot starts when it ends, from its beginning.</summary>
    UpNext
}

/// <summary>The answer for one caller, before it becomes a response.</summary>
public readonly record struct NowPlayingAnswer(NowPlayingKind Kind, ProgramSlot Slot, Guid? NextItemId);

/// <summary>
/// Channels are shared, but what a caller is told about them is not: a slot
/// holding an item the caller may not see (another user's library, above
/// their parental rating) is skipped for that caller everywhere. Its id is
/// never handed out, because an id they can't play is no use to them and
/// still says something about a library they can't open.
/// </summary>
public static class SlotVisibility
{
    /// <summary>
    /// The guide entries this caller may see. A hidden slot is dropped, so the
    /// caller's guide shows a gap there; breaks (no item) stay as they are.
    /// </summary>
    public static IEnumerable<ProgramSlot> Visible(IEnumerable<ProgramSlot> slots, Func<Guid, bool> canSee)
        => slots.Where(slot => slot.ItemId == Guid.Empty || canSee(slot.ItemId));

    /// <summary>
    /// What is airing for this caller. A hidden current slot (or a break
    /// before a hidden one) is off air for them, exactly like a schedule gap;
    /// a hidden next item is simply not announced.
    /// </summary>
    /// <param name="now">The slot airing now, or null when off air.</param>
    /// <param name="slotAt">The slot airing at a given time, for the item after a break.</param>
    /// <param name="canSee">Whether the caller may see an item.</param>
    public static NowPlayingAnswer NowPlaying(ProgramSlot? now, Func<DateTime, ProgramSlot?> slotAt, Func<Guid, bool> canSee)
    {
        if (now is not { } slot)
        {
            return default;
        }

        if (slot.ItemId == Guid.Empty)
        {
            var upcoming = slotAt(slot.EndUtc);
            if (upcoming is not { } next || next.ItemId == Guid.Empty || !canSee(next.ItemId))
            {
                return default;
            }

            return new NowPlayingAnswer(NowPlayingKind.UpNext, next, VisibleNext(next, canSee));
        }

        if (!canSee(slot.ItemId))
        {
            return default;
        }

        return new NowPlayingAnswer(NowPlayingKind.Airing, slot, VisibleNext(slot, canSee));
    }

    private static Guid? VisibleNext(ProgramSlot slot, Func<Guid, bool> canSee)
        => slot.NextItemId != Guid.Empty && canSee(slot.NextItemId) ? slot.NextItemId : null;
}

using Jellyfin.Plugin.Channels;

namespace Jellyfin.Plugin.Channels.Tests;

/// <summary>
/// A slot holding an item the caller may not see is skipped for that caller
/// everywhere: no title, and no id either.
/// </summary>
public class SlotVisibilityTests
{
    private static readonly Guid Visible = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    private static readonly Guid Hidden = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002");
    private static readonly Guid Visible2 = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
    private static readonly DateTime T0 = new(2026, 12, 13, 20, 0, 0, DateTimeKind.Utc);

    private static bool CanSee(Guid id) => id != Hidden;

    private static ProgramSlot Slot(Guid item, int startMinutes, int lengthMinutes, Guid next = default)
        => new(item, 0, T0.AddMinutes(startMinutes), T0.AddMinutes(startMinutes + lengthMinutes), next);

    [Fact]
    public void Guide_drops_hidden_slots_and_keeps_the_rest_in_order()
    {
        var slots = new[] { Slot(Visible, 0, 30), Slot(Hidden, 30, 30), Slot(Visible2, 60, 30) };

        var shown = SlotVisibility.Visible(slots, CanSee).Select(s => s.ItemId).ToArray();

        Assert.Equal([Visible, Visible2], shown);
    }

    [Fact]
    public void Guide_keeps_breaks()
    {
        var slots = new[] { Slot(Guid.Empty, 0, 5), Slot(Visible, 5, 30) };

        Assert.Equal(2, SlotVisibility.Visible(slots, CanSee).Count());
    }

    [Fact]
    public void Now_playing_a_hidden_item_is_off_air_for_that_caller()
    {
        var answer = SlotVisibility.NowPlaying(Slot(Hidden, 0, 30, next: Visible), _ => null, CanSee);

        Assert.Equal(NowPlayingKind.OffAir, answer.Kind);
        Assert.Equal(Guid.Empty, answer.Slot.ItemId);
        Assert.Null(answer.NextItemId);
    }

    [Fact]
    public void Now_playing_does_not_announce_a_hidden_next_item()
    {
        var answer = SlotVisibility.NowPlaying(Slot(Visible, 0, 30, next: Hidden), _ => null, CanSee);

        Assert.Equal(NowPlayingKind.Airing, answer.Kind);
        Assert.Equal(Visible, answer.Slot.ItemId);
        Assert.Null(answer.NextItemId);
    }

    [Fact]
    public void A_break_before_a_hidden_item_is_off_air()
    {
        var upcoming = Slot(Hidden, 5, 30);

        var answer = SlotVisibility.NowPlaying(Slot(Guid.Empty, 0, 5), at => at == upcoming.StartUtc ? upcoming : null, CanSee);

        Assert.Equal(NowPlayingKind.OffAir, answer.Kind);
    }

    [Fact]
    public void A_break_before_a_visible_item_is_up_next()
    {
        var upcoming = Slot(Visible, 5, 30, next: Visible2);

        var answer = SlotVisibility.NowPlaying(Slot(Guid.Empty, 0, 5), at => at == upcoming.StartUtc ? upcoming : null, CanSee);

        Assert.Equal(NowPlayingKind.UpNext, answer.Kind);
        Assert.Equal(Visible, answer.Slot.ItemId);
        Assert.Equal(Visible2, answer.NextItemId);
    }

    [Fact]
    public void Nothing_airing_is_off_air()
    {
        Assert.Equal(NowPlayingKind.OffAir, SlotVisibility.NowPlaying(null, _ => null, CanSee).Kind);
    }
}

using Jellyfin.Plugin.Channels;

namespace Jellyfin.Plugin.Channels.Tests;

/// <summary>
/// The guide works out a user's libraries once per request instead of asking
/// Jellyfin about every item, so this has to agree with Jellyfin's own rule.
/// </summary>
public class LibraryAccessTests
{
    private static readonly Guid Movies = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Shows = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Kids = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid[] All = [Movies, Shows, Kids];

    [Fact]
    public void All_folders_permission_means_every_library()
    {
        Assert.Null(LibraryAccess.AllowedLibraries(All, [], enableAllFolders: true, []));
    }

    [Fact]
    public void Without_all_folders_only_the_enabled_libraries_are_open()
    {
        var allowed = LibraryAccess.AllowedLibraries(All, [], enableAllFolders: false, [Kids]);

        Assert.Equal([Kids], allowed!);
    }

    [Fact]
    public void Nothing_enabled_means_no_library_not_every_library()
    {
        // An empty set must not be mistaken for "no restriction" downstream.
        var allowed = LibraryAccess.AllowedLibraries(All, [], enableAllFolders: false, []);

        Assert.NotNull(allowed);
        Assert.Empty(allowed!);
    }

    [Fact]
    public void A_block_list_wins_even_with_all_folders()
    {
        var allowed = LibraryAccess.AllowedLibraries(All, [Movies], enableAllFolders: true, []);

        Assert.Equal(new HashSet<Guid> { Shows, Kids }, allowed!.ToHashSet());
    }

    [Fact]
    public void An_enabled_library_that_no_longer_exists_is_ignored()
    {
        var gone = Guid.Parse("44444444-4444-4444-4444-444444444444");

        var allowed = LibraryAccess.AllowedLibraries(All, [], enableAllFolders: false, [gone, Shows]);

        Assert.Equal([Shows], allowed!);
    }
}

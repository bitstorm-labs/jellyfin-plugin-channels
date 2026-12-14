namespace Jellyfin.Plugin.Channels;

/// <summary>
/// Which libraries a user may open, worked out once per request from their
/// policy. This mirrors the library check in Jellyfin's
/// <c>BaseItem.IsVisibleStandalone</c>, which the guide used to run per item:
/// for a week of guide that is thousands of parent walks and library-path
/// matches, the cost a previous version of this lookup paid in seconds.
/// </summary>
public static class LibraryAccess
{
    /// <summary>
    /// The ids of the libraries (top-level collection folders) the user may
    /// open, or <c>null</c> when they may open every library.
    /// </summary>
    /// <param name="allLibraries">Every library on the server.</param>
    /// <param name="blockedLibraries">The user's BlockedMediaFolders preference.</param>
    /// <param name="enableAllFolders">The user's EnableAllFolders permission.</param>
    /// <param name="enabledLibraries">The user's EnabledFolders preference.</param>
    public static IReadOnlySet<Guid>? AllowedLibraries(
        IReadOnlyCollection<Guid> allLibraries,
        IReadOnlyCollection<Guid> blockedLibraries,
        bool enableAllFolders,
        IReadOnlyCollection<Guid> enabledLibraries)
    {
        // Same order as Jellyfin: a block list, when present, wins over the
        // all-folders permission and the allow list.
        if (blockedLibraries.Count > 0)
        {
            return allLibraries.Where(id => !blockedLibraries.Contains(id)).ToHashSet();
        }

        if (enableAllFolders)
        {
            return null;
        }

        return enabledLibraries.Where(allLibraries.Contains).ToHashSet();
    }
}

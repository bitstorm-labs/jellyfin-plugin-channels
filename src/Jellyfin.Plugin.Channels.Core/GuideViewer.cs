namespace Jellyfin.Plugin.Channels;

/// <summary>Who a guide is being drawn for.</summary>
public enum GuideViewerKind
{
    /// <summary>No usable identity: the guide carries no titles.</summary>
    Nobody,

    /// <summary>A signed-in user: titles only for items that user may see.</summary>
    User,

    /// <summary>A server API key, which Jellyfin treats as an administrator: every title.</summary>
    ServerApiKey
}

/// <summary>
/// The caller behind a guide request, read from Jellyfin's claims. Channels
/// are shared by every user, but the names in a guide are library metadata,
/// so they follow the caller's library access and parental controls.
/// </summary>
public readonly record struct GuideViewer(GuideViewerKind Kind, Guid UserId)
{
    /// <summary>Jellyfin's claim carrying the signed-in user's id.</summary>
    public const string UserIdClaim = "Jellyfin-UserId";

    /// <summary>Jellyfin's claim marking a request made with a server API key.</summary>
    public const string IsApiKeyClaim = "Jellyfin-IsApiKey";

    /// <summary>Jellyfin's administrator role name.</summary>
    public const string AdministratorRole = "Administrator";

    /// <summary>Classifies a caller from the raw claim values.</summary>
    public static GuideViewer From(string? userIdClaim, string? isApiKeyClaim, bool inAdministratorRole)
    {
        if (Guid.TryParse(userIdClaim, out var userId) && userId != Guid.Empty)
        {
            return new GuideViewer(GuideViewerKind.User, userId);
        }

        if (inAdministratorRole && bool.TryParse(isApiKeyClaim, out var isKey) && isKey)
        {
            return new GuideViewer(GuideViewerKind.ServerApiKey, Guid.Empty);
        }

        return new GuideViewer(GuideViewerKind.Nobody, Guid.Empty);
    }
}

using Jellyfin.Plugin.Channels;

namespace Jellyfin.Plugin.Channels.Tests;

/// <summary>
/// Channels are shared, but the titles in a guide are not: a user must only be
/// told the names of items their own library access and parental controls let
/// them see. These pin down who the guide is being drawn for.
/// </summary>
public class GuideViewerTests
{
    private static readonly Guid Someone = Guid.Parse("6f1c0c43-3c1e-4a49-9e52-2b0d1b8b8f10");

    [Fact]
    public void A_signed_in_user_gets_a_guide_filtered_to_what_they_can_see()
    {
        var viewer = GuideViewer.From(Someone.ToString(), isApiKeyClaim: "false", inAdministratorRole: false);

        Assert.Equal(GuideViewerKind.User, viewer.Kind);
        Assert.Equal(Someone, viewer.UserId);
    }

    [Fact]
    public void An_administrator_signed_in_as_a_user_is_still_filtered_as_that_user()
    {
        // An admin's own account can carry parental controls or limited
        // libraries too; the role alone does not lift them.
        var viewer = GuideViewer.From(Someone.ToString(), isApiKeyClaim: "false", inAdministratorRole: true);

        Assert.Equal(GuideViewerKind.User, viewer.Kind);
    }

    [Fact]
    public void A_server_api_key_sees_every_title()
    {
        // Jellyfin authenticates an API key with an empty user id, the
        // Jellyfin-IsApiKey claim and the Administrator role.
        var viewer = GuideViewer.From(Guid.Empty.ToString(), isApiKeyClaim: "true", inAdministratorRole: true);

        Assert.Equal(GuideViewerKind.ServerApiKey, viewer.Kind);
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("", "false", false)]
    [InlineData("not-a-guid", "false", false)]
    [InlineData("00000000-0000-0000-0000-000000000000", "false", false)]
    [InlineData("00000000-0000-0000-0000-000000000000", "true", false)]
    [InlineData("00000000-0000-0000-0000-000000000000", null, true)]
    public void Anyone_else_gets_no_titles(string? userIdClaim, string? isApiKeyClaim, bool inAdministratorRole)
    {
        var viewer = GuideViewer.From(userIdClaim, isApiKeyClaim, inAdministratorRole);

        Assert.Equal(GuideViewerKind.Nobody, viewer.Kind);
    }

    [Fact]
    public void The_user_id_claim_without_dashes_is_read()
    {
        // Jellyfin writes the Jellyfin-UserId claim as Guid.ToString("N"):
        // 32 hex digits, no dashes. Misreading it would treat every signed-in
        // user as nobody and empty their guide.
        var viewer = GuideViewer.From(Someone.ToString("N"), isApiKeyClaim: "false", inAdministratorRole: false);

        Assert.Equal(GuideViewerKind.User, viewer.Kind);
        Assert.Equal(Someone, viewer.UserId);
    }
}

using ShareX.HelpersLib;
using Xunit;

namespace ShareX.Tools.Tests;

public class ArchiveLinksTests
{
    [Fact]
    public void ArchiveUpdateAndArtifactLinksStayInThisRepository()
    {
        // Checking the target does not perform any network requests.
        GitHubUpdateChecker checker = new(Links.GitHubOwner, Links.GitHubRepository);
        Assert.Equal("ShareX", checker.Owner);
        Assert.Equal("ShareX-Avalonia", checker.Repo);
        Assert.Equal("https://github.com/ShareX/ShareX-Avalonia", Links.GitHub);
        Assert.Equal("https://github.com/ShareX/ShareX-Avalonia/actions", Links.GitHubActions);
        Assert.StartsWith(Links.GitHub + "/issues", Links.GitHubIssues);
    }
}

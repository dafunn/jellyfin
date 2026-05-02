using Emby.Server.Implementations.Playlists;
using Xunit;

namespace Jellyfin.Server.Implementations.Tests.Playlists;

public class PlaylistManagerTests
{
    // Test #32: moving to a non-zero position returns priorIndex + 1
    [Fact]
    public void DetermineAdjustedIndex_MoveToNonZero_ReturnsPriorPlusOne()
    {
        var adjustedIndex = PlaylistManager.DetermineAdjustedIndex(3, 2);

        Assert.Equal(4, adjustedIndex);
    }

    // Test #33: moving to first position with priorIndex > 0 returns priorIndex - 1
    [Fact]
    public void DetermineAdjustedIndex_MoveToFirst_PriorPositive_ReturnsPriorMinusOne()
    {
        var adjustedIndex = PlaylistManager.DetermineAdjustedIndex(5, 0);

        Assert.Equal(4, adjustedIndex);
    }

    // Test #34: moving to first position with priorIndex at 0 clamps to 0
    [Fact]
    public void DetermineAdjustedIndex_MoveToFirst_PriorZero_ReturnsZero()
    {
        var adjustedIndex = PlaylistManager.DetermineAdjustedIndex(0, 0);

        Assert.Equal(0, adjustedIndex);
    }
}

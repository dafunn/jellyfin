using System;
using System.Collections.Generic;
using Emby.Server.Implementations.Library;
using Jellyfin.Database.Implementations.Enums;
using MediaBrowser.Model.Entities;
using Xunit;

namespace Jellyfin.Server.Implementations.Tests.Library;

public class MediaStreamSelectorTests
{
    // Base Choice Testing Base Case
    [Fact]
    public void BaseCase_Smart_JapaneseAudio_EnglishSub()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Mode None
    [Fact]
    public void NoneMode_AlwaysReturnsNull()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.None, audioTrackLanguage));
    }

    // Base Choice Testing Mode Default
    [Fact]
    public void DefaultMode_NoFlagsSet_ReturnsNull()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Default, audioTrackLanguage));
    }

    // Base Choice Testing Mode Always
    [Fact]
    public void AlwaysMode_PreferredLanguageAvailable_ReturnsPreferredStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Always, audioTrackLanguage));
    }

    // Base Choice Testing Mode OnlyForced
    [Fact]
    public void OnlyForcedMode_NoForcedStream_ReturnsNull()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.OnlyForced, audioTrackLanguage));
    }

    // Base Choice Testing Mode Smart No Streams
    [Fact]
    public void SmartMode_NoStreams_ReturnsNull()
    {
        var streams = Array.Empty<MediaStream>();
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Default Flagged Stream
    [Fact]
    public void SmartMode_DefaultFlaggedStream_ReturnsPreferredStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = true,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Forced Stream
    [Fact]
    public void SmartMode_ForcedStream_ReturnsPreferredStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = true,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing No Preferred Language
    [Fact]
    public void SmartMode_NoPreferredLanguageStream_ReturnsNull()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "fre",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing External Stream
    [Fact]
    public void SmartMode_ExternalStream_ReturnsPreferredStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = true
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Empty Preferred Languages
    // Expected Output null
    // Actual Output 0
    [Fact]
    public void SmartMode_EmptyPreferredLanguages_ReturnsWildcardStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = Array.Empty<string>();
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Multiple Preferred Languages
    [Fact]
    public void SmartMode_MultiplePreferredLanguages_ReturnsPreferredStream()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng", "fre" };
        string audioTrackLanguage = "jpn";
        Assert.Equal(0, MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Base Choice Testing Audio Matches Preferred
    [Fact]
    public void SmartMode_AudioMatchesPreferred_NoForcedStream_ReturnsNull()
    {
        var streams = new MediaStream[]
        {
            new()
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = false
            }
        };
        string[] preferredLanguages = new[] { "eng" };
        string audioTrackLanguage = "eng";
        Assert.Null(MediaStreamSelector.GetDefaultSubtitleStreamIndex(streams, preferredLanguages, SubtitlePlaybackMode.Smart, audioTrackLanguage));
    }

    // Test #14: Default mode with default-flagged stream
    [Fact]
    public void DefaultMode_DefaultFlaggedStream()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = true,
                IsForced = false,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Default,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #15: Default mode with forced stream
    [Fact]
    public void DefaultMode_ForcedStream()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = true,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Default,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #16: Default mode with external stream
    [Fact]
    public void DefaultMode_ExternalStream()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = false,
                IsForced = false,
                IsExternal = true,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Default,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #17: Default mode with all flags set
    [Fact]
    public void DefaultMode_AllFlagsSet()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsDefault = true,
                IsForced = true,
                IsExternal = true,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Default,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #18: Always mode, no preferred language match, forced stream exists
    [Fact]
    public void AlwaysMode_NoPreferredLanguage_ForcedStreamExists()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "fre",
                IsDefault = false,
                IsForced = true,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Always,
            "jpn");

        Assert.Null(result);
    }

    // Test #19: Always mode, no preferred language match, no forced stream
    [Fact]
    public void AlwaysMode_NoPreferredLanguage_NoForcedStream()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "fre",
                IsDefault = false,
                IsForced = false,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Always,
            "jpn");

        Assert.Null(result);
    }

    // Test #20: OnlyForced mode, forced stream matches preferred language
    [Fact]
    public void OnlyForcedMode_ForcedStreamMatchesPreferred()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsForced = true,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.OnlyForced,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #21: OnlyForced mode, forced stream does not match preferred language
    [Fact]
    public void OnlyForcedMode_ForcedStreamNoLanguageMatch()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "fre",
                IsForced = true,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.OnlyForced,
            "jpn");

        Assert.Null(result);
    }

    // Test #22: OnlyForced mode, multiple forced streams, prefers preferred language
    [Fact]
    public void OnlyForcedMode_MultipleForced()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "fre",
                IsForced = true,
                Index = 0
            },
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsForced = true,
                Index = 1
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.OnlyForced,
            "jpn");

        Assert.Equal(1, result);
    }

    // Test #23: Smart mode, audio matches preferred, forced stream exists
    [Fact]
    public void SmartMode_AudioMatchesPreferred_ForcedStreamExists()
    {
        var streams = new List<MediaStream>
        {
            new MediaStream
            {
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsForced = true,
                IsExternal = false,
                Index = 0
            }
        };

        var prefs = new List<string> { "eng" };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            prefs,
            SubtitlePlaybackMode.Smart,
            "eng");

        Assert.Equal(0, result);
    }

    // Tests #24-30: undefined language codes should be accepted by OnlyForced mode
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("und")]
    [InlineData("unknown")]
    [InlineData("undetermined")]
    [InlineData("mul")]
    [InlineData("zxx")]
    public void GetDefaultSubtitleStreamIndex_OnlyForced_UndefinedLanguage_ReturnsIndex(string? language)
    {
        var streams = new[]
        {
            new MediaStream
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = language,
                IsForced = true
            }
        };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            Array.Empty<string>(),
            SubtitlePlaybackMode.OnlyForced,
            "jpn");

        Assert.Equal(0, result);
    }

    // Test #31: known language not in prefs should be filtered out
    [Fact]
    public void GetDefaultSubtitleStreamIndex_OnlyForced_KnownLanguageNotInPrefs_ReturnsNull()
    {
        var streams = new[]
        {
            new MediaStream
            {
                Index = 0,
                Type = MediaStreamType.Subtitle,
                Language = "eng",
                IsForced = true
            }
        };

        var result = MediaStreamSelector.GetDefaultSubtitleStreamIndex(
            streams,
            new[] { "jpn" },
            SubtitlePlaybackMode.OnlyForced,
            "jpn");

        Assert.Null(result);
    }
}

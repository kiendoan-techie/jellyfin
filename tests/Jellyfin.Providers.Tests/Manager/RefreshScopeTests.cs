using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Audio;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Providers.Manager;
using Xunit;

namespace Jellyfin.Providers.Tests.Manager
{
    public class RefreshScopeTests
    {
        [Theory]
        // The same item, a folder and something inside it: one waits for the other.
        [InlineData("/media/TV/Show A", "/media/TV/Show A", true)]
        [InlineData("/media/TV/Show A/", "/media/TV/Show A", true)]
        [InlineData("/media/TV", "/media/TV/Show A", true)]
        [InlineData("/media/TV/Show A/Season 1/e01.mkv", "/media/TV/Show A", true)]
        [InlineData("/media/TV/show a", "/media/TV/Show A", true)]
        [InlineData("/", "/media/TV/Show A", true)]
        // Separate shows, movies or libraries: side by side.
        [InlineData("/media/TV/Show A", "/media/TV/Show B", false)]
        [InlineData("/media/TV/Show A", "/media/TV/Show AB", false)]
        [InlineData("/media/TV/Show A/e01.mkv", "/media/TV/Show A/e02.mkv", false)]
        [InlineData("/media/TV", "/media/Movies", false)]
        public void Overlaps_ComparesPaths(string a, string b, bool expected)
        {
            Assert.Equal(expected, RefreshScope.Overlaps(a, b));
            Assert.Equal(expected, RefreshScope.Overlaps(b, a));
        }

        [Fact]
        public void Overlaps_RefreshWithoutScope_RunsAlone()
        {
            Assert.True(RefreshScope.Overlaps(null, "/media/TV/Show A"));
            Assert.True(RefreshScope.Overlaps("/media/TV/Show A", null));
            Assert.True(RefreshScope.Overlaps(null, null));
        }

        [Fact]
        public void Of_ItemsThatGatherFromManyFolders_HaveNoScope()
        {
            Assert.Null(RefreshScope.Of(new CollectionFolder { Path = "/config/root/default/TV" }));
            Assert.Null(RefreshScope.Of(new AggregateFolder { Path = "/config/root" }));
            Assert.Null(RefreshScope.Of(new MusicArtist { Path = "/media/Music/Artist" }));
            Assert.Null(RefreshScope.Of(new BoxSet { Path = "/config/data/collections/Set" }));
        }
    }
}

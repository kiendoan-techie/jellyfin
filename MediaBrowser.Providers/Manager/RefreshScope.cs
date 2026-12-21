using System;
using System.IO;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Audio;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Playlists;

namespace MediaBrowser.Providers.Manager
{
    /// <summary>
    /// What part of the library a queued refresh may change, so refreshes that cannot touch the same items can run side by side.
    /// </summary>
    internal static class RefreshScope
    {
        /// <summary>
        /// Gets the path a refresh of <paramref name="item"/> stays within: the item's own file or folder. A folder's
        /// refresh also validates its children, which all live below that folder.
        /// </summary>
        /// <param name="item">The item about to be refreshed.</param>
        /// <returns>The path, or <c>null</c> when the refresh can reach items anywhere (it then runs alone).</returns>
        public static string? Of(BaseItem item)
        {
            // Libraries, the roots and artists gather items from many folders; collections and playlists link items
            // that live elsewhere.
            if (item is CollectionFolder or AggregateFolder or UserRootFolder or MusicArtist or BoxSet or Playlist)
            {
                return null;
            }

            if (!item.IsFileProtocol || string.IsNullOrEmpty(item.Path))
            {
                return null;
            }

            return item.Path;
        }

        /// <summary>
        /// Whether two refreshes may touch the same items: either runs alone, they are the same path, or one is inside the other.
        /// </summary>
        /// <param name="a">The first refresh's scope (see <see cref="Of"/>).</param>
        /// <param name="b">The second refresh's scope.</param>
        /// <returns><c>true</c> when they must not run at the same time.</returns>
        public static bool Overlaps(string? a, string? b)
        {
            if (a is null || b is null)
            {
                return true;
            }

            var left = Path.TrimEndingDirectorySeparator(a);
            var right = Path.TrimEndingDirectorySeparator(b);

            // Case-insensitive on purpose: treating two paths that differ only in case as overlapping only costs a wait.
            return left.Equals(right, StringComparison.OrdinalIgnoreCase) || Contains(left, right) || Contains(right, left);
        }

        private static bool Contains(string parent, string path)
            => path.Length > parent.Length
                && path.StartsWith(parent, StringComparison.OrdinalIgnoreCase)
                && (Path.EndsInDirectorySeparator(parent) // a root such as "/"
                    || path[parent.Length] == Path.DirectorySeparatorChar
                    || path[parent.Length] == Path.AltDirectorySeparatorChar);
    }
}

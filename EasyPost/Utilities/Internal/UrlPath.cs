using System;
using EasyPost.Exceptions.General;

namespace EasyPost.Utilities.Internal
{
    /// <summary>
    ///     Utility methods for building EasyPost API request paths.
    /// </summary>
    public static class UrlPath
    {
        /// <summary>
        ///     Encode a caller-supplied value (usually an object ID) so it stays a single URL path segment.
        ///     <see cref="Uri.EscapeDataString(string)"/> escapes <c>/</c>, <c>?</c>, <c>#</c> and <c>%</c>, but leaves <c>.</c> alone,
        ///     so the dot segments <c>.</c> and <c>..</c> (and the empty string) are rejected outright.
        /// </summary>
        /// <param name="value">The path parameter, usually an object ID.</param>
        /// <returns>The encoded segment.</returns>
        /// <exception cref="InvalidParameterError">If the value is empty, <c>.</c> or <c>..</c>.</exception>
        public static string Segment(string? value)
        {
            if (string.IsNullOrEmpty(value) || value == "." || value == "..")
            {
                throw new InvalidParameterError("path parameter", $"\"{value}\" cannot be used as a path segment.");
            }

            return Uri.EscapeDataString(value);
        }

        /// <summary>
        ///     Check that an endpoint has no empty, <c>.</c> or <c>..</c> segment. Literal endpoints in this library never
        ///     contain one, so such a segment can only come from an unencoded path parameter, and <see cref="Uri"/> would
        ///     otherwise resolve it into a different API resource.
        /// </summary>
        /// <param name="endpoint">The endpoint, relative to the API version (e.g. <c>shipments/shp_123/buy</c>).</param>
        /// <exception cref="InvalidParameterError">If the endpoint has an empty, <c>.</c> or <c>..</c> segment.</exception>
        public static void CheckSegments(string endpoint)
        {
            foreach (string segment in endpoint.TrimStart('/').Split('/'))
            {
                if (segment.Length == 0 || segment == "." || segment == "..")
                {
                    throw new InvalidParameterError("endpoint", $"\"{endpoint}\" has an empty or dot path segment.");
                }
            }
        }
    }
}

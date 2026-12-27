// SPDX-License-Identifier: MPL-2.0
// ReSharper disable CheckNamespace EmptyNamespace RedundantNameQualifier UseSymbolAlias
namespace Emik.Morsels;

/// <summary>Provides methods to turn <see cref="Version"/> into a <see cref="string"/>.</summary>
static partial class VersionConciseStringFactory
{
    /// <summary>Gets the short display form of the version.</summary>
    /// <param name="version">The <see cref="Version"/> to convert.</param>
    /// <param name="prefix">The prefix to use.</param>
    /// <returns>The full name of the parameter <paramref name="version"/>.</returns>
    [Pure]
    public static string ToShortString(this Version? version, string? prefix = "v")
#if NO_SYSTEM_MEMORY
        =>
            version is not { Major: var major, Minor: var minor, Build: var build, Revision: var revision }
                ? $"{prefix}0"
                : 0 switch
                {
                    _ when revision > 0 => $"{prefix}{major}.{minor}.{build}.{revision}",
                    _ when build > 0 => $"{prefix}{major}.{minor}.{build}",
                    _ when minor > 0 => $"{prefix}{major}.{minor}",
                    _ => $"{prefix}{major}",
                };
#else
    {
        if (version is not { Major: var major, Minor: var minor, Build: var build, Revision: var revision })
            return $"{prefix}0";

        var pre = prefix.AsSpan();

        var length = pre.Length +
            major.DigitCount() +
            0 switch
            {
                _ when revision > 0 => minor.DigitCount() + build.DigitCount() + revision.DigitCount() + 3,
                _ when build > 0 => minor.DigitCount() + build.DigitCount() + 2,
                _ when minor > 0 => minor.DigitCount() + 1,
                _ => 0,
            };

        Span<char> span = stackalloc char[length];
        Format(span, version, pre);
        return span.ToString();
    }

    static void Format(scoped Span<char> span, Version? version, scoped ReadOnlySpan<char> prefix)
    {
        static void PushLast([NonNegativeValue] int next, scoped ref Span<char> span)
        {
            if (!next.TryFormat(span, out var charsWritten))
                System.Diagnostics.Debug.Fail("TryFormat");

            span = span.UnsafelySkip(charsWritten);
        }

        static void Push([NonNegativeValue] int next, scoped ref Span<char> span)
        {
            PushLast(next, ref span);
            span[0] = '.';
            span = span.UnsafelySkip(1);
        }

        var length = prefix.Length;
        prefix.CopyTo(span);
        span = span.UnsafelySkip(length);

        switch (version)
        {
            case { Major: var major, Minor: var minor, Build: var build, Revision: > 0 and var revision }:
                Push(major, ref span);
                Push(minor, ref span);
                Push(build, ref span);
                PushLast(revision, ref span);
                break;
            case { Major: var major, Minor: var minor, Build: > 0 and var build }:
                Push(major, ref span);
                Push(minor, ref span);
                PushLast(build, ref span);
                break;
            case { Major: var major, Minor: > 0 and var minor }:
                Push(major, ref span);
                PushLast(minor, ref span);
                break;
            case { Major: var major }:
                PushLast(major, ref span);
                break;
        }

        System.Diagnostics.Debug.Assert(span.IsEmpty, $"span is drained and not {span.Length} characters long");
    }
#endif
}

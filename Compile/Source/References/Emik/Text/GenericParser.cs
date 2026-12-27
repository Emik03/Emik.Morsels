// SPDX-License-Identifier: MPL-2.0
// ReSharper disable once CheckNamespace
namespace Emik.Morsels;

/// <summary>Provides extension methods to convert representations of text into destination types.</summary>
// ReSharper disable RedundantNameQualifier
static partial class GenericParser
{
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this string? s) => Parse<T>(s, out _);

    /// <summary>Parses the <see cref="string"/> into a <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The type to parse into.</typeparam>
    /// <param name="s">The buffer source.</param>
    /// <param name="success">Whether the parsing was successful.</param>
    /// <returns>The parsed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this string? s, out bool success) =>
        typeof(string) == typeof(T) && (success = true)
            ? (T?)(object?)s
            : FindTryParseFor<T>.WithString(s, out success);
#if !NO_SYSTEM_MEMORY
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this scoped ReadOnlySpan<byte> s) => Parse<T>(s, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this scoped ReadOnlySpan<byte> s, out bool success) =>
        typeof(string) == typeof(T) && (success = true)
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP
            ? (T)(object)Encoding.UTF8.GetString(s)
#else
            ? (T)(object)Encoding.UTF8.GetString(s.ToArray())
#endif
            : FindTryParseFor<T>.WithByteSpan(s, out success);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this scoped ReadOnlySpan<char> s) => Parse<T>(s, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? Parse<T>(this scoped ReadOnlySpan<char> s, out bool success) =>
        typeof(string) == typeof(T) && (success = true)
            ? (T)(object)s.ToString()
            : FindTryParseFor<T>.WithCharSpan(s, out success);
#endif
#if NET7_0_OR_GREATER
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this string? s)
        where T : IParsable<T> =>
        IParse<T>(s, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this string? s, IFormatProvider? provider)
        where T : IParsable<T> =>
        IParse<T>(s, provider, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    // ReSharper disable OutParameterValueIsAlwaysDiscarded.Global
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this string? s, out bool success)
        where T : IParsable<T> =>
        (success = T.TryParse(s, CultureInfo.InvariantCulture, out var result)) ? result : default;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this string? s, IFormatProvider? provider, out bool success)
        where T : IParsable<T> =>
        (success = T.TryParse(s, provider, out var result)) ? result : default;
#if NET8_0_OR_GREATER
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<byte> s)
        where T : IUtf8SpanParsable<T> =>
        IParse<T>(s, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<byte> s, IFormatProvider? provider)
        where T : IUtf8SpanParsable<T> =>
        IParse<T>(s, provider, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<byte> s, out bool success)
        where T : IUtf8SpanParsable<T> =>
        (success = T.TryParse(s, CultureInfo.InvariantCulture, out var result)) ? result : default;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<byte> s, IFormatProvider? provider, out bool success)
        where T : IUtf8SpanParsable<T> =>
        (success = T.TryParse(s, provider, out var result)) ? result : default;
#endif
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<char> s)
        where T : ISpanParsable<T> =>
        IParse<T>(s, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<char> s, IFormatProvider? provider)
        where T : ISpanParsable<T> =>
        IParse<T>(s, provider, out _);

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<char> s, out bool success)
        where T : ISpanParsable<T> =>
        (success = T.TryParse(s, CultureInfo.InvariantCulture, out var result)) ? result : default;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParse<T>(this scoped ReadOnlySpan<char> s, IFormatProvider? provider, out bool success)
        where T : ISpanParsable<T> =>
        (success = T.TryParse(s, provider, out var result)) ? result : default;
#endif
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? ParseOrNull<T>(this string? s)
        where T : struct =>
        Parse<T>(s, out var success) is var value && success ? value : null;
#if !NO_SYSTEM_MEMORY
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? ParseOrNull<T>(this scoped ReadOnlySpan<byte> s)
        where T : struct =>
        Parse<T>(s, out var success) is var value && success ? value : null;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? ParseOrNull<T>(this scoped ReadOnlySpan<char> s)
        where T : struct =>
        Parse<T>(s, out var success) is var value && success ? value : null;
#endif
#if NET7_0_OR_GREATER
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this string? s)
        where T : struct, IParsable<T> =>
        T.TryParse(s, CultureInfo.InvariantCulture, out var result) ? result : null;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this string? s, IFormatProvider? provider)
        where T : struct, IParsable<T> =>
        T.TryParse(s, provider, out var result) ? result : null;
#if NET8_0_OR_GREATER
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this scoped ReadOnlySpan<byte> s)
        where T : struct, IUtf8SpanParsable<T> =>
        T.TryParse(s, CultureInfo.InvariantCulture, out var result) ? result : null;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this scoped ReadOnlySpan<byte> s, IFormatProvider? provider)
        where T : struct, IUtf8SpanParsable<T> =>
        T.TryParse(s, provider, out var result) ? result : null;
#endif
    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this scoped ReadOnlySpan<char> s)
        where T : struct, ISpanParsable<T> =>
        T.TryParse(s, CultureInfo.InvariantCulture, out var result) ? result : null;

    /// <inheritdoc cref="Parse{T}(string, out bool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static T? IParseOrNull<T>(this scoped ReadOnlySpan<char> s, IFormatProvider? provider)
        where T : struct, ISpanParsable<T> =>
        T.TryParse(s, provider, out var result) ? result : null;
#endif
    static class FindTryParseFor<T>
    {
#if !NO_SYSTEM_MEMORY
        [Pure] // ReSharper disable once MemberCanBePrivate.Local
        public delegate T? ByteParser(in ReadOnlySpan<byte> s, out bool success);

        [Pure]
        public delegate T? CharParser(in ReadOnlySpan<char> s, out bool success);

        [Pure]
        delegate bool InByteParser(ReadOnlySpan<byte> s, CultureInfo info, out T? result);

        [Pure]
        delegate bool InCharParser(ReadOnlySpan<char> s, CultureInfo info, out T? result);

        [Pure]
        delegate bool InEnumByteParser(ReadOnlySpan<byte> s, bool ignoreCase, out T? result);

        [Pure]
        delegate bool InEnumCharParser(ReadOnlySpan<char> s, bool ignoreCase, out T? result);

        [Pure]
        delegate bool InNumberByteParser(ReadOnlySpan<byte> s, NumberStyles style, CultureInfo info, out T? result);

        [Pure]
        delegate bool InNumberCharParser(ReadOnlySpan<char> s, NumberStyles style, CultureInfo info, out T? result);
#endif
        [Pure]
        public delegate T? Parser(in string? s, out bool success);

        [Pure]
        delegate bool InEnumParser(string? s, bool ignoreCase, out T? result);

        [Pure]
        delegate bool InNumberParser(string? s, NumberStyles style, CultureInfo info, out T? result);

        [Pure]
        delegate bool InParser(string? s, CultureInfo info, out T? result);

        const BindingFlags Flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy;
#if !NO_SYSTEM_MEMORY
        static readonly InByteParser? s_byteParse = Make<InByteParser>();

        static readonly InCharParser? s_charParse = Make<InCharParser>();

        static readonly InEnumByteParser? s_byteParseEnum = Make<InEnumByteParser>();

        static readonly InEnumCharParser? s_charParseEnum = Make<InEnumCharParser>();

        static readonly InNumberByteParser? s_byteParseNumber = Make<InNumberByteParser>();

        static readonly InNumberCharParser? s_charParseNumber = Make<InNumberCharParser>();
#endif
        static readonly InEnumParser? s_parseEnum = Make<InEnumParser>();

        static readonly InNumberParser? s_parseNumber = Make<InNumberParser>();

        static readonly InParser? s_parse = Make<InParser>();

        public static Parser WithString { [MethodImpl(MethodImplOptions.AggressiveInlining), Pure] get; } =
            s_parseNumber is not null ? ParseNumberInvoker :
            s_parseEnum is not null ? ParseEnumInvoker :
            s_parse is not null ? ParseInvoker : FailedParseInvoker;
#if !NO_SYSTEM_MEMORY
        public static ByteParser WithByteSpan { [MethodImpl(MethodImplOptions.AggressiveInlining), Pure] get; } =
            s_byteParseNumber is not null ? ByteParseNumberInvoker :
            s_byteParseEnum is not null ? ByteParseEnumInvoker :
            s_byteParse is not null ? ByteParseInvoker : ByteFailedParseInvoker;

        public static CharParser WithCharSpan { [MethodImpl(MethodImplOptions.AggressiveInlining), Pure] get; } =
            s_charParseNumber is not null ? CharParseNumberInvoker :
            s_charParseEnum is not null ? CharParseEnumInvoker :
            s_charParse is not null ? CharParseInvoker : CharFailedParseInvoker;

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ByteFailedParseInvoker(in ReadOnlySpan<byte> _, out bool b)
        {
            b = false;
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ByteParseInvoker(in ReadOnlySpan<byte> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_byteParse is not null, "s_byteParse must be initialized");
            b = s_byteParse(s, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ByteParseEnumInvoker(in ReadOnlySpan<byte> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_byteParseEnum is not null, "s_byteParseEnum must be initialized");
            b = s_byteParseEnum(s, true, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ByteParseNumberInvoker(in ReadOnlySpan<byte> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_byteParseNumber is not null, "s_byteParseNumber must be initialized");
            b = s_byteParseNumber(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? CharFailedParseInvoker(in ReadOnlySpan<char> _, out bool b)
        {
            b = false;
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? CharParseInvoker(in ReadOnlySpan<char> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_charParse is not null, "s_charParse must be initialized");
            b = s_charParse(s, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? CharParseEnumInvoker(in ReadOnlySpan<char> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_charParseEnum is not null, "s_charParseEnum must be initialized");
            b = s_charParseEnum(s, true, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? CharParseNumberInvoker(in ReadOnlySpan<char> s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_charParseNumber is not null, "s_charParseNumber must be initialized");
            b = s_charParseNumber(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
            return result;
        }
#endif
        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? FailedParseInvoker(in string? _, out bool b)
        {
            b = false;
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ParseInvoker(in string? s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_parse is not null, "s_parse must be initialized");
            b = s_parse(s, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ParseEnumInvoker(in string? s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_parseEnum is not null, "s_parseEnum must be initialized");
            b = s_parseEnum(s, true, out var result);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
        static T? ParseNumberInvoker(in string? s, out bool b)
        {
            System.Diagnostics.Debug.Assert(s_parseNumber is not null, "s_parseNumber must be initialized");
            b = s_parseNumber(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        [Pure]
        static TDelegate? Make<TDelegate>()
            where TDelegate : Delegate =>
            typeof(T)
               .GetMethods(Flags)
               .Where(x => x.Name is nameof(int.TryParse))
               .Select(x => x.IsGenericMethodDefinition && x.GetGenericArguments() is { Length: 1 } ? TryCoerce(x) : x)
               .Select(x => Delegate.CreateDelegate(typeof(TDelegate), x, false))
               .OfType<TDelegate>()
               .FirstOrDefault();

        [MustUseReturnValue] // ReSharper disable RedundantNameQualifier
        static System.Reflection.MethodInfo TryCoerce(System.Reflection.MethodInfo x)
        {
            try
            {
                return x.MakeGenericMethod(typeof(T));
            }
            catch (ArgumentException)
            {
                return x;
            }
        }
    }
}

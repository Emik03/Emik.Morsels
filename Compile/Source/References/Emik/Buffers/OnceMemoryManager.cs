// SPDX-License-Identifier: MPL-2.0
// ReSharper disable once CheckNamespace EmptyNamespace
namespace Emik.Morsels;
#if !NO_SYSTEM_MEMORY
/// <summary>Encapsulates a single value to be exposed as a <see cref="Memory{T}"/> of size 1.</summary>
/// <typeparam name="T">The type of value.</typeparam>
/// <param name="value">The value to encapsulate.</param>
sealed partial class OnceMemoryManager<T>(T value) : MemoryManager<T>, IEnumerable<T>
{
    GCHandle _gc;

    T _value = value;

    /// <summary>Wraps the <typeparamref name="T"/> instance into the <see cref="OnceMemoryManager{T}"/>.</summary>
    /// <param name="value">The value to wrap.</param>
    /// <returns>The wrapped value.</returns>
    public static explicit operator OnceMemoryManager<T>(T value) => new(value);

    /// <summary>Creates a new <see cref="ReadOnlySpan{T}"/> of length 1 around the specified reference.</summary>
    /// <param name="reference">A reference to data.</param>
    /// <returns>The created span over the parameter <paramref name="reference"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static ReadOnlySpan<T> In(in T reference) =>
#if NET7_0_OR_GREATER
        new(LValue(reference));
#elif NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
        MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(reference), 1);
#else
        new([reference]);
#endif

    /// <summary>Creates a new <see cref="Span{T}"/> of length 1 around the specified reference.</summary>
    /// <param name="reference">A reference to data.</param>
    /// <returns>The created span over the parameter <paramref name="reference"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public static Span<T> Ref(ref T reference) =>
#if NET7_0_OR_GREATER
        new(ref reference);
#elif NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
        MemoryMarshal.CreateSpan(ref reference, 1);
#else
        new([reference]);
#endif
    /// <summary>Turns the expression into an l-value.</summary>
    /// <typeparam name="T">The type of value.</typeparam>
    /// <param name="expression">The value to return.</param>
    /// <returns>The parameter <paramref name="expression"/> by reference.</returns>
    public static ref readonly T LValue(in T expression) => ref expression;

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#pragma warning disable IDISP010 // https://github.com/DotNetAnalyzers/IDisposableAnalyzers/issues/575
    protected override void Dispose(bool disposing)
#pragma warning restore IDISP010
    {
        if (_gc.IsAllocated)
            _gc.Free();
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override void Unpin() => Dispose(true);

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    public IEnumerator<T> GetEnumerator() =>
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
        MemoryMarshal.ToEnumerable<T>(Memory).GetEnumerator();
#else
        ((IEnumerable<T>)[_value]).GetEnumerator();
#endif
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining), MustUseReturnValue]
    // ReSharper disable once RedundantUnsafeContext
    public override unsafe MemoryHandle Pin(int elementIndex = 0) =>
        typeof(T).IsValueType ? default :
        elementIndex is not 0 ? throw new() :
        new((void*)(_gc.IsAllocated ? _gc : _gc = GCHandle.Alloc(_value, GCHandleType.Pinned)).AddrOfPinnedObject());

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining), Pure]
    public override Span<T> GetSpan() => Ref(ref _value);
}
#endif

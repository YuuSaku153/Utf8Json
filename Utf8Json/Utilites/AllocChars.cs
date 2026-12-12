using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Manages character buffer allocation with automatic strategy selection based on size.<br/>
    /// サイズに応じて自動的に割当戦略を選択する文字バッファの割当を管理します。
    /// </summary>
    internal ref struct AllocChars : IDisposable
    {
        /// <summary>
        /// The default stack allocation length for characters.<br/>
        /// 文字のデフォルトスタック割当長です。
        /// </summary>
        public const int CharsStackAllocLength = 1024 / sizeof(char);

        /// <summary>
        /// The threshold above which native memory allocation is used instead of array pooling.<br/>
        /// アレイプーリングではなくネイティブメモリ割当が使用される閾値です。
        /// </summary>
        private const int CharsPoolSharedThreshold = 1024 * 1024 / sizeof(char);

        /// <summary>
        /// Gets the allocated character span.<br/>
        /// 割当された文字スパンを取得します。
        /// </summary>
        public Span<char> Span { get; private set; }

        private char[]? _arrayPool = null;
        private Span<char> _native = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocChars"/> struct with a specified length and stack buffer.<br/>
        /// 指定された長さとスタックバッファを使用して、<see cref="AllocChars"/> の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="length">The length of the character buffer to allocate.<br/>
        /// 割当する文字バッファの長さです。</param>
        /// <param name="stackBuffer">The stack buffer to use if the length is within stack allocation limits.<br/>
        /// 長さがスタック割当制限内である場合に使用するスタックバッファです。</param>
        public AllocChars(int length, Span<char> stackBuffer)
        {
            if (CharsPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                Span = stackBuffer;
            }

            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocChars"/> struct with the specified length.<br/>
        /// 指定された長さで <see cref="AllocChars"/> の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="length">The length of the character buffer to allocate.<br/>
        /// 割当する文字バッファの長さです。</param>
        public AllocChars(int length)
        {
            if (CharsPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }

            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Releases all resources used by the <see cref="AllocChars"/> instance.<br/>
        /// <see cref="AllocChars"/> インスタンスによって使用されるすべてのリソースを解放します。
        /// </summary>
        public void Dispose()
        {
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }
            if (_arrayPool != null)
            {
                ArrayPool<char>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }
            Span = default;
        }

        /// <summary>
        /// Allocates native memory for the specified size.<br/>
        /// 指定されたサイズに対してネイティブメモリを割当します。
        /// </summary>
        /// <param name="size">The size in characters to allocate.<br/>
        /// 割当するサイズ（文字単位）です。</param>
        /// <returns>A <see cref="Span{T}"/> wrapping the allocated native memory.<br/>
        /// 割当されたネイティブメモリをラップする <see cref="Span{T}"/> です。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<char> AllocNativeMemory(int size)
        {
            void* ptr = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size * sizeof(char));
            return new Span<char>(ptr, size);
        }

        /// <summary>
        /// Frees native memory from the specified span.<br/>
        /// 指定されたスパンからネイティブメモリを解放します。
        /// </summary>
        /// <param name="span">The span containing the native memory to free.<br/>
        /// 解放するネイティブメモリを含むスパンです。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<char> span)
        {
            ref char firstElement = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(span);
            char* ptr = (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref firstElement);
            System.Runtime.InteropServices.NativeMemory.Free(ptr);
        }
    }

}

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Provides a ref struct for managing byte arrays with automatic memory allocation strategy based on size.<br/>
    /// サイズに基づいて自動的なメモリ割り当て戦略を持つバイト配列を管理するための ref 構造体を提供します。
    /// </summary>
    internal ref struct AllocBytes : IDisposable
    {
        public const int BytesStackAllocLength = 1024 / sizeof(byte);
        private const int BytesPoolSharedThreshold = 1024 * 1024 / sizeof(byte);

        /// <summary>
        /// Gets the allocated byte span with the specified length.<br/>
        /// 指定された長さの割り当てられたバイトスパンを取得します。
        /// </summary>
        public Span<byte> Span { get; private set; }
        private byte[]? _arrayPool = null;
        private Span<byte> _native = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocBytes"/> struct with the specified length and stack buffer.<br/>
        /// 指定された長さとスタックバッファを使用して、<see cref="AllocBytes"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="length">The length of the byte array to allocate.<br/>
        /// 割り当てるバイト配列の長さ。</param>
        /// <param name="stackBuffer">The stack-allocated buffer to use if the length is within stack allocation threshold.<br/>
        /// 長さがスタック割り当て閾値内である場合に使用するスタック割り当てバッファ。</param>
        public AllocBytes(int length, Span<byte> stackBuffer)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                Span = stackBuffer;
            }

            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocBytes"/> struct with the specified length.<br/>
        /// 指定された長さを使用して、<see cref="AllocBytes"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="length">The length of the byte array to allocate.<br/>
        /// 割り当てるバイト配列の長さ。</param>
        public AllocBytes(int length)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }

            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Releases all resources used by the <see cref="AllocBytes"/> instance.<br/>
        /// <see cref="AllocBytes"/> インスタンスによって使用されるすべてのリソースを解放します。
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
                ArrayPool<byte>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }
            Span = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<byte> AllocNativeMemory(int size)
        {
            void* ptr = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size * sizeof(byte));
            return new Span<byte>(ptr, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<byte> span)
        {
            ref byte firstElement = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(span);
            byte* ptr = (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref firstElement);
            System.Runtime.InteropServices.NativeMemory.Free(ptr);
        }
    }

}

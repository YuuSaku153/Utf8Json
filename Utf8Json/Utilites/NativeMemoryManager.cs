using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents a native memory block for managed types that are unmanaged.<br/>
    /// 未管理型であるジェネリック型 T 用のネイティブメモリブロックを表します。
    /// </summary>
    /// <typeparam name="T">The unmanaged type to manage.<br/>管理する未管理型。</typeparam>
    internal sealed unsafe class NativeMemoryManager<T> : MemoryManager<T> where T : unmanaged
    {
        private T* _pointer;
        private int _length;

        /// <summary>
        /// Initializes a new instance of the <see cref="NativeMemoryManager{T}"/> class with the specified length.<br/>
        /// 指定された長さを持つ <see cref="NativeMemoryManager{T}"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="length">The number of elements to allocate.<br/>割り当てる要素の数。</param>
        public unsafe NativeMemoryManager(int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            _pointer = (T*)NativeMemory.Alloc((nuint)length, (nuint)sizeof(T));
            _length = length;
        }

        /// <summary>
        /// Returns a span of the memory.<br/>
        /// メモリのスパンを返します。
        /// </summary>
        /// <returns>A span of the allocated memory.<br/>割り当てられたメモリのスパン。</returns>
        public override Span<T> GetSpan() => new Span<T>(_pointer, _length);

        /// <summary>
        /// Pins the memory at the specified element index.<br/>
        /// 指定された要素インデックスでメモリをピン留めします。
        /// </summary>
        /// <param name="elementIndex">The index of the element to pin.<br/>ピン留めする要素のインデックス。</param>
        /// <returns>A handle to the pinned memory.<br/>ピン留めされたメモリのハンドル。</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="elementIndex"/> is negative or greater than or equal to <see cref="_length"/>.<br/>
        /// <paramref name="elementIndex"/> が負、または <see cref="_length"/> 以上である場合にスローされます。</exception>
        public override MemoryHandle Pin(int elementIndex = 0)
        {
            if (elementIndex < 0 || elementIndex >= _length)
                throw new ArgumentOutOfRangeException(nameof(elementIndex));

            return new MemoryHandle(_pointer + elementIndex);
        }

        /// <summary>
        /// Unpins the memory.<br/>
        /// メモリのピン留めを解除します。
        /// </summary>
        public override void Unpin() { }

        /// <summary>
        /// Releases the native memory.<br/>
        /// ネイティブメモリを解放します。
        /// </summary>
        /// <param name="disposing"><see langword="true"/> to release managed and unmanaged resources; <see langword="false"/> to release only unmanaged resources.<br/>
        /// 管理リソースと未管理リソースの両方を解放する場合は <see langword="true"/>。未管理リソースのみを解放する場合は <see langword="false"/>。</param>
        protected override void Dispose(bool disposing)
        {
            if (_pointer != null)
            {
                NativeMemory.Free(_pointer);
                _pointer = null;
            }
        }

        /// <summary>
        /// Releases all resources used by this instance.<br/>
        /// このインスタンスで使用されるすべてのリソースを解放します。
        /// </summary>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }

}
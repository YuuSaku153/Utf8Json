using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents a segment in a read-only sequence of UTF-8 JSON internal elements.<br/>
    /// UTF-8 JSON 内部要素の読み取り専用シーケンス内のセグメントを表します。
    /// </summary>
    internal sealed class Utf8JsonInternalElementSegment : ReadOnlySequenceSegment<Utf8JsonInternalElement>
    {
        /// <summary>
        /// Gets the memory buffer containing the UTF-8 JSON internal elements.<br/>
        /// UTF-8 JSON 内部要素を含むメモリバッファを取得します。
        /// </summary>
        public Memory<Utf8JsonInternalElement> Array;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonInternalElementSegment"/> class.<br/>
        /// <see cref="Utf8JsonInternalElementSegment"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="array">
        /// The memory buffer to store the UTF-8 JSON internal elements.<br/>
        /// UTF-8 JSON 内部要素を格納するメモリバッファ。
        /// </param>
        public Utf8JsonInternalElementSegment(Memory<Utf8JsonInternalElement> array)
        {
            Array = array;
            Memory = array;
            RunningIndex = 0;
        }

        /// <summary>
        /// Appends a new segment with the specified array to this sequence.<br/>
        /// このシーケンスに指定された配列を持つ新しいセグメントを追加します。
        /// </summary>
        /// <param name="array">
        /// The memory buffer for the new segment's UTF-8 JSON internal elements.<br/>
        /// 新しいセグメントの UTF-8 JSON 内部要素用のメモリバッファ。
        /// </param>
        /// <returns>
        /// The newly created segment that was appended to the sequence.<br/>
        /// シーケンスに追加された新しく作成されたセグメント。
        /// </returns>
        public Utf8JsonInternalElementSegment Append(Memory<Utf8JsonInternalElement> array)
        {
            var nextSegment = new Utf8JsonInternalElementSegment(array)
            {
                RunningIndex = RunningIndex + Memory.Length
            };
            Next = nextSegment;
            return nextSegment;
        }
    }

}

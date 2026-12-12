using System;
using System.Text;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace YuuSaku.Text.Utf8Json
{
    public readonly partial struct Utf8JsonElement
    {
        /// <summary>
        /// Provides helper methods for processing byte sequences in object enumeration.<br/>
        /// オブジェクト列挙でバイトシーケンスを処理するためのヘルパーメソッドを提供します。
        /// </summary>
        internal struct ByteSequenceHelper
        {
            private Utf8StringSequence _sequence;
            private long _position;

            /// <summary>
            /// Initializes a new instance of the <see cref="ByteSequenceHelper"/> struct.<br/>
            /// <see cref="ByteSequenceHelper"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="element">The JSON element to extract the sequence from.<br/>シーケンスを抽出する JSON 要素。</param>
            public ByteSequenceHelper(in Utf8JsonElement element)
            {
                _position = element._element.Position;
                _sequence = element._document.GetJsonSequence(_position);
            }

            /// <summary>
            /// Seeks to the specified position in the sequence.<br/>
            /// シーケンス内の指定された位置に移動します。
            /// </summary>
            /// <param name="position">The position to seek to.<br/>移動する位置。</param>
            /// <returns>The sliced sequence from the specified position.<br/>指定された位置から切り出されたシーケンス。</returns>
            public Utf8StringSequence Seek(long position)
            {
                _sequence = _sequence.Slice(position - _position);
                _position = position;
                return _sequence;
            }
        }

        /// <summary>
        /// Provides helper methods for processing element sequences in enumeration.<br/>
        /// 列挙で要素シーケンスを処理するためのヘルパーメソッドを提供します。
        /// </summary>
        internal struct ElementSequenceHelper
        {
            private ReadOnlySequence<Utf8JsonInternalElement> _sequence;
            private long _position;

            /// <summary>
            /// Gets the current sequence of JSON elements.<br/>
            /// 現在の JSON 要素のシーケンスを取得します。
            /// </summary>
            public ReadOnlySequence<Utf8JsonInternalElement> Sequence => _sequence;

            /// <summary>
            /// Initializes a new instance of the <see cref="ElementSequenceHelper"/> struct from a JSON element.<br/>
            /// JSON 要素から <see cref="ElementSequenceHelper"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="element">The JSON element to extract the sequence from.<br/>シーケンスを抽出する JSON 要素。</param>
            public ElementSequenceHelper(in Utf8JsonElement element)
            {
                _sequence = element._elementSequence;
                _position = 0;
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="ElementSequenceHelper"/> struct from an element sequence.<br/>
            /// 要素シーケンスから <see cref="ElementSequenceHelper"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="elementSequence">The sequence of JSON elements.<br/>JSON 要素のシーケンス。</param>
            public ElementSequenceHelper(in ReadOnlySequence<Utf8JsonInternalElement> elementSequence)
            {
                _sequence = elementSequence;
                _position = 0;
            }

            /// <summary>
            /// Seeks to the specified position in the sequence.<br/>
            /// シーケンス内の指定された位置に移動します。
            /// </summary>
            /// <param name="position">The position to seek to.<br/>移動する位置。</param>
            public void Seek(long position)
            {
                _sequence = _sequence.Slice(position - _position);
                _position = position;
            }
        }

    }
}

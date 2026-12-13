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
        /// Gets an enumerator for iterating over the array elements.<br/>
        /// 配列要素を反復処理するための列挙子を取得します。
        /// </summary>
        /// <returns>An enumerator that can iterate over the array elements.<br/>配列要素を反復処理できる列挙子。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public ArrayEnumerator EnumerateArray()
        {
            if (this._document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (this.InternalType != InternalElementType.ArrayStart)
            {
                throw new InvalidOperationException();
            }
            else
            {
                return new ArrayEnumerator(in this);
            }
        }

        /// <summary>
        /// Represents an enumerator for iterating over array elements in a JSON document.<br/>
        /// JSON ドキュメントの配列要素を反復処理するための列挙子を表します。
        /// </summary>
        public struct ArrayEnumerator : IDisposable,
            IEnumerable<KeyValuePair<int, Utf8JsonElement>>, IEnumerable, 
            IEnumerator<KeyValuePair<int, Utf8JsonElement>>, IEnumerator
        {
            private readonly Utf8JsonElement _element;
            private InternalArrayEnumerator _base;

            object IEnumerator.Current => Current;

            /// <summary>
            /// Initializes a new instance of the <see cref="ArrayEnumerator"/> struct.<br/>
            /// <see cref="ArrayEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="element">The JSON element to enumerate.<br/>反復処理する JSON 要素。</param>
            internal ArrayEnumerator(in Utf8JsonElement element)
            {
                _element = element;
                _base = new InternalArrayEnumerator(element._elementSequence);
            }

            void IDisposable.Dispose()
            {
            }

            IEnumerator<KeyValuePair<int, Utf8JsonElement>> 
                IEnumerable<KeyValuePair<int, Utf8JsonElement>>.GetEnumerator()
            {
                return this;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Returns the enumerator for iterating over array elements.<br/>
            /// 配列要素を反復処理するための列挙子を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>列挙子。</returns>
            public ArrayEnumerator GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Advances the enumerator to the next element of the array.<br/>
            /// 列挙子を配列の次の要素に進めます。
            /// </summary>
            /// <returns><see langword="true"/> if the enumerator was successfully advanced to the next element; <see langword="false"/> if the enumerator has passed the end of the array.<br/>
            /// 列挙子が正常に次の要素に進んだ場合は <see langword="true"/> を返し、列挙子が配列の末尾を過ぎた場合は <see langword="false"/> を返します。</returns>
            public bool MoveNext()
            {
                return _base.MoveNext();
            }

            /// <summary>
            /// Resets the enumerator to its initial position.<br/>
            /// 列挙子を初期位置にリセットします。
            /// </summary>
            public void Reset()
            {
                _base = new InternalArrayEnumerator(_element._elementSequence);
            }

            /// <summary>
            /// Gets the current element in the array.<br/>
            /// 配列の現在の要素を取得します。
            /// </summary>
            /// <returns>The current key-value pair containing the index and element.<br/>インデックスと要素を含む現在のキー/値ペア。</returns>
            public KeyValuePair<int, Utf8JsonElement> Current
            {
                get => new(_base.CurrentIndex, new Utf8JsonElement(_base.Current, _element._document));
            }
        }

        /// <summary>
        /// Represents an internal enumerator for iterating over array elements.<br/>
        /// 配列要素を反復処理するための内部列挙子を表します。
        /// </summary>
        internal struct InternalArrayEnumerator
        {
            private ElementSequenceHelper _elements;
            private ReadOnlySequence<Utf8JsonInternalElement> _currentValue;
            private int _currentIndex = -1;

            /// <summary>
            /// Initializes a new instance of the <see cref="InternalArrayEnumerator"/> struct.<br/>
            /// <see cref="InternalArrayEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="elementSequence">The sequence of JSON elements to enumerate.<br/>反復処理する JSON 要素のシーケンス。</param>
            internal InternalArrayEnumerator(ReadOnlySequence<Utf8JsonInternalElement> elementSequence)
            {
                _elements = new ElementSequenceHelper(elementSequence);
                _elements.Seek(1);
            }

            /// <summary>
            /// Returns the enumerator for iterating over array elements.<br/>
            /// 配列要素を反復処理するための列挙子を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>列挙子。</returns>
            public InternalArrayEnumerator GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Advances the enumerator to the next element of the array.<br/>
            /// 列挙子を配列の次の要素に進めます。
            /// </summary>
            /// <returns><see langword="true"/> if the enumerator was successfully advanced to the next element; <see langword="false"/> if the enumerator has passed the end of the array.<br/>
            /// 列挙子が正常に次の要素に進んだ場合は <see langword="true"/> を返し、列挙子が配列の末尾を過ぎた場合は <see langword="false"/> を返します。</returns>
            /// <exception cref="InvalidOperationException">Thrown when the array structure is invalid.<br/>配列の構造が無効な場合にスローされます。</exception>
            public bool MoveNext()
            {
                var elereader = new SequenceReader<Utf8JsonInternalElement>(_elements.Sequence);
                if (elereader.TryRead(out var inner))
                {
                    if (inner.InternalType == InternalElementType.ArrayNextChildren)
                    {
                        if (elereader.TryPeek(out var inner2) && inner2.InternalType
                            is (InternalElementType.ScalarNumber
                            or InternalElementType.ScalarString
                            or InternalElementType.ScalarTrue
                            or InternalElementType.ScalarFalse
                            or InternalElementType.ScalarNull
                            or InternalElementType.ObjectStart
                            or InternalElementType.ArrayStart))
                        {
                            _currentIndex++;
                            _currentValue = elereader.UnreadSequence;
                            _elements.Seek(inner.Position);
                            return true;
                        }
                        else
                        {
                            throw new InvalidOperationException();
                        }
                    }

                    if (inner.InternalType == InternalElementType.ArrayEnd)
                    {
                        return false;
                    }
                }

                throw new InvalidOperationException();
            }

            /// <summary>
            /// Gets the current element in the array.<br/>
            /// 配列の現在の要素を取得します。
            /// </summary>
            /// <returns>The current JSON element value.<br/>現在の JSON 要素の値。</returns>
            public ReadOnlySequence<Utf8JsonInternalElement> Current
            {
                get => _currentValue;
            }

            /// <summary>
            /// Gets the index of the current element.<br/>
            /// 現在の要素のインデックスを取得します。
            /// </summary>
            /// <returns>The zero-based index of the current element.<br/>現在の要素の 0 から始まるインデックス。</returns>
            public int CurrentIndex
            {
                get => _currentIndex;
            }
        }

    }
}

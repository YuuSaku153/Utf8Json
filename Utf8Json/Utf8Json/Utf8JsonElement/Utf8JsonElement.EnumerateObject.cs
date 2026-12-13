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
        /// Gets an enumerator for iterating over the object properties.<br/>
        /// オブジェクトのプロパティを反復処理するための列挙子を取得します。
        /// </summary>
        /// <returns>An enumerator that can iterate over the object properties.<br/>オブジェクトのプロパティを反復処理できる列挙子。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an object.<br/>要素がオブジェクトでない場合にスローされます。</exception>
        public ObjectEnumerator EnumerateObject()
        {
            if (this._document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (this.InternalType != InternalElementType.ObjectStart)
            {
                throw new InvalidOperationException();
            }
            else
            {
                return new ObjectEnumerator(in this);
            }
        }

        /// <summary>
        /// Represents an enumerator for iterating over object properties in a JSON document.<br/>
        /// JSON ドキュメントのオブジェクトプロパティを反復処理するための列挙子を表します。
        /// </summary>
        public struct ObjectEnumerator : IDisposable,
            IEnumerable<KeyValuePair<Utf8StringSequence, Utf8JsonElement>>, IEnumerable,
            IEnumerator<KeyValuePair<Utf8StringSequence, Utf8JsonElement>>, IEnumerator
        {
            private readonly Utf8JsonElement _element;
            private InternalObjectEnumerator _base;
            private ByteSequenceHelper _sequence;

            object IEnumerator.Current => Current;

            /// <summary>
            /// Initializes a new instance of the <see cref="ObjectEnumerator"/> struct.<br/>
            /// <see cref="ObjectEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="element">The JSON element to enumerate.<br/>反復処理する JSON 要素。</param>
            internal ObjectEnumerator(in Utf8JsonElement element)
            {
                _element = element;
                _sequence = new ByteSequenceHelper(element);
                _base = new InternalObjectEnumerator(element._elementSequence, _sequence);
            }

            void IDisposable.Dispose()
            {
            }

            IEnumerator<KeyValuePair<Utf8StringSequence, Utf8JsonElement>>
                IEnumerable<KeyValuePair<Utf8StringSequence, Utf8JsonElement>>.GetEnumerator()
            {
                return this;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Returns the enumerator for iterating over object properties.<br/>
            /// オブジェクトプロパティを反復処理するための列挙子を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>列挙子。</returns>
            public ObjectEnumerator GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Advances the enumerator to the next property of the object.<br/>
            /// 列挙子をオブジェクトの次のプロパティに進めます。
            /// </summary>
            /// <returns><see langword="true"/> if the enumerator was successfully advanced to the next property; <see langword="false"/> if the enumerator has passed the end of the object.<br/>
            /// 列挙子が正常に次のプロパティに進んだ場合は <see langword="true"/> を返し、列挙子がオブジェクトの末尾を過ぎた場合は <see langword="false"/> を返します。</returns>
            public bool MoveNext()
            {
                return _base.MoveNext();
            }

            /// <summary>
            /// Gets the current property of the object.<br/>
            /// オブジェクトの現在のプロパティを取得します。
            /// </summary>
            /// <returns>The current key-value pair containing the property name and value.<br/>プロパティ名と値を含む現在のキー/値ペア。</returns>
            public KeyValuePair<Utf8StringSequence, Utf8JsonElement> Current
            {
                get => new(_base.CurrentName, new Utf8JsonElement(_base.CurrentValue, _element._document));
            }

            /// <summary>
            /// Resets the enumerator to its initial position.<br/>
            /// 列挙子を初期位置にリセットします。
            /// </summary>
            /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
            public void Reset()
            {
                if (_element._document.IsDisposed)
                {
                    throw new ObjectDisposedException(nameof(Utf8JsonDocument));
                }
                _base = new InternalObjectEnumerator(_element._elementSequence, _sequence);
            }
        }

        /// <summary>
        /// Represents an internal enumerator for iterating over object properties.<br/>
        /// オブジェクトプロパティを反復処理するための内部列挙子を表します。
        /// </summary>
        internal struct InternalObjectEnumerator
        {
            private ByteSequenceHelper _sequence;
            private ElementSequenceHelper _elements;
            private Utf8StringSequence _currentName;
            private ReadOnlySequence<Utf8JsonInternalElement> _currentValue;

            /// <summary>
            /// Initializes a new instance of the <see cref="InternalObjectEnumerator"/> struct.<br/>
            /// <see cref="InternalObjectEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="elementSequence">The sequence of JSON elements to enumerate.<br/>反復処理する JSON 要素のシーケンス。</param>
            /// <param name="sequence">The sequence helper for processing byte sequences.<br/>バイトシーケンスの処理に使用するシーケンスヘルパー。</param>
            internal InternalObjectEnumerator(ReadOnlySequence<Utf8JsonInternalElement> elementSequence, ByteSequenceHelper sequence)
            {
                _sequence = sequence;
                _elements = new ElementSequenceHelper(elementSequence);
                _elements.Seek(1);
            }

            /// <summary>
            /// Returns the enumerator for iterating over object properties.<br/>
            /// オブジェクトプロパティを反復処理するための列挙子を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>列挙子。</returns>
            public InternalObjectEnumerator GetEnumerator()
            {
                return this;
            }

            /// <summary>
            /// Advances the enumerator to the next property of the object.<br/>
            /// 列挙子をオブジェクトの次のプロパティに進めます。
            /// </summary>
            /// <returns><see langword="true"/> if the enumerator was successfully advanced to the next property; <see langword="false"/> if the enumerator has passed the end of the object.<br/>
            /// 列挙子が正常に次のプロパティに進んだ場合は <see langword="true"/> を返し、列挙子がオブジェクトの末尾を過ぎた場合は <see langword="false"/> を返します。</returns>
            /// <exception cref="InvalidOperationException">Thrown when the object structure is invalid.<br/>オブジェクトの構造が無効な場合にスローされます。</exception>
            public bool MoveNext()
            {
                var elereader = new SequenceReader<Utf8JsonInternalElement>(_elements.Sequence);
                if (elereader.TryRead(out var inner))
                {
                    if (inner.InternalType == InternalElementType.ObjectPropertyName)
                    {
                        _currentName = _sequence.Seek(inner.Position).Slice(0, inner.Length);

                        if ((elereader.TryRead(out var inner1) && inner1.InternalType == InternalElementType.ObjectNextChildren)
                         && (elereader.TryPeek(out var inner2) && inner2.InternalType
                            is (InternalElementType.ScalarNumber
                            or InternalElementType.ScalarString
                            or InternalElementType.ScalarTrue
                            or InternalElementType.ScalarFalse
                            or InternalElementType.ScalarNull
                            or InternalElementType.ObjectStart
                            or InternalElementType.ArrayStart)))
                        {
                            _currentValue = elereader.UnreadSequence;
                            _elements.Seek(inner1.Position);
                            return true;
                        }
                        else
                        {
                            throw new InvalidOperationException();
                        }
                    }

                    if (inner.InternalType == InternalElementType.ObjectEnd)
                    {
                        return false;
                    }
                }

                throw new InvalidOperationException();
            }

            /// <summary>
            /// Gets the current property of the object.<br/>
            /// オブジェクトの現在のプロパティを取得します。
            /// </summary>
            /// <returns>The current key-value pair containing the property name and value.<br/>プロパティ名と値を含む現在のキー/値ペア。</returns>
            public KeyValuePair<Utf8StringSequence, ReadOnlySequence<Utf8JsonInternalElement>> Current
            {
                get => new(_currentName, _currentValue);
            }

            /// <summary>
            /// Gets the name of the current property.<br/>
            /// 現在のプロパティの名前を取得します。
            /// </summary>
            /// <returns>The property name as a UTF-8 string sequence.<br/>UTF-8 文字列シーケンスとしてのプロパティ名。</returns>
            public Utf8StringSequence CurrentName
            {
                get => _currentName;
            }

            /// <summary>
            /// Gets the value of the current property.<br/>
            /// 現在のプロパティの値を取得します。
            /// </summary>
            /// <returns>The property value as a read-only byte sequence.<br/>読み取り専用のバイトシーケンスとしてのプロパティ値。</returns>
            public ReadOnlySequence<Utf8JsonInternalElement> CurrentValue
            {
                get => _currentValue;
            }
        }

    }
}

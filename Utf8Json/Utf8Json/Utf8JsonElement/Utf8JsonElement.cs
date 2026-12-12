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
    /// <summary>
    /// Represents a JSON element that can be accessed from UTF-8 encoded JSON data.<br/>
    /// UTF-8 でエンコードされた JSON データからアクセスできる JSON 要素を表します。
    /// </summary>
    [System.Diagnostics.DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public readonly partial struct Utf8JsonElement
    {
        private const int StackBufferLength = 1024;

        internal readonly ReadOnlySequence<Utf8JsonInternalElement> _elementSequence;
        internal readonly Utf8JsonDocument _document;

        internal ref readonly Utf8JsonInternalElement _element
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref _elementSequence.FirstSpan[0];
        }

        /// <summary>
        /// Gets the internal type of this element.<br/>
        /// この要素の内部型を取得します。
        /// </summary>
        internal readonly InternalElementType InternalType { get => _element.InternalType; }
        /// <summary>
        /// Gets the type of this JSON element.<br/>
        /// この JSON 要素の型を取得します。
        /// </summary>
        public readonly Utf8JsonElementType ElementType { get => _element.ElementType; }
        /// <summary>
        /// Gets the kind of value held by this element.<br/>
        /// この要素が保持する値の種類を取得します。
        /// </summary>
        public readonly Utf8JsonValueType ValueType { get => _element.ValueType; }
        /// <summary>
        /// Gets whether property name comparison is case-insensitive.<br/>
        /// プロパティ名の比較が大文字小文字を区別しないかどうかを取得します。
        /// </summary>
        public readonly bool PropertyNameCaseInsensitive { get => _document.PropertyNameCaseInsensitive; }
        /// <summary>
        /// Numerical values ​​can be considered as starting from the point following the string. Nothing prevents a numerical value from being read from the Number type.<br/>
        /// 数値は、 String トークンから読み取ることができます。 Number トークンから数値が読み取られるのを防ぐことはありません。
        /// </summary>
        public readonly bool AllowReadingFromString { get => _document.AllowReadingFromString; }
        /// <summary>
        /// Gets a value indicating whether the <see cref="Utf8JsonDocument" /> has been disposed.<br/>
        /// <see cref="Utf8JsonDocument" /> が破棄されたかどうかを示す値を取得します。
        /// </summary>
        public readonly bool IsDisposed { get => _document.IsDisposed; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonElement"/> struct.<br/>
        /// <see cref="Utf8JsonElement"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="elementSequence">The sequence of JSON internal elements.<br/>JSON 内部要素のシーケンス。</param>
        /// <param name="document">The document that owns this element.<br/>この要素を所有するドキュメント。</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the element sequence is empty.<br/>要素シーケンスが空の場合にスローされます。</exception>
        internal Utf8JsonElement(ReadOnlySequence<Utf8JsonInternalElement> elementSequence, Utf8JsonDocument document)
        {
            if (!elementSequence.IsEmpty)
            {
                _elementSequence = elementSequence;
                _document = document;
            }
            else
            {
                throw new IndexOutOfRangeException();
            }
        }

        /// <summary>
        /// Gets the property with the specified name.<br/>
        /// 指定された名前のプロパティを取得します。
        /// </summary>
        /// <param name="propertyName">The name of the property to get.<br/>取得するプロパティの名前。</param>
        /// <returns>The value of the property. Returns null if the property is not found.<br/>プロパティの値を返します。プロパティが見つからない場合はnullを返します。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an object.<br/>要素がオブジェクトでない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public Utf8JsonElement? this[Utf8StringSpan propertyName]
        {
            get
            {
                var document = _document;
                if (document.IsDisposed)
                {
                    throw new ObjectDisposedException(nameof(Utf8JsonDocument));
                }
                else
                {
                    ref readonly var element = ref _element;

                    if (element.InternalType != InternalElementType.ObjectStart)
                    {
                        throw new InvalidOperationException();
                    }

                    var stackbuf = (stackalloc byte[StackBufferLength]);
                    var comparisonType = (document.PropertyNameCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

                    foreach (var (nameseq, childElement) in
                        new Utf8JsonElement.InternalObjectEnumerator(_elementSequence, new Utf8JsonElement.ByteSequenceHelper(this)))
                    {
                        var namelen = (int)nameseq.Length;
                        using var buffer = new AllocBytes(namelen, stackbuf);
                        var namebuf = Common.Unescape(nameseq, buffer.Span);

                        if (propertyName.Equals(namebuf, comparisonType))
                        {
                            return new Utf8JsonElement(childElement, document);
                        }
                    }
                    return null;
                }
            }
        }

        /// <summary>
        /// Gets the child element at the specified index.<br/>
        /// 指定されたインデックスにある子要素を取得します。
        /// </summary>
        /// <param name="index">The zero-based index of the element to get.<br/>取得する要素の 0 から始まるインデックス。</param>
        /// <returns>The child element at the specified index.<br/>指定されたインデックスにある子要素。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is out of range.<br/>インデックスが範囲外の場合にスローされます。</exception>
        public Utf8JsonElement this[int index]
        {
            get
            {
                var document = _document;
                if (document.IsDisposed)
                {
                    throw new ObjectDisposedException(nameof(Utf8JsonDocument));
                }
                else
                {
                    ref readonly var element = ref _element;

                    if (element.InternalType != InternalElementType.ArrayStart)
                    {
                        throw new InvalidOperationException();
                    }

                    if (0 <= index && index < element.Length)
                    {
                        var currentIndex = 0;
                        foreach (var childElement in new Utf8JsonElement.InternalArrayEnumerator(_elementSequence))
                        {
                            if (index == currentIndex)
                            {
                                return new Utf8JsonElement(childElement, document);
                            }
                            currentIndex++;
                        }
                    }

                    throw new ArgumentOutOfRangeException();
                }
            }
        }

        /// <summary>
        /// Tries to get the property with the specified name.<br/>
        /// 指定された名前のプロパティを取得しようとします。
        /// </summary>
        /// <param name="propertyName">The name of the property to get.<br/>取得するプロパティの名前。</param>
        /// <param name="value">When this method returns, contains the property value if successful.<br/>このメソッドが正常に実行された場合、プロパティ値を格納します。</param>
        /// <param name="comparisonType">One of the System.StringComparison values.<br/>System.StringComparison のいずれかの値。</param>
        /// <returns><see langword="true"/> if the property was found; otherwise, <see langword="false"/>.<br/>
        /// プロパティが見つかった場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an object.<br/>要素がオブジェクトでない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetProperty(Utf8StringSpan propertyName, out Utf8JsonElement value, StringComparison? comparisonType = null)
        {
            var stackbuf = (stackalloc byte[StackBufferLength]);
            comparisonType ??= (PropertyNameCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }

            if (InternalType != InternalElementType.ObjectStart)
            {
                throw new InvalidOperationException();
            }

            foreach (var (nameseq, childElement) in
                new Utf8JsonElement.InternalObjectEnumerator(_elementSequence, new Utf8JsonElement.ByteSequenceHelper(this)))
            {
                var namelen = (int)nameseq.Length;
                using var buffer = new AllocBytes(namelen, stackbuf);
                var namebuf = Common.Unescape(nameseq, buffer.Span);

                if (propertyName.Equals(namebuf, comparisonType.Value))
                {
                    value = new Utf8JsonElement(childElement, document);
                    return true;
                }
            }

            value = default;
            return false;
        }

        /// <summary>
        /// Gets the number of elements in the array.<br/>
        /// 配列の要素数を取得します。
        /// </summary>
        /// <returns>The number of elements in the array.<br/>配列の要素数。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public int GetArrayLength()
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (element.InternalType != InternalElementType.ArrayStart)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    return element.Length;
                }
            }
        }

        /// <summary>
        /// Gets the number of properties in the object.<br/>
        /// オブジェクトのプロパティ数を取得します。
        /// </summary>
        /// <returns>The number of properties in the object.<br/>オブジェクトのプロパティ数。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an object.<br/>要素がオブジェクトでない場合にスローされます。</exception>
        public int GetPropertyCount()
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (element.InternalType != InternalElementType.ObjectStart)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    return element.Length;
                }
            }
        }

        /// <summary>
        /// Determines whether this element is equal to the specified UTF-8 text.<br/>
        /// この要素が指定された UTF-8 テキストと等しいかどうかを判定します。
        /// </summary>
        /// <param name="utf8Text">The UTF-8 text to compare.<br/>比較する UTF-8 テキスト。</param>
        /// <param name="comparisonType">One of the System.StringComparison values.<br/>System.StringComparison のいずれかの値。</param>
        /// <returns><see langword="true"/> if the element is equal to the specified text; otherwise, <see langword="false"/>.<br/>
        /// 要素が指定されたテキストと等しい場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool ValueEquals(Utf8StringSpan utf8Text, StringComparison comparisonType = StringComparison.Ordinal)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (element.ValueType != Utf8JsonValueType.String)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    var strlen = element.Length - 2;
                    var sequence = document.GetJsonSequence(element.Position + 1, strlen);
                    using var strbuf = new AllocBytes(strlen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                    var unescape = Common.Unescape(sequence, strbuf.Span);
                    return utf8Text.Equals(unescape, comparisonType);
                }
            }
        }


    }
}

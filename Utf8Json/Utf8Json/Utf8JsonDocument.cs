using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using StdJson = System.Text.Json;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents a UTF-8 encoded JSON document that can be parsed and traversed.<br/>
    /// It uses the provided string buffer, allowing for parsing with minimal heap memory usage.<br/>
    /// UTF-8 エンコードされた JSON ドキュメントを表し、解析とトラバースが可能です。<br/>
    /// 提供された文字列バッファを使用するため、ヒープメモリの消費を最小限に抑えて解析を行うことができます。
    /// </summary>
    public sealed class Utf8JsonDocument : IDisposable
    {
        private const int _startAllocLength = 256;
        private Utf8StringSequence _sequence;
        private Utf8JsonInternalElementSegment _startSegment;
        private Utf8JsonInternalElementSegment _currentSegment;
        private int _currentIndex;
        private long _currentPosition;
        private int _nextAllocLength;
        private Utf8StringSequence _cacheSequence;
        private long _cachePosition;
        private bool _disposedValue;

        /// <summary>
        /// Gets a value indicating whether property names are case-insensitive.<br/>
        /// プロパティ名が大文字小文字を区別しないかどうかを示す値を取得します。
        /// </summary>
        public bool PropertyNameCaseInsensitive { get; private set;  }

        /// <summary>
        /// Numerical values ​​can be considered as starting from the point following the string. Nothing prevents a numerical value from being read from the Number type.<br/>
        /// 数値は、 String トークンから読み取ることができます。 Number トークンから数値が読み取られるのを防ぐことはありません。
        /// </summary>
        public bool AllowReadingFromString { get; private set; } = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonDocument" /> class with the specified UTF-8 JSON data and parsing options.<br/>
        /// 指定された UTF-8 JSON データと解析オプションを使用して、<see cref="Utf8JsonDocument" /> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="utf8Json">The UTF-8 JSON data to parse as <see cref="Utf8StringSequence" />.<br/>
        /// 解析する <see cref="Utf8StringSequence" /> 形式の UTF-8 JSON データ。</param>
        /// <param name="propertyNameCaseInsensitive">A value indicating whether property names should be compared case-insensitively.<br/>
        /// プロパティ名を大文字小文字を区別して比較するかどうかを示す値。</param>
        internal Utf8JsonDocument(Utf8StringSequence utf8Json, bool propertyNameCaseInsensitive, bool allowReadingFromString)
        {
            _sequence = utf8Json;
            _startSegment = new Utf8JsonInternalElementSegment(ArrayPool<Utf8JsonInternalElement>.Shared.Rent(_startAllocLength));
            _currentSegment = _startSegment;
            _currentIndex = -1;
            _currentPosition = -1;
            _nextAllocLength = _startSegment.Array.Length * 2;
            _cacheSequence = _sequence;
            _cachePosition = 0;
            _disposedValue = false;
            _currentSegment.Array.Span.Clear();
            PropertyNameCaseInsensitive = propertyNameCaseInsensitive;
            AllowReadingFromString = allowReadingFromString;
        }

        private void Dispose(bool disposing)
        {
            if (!Interlocked.CompareExchange(ref _disposedValue, true, false))
            {
                if (disposing)
                {
                    FreeElement(_startSegment);
                }
            }
        }

        /// <summary>
        /// Releases the resources used by the <see cref="Utf8JsonDocument" />.<br/>
        /// <see cref="Utf8JsonDocument" /> が使用するリソースを解放します。
        /// </summary>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Utf8JsonDocument" /> has been disposed.<br/>
        /// <see cref="Utf8JsonDocument" /> が破棄されたかどうかを示す値を取得します。
        /// </summary>
        public bool IsDisposed
        {
            get => _disposedValue;
        }

        /// <summary>
        /// Gets the root element of the JSON document.<br/>
        /// JSON ドキュメントのルート要素を取得します。
        /// </summary>
        /// <returns>The root <see cref="Utf8JsonElement" /> representing the JSON document.<br/>
        /// JSON ドキュメントを表すルート <see cref="Utf8JsonElement" />。</returns>
        public Utf8JsonElement RootElement
        {
            get
            {
                var elements = new ReadOnlySequence<Utf8JsonInternalElement>(_startSegment, 0, _currentSegment, _currentIndex + 1);
                return new Utf8JsonElement(elements, this);
            }
        }

        /// <summary>
        /// Parses the JSON data from the specified <see cref="Utf8JsonParserContext" />.<br/>
        /// 指定された <see cref="Utf8JsonParserContext" /> から JSON データを解析します。
        /// </summary>
        /// <param name="context">The parsing context containing the JSON data to parse.<br/>
        /// 解析対象の JSON データを含む解析コンテキスト。</param>
        /// <exception cref="System.Text.Json.JsonException">The JSON data is invalid or the reader depth is not zero after parsing.<br/>
        /// JSON データが無効な場合、または解析後にリーダーの深さが 0 ではない場合にスローされます。</exception>
        internal void Parse(ref Utf8JsonParserContext context)
        {
            ref var reader = ref context._reader;

            ParseBranch(ref reader);

            if (reader.CurrentDepth != 0)
            {
                throw new StdJson.JsonException();
            }
        }

        /// <summary>
        /// Gets a <see cref="Utf8StringSequence" /> slice starting at the specified index.<br/>
        /// 指定されたインデックスから始まる <see cref="Utf8StringSequence" /> スライスを取得します。
        /// </summary>
        /// <param name="index">The starting position in the sequence.<br/>
        /// シーケンス内の開始位置。</param>
        /// <param name="length">The length of the slice, or -1 to return the remainder of the sequence.<br/>
        /// スライスの長さ、またはシーケンスの残りを返す場合は -1。</param>
        /// <returns>A <see cref="Utf8StringSequence" /> representing the sliced portion of the JSON data.<br/>
        /// JSON データのスライスされた部分を表す <see cref="Utf8StringSequence" />。</returns>
        internal Utf8StringSequence GetJsonSequence(long index, long length = -1)
        {
            if (index < 65536)
            {
                if (length < 0)
                    return _sequence.Slice(index);
                else
                    return _sequence.Slice(index, length);
            }

            // 検索を早くするために32768バイト前をキャッシュしておく
            lock (this)
            {
                if (_cachePosition < (index - 32768))
                {
                    var old = _cachePosition;
                    _cachePosition = index - 32768;
                    _cacheSequence = _cacheSequence.Slice(_cachePosition - old);
                }
                else if (_cachePosition > index)
                {
                    _cachePosition = index - 32768;
                    _cacheSequence = _sequence.Slice(_cachePosition);
                }

                if (length < 0)
                    return _cacheSequence.Slice(index - _cachePosition);
                else
                    return _cacheSequence.Slice(index - _cachePosition, length);
            }
        }

        private static void FreeElement(Utf8JsonInternalElementSegment? segment)
        {
            while (segment != null)
            {
                var next = segment.Next;

                if (MemoryMarshal.TryGetArray<Utf8JsonInternalElement>(segment.Array, out var array))
                {
                    ArrayPool<Utf8JsonInternalElement>.Shared.Return(array.Array!, clearArray: true);
                }
                else if (MemoryMarshal.TryGetMemoryManager<Utf8JsonInternalElement, NativeMemoryManager<Utf8JsonInternalElement>>(segment.Array, out var memory) && memory != null)
                {
                    memory.Dispose();
                }

                segment = next as Utf8JsonInternalElementSegment;
            }
        }

        private static void ReadNext(ref StdJson.Utf8JsonReader reader)
        {
            if (!reader.Read())
            {
                throw new StdJson.JsonException();
            }
        }

        private void ParseBranch(ref StdJson.Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case StdJson.JsonTokenType.StartObject: ParseObject(ref reader); break;
                case StdJson.JsonTokenType.StartArray: ParseArray(ref reader); break;
                case StdJson.JsonTokenType.String: ParseStringt(ref reader); break;
                case StdJson.JsonTokenType.Number: ParseNumber(ref reader); break;
                case StdJson.JsonTokenType.True: ParseTrue(ref reader); break;
                case StdJson.JsonTokenType.False: ParseFalse(ref reader); break;
                case StdJson.JsonTokenType.Null: ParseNull(ref reader); break;
                default: throw new StdJson.JsonException();
            }
        }

        private void ParseObject(ref StdJson.Utf8JsonReader reader)
        {
            var lengthOfChildren = 0;
            ref var objectElement = ref AllocElement();
            var startPositin = _currentPosition;
            objectElement.InternalType = InternalElementType.ObjectStart;
            objectElement.Position = reader.TokenStartIndex;

            ReadNext(ref reader);

            while (reader.TokenType != StdJson.JsonTokenType.EndObject)
            {
                if (lengthOfChildren >= int.MaxValue)
                {
                    throw new OutOfMemoryException("The object of JSON text is too long.");
                }

                if (reader.TokenType == StdJson.JsonTokenType.PropertyName)
                {
                    ref var propertyElement = ref AllocElement();
                    propertyElement.InternalType = InternalElementType.ObjectPropertyName;
                    propertyElement.Position = reader.TokenStartIndex + 1;
                    long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
                    propertyElement.Length = checked((int)(byteLength));
                }
                else
                {
                    throw new StdJson.JsonException();
                }

                ref var nextChildElement = ref AllocElement();

                ReadNext(ref reader);
                ParseBranch(ref reader);
                ReadNext(ref reader);

                nextChildElement.InternalType = InternalElementType.ObjectNextChildren;
                nextChildElement.Position = _currentPosition + 1 - startPositin;
                nextChildElement.Length = 0;
                lengthOfChildren++;
            }

            objectElement.Length = lengthOfChildren;
            objectElement.ElementType = Utf8JsonElementType.Object;

            ref var end = ref AllocElement();
            end.InternalType = InternalElementType.ObjectEnd;
            end.Position = reader.TokenStartIndex;
        }

        private void ParseArray(ref StdJson.Utf8JsonReader reader)
        {
            var lengthOfChildren = 0;
            ref var arrayElement = ref AllocElement();
            var startPositin = _currentPosition;
            arrayElement.InternalType = InternalElementType.ArrayStart;
            arrayElement.Position = reader.TokenStartIndex;

            ReadNext(ref reader);

            while (reader.TokenType != StdJson.JsonTokenType.EndArray)
            {
                if (lengthOfChildren >= int.MaxValue)
                {
                    throw new OutOfMemoryException("The array of JSON text is too long.");
                }

                ref var nextChildElement = ref AllocElement();

                ParseBranch(ref reader);
                ReadNext(ref reader);

                nextChildElement.InternalType = InternalElementType.ArrayNextChildren;
                nextChildElement.Position = _currentPosition + 1 - startPositin;
                nextChildElement.Length = 0;
                lengthOfChildren++;
            }

            arrayElement.Length = lengthOfChildren;
            arrayElement.ElementType = Utf8JsonElementType.Array;

            ref var end = ref AllocElement();
            end.InternalType = InternalElementType.ArrayEnd;
            end.Position = reader.TokenStartIndex;
        }

        private void ParseStringt(ref StdJson.Utf8JsonReader reader)
        {
            ref var element = ref AllocElement();
            element.Position = reader.TokenStartIndex;
            long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            element.Length = checked((int)byteLength + 2);
            element.InternalType = InternalElementType.Scalar;
            element.ElementType = Utf8JsonElementType.Scalar;
            element.ValueType = Utf8JsonValueType.String;
        }

        private void ParseNumber(ref StdJson.Utf8JsonReader reader)
        {
            ref var element = ref AllocElement();
            element.Position = reader.TokenStartIndex;
            long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            element.Length = checked((int)byteLength);
            element.InternalType = InternalElementType.Scalar;
            element.ElementType = Utf8JsonElementType.Scalar;
            element.ValueType = Utf8JsonValueType.Number;
        }

        private void ParseTrue(ref StdJson.Utf8JsonReader reader)
        {
            ref var element = ref AllocElement();
            element.Position = reader.TokenStartIndex;
            long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            element.Length = checked((int)byteLength);
            element.ValueOfBoolean = true;
            element.InternalType = InternalElementType.Scalar;
            element.ElementType = Utf8JsonElementType.Scalar;
            element.ValueType = Utf8JsonValueType.Boolean;
        }

        private void ParseFalse(ref StdJson.Utf8JsonReader reader)
        {
            ref var element = ref AllocElement();
            element.Position = reader.TokenStartIndex;
            long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            element.Length = checked((int)byteLength);
            element.ValueOfBoolean = false;
            element.InternalType = InternalElementType.Scalar;
            element.ElementType = Utf8JsonElementType.Scalar;
            element.ValueType = Utf8JsonValueType.Boolean;
        }

        private void ParseNull(ref StdJson.Utf8JsonReader reader)
        {
            ref var element = ref AllocElement();
            element.Position = reader.TokenStartIndex;
            long byteLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            element.Length = checked((int)byteLength);
            element.InternalType = InternalElementType.Scalar;
            element.ElementType = Utf8JsonElementType.Scalar;
            element.ValueType = Utf8JsonValueType.Null;
        }

        private ref Utf8JsonInternalElement AllocElement()
        {
            if (_currentIndex < _currentSegment.Array.Length - 1)
            {
                _currentIndex++;
                _currentPosition++;
            }
            else
            {
                if (_nextAllocLength <= 1024 * 8)
                {
                    var memory = ArrayPool<Utf8JsonInternalElement>.Shared.Rent(_nextAllocLength);
                    _currentSegment = _currentSegment.Append(memory);
                }
                else
                {
                    var memory = new NativeMemoryManager<Utf8JsonInternalElement>(_nextAllocLength);
                    _currentSegment = _currentSegment.Append(memory.Memory);
                }

                _nextAllocLength = Math.Min(_currentSegment.Array.Length * 2, 1024 * 1024 * 8);
                _currentSegment.Array.Span.Clear();
                _currentIndex = 0;
                _currentPosition++;
            }

            return ref _currentSegment.Array.Span[_currentIndex];
        }

    }
}

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using StdJson = System.Text.Json;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Provides a context for parsing UTF-8 encoded JSON data into <see cref="Utf8JsonDocument"/> instances.<br/>
    /// It uses the provided string buffer, allowing for parsing with minimal heap memory usage.<br/>
    /// UTF-8 エンコードされた JSON データを <see cref="Utf8JsonDocument"/> インスタンスに解析するためのコンテキストを提供します。<br/>
    /// 提供された文字列バッファを使用するため、ヒープメモリの消費を最小限に抑えて解析を行うことができます。
    /// </summary>
    public ref struct Utf8JsonParserContext
    {
        internal StdJson.Utf8JsonReader _reader;
        internal readonly Utf8StringSequence _sequence;
        internal readonly Utf8JsonParserOptions _options;

        /// <summary>
        /// Gets the total number of bytes consumed so far by this instance of the Utf8JsonParserContext.<br/>
        /// この Utf8JsonParserContext インスタンスによってこれまでに消費されたバイトの合計数を取得します。
        /// </summary>
        public long BytesConsumed { get; private set; } = 0;

        /// <summary>
        /// Gets a value indicating whether there are more documents to parse.<br/>
        /// 解析対象のドキュメントがさらに存在するかどうかを示す値を取得します。
        /// </summary>
        public bool HasNextDocument { get; private set; } = false;

        /// <summary>
        /// Do not use.<br/>
        /// 使用しないでください。
        /// </summary>
        /// <exception cref="InvalidOperationException">Always thrown when called.<br/>
        /// 呼び出されると常にスローされます。</exception>
        [Obsolete("Do not use.", error: true)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Utf8JsonParserContext()
        {
            throw new InvalidOperationException();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonParserContext"/> class with the specified UTF-8 JSON data.<br/>
        /// 指定された UTF-8 JSON データを使用して、<see cref="Utf8JsonParserContext"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="utf8Json">The UTF-8 JSON data to parse as <see cref="Utf8StringMemory"/>.<br/>
        /// 解析する <see cref="Utf8StringMemory"/> 形式の UTF-8 JSON データ。</param>
        /// <param name="options">Optional parsing options.<br/>
        /// 解析オプション（オプション）。</param>
        /// <exception cref="System.Text.Json.JsonException">
        /// An invalid JSON token according to the JSON RFC is encountered. 
        ///  -or- The current depth exceeds the recursive limit set by the maximum depth.</exception>
        public Utf8JsonParserContext(in Utf8StringMemory utf8Json, Utf8JsonParserOptions? options = null)
        {
            _options = options ?? new Utf8JsonParserOptions();
            _sequence = new Utf8StringSequence(utf8Json);
            InitReader(out _reader);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonParserContext"/> class with the specified UTF-8 string sequence.<br/>
        /// 指定された UTF-8 文字列シーケンスを使用して、<see cref="Utf8JsonParserContext"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="utf8Json">The UTF-8 string sequence to parse.<br/>
        /// 解析する UTF-8 文字列シーケンス。</param>
        /// <param name="options">Optional parsing options.<br/>
        /// 解析オプション（オプション）。</param>
        /// <exception cref="System.Text.Json.JsonException">
        /// An invalid JSON token according to the JSON RFC is encountered. 
        ///  -or- The current depth exceeds the recursive limit set by the maximum depth.</exception>
        public Utf8JsonParserContext(in Utf8StringSequence utf8Json, Utf8JsonParserOptions? options = null)
        {
            _options = options ?? new Utf8JsonParserOptions();
            _sequence = utf8Json;
            InitReader(out _reader);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8JsonParserContext"/> class with the specified byte sequence.<br/>
        /// 指定されたバイトシーケンスを使用して、<see cref="Utf8JsonParserContext"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="utf8Json">The UTF-8 byte sequence to parse as <see cref="ReadOnlySequence{T}"/>.<br/>
        /// 解析する <see cref="ReadOnlySequence{T}"/> 形式の UTF-8 バイトシーケンス。</param>
        /// <param name="options">Optional parsing options.<br/>
        /// 解析オプション（オプション）。</param>
        /// <exception cref="System.Text.Json.JsonException">
        /// An invalid JSON token according to the JSON RFC is encountered. 
        ///  -or- The current depth exceeds the recursive limit set by the maximum depth.</exception>
        public Utf8JsonParserContext(in ReadOnlySequence<byte> utf8Json, Utf8JsonParserOptions? options = null)
        {
            _options = options ?? new Utf8JsonParserOptions();
            _sequence = new Utf8StringSequence(utf8Json);
            InitReader(out _reader);
        }

        private void InitReader(out StdJson.Utf8JsonReader reader)
        {
            var stdoption = new StdJson.JsonReaderOptions()
            {
                CommentHandling = _options.CommentHandling == Utf8JsonCommentHandling.Disallow
                    ? StdJson.JsonCommentHandling.Disallow
                    : StdJson.JsonCommentHandling.Skip,
                AllowMultipleValues = _options.AllowMultipleValues,
                AllowTrailingCommas = _options.AllowTrailingCommas,
                MaxDepth = _options.MaxDepth,
            };

            reader = new StdJson.Utf8JsonReader(_sequence, stdoption);

            if (_reader.Read())
            {
                HasNextDocument = true;
            }
            else
            {
                HasNextDocument = false;
            }
        }

        /// <summary>
        /// Parses the JSON data and returns a <see cref="Utf8JsonDocument"/> instance.<br/>
        /// JSON データを解析し、<see cref="Utf8JsonDocument"/> インスタンスを返します。
        /// </summary>
        /// <returns>The parsed <see cref="Utf8JsonDocument"/> instance.<br/>
        /// 解析された <see cref="Utf8JsonDocument"/> インスタンス。</returns>
        /// <exception cref="System.Text.Json.JsonException">
        /// An invalid JSON token according to the JSON RFC is encountered. 
        ///  -or- The current depth exceeds the recursive limit set by the maximum depth.</exception>
        public Utf8JsonDocument Parse()
        {
            var doc = new Utf8JsonDocument(_sequence, 
                _options.PropertyNameCaseInsensitive,
                _options.AllowReadingFromString);

            try
            {
                doc.Parse(ref this);

                if (_options.AllowMultipleValues && _reader.Read())
                {
                    BytesConsumed = _reader.BytesConsumed;
                    HasNextDocument = true;
                }
                else
                {
                    BytesConsumed = _reader.BytesConsumed;
                    HasNextDocument = false;
                }

                return doc;
            }
            catch
            {
                doc.Dispose();
                throw;
            }
        }


    }
}

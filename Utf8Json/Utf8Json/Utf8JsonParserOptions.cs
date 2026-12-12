using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents configuration options for parsing UTF-8 JSON documents.<br/>
    /// UTF-8 JSON ドキュメントの解析用の設定オプションを表します。
    /// </summary>
    public struct Utf8JsonParserOptions()
    {
        /// <summary>
        /// Gets or sets a value indicating whether trailing commas are allowed in arrays and objects.<br/>
        /// 配列およびオブジェクトでの末尾のカンマの許可を取得または設定します。
        /// </summary>
        public bool AllowTrailingCommas { readonly get; set; } = false;

        /// <summary>
        /// Numerical values ​​can be considered as starting from the point following the string. Nothing prevents a numerical value from being read from the Number type.<br/>
        /// 数値は、 String トークンから読み取ることができます。 Number トークンから数値が読み取られるのを防ぐことはありません。
        /// </summary>
        public bool AllowReadingFromString { readonly get; set; } = false;

        /// <summary>
        /// Gets or sets a value that indicates whether the System.Text.Json.Utf8JsonReader should tolerate zero or more top-level JSON values that are whitespace separated.<br/>
        /// System.Text.Json.Utf8JsonReader が、空白で区切られたトップレベルの JSON 値（0 個以上）を許容するかどうかを示す値を取得または設定します。
        /// </summary>
        public bool AllowMultipleValues { readonly get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether property name comparison is case-insensitive.<br/>
        /// プロパティ名の比較が大文字小文字を区別しないかを取得または設定します。
        /// </summary>
        public bool PropertyNameCaseInsensitive { readonly get; set; } = false;

        /// <summary>
        /// Gets or sets the comment handling behavior during parsing.<br/>
        /// 解析中のコメント処理動作を取得または設定します。
        /// </summary>
        public Utf8JsonCommentHandling CommentHandling { readonly get; set; } = Utf8JsonCommentHandling.Disallow;

        /// <summary>
        /// Gets or sets the maximum depth allowed when parsing JSON.<br/>
        /// JSON 解析時に許可される最大ネスト深度を取得または設定します。
        /// </summary>
        public int MaxDepth { readonly get; set; } = 128;
    }

}

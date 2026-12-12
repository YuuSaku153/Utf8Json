using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents the element types in a UTF-8 JSON document.<br/>
    /// UTF-8 JSON ドキュメント内のエレメント型を表します。
    /// </summary>
    public enum Utf8JsonElementType : byte
    {
        /// <summary>
        /// </summary>
        None = 0,
        /// <summary>
        /// JSON object.<br/>
        /// JSON オブジェクト。
        /// </summary>
        Object = 1,
        /// <summary>
        /// JSON array.<br/>
        /// JSON 配列。
        /// </summary>
        Array = 2,
        /// <summary>
        /// JSON scalar value (string, number, boolean, null).<br/>
        /// JSON スカラー値（文字列、数値、ブール、null）。
        /// </summary>
        Scalar = 3,
    }

    /// <summary>
    /// Represents the kind of value in a UTF-8 JSON document.<br/>
    /// UTF-8 JSON ドキュメント内の値の種類を表します。
    /// </summary>
    public enum Utf8JsonValueType : byte
    {
        /// <summary>
        /// </summary>
        None = 0,
        /// <summary>
        /// JSON string value.<br/>
        /// JSON 文字列値。
        /// </summary>
        String = 1,
        /// <summary>
        /// JSON number value.<br/>
        /// JSON 数値。
        /// </summary>
        Number = 2,
        /// <summary>
        /// JSON boolean value.<br/>
        /// JSON ブール値。
        /// </summary>
        Boolean = 3,
        /// <summary>
        /// JSON null value.<br/>
        /// JSON null 値。
        /// </summary>
        Null = 4,
    }

    /// <summary>
    /// Specifies how to handle comments in UTF-8 JSON parsing.<br/>
    /// UTF-8 JSON パース時のコメントの扱いを指定します。
    /// </summary>
    public enum Utf8JsonCommentHandling : byte
    {
        /// <summary>
        /// Comments are not allowed; parsing will fail if comments are encountered.<br/>
        /// コメントを許可しない。コメントを検出した場合、パースは失敗します。
        /// </summary>
        Disallow = 0,
        /// <summary>
        /// Comments are skipped during parsing.<br/>
        /// パース中にコメントをスキップします。
        /// </summary>
        Skip = 1,
    }

}

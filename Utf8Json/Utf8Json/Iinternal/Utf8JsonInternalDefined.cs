using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents the internal element types for UTF-8 JSON structure.<br/>
    /// UTF-8 JSON の構造を表す内部エレメント型です。
    /// </summary>
    internal enum InternalElementType : byte
    {
        None = 0,
        ObjectStart = 1,
        ObjectPropertyName = 2,
        ObjectNextChildren = 3,
        ObjectEnd = 4,
        ArrayStart = 5,
        ArrayNextChildren = 6,
        ArrayEnd = 7,
        ScalarNumber = 8,
        ScalarString = 9,
        ScalarTrue = 10,
        ScalarFalse = 11,
        ScalarNull = 12,
    }

}

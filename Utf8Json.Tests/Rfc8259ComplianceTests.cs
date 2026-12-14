namespace Utf8Json.Tests.Rfc8259
{
    using System;
    using System.Buffers;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides comprehensive unit tests for RFC 8259 (IETF STD 90) JSON specification compliance.
    /// RFC 8259 (IETF STD 90) JSON 仕様準拠のための包括的な単体テストを提供します。
    /// </summary>
    public class Rfc8259ComplianceTests
    {
        #region JSON Values - Object

        /// <summary>
        /// Test: Empty object parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った空のオブジェクトの解析。
        /// </summary>
        [Fact]
        public void Parse_EmptyObject_ValidEmptyObject_ReturnsObjectWithZeroProperties()
        {
            // Arrange
            var json = "{}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.False(rootElement.TryGetProperty("nonexistent"u8, out _));
        }

        /// <summary>
        /// Test: Object with single property parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った単一プロパティを持つオブジェクトの解析。
        /// </summary>
        [Fact]
        public void Parse_ObjectWithSingleProperty_ValidObject_ReturnsObjectWithOneProperty()
        {
            // Arrange
            var json = "{\"name\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.True(rootElement.TryGetProperty("name"u8, out var value));
            Assert.Equal("value", value.GetString());
        }

        /// <summary>
        /// Test: Object with multiple properties parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った複数のプロパティを持つオブジェクトの解析。
        /// </summary>
        [Fact]
        public void Parse_ObjectWithMultipleProperties_ValidObject_ReturnsObjectWithAllProperties()
        {
            // Arrange
            var json = "{\"a\":1,\"b\":2,\"c\":3}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.Equal(1, rootElement["a"u8]?.GetInt32());
            Assert.Equal(2, rootElement["b"u8]?.GetInt32());
            Assert.Equal(3, rootElement["c"u8]?.GetInt32());
        }

        /// <summary>
        /// Test: Object with nested objects parsing according to RFC 8259.
        /// テスト：RFC 8259 に従ったネストされたオブジェクトを持つオブジェクトの解析。
        /// </summary>
        [Fact]
        public void Parse_ObjectWithNestedObjects_ValidObject_ReturnsNestedStructure()
        {
            // Arrange
            var json = "{\"outer\":{\"inner\":{\"value\":42}}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            var outer = rootElement["outer"u8];
            Assert.Equal(Utf8JsonElementType.Object, outer?.ElementType);
            var inner = outer?["inner"u8];
            Assert.Equal(Utf8JsonElementType.Object, inner?.ElementType);
            Assert.Equal(42, inner?["value"u8]?.GetInt32());
        }

        #endregion

        #region JSON Values - Array

        /// <summary>
        /// Test: Empty array parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った空の配列の解析。
        /// </summary>
        [Fact]
        public void Parse_EmptyArray_ValidEmptyArray_ReturnsArrayWithZeroElements()
        {
            // Arrange
            var json = "[]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            Assert.Empty(rootElement.EnumerateArray());
        }

        /// <summary>
        /// Test: Array with single element parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った単一要素を持つ配列の解析。
        /// </summary>
        [Fact]
        public void Parse_ArrayWithSingleElement_ValidArray_ReturnsArrayWithOneElement()
        {
            // Arrange
            var json = "[42]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            Assert.Equal(42, rootElement[0].GetInt32());
        }

        /// <summary>
        /// Test: Array with multiple elements parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った複数の要素を持つ配列の解析。
        /// </summary>
        [Fact]
        public void Parse_ArrayWithMultipleElements_ValidArray_ReturnsArrayWithAllElements()
        {
            // Arrange
            var json = "[1,2,3,4,5]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            Assert.Equal(1, rootElement[0].GetInt32());
            Assert.Equal(2, rootElement[1].GetInt32());
            Assert.Equal(3, rootElement[2].GetInt32());
            Assert.Equal(4, rootElement[3].GetInt32());
            Assert.Equal(5, rootElement[4].GetInt32());
        }

        /// <summary>
        /// Test: Array with mixed types parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った混合タイプの配列の解析。
        /// </summary>
        [Fact]
        public void Parse_ArrayWithMixedTypes_ValidArray_ReturnsArrayWithCorrectTypes()
        {
            // Arrange
            var json = "[\"string\",42,true,null,3.14]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            Assert.Equal(Utf8JsonValueType.String, rootElement[0].ValueType);
            Assert.Equal("string", rootElement[0].GetString());
            Assert.Equal(Utf8JsonValueType.Number, rootElement[1].ValueType);
            Assert.Equal(42, rootElement[1].GetInt32());
            Assert.Equal(Utf8JsonValueType.Boolean, rootElement[2].ValueType);
            Assert.True(rootElement[2].GetBoolean());
            Assert.Equal(Utf8JsonValueType.Null, rootElement[3].ValueType);
            Assert.Equal(Utf8JsonValueType.Number, rootElement[4].ValueType);
            Assert.Equal(3.14, rootElement[4].GetDouble());
        }

        /// <summary>
        /// Test: Array with nested arrays parsing according to RFC 8259.
        /// テスト：RFC 8259 に従ったネストされた配列を持つ配列の解析。
        /// </summary>
        [Fact]
        public void Parse_ArrayWithNestedArrays_ValidArray_ReturnsNestedStructure()
        {
            // Arrange
            var json = "[[1,2],[3,4],[5,6]]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            Assert.Equal(Utf8JsonElementType.Array, rootElement[0].ElementType);
            Assert.Equal(1, rootElement[0][0].GetInt32());
            Assert.Equal(2, rootElement[0][1].GetInt32());
            Assert.Equal(3, rootElement[1][0].GetInt32());
            Assert.Equal(4, rootElement[1][1].GetInt32());
        }

        #endregion

        #region JSON Values - String

        /// <summary>
        /// Test: Empty string parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った空文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_EmptyString_ValidEmptyString_ReturnsEmptyString()
        {
            // Arrange
            var json = "\"\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("", rootElement.GetString());
        }

        /// <summary>
        /// Test: String with escape sequences according to RFC 8259.
        /// テスト：RFC 8259 に従ったエスケープシーケンスを含む文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_StringWithAllEscapeSequences_ValidString_ReturnsUnescapedString()
        {
            // Arrange
            var json = "\"\\\"\\\\\\/\\b\\f\\n\\r\\t\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("\"\\/\b\f\n\r\t", rootElement.GetString());
        }

        /// <summary>
        /// Test: String with Unicode escape sequence \\uXXXX according to RFC 8259.
        /// テスト：RFC 8259 に従った Unicode エスケープシーケンス \\uXXXX を含む文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_StringWithUnicodeEscapeSequence_ValidString_ReturnsUnicodeCharacter()
        {
            // Arrange
            var json = "\"\\u0041\\u0042\\u0043\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("ABC", rootElement.GetString());
        }

        /// <summary>
        /// Test: String with surrogate pairs according to RFC 8259.
        /// テスト：RFC 8259 に従ったサロゲートペアを含む文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_StringWithSurrogatePairs_ValidString_ReturnsSupplementaryCharacter()
        {
            // Arrange
            var json = "\"\\uD83D\\uDE00\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("😀", rootElement.GetString());
        }

        /// <summary>
        /// Test: String with UTF-8 encoded characters according to RFC 8259.
        /// テスト：RFC 8259 に従った UTF-8 エンコードされた文字を含む文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_StringWithUtf8Characters_ValidString_ReturnsCorrectString()
        {
            // Arrange
            var json = "\"こんにちは世界\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("こんにちは世界", rootElement.GetString());
        }

        /// <summary>
        /// Test: String with special characters according to RFC 8259.
        /// テスト：RFC 8259 に従った特殊文字を含む文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_StringWithSpecialCharacters_ValidString_ReturnsCorrectString()
        {
            // Arrange
            var json = "\"\\u0000\\u001F\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("\u0000\u001F", rootElement.GetString());
        }

        #endregion

        #region JSON Values - Number

        /// <summary>
        /// Test: Integer number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った整数の解析。
        /// </summary>
        [Fact]
        public void Parse_IntegerNumber_ValidInteger_ReturnsInteger()
        {
            // Arrange
            var json = "42";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(42, rootElement.GetInt32());
        }

        /// <summary>
        /// Test: Negative integer number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った負の整数の解析。
        /// </summary>
        [Fact]
        public void Parse_NegativeIntegerNumber_ValidNegativeInteger_ReturnsNegativeInteger()
        {
            // Arrange
            var json = "-42";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(-42, rootElement.GetInt32());
        }

        /// <summary>
        /// Test: Zero number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従ったゼロの解析。
        /// </summary>
        [Fact]
        public void Parse_ZeroNumber_ValidZero_ReturnsZero()
        {
            // Arrange
            var json = "0";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(0, rootElement.GetInt32());
        }

        /// <summary>
        /// Test: Fractional number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った小数の解析。
        /// </summary>
        [Fact]
        public void Parse_FractionalNumber_ValidFractional_ReturnsFractional()
        {
            // Arrange
            var json = "3.14159";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(3.14159, rootElement.GetDouble());
        }

        /// <summary>
        /// Test: Negative fractional number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った負の小数の解析。
        /// </summary>
        [Fact]
        public void Parse_NegativeFractionalNumber_ValidNegativeFractional_ReturnsNegativeFractional()
        {
            // Arrange
            var json = "-3.14159";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(-3.14159, rootElement.GetDouble());
        }

        /// <summary>
        /// Test: Exponential notation number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った指数表記の解析。
        /// </summary>
        [Fact]
        public void Parse_ExponentialNotationNumber_ValidExponential_ReturnsExponential()
        {
            // Arrange
            var json = "1.23e10";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(1.23e10, rootElement.GetDouble());
        }

        /// <summary>
        /// Test: Exponential notation with lowercase e parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った小文字 e の指数表記の解析。
        /// </summary>
        [Fact]
        public void Parse_ExponentialNotationLowercaseE_ValidExponential_ReturnsExponential()
        {
            // Arrange
            var json = "1.23e-10";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(1.23e-10, rootElement.GetDouble());
        }

        /// <summary>
        /// Test: Exponential notation with uppercase E parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った大文字 E の指数表記の解析。
        /// </summary>
        [Fact]
        public void Parse_ExponentialNotationUppercaseE_ValidExponential_ReturnsExponential()
        {
            // Arrange
            var json = "1.23E+10";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(1.23e+10, rootElement.GetDouble());
        }

        /// <summary>
        /// Test: Large integer number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った大きな整数の解析。
        /// </summary>
        [Fact]
        public void Parse_LargeIntegerNumber_ValidLargeInteger_ReturnsLargeInteger()
        {
            // Arrange
            var json = "9223372036854775807";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(long.MaxValue, rootElement.GetInt64());
        }

        /// <summary>
        /// Test: Negative large integer number parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った大きな負の整数の解析。
        /// </summary>
        [Fact]
        public void Parse_NegativeLargeIntegerNumber_ValidNegativeLargeInteger_ReturnsNegativeLargeInteger()
        {
            // Arrange
            var json = "-9223372036854775808";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Number, rootElement.ValueType);
            Assert.Equal(long.MinValue, rootElement.GetInt64());
        }

        #endregion

        #region JSON Values - Boolean

        /// <summary>
        /// Test: Boolean true value parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った true ブール値の解析。
        /// </summary>
        [Fact]
        public void Parse_BooleanTrue_ValidTrue_ReturnsTrue()
        {
            // Arrange
            var json = "true";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Boolean, rootElement.ValueType);
            Assert.True(rootElement.GetBoolean());
        }

        /// <summary>
        /// Test: Boolean false value parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った false ブール値の解析。
        /// </summary>
        [Fact]
        public void Parse_BooleanFalse_ValidFalse_ReturnsFalse()
        {
            // Arrange
            var json = "false";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Boolean, rootElement.ValueType);
            Assert.False(rootElement.GetBoolean());
        }

        #endregion

        #region JSON Values - Null

        /// <summary>
        /// Test: Null value parsing according to RFC 8259.
        /// テスト：RFC 8259 に従った null 値の解析。
        /// </summary>
        [Fact]
        public void Parse_NullValue_ValidNull_ReturnsNull()
        {
            // Arrange
            var json = "null";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.Null, rootElement.ValueType);
        }

        #endregion

        #region Whitespace Handling

        /// <summary>
        /// Test: Whitespace before JSON value according to RFC 8259.
        /// テスト：RFC 8259 に従った JSON 値前の空白の処理。
        /// </summary>
        [Fact]
        public void Parse_WhitespaceBeforeValue_ValidWhitespace_IgnoresWhitespace()
        {
            // Arrange
            var json = "  \t\n\r  {\"key\":\"value\"}  \t\n\r  ";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.Equal("value", rootElement["key"u8]?.GetString());
        }

        /// <summary>
        /// Test: Whitespace between elements according to RFC 8259.
        /// テスト：RFC 8259 に従った要素間の空白の処理。
        /// </summary>
        [Fact]
        public void Parse_WhitespaceBetweenElements_ValidWhitespace_IgnoresWhitespace()
        {
            // Arrange
            var json = "{\n  \"key1\"  :  \"value1\"  ,\n  \"key2\"  :  \"value2\"\n}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.Equal("value1", rootElement["key1"u8]?.GetString());
            Assert.Equal("value2", rootElement["key2"u8]?.GetString());
        }

        #endregion

        #region Unicode Handling

        /// <summary>
        /// Test: Unicode string with various scripts according to RFC 8259.
        /// テスト：RFC 8259 に従った様々なスクリプトを含む Unicode 文字列の解析。
        /// </summary>
        [Fact]
        public void Parse_UnicodeStringWithVariousScripts_ValidString_ReturnsCorrectString()
        {
            // Arrange
            var json = "\"日本語 中文 한국어 Ελληνικά עברית العربية தமிழ்\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("日本語 中文 한국어 Ελληνικά עברית العربية தமிழ்", rootElement.GetString());
        }

        /// <summary>
        /// Test: Unicode escape sequences for surrogate pairs according to RFC 8259.
        /// テスト：RFC 8259 に従ったサロゲートペアの Unicode エスケープシーケンスの解析。
        /// </summary>
        [Fact]
        public void Parse_UnicodeEscapeSequencesForSurrogatePairs_ValidString_ReturnsCorrectString()
        {
            // Arrange
            var json = "\"\\uD834\\uDD1E\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonValueType.String, rootElement.ValueType);
            Assert.Equal("\uD834\uDD1E", rootElement.GetString());
        }

        #endregion

        #region Error Cases - Invalid JSON

        /// <summary>
        /// Test: Invalid JSON with unquoted string should throw JsonException.
        /// テスト：無効な JSON で引用符のない文字列は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidUnquotedString_ThrowsJsonException()
        {
            // Arrange
            var json = "{key: \"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with trailing comma in object should throw JsonException.
        /// テスト：無効な JSON でオブジェクトの末尾のカンマは JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidTrailingCommaInObject_ThrowsJsonException()
        {
            // Arrange
            var json = "{\"key\": \"value\",}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with trailing comma in array should throw JsonException.
        /// テスト：無効な JSON で配列の末尾のカンマは JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidTrailingCommaInArray_ThrowsJsonException()
        {
            // Arrange
            var json = "[1, 2, 3,]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with single quotes should throw JsonException.
        /// テスト：無効な JSON で単一引用符は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidSingleQuotes_ThrowsJsonException()
        {
            // Arrange
            var json = "{'key': 'value'}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with missing closing brace should throw JsonException.
        /// テスト：無効な JSON で閉じ括弧の欠落は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidMissingClosingBrace_ThrowsJsonException()
        {
            // Arrange
            var json = "{\"key\": \"value\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with missing closing bracket should throw JsonException.
        /// テスト：無効な JSON で閉じ角括弧の欠落は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidMissingClosingBracket_ThrowsJsonException()
        {
            // Arrange
            var json = "[1, 2, 3";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with invalid escape sequence should throw JsonException.
        /// テスト：無効な JSON で無効なエスケープシーケンスは JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidEscapeSequence_ThrowsJsonException()
        {
            // Arrange
            var json = "\"\\x\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with incomplete Unicode escape should throw JsonException.
        /// テスト：無効な JSON で不完全な Unicode エスケープは JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_IncompleteUnicodeEscape_ThrowsJsonException()
        {
            // Arrange
            var json = "\"\\u123\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with invalid number format should throw JsonException.
        /// テスト：無効な JSON で無効な数値形式は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidNumberFormat_ThrowsJsonException()
        {
            // Arrange
            var json = "01";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with invalid number format (leading zero with decimal) should throw JsonException.
        /// テスト：無効な JSON で小数点付きの先頭ゼロは JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidNumberFormatLeadingZeroWithDecimal_ThrowsJsonException()
        {
            // Arrange
            var json = "01.23";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with invalid number format (trailing decimal) should throw JsonException.
        /// テスト：無効な JSON で末尾の小数点は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidNumberFormatTrailingDecimal_ThrowsJsonException()
        {
            // Arrange
            var json = "1.";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        /// <summary>
        /// Test: Invalid JSON with invalid number format (trailing exponent) should throw JsonException.
        /// テスト：無効な JSON で末尾の指数は JsonException をスローする。
        /// </summary>
        [Fact]
        public void Parse_InvalidNumberFormatTrailingExponent_ThrowsJsonException()
        {
            // Arrange
            var json = "1e";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));

            // Act & Assert
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => {
                var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
                {
                    AllowReadingFromString = true
                });
                parser.Parse();
            });
        }

        #endregion

        #region Nested Depth Tests

        /// <summary>
        /// Test: Deeply nested structure within default max depth according to RFC 8259.
        /// テスト：RFC 8259 に従ったデフォルトの最大深度内の深くネストされた構造。
        /// </summary>
        [Fact]
        public void Parse_DeeplyNestedStructure_WithinMaxDepth_ReturnsNestedStructure()
        {
            // Arrange
            var json = "{\"outer\":{\"inner\":{\"a\":{\"b\":{\"c\":{\"d\":{\"e\":{\"f\":{\"g\":{\"h\":{\"i\":{\"j\":{\"key\": \"value\"}}}}}}}}}}}}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            var current = rootElement;
            current = current["outer"u8]!.Value;
            current = current["inner"u8]!.Value;
            Assert.Equal(Utf8JsonElementType.Object, current.ElementType);
            current = current["a"u8]!.Value;
            current = current["b"u8]!.Value;
            current = current["c"u8]!.Value;
            current = current["d"u8]!.Value;
            current = current["e"u8]!.Value;
            current = current["f"u8]!.Value;
            current = current["g"u8]!.Value;
            current = current["h"u8]!.Value;
            current = current["i"u8]!.Value;
            current = current["j"u8]!.Value;
            Assert.Equal("value", current["key"u8]?.GetString());

        }

        /// <summary>
        /// Test: Deeply nested array structure within default max depth according to RFC 8259.
        /// テスト：RFC 8259 に従ったデフォルトの最大深度内の深くネストされた配列構造。
        /// </summary>
        [Fact]
        public void Parse_DeeplyNestedArrayStructure_WithinMaxDepth_ReturnsNestedStructure()
        {
            // Arrange
            var json = "[[[[[[[[[[[[42]]]]]]]]]]]]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Array, rootElement.ElementType);
            var current = rootElement;
            for (int i = 0; i < 12; i++)
            {
                Assert.Equal(Utf8JsonElementType.Array, current.ElementType);
                current = current[0];
            }
            Assert.Equal(42, current.GetInt32());
        }

        #endregion

        #region Deep Nesting Tests

        /// <summary>
        /// Test: 100-level deep nested structure with mixed objects and arrays according to RFC 8259.
        /// テスト：RFC 8259 に従った 100 階層の深くネストされたオブジェクトと配列が混在した構造。
        /// </summary>
        [Fact]
        public void Parse_100LevelDeepMixedNestedStructure_WithinMaxDepth_ReturnsNestedStructure()
        {
            // Arrange
            // Create a JSON string with 100 levels of nesting, alternating between objects and arrays
            // Structure: [{[{[{...{value}...]...}]}]}
            var json = BuildDeepMixedNestedJson(100);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true,
                MaxDepth = 128  // Default max depth is 128, which should accommodate 100 levels
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            // Navigate through the nested structure
            var current = rootElement;
            for (int i = 0; i < 100; i++)
            {
                if (i % 2 == 0)
                {
                    // Even levels are arrays
                    Assert.Equal(Utf8JsonElementType.Array, current.ElementType);
                    current = current[0];
                }
                else
                {
                    // Odd levels are objects
                    Assert.Equal(Utf8JsonElementType.Object, current.ElementType);
                    current = current["value"u8]!.Value;
                }
            }
            // Final value should be a scalar
            Assert.Equal(Utf8JsonElementType.Scalar, current.ElementType);
            Assert.Equal("deep_value", current.GetString());
        }

        /// <summary>
        /// Helper method to build a deeply nested JSON string with alternating objects and arrays.
        /// 深くネストされた JSON 文字列を構築するヘルパーメソッド。
        /// </summary>
        /// <param name="depth">The depth of nesting.</param>
        /// <returns>A JSON string with the specified depth.</returns>
        private static string BuildDeepMixedNestedJson(int depth)
        {
            var sb = new System.Text.StringBuilder();

            // Build opening brackets/braces
            for (int i = 0; i < depth; i++)
            {
                if (i % 2 == 0)
                    sb.Append('[');
                else
                    sb.Append("{\"value\":");
            }

            // Add the value
            sb.Append("\"deep_value\"");

            // Build closing brackets/braces in reverse order
            for (int i = depth - 1; i >= 0; i--)
            {
                if (i % 2 == 0)
                    sb.Append(']');
                else
                    sb.Append('}');
            }

            return sb.ToString();
        }

        #endregion

        #region Complex JSON Documents

        /// <summary>
        /// Test: Complex JSON document with all value types according to RFC 8259.
        /// テスト：RFC 8259 に従ったすべての値タイプを持つ複雑な JSON ドキュメント。
        /// </summary>
        [Fact]
        public void Parse_ComplexDocumentWithAllValueTypes_ValidDocument_ReturnsCorrectStructure()
        {
            // Arrange
            var json = """
            {
                "string": "value",
                "number": 42,
                "negative": -3.14,
                "boolean_true": true,
                "boolean_false": false,
                "null_value": null,
                "array": [1, 2, 3],
                "nested_object": {
                    "inner": "value"
                },
                "mixed_array": [
                    "string",
                    42,
                    true,
                    null,
                    {
                        "key": "value"
                    },
                    [1, 2, 3]
                ]
            }
            """;
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });

            // Act
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Assert
            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);
            Assert.Equal("value", rootElement["string"u8]?.GetString());
            Assert.Equal(42, rootElement["number"u8]?.GetInt32());
            Assert.Equal(-3.14, rootElement["negative"u8]?.GetDouble());
            Assert.True(rootElement["boolean_true"u8]?.GetBoolean());
            Assert.False(rootElement["boolean_false"u8]?.GetBoolean());
            Assert.Equal(Utf8JsonValueType.Null, rootElement["null_value"u8]?.ValueType);
            Assert.Equal(Utf8JsonElementType.Array, rootElement["array"u8]?.ElementType);
            Assert.Equal(1, rootElement["array"u8]?[0].GetInt32());
            Assert.Equal(2, rootElement["array"u8]?[1].GetInt32());
            Assert.Equal(3, rootElement["array"u8]?[2].GetInt32());
            Assert.Equal(Utf8JsonElementType.Object, rootElement["nested_object"u8]?.ElementType);
            Assert.Equal("value", rootElement["nested_object"u8]?["inner"u8]?.GetString());
            Assert.Equal(Utf8JsonElementType.Array, rootElement["mixed_array"u8]?.ElementType);
            Assert.Equal("string", rootElement["mixed_array"u8]?[0].GetString());
            Assert.Equal(42, rootElement["mixed_array"u8]?[1].GetInt32());
            Assert.True(rootElement["mixed_array"u8]?[2].GetBoolean());
            Assert.Equal(Utf8JsonValueType.Null, rootElement["mixed_array"u8]?[3].ValueType);
            Assert.Equal(Utf8JsonElementType.Object, rootElement["mixed_array"u8]?[4].ElementType);
            Assert.Equal("value", rootElement["mixed_array"u8]?[4]["key"u8]?.GetString());
            Assert.Equal(Utf8JsonElementType.Array, rootElement["mixed_array"u8]?[5].ElementType);
        }

        #endregion

        #region Large JSON (>4GB)

        /// <summary>
        /// Test: Parsing JSON with large array exceeding 4GB total size.
        /// テスト：合計サイズが 4GB を超える大きな配列を持つ JSON の解析。
        /// </summary>
        [Fact]
        public void Parse_LargeJson_Over4GB_LargeArray_ParsesSuccessfully()
        {
            // Arrange: Create a JSON with a large array (>4GB)
            var largeArraySize = 4L * 1024 * 1024 * 1024 + 1024 * 1024; // 4GB + 1MB
            var chunkSize = 1024 * 1024; // 1MB chunks

            var builder = new Utf8StringBuilder();

            // Start JSON array
            builder.Append(" {\"array\" : ["u8.ToArray());

            // Append large content in chunks
            var arrayCount = 0;
            var chunk = new byte[chunkSize];
            for (long i = 0; i < largeArraySize; i += chunkSize)
            {
                var remaining = largeArraySize - i;
                var currentChunkSize = Math.Min(chunkSize, remaining);
                var bytesWriten = 0;

                // Fill chunk with pattern
                for (int j = 0; j < currentChunkSize - 10; j += 9)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        chunk[j + k] = (byte)('0' + ((k + 1) % 10)); // Cycle through 0-9
                        bytesWriten++;
                    }
                    chunk[j + 8] = (byte)',';
                    bytesWriten++;
                    arrayCount++;
                }

                builder.Append(new Utf8StringMemory(chunk, 0, bytesWriten));
            }

            // Close JSON array
            builder.Append("],"u8.ToArray());
            builder.Append(" \"value\" : 321 } \n "u8.ToArray());
            builder.Append(" { \"value\" : \"test\" } \n "u8.ToArray());

            var sequence = builder.AsStringSequence();
            var parser = new Utf8JsonParserContext(sequence, new Utf8JsonParserOptions
            {
                AllowTrailingCommas = true,
                AllowReadingFromString = true,
                AllowMultipleValues = true,
            });

            // Act & Assert: Should parse without memory issues
            using var document = parser.Parse();
            var objectElement = document.RootElement;
            var arrayElement = objectElement["array"u8]!.Value;

            Assert.Equal(Utf8JsonElementType.Array, arrayElement.ElementType);

            // Verify array has content
            var count = 0;
            foreach (var element in arrayElement.EnumerateArray())
            {
                Assert.Equal(12345678, element.Value.GetInt32());
                Assert.Equal(count, element.Key);
                count++;
            }
            Assert.Equal(arrayCount, count);

            var valueElement = objectElement["value"u8]!.Value;
            Assert.Equal(321, valueElement.GetInt32());

            using var document2 = parser.Parse();
            var rootElement2 = document2.RootElement;
            Assert.True(rootElement2["value"u8]!.Value.ValueEquals("test"u8));

        }

        /// <summary>
        /// Test: Parsing JSON with extremely long property name (1.5GB).
        /// テスト：非常に長いプロパティ名（1.5GB）を持つ JSON の解析。
        /// </summary>
        [Fact]
        public void Parse_LargeJson_With1_5GB_PropertyName_ParsesSuccessfully()
        {
            // Arrange: Create a JSON with a 1.5GB property name
            var chunkSize = 1024 * 1024; // 1MB chunks
            var propertyNameSize = chunkSize * 1501; // 1.5GB

            var propertyName = new byte[propertyNameSize];
            var builder = new Utf8StringBuilder();

            // Start JSON object with opening brace and quote
            builder.Append("{\""u8.ToArray());

            // Append property name in chunks (using 'a' character)
            var chunk = new byte[chunkSize];
            for (int i = 0; i < propertyNameSize; i += chunkSize)
            {
                var remaining = propertyNameSize - i;
                var currentChunkSize = (int)Math.Min(chunkSize, remaining);

                // Fill chunk with 'a' characters
                for (int j = 0; j < currentChunkSize; j++)
                {
                    chunk[j] = (byte)'a';
                }

                var memory = new Utf8StringMemory(chunk, 0, currentChunkSize);
                chunk.AsSpan().CopyTo(propertyName.AsSpan().Slice(i));
                builder.Append(memory);
            }

            // Close property name quote and add colon
            builder.Append("\":"u8.ToArray());

            // Add a simple value
            builder.Append("\"value\""u8.ToArray());

            // Close JSON object
            builder.Append("}"u8.ToArray());

            var sequence = builder.AsStringSequence();
            var parser = new Utf8JsonParserContext(sequence, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true,
            });

            // Act & Assert: Should parse without memory issues
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);

            // Verify we can access the property (search by iterating since name is too long)
            var foundProperty = false;
            foreach (var prop in rootElement.EnumerateObject())
            {
                foundProperty = true;
                Assert.Equal("value", prop.Value.GetString());
                // Property name should be very long (1.5GB)
                Assert.Equal(propertyNameSize, prop.Key.Length);
                break;
            }

            Assert.True(foundProperty, "Expected to find at least one property with 1.5GB name");

            Assert.Equal("value", rootElement[propertyName]?.GetString());
        }

        #endregion
    }
}

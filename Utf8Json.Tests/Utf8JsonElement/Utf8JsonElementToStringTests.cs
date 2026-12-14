namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the public ToString method of Utf8JsonElement.
    /// Utf8JsonElement の公開メソッド ToString に対する単体テストを提供します。
    /// </summary>
    public class Utf8JsonElementToStringTests
    {
        #region ToString

        /// <summary>
        /// Test: ToString with a simple object returns correct JSON string.
        /// テスト：単純なオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_SimpleObject_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"name\":\"Alice\",\"age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"name\":\"Alice\",\"age\":30}", result);
        }

        /// <summary>
        /// Test: ToString with a simple array returns correct JSON string.
        /// テスト：単純な配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_SimpleArray_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[1,2,3,\"four\",true,false,null]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("[1,2,3,\"four\",true,false,null]", result);
        }

        /// <summary>
        /// Test: ToString with nested object returns correct JSON string.
        /// テスト：ネストされたオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_NestedObject_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"person\":{\"name\":\"Bob\",\"address\":{\"city\":\"Tokyo\",\"zip\":\"100-0001\"}}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"person\":{\"name\":\"Bob\",\"address\":{\"city\":\"Tokyo\",\"zip\":\"100-0001\"}}}", result);
        }

        /// <summary>
        /// Test: ToString with nested array returns correct JSON string.
        /// テスト：ネストされた配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_NestedArray_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[[1,2],[3,4],[5,[6,7]]]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("[[1,2],[3,4],[5,[6,7]]]", result);
        }

        /// <summary>
        /// Test: ToString with mixed nested structure returns correct JSON string.
        /// テスト：混合されたネスト構造の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_MixedNestedStructure_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"users\":[{\"name\":\"Alice\",\"age\":25},{\"name\":\"Bob\",\"age\":30}],\"count\":2}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"users\":[{\"name\":\"Alice\",\"age\":25},{\"name\":\"Bob\",\"age\":30}],\"count\":2}", result);
        }

        /// <summary>
        /// Test: ToString with empty object returns correct JSON string.
        /// テスト：空のオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_EmptyObject_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{}", result);
        }

        /// <summary>
        /// Test: ToString with empty array returns correct JSON string.
        /// テスト：空の配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_EmptyArray_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("[]", result);
        }

        /// <summary>
        /// Test: ToString with string value returns correct JSON string.
        /// テスト：文字列値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_StringValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "\"Hello, World!\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("\"Hello, World!\"", result);
        }

        /// <summary>
        /// Test: ToString with number value returns correct JSON string.
        /// テスト：数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_NumberValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "42";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("42", result);
        }

        /// <summary>
        /// Test: ToString with decimal number value returns correct JSON string.
        /// テスト：小数点数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_DecimalNumberValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "3.14159";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("3.14159", result);
        }

        /// <summary>
        /// Test: ToString with boolean true value returns correct JSON string.
        /// テスト：真値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_BooleanTrueValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "true";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("true", result);
        }

        /// <summary>
        /// Test: ToString with boolean false value returns correct JSON string.
        /// テスト：偽値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_BooleanFalseValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "false";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("false", result);
        }

        /// <summary>
        /// Test: ToString with null value returns correct JSON string.
        /// テスト：null 値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_NullValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "null";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("null", result);
        }

        /// <summary>
        /// Test: ToString with Japanese characters returns correct JSON string.
        /// テスト：日本語文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_JapaneseCharacters_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"message\":\"こんにちは\",\"greeting\":\"おはよう\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"message\":\"こんにちは\",\"greeting\":\"おはよう\"}", result);
        }

        /// <summary>
        /// Test: ToString with special characters in string returns correct JSON string.
        /// テスト：文字列内の特殊文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_SpecialCharactersInString_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"text\":\"line1\\nline2\\ttabbed\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"text\":\"line1\\nline2\\ttabbed\"}", result);
        }

        /// <summary>
        /// Test: ToString with negative number returns correct JSON string.
        /// テスト：負の数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_NegativeNumber_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"temperature\":-10.5}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"temperature\":-10.5}", result);
        }

        /// <summary>
        /// Test: ToString with large number returns correct JSON string.
        /// テスト：大きな数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_LargeNumber_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"bigNumber\":999999999999999999}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"bigNumber\":999999999999999999}", result);
        }

        /// <summary>
        /// Test: ToString with deeply nested structure returns correct JSON string.
        /// テスト：深くネストされた構造の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_DeeplyNestedStructure_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"a\":{\"b\":{\"c\":{\"d\":{\"e\":1}}}}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"a\":{\"b\":{\"c\":{\"d\":{\"e\":1}}}}}", result);
        }

        /// <summary>
        /// Test: ToString on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで ToString を呼び出すと ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void ToString_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"name\":\"Test\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => rootElement.ToString());
        }

        /// <summary>
        /// Test: ToString with array element returns correct JSON string.
        /// テスト：配列要素の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_ArrayElement_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[\"apple\",\"banana\",\"cherry\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var firstElement = rootElement[0];

            // Act
            var result = firstElement.ToString();

            // Assert
            Assert.Equal("\"apple\"", result);
        }

        /// <summary>
        /// Test: ToString with object property element returns correct JSON string.
        /// テスト：オブジェクトプロパティ要素の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_ObjectPropertyElement_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"name\":\"Charlie\",\"age\":35}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var nameProperty = rootElement["name"u8];

            // Act
            var result = nameProperty.ToString();

            // Assert
            Assert.Equal("\"Charlie\"", result);
        }

        /// <summary>
        /// Test: ToString with scientific notation number returns correct JSON string.
        /// テスト：科学記法数の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_ScientificNotationNumber_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"value\":1.23e-4}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"value\":1.23e-4}", result);
        }

        /// <summary>
        /// Test: ToString with Unicode characters returns correct JSON string.
        /// テスト：Unicode 文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_UnicodeCharacters_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"emoji\":\"😀\",\"chinese\":\"中文\",\"korean\":\"한국어\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"emoji\":\"😀\",\"chinese\":\"中文\",\"korean\":\"한국어\"}", result);
        }

        /// <summary>
        /// Test: ToString with array of objects returns correct JSON string.
        /// テスト：オブジェクトの配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_ArrayOfObjects_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[{\"id\":1,\"name\":\"A\"},{\"id\":2,\"name\":\"B\"},{\"id\":3,\"name\":\"C\"}]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("[{\"id\":1,\"name\":\"A\"},{\"id\":2,\"name\":\"B\"},{\"id\":3,\"name\":\"C\"}]", result);
        }

        /// <summary>
        /// Test: ToString with single element array returns correct JSON string.
        /// テスト：単一要素配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_SingleElementArray_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "[42]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("[42]", result);
        }

        /// <summary>
        /// Test: ToString with single property object returns correct JSON string.
        /// テスト：単一プロパティオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_SinglePropertyObject_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "{\"value\":100}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("{\"value\":100}", result);
        }

        /// <summary>
        /// Test: ToString with zero value returns correct JSON string.
        /// テスト：ゼロ値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_ZeroValue_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "0";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("0", result);
        }

        /// <summary>
        /// Test: ToString with empty string returns correct JSON string.
        /// テスト：空文字列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToString_EmptyString_ReturnsCorrectJsonString()
        {
            // Arrange
            var json = "\"\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var result = rootElement.ToString();

            // Assert
            Assert.Equal("\"\"", result);
        }

        #endregion ToString
    }
}

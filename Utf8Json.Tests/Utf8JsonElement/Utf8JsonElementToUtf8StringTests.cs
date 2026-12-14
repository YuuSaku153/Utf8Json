namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the public ToUtf8String method of Utf8JsonElement.
    /// Utf8JsonElement の公開メソッド ToUtf8String に対する単体テストを提供します。
    /// </summary>
    public class Utf8JsonElementToUtf8StringTests
    {
        #region ToUtf8String

        /// <summary>
        /// Test: ToUtf8String with a simple object returns correct JSON string.
        /// テスト：単純なオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_SimpleObject_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"name\":\"Alice\",\"age\":30}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with a simple array returns correct JSON string.
        /// テスト：単純な配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_SimpleArray_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("[1,2,3,\"four\",true,false,null]", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with nested object returns correct JSON string.
        /// テスト：ネストされたオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_NestedObject_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"person\":{\"name\":\"Bob\",\"address\":{\"city\":\"Tokyo\",\"zip\":\"100-0001\"}}}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with nested array returns correct JSON string.
        /// テスト：ネストされた配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_NestedArray_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("[[1,2],[3,4],[5,[6,7]]]", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with mixed nested structure returns correct JSON string.
        /// テスト：混合されたネスト構造の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_MixedNestedStructure_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"users\":[{\"name\":\"Alice\",\"age\":25},{\"name\":\"Bob\",\"age\":30}],\"count\":2}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with empty object returns correct JSON string.
        /// テスト：空のオブジェクトの場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_EmptyObject_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with empty array returns correct JSON string.
        /// テスト：空の配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_EmptyArray_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("[]", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with string value returns correct JSON string.
        /// テスト：文字列値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_StringValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("\"Hello, World!\"", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with number value returns correct JSON string.
        /// テスト：数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_NumberValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("42", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with decimal number value returns correct JSON string.
        /// テスト：小数点数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_DecimalNumberValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("3.14159", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with boolean true value returns correct JSON string.
        /// テスト：真値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_BooleanTrueValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("true", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with boolean false value returns correct JSON string.
        /// テスト：偽値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_BooleanFalseValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("false", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with null value returns correct JSON string.
        /// テスト：null 値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_NullValue_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("null", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with Japanese characters returns correct JSON string.
        /// テスト：日本語文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_JapaneseCharacters_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"message\":\"こんにちは\",\"greeting\":\"おはよう\"}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with special characters in string returns correct JSON string.
        /// テスト：文字列内の特殊文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_SpecialCharactersInString_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"text\":\"line1\\nline2\\ttabbed\"}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with negative number returns correct JSON string.
        /// テスト：負の数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_NegativeNumber_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"temperature\":-10.5}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with large number returns correct JSON string.
        /// テスト：大きな数値の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_LargeNumber_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"bigNumber\":999999999999999999}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with deeply nested structure returns correct JSON string.
        /// テスト：深くネストされた構造の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_DeeplyNestedStructure_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"a\":{\"b\":{\"c\":{\"d\":{\"e\":1}}}}}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで ToUtf8String を呼び出すと ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void ToUtf8String_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => rootElement.ToUtf8String());
        }

        /// <summary>
        /// Test: ToUtf8String with array element returns correct JSON string.
        /// テスト：配列要素の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_ArrayElement_ReturnsCorrectJsonString()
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
            var result = firstElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("\"apple\"", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with object property element returns correct JSON string.
        /// テスト：オブジェクトプロパティ要素の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_ObjectPropertyElement_ReturnsCorrectJsonString()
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

            Assert.True(nameProperty.HasValue);

            // Act
            var result = nameProperty.Value.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("\"Charlie\"", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with scientific notation number returns correct JSON string.
        /// テスト：科学記法数の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_ScientificNotationNumber_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"value\":1.23e-4}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with Unicode characters returns correct JSON string.
        /// テスト：Unicode 文字の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_UnicodeCharacters_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("{\"emoji\":\"😀\",\"chinese\":\"中文\",\"korean\":\"한국어\"}", resultString);
        }

        /// <summary>
        /// Test: ToUtf8String with array of objects returns correct JSON string.
        /// テスト：オブジェクトの配列の場合、正しい JSON 文字列を返す。
        /// </summary>
        [Fact]
        public void ToUtf8String_ArrayOfObjects_ReturnsCorrectJsonString()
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
            var result = rootElement.ToUtf8String();

            // Assert
            var resultString = result.ToString();
            Assert.Equal("[{\"id\":1,\"name\":\"A\"},{\"id\":2,\"name\":\"B\"},{\"id\":3,\"name\":\"C\"}]", resultString);
        }

        #endregion ToUtf8String
    }
}

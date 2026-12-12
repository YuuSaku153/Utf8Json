namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetBytesFromBase64 and GetRawText methods of Utf8JsonElement.
    /// Utf8JsonElement の GetBytesFromBase64 と GetRawText メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetRawText

        /// <summary>
        /// Test: GetRawText with valid string value.
        /// テスト：有効な文字列値で GetRawText を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetRawText_StringValue_ValidString_ReturnsRawText()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("name"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetRawText();

            // Assert
            Assert.Equal("\"Alice\"", result);
        }

        /// <summary>
        /// Test: GetRawText with empty string value.
        /// テスト：空文字列値で GetRawText を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetRawText_StringValue_EmptyString_ReturnsEmptyQuotedString()
        {
            // Arrange
            var json = "{\"name\":\"\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("name"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetRawText();

            // Assert
            Assert.Equal("\"\"", result);
        }

        /// <summary>
        /// Test: GetRawText with number value.
        /// テスト：数値で GetRawText を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetRawText_IntValue_Number_ReturnsRawNumberText()
        {
            // Arrange
            var json = "{\"value\":42}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetRawText();

            // Assert
            Assert.Equal("42", result);
        }

        /// <summary>
        /// Test: GetRawText with boolean value.
        /// テスト：ブール値で GetRawText を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetRawText_BoolValue_ReturnsRawBooleanText()
        {
            // Arrange
            var json = "{\"flag\":true}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("flag"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetRawText();

            // Assert
            Assert.Equal("true", result);
        }

        /// <summary>
        /// Test: GetRawText with null value.
        /// テスト：null 値で GetRawText を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetRawText_NullValue_ReturnsRawNullText()
        {
            // Arrange
            var json = "{\"value\":null}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetRawText();

            // Assert
            Assert.Equal("null", result);
        }

        /// <summary>
        /// Test: GetRawText with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetRawText を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetRawText_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("name"u8, out var element);
            Assert.True(found);
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => element.GetRawText());
        }

        #endregion GetRawText

    }
}

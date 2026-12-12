namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetString method of Utf8JsonElement.
    /// Utf8JsonElement の GetString メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetString

        /// <summary>
        /// Test: GetString with valid simple string value.
        /// テスト：有効な単純な文字列値で GetString を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetString_StringValue_ValidSimpleString_ReturnsString()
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
            var result = element.GetString();

            // Assert
            Assert.Equal("Alice", result);
        }

        /// <summary>
        /// Test: GetString with empty string value.
        /// テスト：空文字列値で GetString を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetString_StringValue_EmptyString_ReturnsEmptyString()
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
            var result = element.GetString();

            // Assert
            Assert.Equal("", result);
        }

        /// <summary>
        /// Test: GetString with Unicode characters.
        /// テスト：Unicode 文字で GetString を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetString_StringValue_WithUnicodeCharacters_ReturnsString()
        {
            // Arrange
            var json = "{\"greeting\":\"こんにちは世界\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("greeting"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetString();

            // Assert
            Assert.Equal("こんにちは世界", result);
        }

        /// <summary>
        /// Test: GetString with non-string value throws InvalidOperationException.
        /// テスト：文字列でない値で GetString を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_IntValue_InvalidNonStringValue_ThrowsInvalidOperationException()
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

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetString());
        }

        /// <summary>
        /// Test: GetString with boolean value throws InvalidOperationException.
        /// テスト：ブール値で GetString を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_BoolValue_InvalidNonStringValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":true}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetString());
        }

        /// <summary>
        /// Test: GetString with null value throws InvalidOperationException.
        /// テスト：null 値で GetString を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_NullValue_InvalidNonStringValue_ThrowsInvalidOperationException()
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

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetString());
        }

        /// <summary>
        /// Test: GetString with object value throws InvalidOperationException.
        /// テスト：オブジェクト値で GetString を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_ObjectValue_InvalidNonStringValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":{\"key\":\"value\"}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetString());
        }

        /// <summary>
        /// Test: GetString with array value throws InvalidOperationException.
        /// テスト：配列値で GetString を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_ArrayValue_InvalidNonStringValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":[1,2,3]}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetString());
        }

        /// <summary>
        /// Test: GetString with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetString を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetString_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.GetString());
        }

        #endregion GetString
    }
}

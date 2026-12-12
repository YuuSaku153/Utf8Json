namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetBoolean method of Utf8JsonElement.
    /// Utf8JsonElement の GetBoolean メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetBoolean

        /// <summary>
        /// Test: GetBoolean with valid boolean true value.
        /// テスト：有効な true ブール値で GetBoolean を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetBoolean_BoolTrue_ValidTrueValue_ReturnsTrue()
        {
            // Arrange
            var json = "{\"flag\":true}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("flag"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetBoolean();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: GetBoolean with valid boolean false value.
        /// テスト：有効な false ブール値で GetBoolean を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetBoolean_BoolFalse_ValidFalseValue_ReturnsFalse()
        {
            // Arrange
            var json = "{\"flag\":false}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("flag"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetBoolean();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: GetBoolean with non-boolean value throws InvalidOperationException.
        /// テスト：ブール値でない値で GetBoolean を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetBoolean_IntValue_InvalidNonBooleanValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetBoolean());
        }

        /// <summary>
        /// Test: GetBoolean with string value throws InvalidOperationException.
        /// テスト：文字列値で GetBoolean を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetBoolean_StringValue_InvalidNonBooleanValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":\"true\"}";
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
            Assert.Throws<InvalidOperationException>(() => element.GetBoolean());
        }

        /// <summary>
        /// Test: GetBoolean with null value throws InvalidOperationException.
        /// テスト：null 値で GetBoolean を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetBoolean_NullValue_InvalidNonBooleanValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetBoolean());
        }

        /// <summary>
        /// Test: GetBoolean with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetBoolean を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetBoolean_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"flag\":true}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("flag"u8, out var element);
            Assert.True(found);
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => element.GetBoolean());
        }

        #endregion GetBoolean
    }
}

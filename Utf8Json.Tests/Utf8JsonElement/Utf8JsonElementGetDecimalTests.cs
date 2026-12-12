namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetDateTime, GetDateTimeOffset, GetGuid, and GetDecimal methods of Utf8JsonElement.
    /// Utf8JsonElement の GetDateTime、GetDateTimeOffset、GetGuid、GetDecimal メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetDecimal

        /// <summary>
        /// Test: GetDecimal with valid positive decimal value.
        /// テスト：有効な正の decimal 値で GetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDecimal_NumberValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123.45}";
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
            var result = element.GetDecimal();

            // Assert
            Assert.Equal(123.45m, result);
        }

        /// <summary>
        /// Test: GetDecimal with valid negative decimal value.
        /// テスト：有効な負の decimal 値で GetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDecimal_NumberValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-123.45}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetDecimal();

            // Assert
            Assert.Equal(-123.45m, result);
        }

        /// <summary>
        /// Test: GetDecimal with valid negative decimal value.
        /// テスト：有効な負の文字列で GetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDecimal_NumberValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-123.45\"}";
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
            var result = element.GetDecimal();

            // Assert
            Assert.Equal(-123.45m, result);
        }

        /// <summary>
        /// Test: GetDecimal with zero value.
        /// テスト：ゼロ値で GetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDecimal_NumberValue_Zero_ReturnsZero()
        {
            // Arrange
            var json = "{\"value\":0}";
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
            var result = element.GetDecimal();

            // Assert
            Assert.Equal(0m, result);
        }

        /// <summary>
        /// Test: GetDecimal with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetDecimal を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetDecimal_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":\"not a number\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetDecimal());
        }

        /// <summary>
        /// Test: GetDecimal with boolean value throws InvalidOperationException.
        /// テスト：ブール値で GetDecimal を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetDecimal_BoolValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetDecimal());
        }

        /// <summary>
        /// Test: GetDecimal with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetDecimal を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetDecimal_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":123.45}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => element.GetDecimal());
        }

        #endregion GetDecimal

    }
}

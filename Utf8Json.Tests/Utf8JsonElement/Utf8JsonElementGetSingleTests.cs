namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetSingle, GetUInt16, GetUInt32, GetUInt64, and GetUInt128 methods of Utf8JsonElement.
    /// Utf8JsonElement の GetSingle、GetUInt16、GetUInt32、GetUInt64、GetUInt128 メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetSingle

        /// <summary>
        /// Test: GetSingle with valid positive value.
        /// テスト：有効な正の値で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":3.14}";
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(3.14f, result);
        }

        /// <summary>
        /// Test: GetSingle with valid negative value.
        /// テスト：有効な負の値で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-3.14}";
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(-3.14f, result);
        }

        /// <summary>
        /// Test: GetSingle with valid negative value.
        /// テスト：有効な負の文字列で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-3.14\"}";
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(-3.14f, result);
        }

        /// <summary>
        /// Test: GetSingle with zero value.
        /// テスト：ゼロ値で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_Zero_ReturnsZero()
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(0f, result);
        }

        /// <summary>
        /// Test: GetSingle with very small value.
        /// テスト：非常に小さな値で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_VerySmallValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":0.0000001}";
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(0.0000001f, result);
        }

        /// <summary>
        /// Test: GetSingle with very large value.
        /// テスト：非常に大きな値で GetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSingle_NumberValue_VeryLargeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123456789.0}";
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
            var result = element.GetSingle();

            // Assert
            Assert.Equal(123456789.0f, result);
        }

        /// <summary>
        /// Test: GetSingle with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetSingle を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetSingle_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetSingle());
        }

        /// <summary>
        /// Test: GetSingle with boolean value throws InvalidOperationException.
        /// テスト：ブール値で GetSingle を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetSingle_BoolValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetSingle());
        }

        /// <summary>
        /// Test: GetSingle with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetSingle を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetSingle_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":3.14}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetSingle());
        }

        #endregion GetSingle

    }
}

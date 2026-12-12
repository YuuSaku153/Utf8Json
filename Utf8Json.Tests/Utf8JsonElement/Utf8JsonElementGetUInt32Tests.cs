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
        #region GetUInt32

        /// <summary>
        /// Test: GetUInt32 with valid value.
        /// テスト：有効な値で GetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_ValidValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":1234567890}";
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
            var result = element.GetUInt32();

            // Assert
            Assert.Equal(1234567890U, result);
        }

        /// <summary>
        /// Test: GetUInt32 with valid value.
        /// テスト：有効な文字列で GetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_ValidString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"1234567890\"}";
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
            var result = element.GetUInt32();

            // Assert
            Assert.Equal(1234567890U, result);
        }

        /// <summary>
        /// Test: GetUInt32 with UInt32.MaxValue.
        /// テスト：UInt32.MaxValue で GetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_UInt32MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":4294967295}";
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
            var result = element.GetUInt32();

            // Assert
            Assert.Equal(uint.MaxValue, result);
        }

        /// <summary>
        /// Test: GetUInt32 with UInt32.MinValue.
        /// テスト：UInt32.MinValue で GetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_UInt32MinValue_ReturnsMinValue()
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
            var result = element.GetUInt32();

            // Assert
            Assert.Equal(uint.MinValue, result);
        }

        /// <summary>
        /// Test: GetUInt32 with value exceeding UInt32.MaxValue throws FormatException.
        /// テスト：UInt32.MaxValue を超過する値で GetUInt32 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_OverUInt32MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":4294967296}";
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
            Assert.Throws<FormatException>(() => element.GetUInt32());
        }

        /// <summary>
        /// Test: GetUInt32 with negative value throws FormatException.
        /// テスト：負の値で GetUInt32 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt32_IntValue_NegativeValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":-1}";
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
            Assert.Throws<FormatException>(() => element.GetUInt32());
        }

        /// <summary>
        /// Test: GetUInt32 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetUInt32 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt32_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetUInt32());
        }

        /// <summary>
        /// Test: GetUInt32 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetUInt32 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt32_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":1234567890}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetUInt32());
        }

        #endregion GetUInt32

    }
}

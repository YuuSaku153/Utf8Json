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
        #region GetUInt64

        /// <summary>
        /// Test: GetUInt64 with valid value.
        /// テスト：有効な値で GetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_ValidValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":1234567890123456789}";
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
            var result = element.GetUInt64();

            // Assert
            Assert.Equal(1234567890123456789UL, result);
        }

        /// <summary>
        /// Test: GetUInt64 with valid value.
        /// テスト：有効な文字列で GetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_ValidString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"1234567890123456789\"}";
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
            var result = element.GetUInt64();

            // Assert
            Assert.Equal(1234567890123456789UL, result);
        }

        /// <summary>
        /// Test: GetUInt64 with UInt64.MaxValue.
        /// テスト：UInt64.MaxValue で GetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_UInt64MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":18446744073709551615}";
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
            var result = element.GetUInt64();

            // Assert
            Assert.Equal(ulong.MaxValue, result);
        }

        /// <summary>
        /// Test: GetUInt64 with UInt64.MinValue.
        /// テスト：UInt64.MinValue で GetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_UInt64MinValue_ReturnsMinValue()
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
            var result = element.GetUInt64();

            // Assert
            Assert.Equal(ulong.MinValue, result);
        }

        /// <summary>
        /// Test: GetUInt64 with value exceeding UInt64.MaxValue throws FormatException.
        /// テスト：UInt64.MaxValue を超過する値で GetUInt64 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_OverUInt64MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":18446744073709551616}";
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
            Assert.Throws<FormatException>(() => element.GetUInt64());
        }

        /// <summary>
        /// Test: GetUInt64 with negative value throws FormatException.
        /// テスト：負の値で GetUInt64 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt64_IntValue_NegativeValue_ThrowsFormatException()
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
            Assert.Throws<FormatException>(() => element.GetUInt64());
        }

        /// <summary>
        /// Test: GetUInt64 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetUInt64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt64_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetUInt64());
        }

        /// <summary>
        /// Test: GetUInt64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetUInt64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt64_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":1234567890123456789}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetUInt64());
        }

        #endregion GetUInt64

    }
}

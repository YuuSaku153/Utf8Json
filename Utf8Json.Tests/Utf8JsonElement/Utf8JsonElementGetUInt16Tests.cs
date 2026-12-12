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
        #region GetUInt16

        /// <summary>
        /// Test: GetUInt16 with valid value.
        /// テスト：有効な値で GetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_ValidValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":1000}";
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
            var result = element.GetUInt16();

            // Assert
            Assert.Equal(1000, result);
        }

        /// <summary>
        /// Test: GetUInt16 with valid value.
        /// テスト：有効な文字列で GetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_ValidString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"1000\"}";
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
            var result = element.GetUInt16();

            // Assert
            Assert.Equal(1000, result);
        }

        /// <summary>
        /// Test: GetUInt16 with UInt16.MaxValue.
        /// テスト：UInt16.MaxValue で GetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_UInt16MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":65535}";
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
            var result = element.GetUInt16();

            // Assert
            Assert.Equal(ushort.MaxValue, result);
        }

        /// <summary>
        /// Test: GetUInt16 with UInt16.MinValue.
        /// テスト：UInt16.MinValue で GetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_UInt16MinValue_ReturnsMinValue()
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
            var result = element.GetUInt16();

            // Assert
            Assert.Equal(ushort.MinValue, result);
        }

        /// <summary>
        /// Test: GetUInt16 with value exceeding UInt16.MaxValue throws FormatException.
        /// テスト：UInt16.MaxValue を超過する値で GetUInt16 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_OverUInt16MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":65536}";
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
            Assert.Throws<FormatException>(() => element.GetUInt16());
        }

        /// <summary>
        /// Test: GetUInt16 with negative value throws FormatException.
        /// テスト：負の値で GetUInt16 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt16_IntValue_NegativeValue_ThrowsFormatException()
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
            Assert.Throws<FormatException>(() => element.GetUInt16());
        }

        /// <summary>
        /// Test: GetUInt16 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetUInt16 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt16_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetUInt16());
        }

        /// <summary>
        /// Test: GetUInt16 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetUInt16 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt16_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":1000}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetUInt16());
        }

        #endregion GetUInt16

    }
}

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
        #region GetUInt128

        /// <summary>
        /// Test: GetUInt128 with valid value.
        /// テスト：有効な値で GetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_ValidValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123456789012345678901234567890}";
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
            var result = element.GetUInt128();

            // Assert
            var expected = UInt128.Parse("123456789012345678901234567890");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetUInt128 with valid value.
        /// テスト：有効な文字列で GetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_ValidString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"123456789012345678901234567890\"}";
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
            var result = element.GetUInt128();

            // Assert
            var expected = UInt128.Parse("123456789012345678901234567890");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetUInt128 with UInt128.MaxValue.
        /// テスト：UInt128.MaxValue で GetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_UInt128MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":340282366920938463463374607431768211455}";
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
            var result = element.GetUInt128();

            // Assert
            Assert.Equal(UInt128.MaxValue, result);
        }

        /// <summary>
        /// Test: GetUInt128 with UInt128.MinValue.
        /// テスト：UInt128.MinValue で GetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_UInt128MinValue_ReturnsMinValue()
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
            var result = element.GetUInt128();

            // Assert
            Assert.Equal(UInt128.Zero, result);
        }

        /// <summary>
        /// Test: GetUInt128 with value exceeding UInt128.MaxValue throws FormatException.
        /// テスト：UInt128.MaxValue を超過する値で GetUInt128 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_OverUInt128MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":340282366920938463463374607431768211456}";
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
            Assert.Throws<FormatException>(() => element.GetUInt128());
        }

        /// <summary>
        /// Test: GetUInt128 with negative value throws FormatException.
        /// テスト：負の値で GetUInt128 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt128_IntValue_NegativeValue_ThrowsFormatException()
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
            Assert.Throws<FormatException>(() => element.GetUInt128());
        }

        /// <summary>
        /// Test: GetUInt128 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetUInt128 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt128_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetUInt128());
        }

        /// <summary>
        /// Test: GetUInt128 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetUInt128 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetUInt128_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":123456789012345678901234567890}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetUInt128());
        }

        #endregion GetUInt128

    }
}

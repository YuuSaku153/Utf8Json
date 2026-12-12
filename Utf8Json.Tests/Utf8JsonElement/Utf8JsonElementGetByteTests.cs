namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetByte method of Utf8JsonElement.
    /// Utf8JsonElement の GetByte メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetByte

        /// <summary>
        /// Test: GetByte with valid byte value (0).
        /// テスト：有効なバイト値 (0) で GetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetByte_IntValue_Zero_ValidByteValue_ReturnsZero()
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
            var result = element.GetByte();

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Test: GetByte with valid byte value (255).
        /// テスト：有効なバイト値 (255) で GetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetByte_IntValue_TwoFiftyFive_ValidByteValue_ReturnsTwoFiftyFive()
        {
            // Arrange
            var json = "{\"value\":255}";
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
            var result = element.GetByte();

            // Assert
            Assert.Equal(255, result);
        }

        /// <summary>
        /// Test: GetByte with valid byte value (128).
        /// テスト：有効なバイト値 (128) で GetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetByte_IntValue_OneTwentyEight_ValidByteValue_ReturnsOneTwentyEight()
        {
            // Arrange
            var json = "{\"value\":128}";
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
            var result = element.GetByte();

            // Assert
            Assert.Equal(128, result);
        }

        /// <summary>
        /// Test: GetByte with value below byte range throws FormatException.
        /// テスト：バイト範囲未満の値で GetByte を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetByte_IntValue_NegativeValue_ThrowsFormatException()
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
            Assert.Throws<FormatException>(() => element.GetByte());
        }

        /// <summary>
        /// Test: GetByte with value above byte range throws FormatException.
        /// テスト：バイト範囲超過の値で GetByte を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetByte_IntValue_OverTwoFiftyFive_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":256}";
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
            Assert.Throws<FormatException>(() => element.GetByte());
        }

        /// <summary>
        /// Test: GetByte with non-numeric value throws FormatException.
        /// テスト：数値でない値で GetByte を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetByte_StringValue_InvalidNonNumericValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":\"not a number\"}";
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
            Assert.Throws<FormatException>(() => element.GetByte());
        }

        /// <summary>
        /// Test: GetByte with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetByte を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetByte_DisposedDocument_ThrowsObjectDisposedException()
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
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => element.GetByte());
        }

        #endregion GetByte
    }
}

namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetByte method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetByte メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetByte

        /// <summary>
        /// Test: TryGetByte with valid byte value (0).
        /// テスト：有効なバイト値 (0) で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_Zero_ValidByteValue_ReturnsTrueAndZero()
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetByte with valid byte value (255).
        /// テスト：有効なバイト値 (255) で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_TwoFiftyFive_ValidByteValue_ReturnsTrueAndTwoFiftyFive()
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(255, value);
        }

        /// <summary>
        /// Test: TryGetByte with valid byte value (128).
        /// テスト：有効なバイト値 (128) で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_OneTwentyEight_ValidByteValue_ReturnsTrueAndOneTwentyEight()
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(128, value);
        }

        /// <summary>
        /// Test: TryGetByte with valid byte value from string "0".
        /// テスト：文字列 "0" から有効なバイト値で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_StringValue_Zero_ValidByteValue_ReturnsTrueAndZero()
        {
            // Arrange
            var json = "{\"value\":\"0\"}";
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetByte with valid byte value from string "255".
        /// テスト：文字列 "255" から有効なバイト値で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_StringValue_TwoFiftyFive_ValidByteValue_ReturnsTrueAndTwoFiftyFive()
        {
            // Arrange
            var json = "{\"value\":\"255\"}";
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(255, value);
        }

        /// <summary>
        /// Test: TryGetByte with negative number returns false.
        /// テスト：負の数値で TryGetByte を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_NegativeValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.False(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetByte with value above byte range (256) returns false.
        /// テスト：バイト範囲超過の値 (256) で TryGetByte を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_OverTwoFiftyFive_ReturnsFalse()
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

            // Act
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.False(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetByte with invalid string returns false.
        /// テスト：無効な文字列で TryGetByte を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetByte_StringValue_InvalidNonNumeric_ReturnsFalse()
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

            // Act
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.False(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetByte with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetByte を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetByte_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetByte(out _));
        }

        /// <summary>
        /// Test: TryGetByte with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetByte を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetByte_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetByte(out _));
        }

        /// <summary>
        /// Test: TryGetByte with boundary value MinValue (0).
        /// テスト：境界値 MinValue (0) で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_MinValue_Boundary_ReturnsTrueAndZero()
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(byte.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetByte with boundary value MaxValue (255).
        /// テスト：境界値 MaxValue (255) で TryGetByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetByte_IntValue_MaxValue_Boundary_ReturnsTrueAndTwoFiftyFive()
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
            var result = element.TryGetByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(byte.MaxValue, value);
        }

        #endregion TryGetByte
    }
}

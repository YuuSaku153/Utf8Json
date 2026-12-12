namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetBytesFromBase64 method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetBytesFromBase64 メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetBytesFromBase64

        /// <summary>
        /// Test: TryGetBytesFromBase64 with valid Base64 string.
        /// テスト：有効な Base64 文字列で TryGetBytesFromBase64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_ValidBase64_ReturnsTrueAndDecodedBytes()
        {
            // Arrange
            var originalBytes = new byte[] { 72, 101, 108, 108, 111 }; // "Hello"
            var base64String = Convert.ToBase64String(originalBytes);
            var json = $"{{\"value\":\"{base64String}\"}}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(originalBytes, value.ToArray());
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with empty string returns true with empty array.
        /// テスト：空文字列で TryGetBytesFromBase64 を呼び出した場合、true と空配列を返す。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_EmptyString_ReturnsTrueAndEmptyArray()
        {
            // Arrange
            var json = "{\"value\":\"\"}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.True(result);
            Assert.Empty(value.ToArray());
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with valid Base64 for single byte.
        /// テスト：単一バイトの有効な Base64 で TryGetBytesFromBase64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_SingleByteBase64_ReturnsTrueAndSingleByte()
        {
            // Arrange
            var originalBytes = new byte[] { 42 };
            var base64String = Convert.ToBase64String(originalBytes);
            var json = $"{{\"value\":\"{base64String}\"}}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(originalBytes, value.ToArray());
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with invalid Base64 string returns false.
        /// テスト：無効な Base64 文字列で TryGetBytesFromBase64 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_InvalidBase64_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":\"not-valid-base64!!!\"}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with non-Base64 characters returns false.
        /// テスト：Base64 以外の文字を含む文字列で TryGetBytesFromBase64 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_NonBase64Characters_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":\"@#$%^&*()\"}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with number value throws InvalidOperationException.
        /// テスト：数値で TryGetBytesFromBase64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_IntValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetBytesFromBase64(out _));
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetBytesFromBase64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_BooleanValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetBytesFromBase64(out _));
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetBytesFromBase64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var originalBytes = new byte[] { 72, 101, 108, 108, 111 };
            var base64String = Convert.ToBase64String(originalBytes);
            var json = $"{{\"value\":\"{base64String}\"}}";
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetBytesFromBase64(out _));
        }

        /// <summary>
        /// Test: TryGetBytesFromBase64 with large Base64 string.
        /// テスト：大きな Base64 文字列で TryGetBytesFromBase64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetBytesFromBase64_StringValue_LargeBase64_ReturnsTrueAndDecodedBytes()
        {
            // Arrange
            var originalBytes = new byte[1024 * 1024];
            for (int i = 0; i < originalBytes.Length; i++)
            {
                originalBytes[i] = (byte)(i % 256);
            }
            var base64String = Convert.ToBase64String(originalBytes);
            var json = $"{{\"value\":\"{base64String}\"}}";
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
            var result = element.TryGetBytesFromBase64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(originalBytes, value.ToArray());
        }

        #endregion TryGetBytesFromBase64
    }
}

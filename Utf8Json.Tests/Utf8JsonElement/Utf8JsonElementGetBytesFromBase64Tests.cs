namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetBytesFromBase64 and GetRawText methods of Utf8JsonElement.
    /// Utf8JsonElement の GetBytesFromBase64 と GetRawText メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetBytesFromBase64

        /// <summary>
        /// Test: GetBytesFromBase64 with valid Base64 string.
        /// テスト：有効な Base64 文字列で GetBytesFromBase64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetBytesFromBase64_StringValue_ValidBase64_ReturnsDecodedBytes()
        {
            // Arrange
            var json1 = "{\"value\":\"SGVs"; // "Hello" in Base64
            var json2 = "bG8=\"}";
            var memory1 = new Utf8StringMemory(Encoding.UTF8.GetBytes(json1));
            var memory2 = new Utf8StringMemory(Encoding.UTF8.GetBytes(json2));
            var builder = new Utf8StringBuilder();
            builder.Append(memory1);
            builder.Append(memory2);
            var sequence = builder.AsStringSequence();
            var parser = new Utf8JsonParserContext(sequence, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetBytesFromBase64();

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetBytesFromBase64 with empty Base64 string.
        /// テスト：空の Base64 文字列で GetBytesFromBase64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetBytesFromBase64_StringValue_EmptyBase64_ReturnsEmptyArray()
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
            var result = element.GetBytesFromBase64();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Test: GetBytesFromBase64 with invalid Base64 string throws FormatException.
        /// テスト：無効な Base64 文字列で GetBytesFromBase64 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetBytesFromBase64_StringValue_InvalidBase64_ThrowsFormatException()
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

            // Act & Assert
            Assert.Throws<FormatException>(() => element.GetBytesFromBase64());
        }

        /// <summary>
        /// Test: GetBytesFromBase64 with non-string value throws InvalidOperationException.
        /// テスト：文字列でない値で GetBytesFromBase64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetBytesFromBase64_IntValue_InvalidNonStringValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetBytesFromBase64());
        }

        /// <summary>
        /// Test: GetBytesFromBase64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetBytesFromBase64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetBytesFromBase64_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":\"SGVsbG8=\"}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetBytesFromBase64());
        }

        #endregion GetBytesFromBase64

    }
}

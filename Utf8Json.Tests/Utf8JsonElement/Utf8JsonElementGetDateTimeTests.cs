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
        #region GetDateTime

        /// <summary>
        /// Test: GetDateTime with valid ISO 8601 date string.
        /// テスト：有効な ISO 8601 日付文字列で GetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDateTime_StringValue_ValidISO8601Date_ReturnsDateTime()
        {
            // Arrange
            var json = "{\"value\":\"2024-01-15T10:30:00Z\"}";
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
            var result = element.GetDateTime().ToUniversalTime();

            // Assert
            var expected = new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetDateTime with valid date string without time.
        /// テスト：時間なしの有効な日付文字列で GetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDateTime_StringValue_ValidDateOnly_ReturnsDateTime()
        {
            // Arrange
            var json = "{\"value\":\"2024-01-15\"}";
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
            var result = element.GetDateTime();

            // Assert
            var expected = new DateTime(2024, 1, 15);
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetDateTime with invalid date string throws FormatException.
        /// テスト：無効な日付文字列で GetDateTime を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetDateTime_StringValue_InvalidDate_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":\"not-a-date\"}";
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
            Assert.Throws<FormatException>(() => element.GetDateTime());
        }

        /// <summary>
        /// Test: GetDateTime with non-string value throws InvalidOperationException.
        /// テスト：文字列でない値で GetDateTime を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetDateTime_IntValue_InvalidNonStringValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetDateTime());
        }

        /// <summary>
        /// Test: GetDateTime with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetDateTime を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetDateTime_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":\"2024-01-15T10:30:00Z\"}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetDateTime());
        }

        #endregion GetDateTime

    }
}

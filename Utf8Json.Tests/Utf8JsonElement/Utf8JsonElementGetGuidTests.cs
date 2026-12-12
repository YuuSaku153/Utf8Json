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
        #region GetGuid

        /// <summary>
        /// Test: GetGuid with valid GUID string.
        /// テスト：有効な GUID 文字列で GetGuid を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetGuid_StringValue_ValidGuid_ReturnsGuid()
        {
            // Arrange
            var json = "{\"value\":\"550e8400-e29b-41d4-a716-446655440000\"}";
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
            var result = element.GetGuid();

            // Assert
            var expected = new Guid("550e8400-e29b-41d4-a716-446655440000");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetGuid with invalid GUID string throws FormatException.
        /// テスト：無効な GUID 文字列で GetGuid を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetGuid_StringValue_InvalidGuid_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":\"not-a-guid\"}";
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
            Assert.Throws<FormatException>(() => element.GetGuid());
        }

        /// <summary>
        /// Test: GetGuid with non-string value throws InvalidOperationException.
        /// テスト：文字列でない値で GetGuid を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetGuid_IntValue_InvalidNonStringValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetGuid());
        }

        /// <summary>
        /// Test: GetGuid with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetGuid を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetGuid_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":\"550e8400-e29b-41d4-a716-446655440000\"}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetGuid());
        }

        #endregion GetGuid

    }
}

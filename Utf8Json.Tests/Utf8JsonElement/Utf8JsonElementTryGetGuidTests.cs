namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetGuid method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetGuid メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetGuid

        /// <summary>
        /// Test: TryGetGuid with valid GUID string.
        /// テスト：有効な GUID 文字列で TryGetGuid を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_ValidGUID_ReturnsTrueAndGUID()
        {
            // Arrange
            var guid = Guid.NewGuid();
            var json = $"{{\"value\":\"{guid}\"}}";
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
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(guid, value);
        }

        /// <summary>
        /// Test: TryGetGuid with valid GUID string without dashes.
        /// テスト：ダッシュなしの有効な GUID 文字列で TryGetGuid を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_ValidGUIDWithoutDashes_ReturnsTrueAndGUID()
        {
            // Arrange
            var guid = new Guid("01234567-89AB-CDEF-0123-456789ABCDEF");
            var guidString = guid.ToString("N"); // Without dashes
            var json = $"{{\"value\":\"{guidString}\"}}";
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
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(guid, value);
        }

        /// <summary>
        /// Test: TryGetGuid with empty string returns false.
        /// テスト：空文字列で TryGetGuid を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_EmptyString_ReturnsFalse()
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
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetGuid with invalid GUID string returns false.
        /// テスト：無効な GUID 文字列で TryGetGuid を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_InvalidGUID_ReturnsFalse()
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

            // Act
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetGuid with too short GUID string returns false.
        /// テスト：短すぎる GUID 文字列で TryGetGuid を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_TooShortGUID_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":\"12345678\"}";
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
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetGuid with Guid.Empty.
        /// テスト：Guid.Empty で TryGetGuid を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetGuid_StringValue_GuidEmpty_Boundary_ReturnsTrueAndGuidEmpty()
        {
            // Arrange
            var json = "{\"value\":\"00000000-0000-0000-0000-000000000000\"}";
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
            var result = element.TryGetGuid(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(Guid.Empty, value);
        }

        /// <summary>
        /// Test: TryGetGuid with number value throws InvalidOperationException.
        /// テスト：数値で TryGetGuid を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetGuid_IntValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetGuid(out _));
        }

        /// <summary>
        /// Test: TryGetGuid with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetGuid を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetGuid_BooleanValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetGuid(out _));
        }

        /// <summary>
        /// Test: TryGetGuid with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetGuid を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetGuid_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var guid = Guid.NewGuid();
            var json = $"{{\"value\":\"{guid}\"}}";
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetGuid(out _));
        }

        #endregion TryGetGuid
    }
}

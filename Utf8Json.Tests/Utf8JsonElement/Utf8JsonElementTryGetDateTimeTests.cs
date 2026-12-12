namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetDateTime method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetDateTime メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetDateTime

        /// <summary>
        /// Test: TryGetDateTime with valid ISO 8601 UTC date string.
        /// テスト：有効な ISO 8601 UTC 日付文字列で TryGetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_ValidISO8601UTC_ReturnsTrueAndDateTime()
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.True(result);
            var expected = new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            Assert.Equal(expected, value.ToUniversalTime());
        }

        /// <summary>
        /// Test: TryGetDateTime with valid date string without time.
        /// テスト：時間なしの有効な日付文字列で TryGetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_ValidDateOnly_ReturnsTrueAndDateTime()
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.True(result);
            var expected = new DateTime(2024, 1, 15);
            Assert.Equal(expected, value);
        }

        /// <summary>
        /// Test: TryGetDateTime with valid ISO 8601 date string with offset.
        /// テスト：オフセット付きの有効な ISO 8601 日付文字列で TryGetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_ValidISO8601WithOffset_ReturnsTrueAndDateTime()
        {
            // Arrange
            var json = "{\"value\":\"2024-01-15T10:30:00+09:00\"}";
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: TryGetDateTime with MinValue date.
        /// テスト：MinValue 日付で TryGetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_MinValueDate_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":\"{DateTime.MinValue:yyyy-MM-dd}\"}}";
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(DateTime.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetDateTime with MaxValue date.
        /// テスト：MaxValue 日付で TryGetDateTime を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_MaxValueDate_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":\"{DateTime.MaxValue:yyyy-MM-dd HH:mm:ss.fffffff}\"}}";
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(DateTime.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetDateTime with invalid date string returns false.
        /// テスト：無効な日付文字列で TryGetDateTime を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_InvalidDate_ReturnsFalse()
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

            // Act
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDateTime with empty string returns false.
        /// テスト：空文字列で TryGetDateTime を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDateTime_StringValue_EmptyString_ReturnsFalse()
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
            var result = element.TryGetDateTime(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDateTime with number value throws InvalidOperationException.
        /// テスト：数値で TryGetDateTime を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTime_IntValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDateTime(out _));
        }

        /// <summary>
        /// Test: TryGetDateTime with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetDateTime を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTime_BooleanValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDateTime(out _));
        }

        /// <summary>
        /// Test: TryGetDateTime with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetDateTime を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTime_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetDateTime(out _));
        }

        #endregion TryGetDateTime
    }
}

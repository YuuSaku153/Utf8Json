namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetDateTimeOffset method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetDateTimeOffset メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetDateTimeOffset

        /// <summary>
        /// Test: TryGetDateTimeOffset with valid ISO 8601 UTC date string.
        /// テスト：有効な ISO 8601 UTC 日付文字列で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_ValidISO8601UTC_ReturnsTrueAndDateTimeOffset()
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
            var expected = new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.Zero);
            Assert.Equal(expected, value);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with valid ISO 8601 date string with positive offset.
        /// テスト：正のオフセット付きの有効な ISO 8601 日付文字列で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_ValidISO8601WithPositiveOffset_ReturnsTrueAndDateTimeOffset()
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(TimeSpan.FromHours(9), value.Offset);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with valid ISO 8601 date string with negative offset.
        /// テスト：負のオフセット付きの有効な ISO 8601 日付文字列で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_ValidISO8601WithNegativeOffset_ReturnsTrueAndDateTimeOffset()
        {
            // Arrange
            var json = "{\"value\":\"2024-01-15T10:30:00-05:00\"}";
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(TimeSpan.FromHours(-5), value.Offset);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with valid date string without time.
        /// テスト：時間なしの有効な日付文字列で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_ValidDateOnly_ReturnsTrueAndDateTimeOffset()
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with MinValue date.
        /// テスト：MinValue 日付で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_MinValueDate_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":\"{DateTimeOffset.MinValue:yyyy-MM-dd HH:mm:ss.fffffff zzz}\"}}";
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(DateTimeOffset.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with MaxValue date.
        /// テスト：MaxValue 日付で TryGetDateTimeOffset を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_MaxValueDate_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":\"{DateTimeOffset.MaxValue:yyyy-MM-dd HH:mm:ss.fffffff zzz}\"}}";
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(DateTimeOffset.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with invalid date string returns false.
        /// テスト：無効な日付文字列で TryGetDateTimeOffset を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_InvalidDate_ReturnsFalse()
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with empty string returns false.
        /// テスト：空文字列で TryGetDateTimeOffset を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_StringValue_EmptyString_ReturnsFalse()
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
            var result = element.TryGetDateTimeOffset(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with number value throws InvalidOperationException.
        /// テスト：数値で TryGetDateTimeOffset を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_IntValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDateTimeOffset(out _));
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetDateTimeOffset を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_BooleanValue_InvalidNonStringThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDateTimeOffset(out _));
        }

        /// <summary>
        /// Test: TryGetDateTimeOffset with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetDateTimeOffset を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDateTimeOffset_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetDateTimeOffset(out _));
        }

        #endregion TryGetDateTimeOffset
    }
}

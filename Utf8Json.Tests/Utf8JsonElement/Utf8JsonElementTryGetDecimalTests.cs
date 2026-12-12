namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Globalization;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetDecimal method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetDecimal メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetDecimal

        /// <summary>
        /// Test: TryGetDecimal with valid decimal value (0).
        /// テスト：有効な decimal 値 (0) で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_Zero_ValidDecimal_ReturnsTrueAndZero()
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0m, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with valid decimal value (123.456).
        /// テスト：有効な decimal 値 (123.456) で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_OneTwentyThreePointFourFiveSix_ValidDecimal_ReturnsTrueAndValue()
        {
            // Arrange
            var json = "{\"value\":123.456}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(123.456m, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with negative decimal value.
        /// テスト：負の decimal 値で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_Negative_ValidDecimal_ReturnsTrueAndNegativeValue()
        {
            // Arrange
            var json = "{\"value\":-99.99}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(-99.99m, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with valid decimal from string.
        /// テスト：文字列から有効な decimal 値で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_StringValue_ValidDecimal_ReturnsTrueAndValue()
        {
            // Arrange
            var json = "{\"value\":\"987.654321\"}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(987.654321m, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with scientific notation.
        /// テスト：科学記法で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_ScientificNotation_ValidDecimal_ReturnsTrueAndValue()
        {
            // Arrange
            var json = "{\"value\":1.23E+02}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(123m, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with MinValue.
        /// テスト：MinValue で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{decimal.MinValue}}}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(decimal.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with MaxValue.
        /// テスト：MaxValue で TryGetDecimal を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDecimal_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{decimal.MaxValue}}}";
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(decimal.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetDecimal with invalid string returns false.
        /// テスト：無効な文字列で TryGetDecimal を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDecimal_StringValue_InvalidNonNumeric_ReturnsFalse()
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
            var result = element.TryGetDecimal(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDecimal with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetDecimal を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDecimal_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDecimal(out _));
        }

        /// <summary>
        /// Test: TryGetDecimal with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetDecimal を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDecimal_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":123.456}";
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetDecimal(out _));
        }

        #endregion TryGetDecimal
    }
}

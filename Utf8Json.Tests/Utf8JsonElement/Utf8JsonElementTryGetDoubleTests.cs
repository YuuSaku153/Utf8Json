namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Globalization;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetDouble method of Utf8JsonElement.
    /// Utf8JsonElement の TryGetDouble メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetDouble

        /// <summary>
        /// Test: TryGetDouble with valid double value (0).
        /// テスト：有効な double 値 (0) で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_Zero_ValidDouble_ReturnsTrueAndZero()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0.0, value);
        }

        /// <summary>
        /// Test: TryGetDouble with valid double value (123.456).
        /// テスト：有効な double 値 (123.456) で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_OneTwentyThreePointFourFiveSix_ValidDouble_ReturnsTrueAndValue()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(123.456, value);
        }

        /// <summary>
        /// Test: TryGetDouble with negative double value.
        /// テスト：負の double 値で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_Negative_ValidDouble_ReturnsTrueAndNegativeValue()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(-99.99, value);
        }

        /// <summary>
        /// Test: TryGetDouble with valid double from string.
        /// テスト：文字列から有効な double 値で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_StringValue_ValidDouble_ReturnsTrueAndValue()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(987.654321, value);
        }

        /// <summary>
        /// Test: TryGetDouble with scientific notation.
        /// テスト：科学記法で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_ScientificNotation_ValidDouble_ReturnsTrueAndValue()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(123.0, value);
        }

        /// <summary>
        /// Test: TryGetDouble with positive value near MaxValue returns false (Infinity not allowed).
        /// テスト：MaxValue に近い正の値で TryGetDouble を呼び出した場合、false を返す（Infinity は許可されない）。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_OverMaxValue_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":1.7976931348623157E+309}";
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDouble with MinValue.
        /// テスト：MinValue で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{double.MinValue}}}";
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result); // MinValue is -Infinity, which is not finite
        }

        /// <summary>
        /// Test: TryGetDouble with MaxValue.
        /// テスト：MaxValue で TryGetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetDouble_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{double.MaxValue}}}";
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(double.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetDouble with invalid string returns false.
        /// テスト：無効な文字列で TryGetDouble を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetDouble_StringValue_InvalidNonNumeric_ReturnsFalse()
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
            var result = element.TryGetDouble(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetDouble with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetDouble を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDouble_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetDouble(out _));
        }

        /// <summary>
        /// Test: TryGetDouble with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetDouble を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetDouble_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetDouble(out _));
        }

        #endregion TryGetDouble
    }
}

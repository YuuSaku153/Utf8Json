namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetDouble method of Utf8JsonElement.
    /// Utf8JsonElement の GetDouble メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetDouble

        /// <summary>
        /// Test: GetDouble with valid positive double value.
        /// テスト：有効な正の double 値で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":3.14}";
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
            var result = element.GetDouble();

            // Assert
            Assert.Equal(3.14, result);
        }

        /// <summary>
        /// Test: GetDouble with valid negative double value.
        /// テスト：有効な負の double 値で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-3.14}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act
            var result = element.GetDouble();

            // Assert
            Assert.Equal(-3.14, result);
        }

        /// <summary>
        /// Test: GetDouble with valid negative double value.
        /// テスト：有効な負の文字列で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-3.14\"}";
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
            var result = element.GetDouble();

            // Assert
            Assert.Equal(-3.14, result);
        }

        /// <summary>
        /// Test: GetDouble with zero value.
        /// テスト：ゼロ値で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_Zero_ReturnsZero()
        {
            // Arrange
            var json = "{\"value\":0.0}";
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
            var result = element.GetDouble();

            // Assert
            Assert.Equal(0.0, result);
        }

        /// <summary>
        /// Test: GetDouble with integer value (implicitly convertible to double).
        /// テスト：整数値で GetDouble を呼び出した場合（double に暗黙的に変換可能）。
        /// </summary>
        [Fact]
        public void GetDouble_IntValue_IntegerValue_ReturnsDoubleValue()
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

            // Act
            var result = element.GetDouble();

            // Assert
            Assert.Equal(42.0, result);
        }

        /// <summary>
        /// Test: GetDouble with very small value.
        /// テスト：非常に小さな値で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_VerySmallValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":0.0000001}";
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
            var result = element.GetDouble();

            // Assert
            Assert.Equal(0.0000001, result);
        }

        /// <summary>
        /// Test: GetDouble with very large value.
        /// テスト：非常に大きな値で GetDouble を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetDouble_DoubleValue_VeryLargeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123456789012345.0}";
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
            var result = element.GetDouble();

            // Assert
            Assert.Equal(123456789012345.0, result);
        }

        /// <summary>
        /// Test: GetDouble with non-numeric value throws FormatException.
        /// テスト：数値でない値で GetDouble を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetDouble_StringValue_InvalidNonNumericValue_ThrowsFormatException()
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

            // Act & Assert
            Assert.Throws<FormatException>(() => element.GetDouble());
        }

        /// <summary>
        /// Test: GetDouble with boolean value throws InvalidOperationException.
        /// テスト：ブール値で GetDouble を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetDouble_BoolValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetDouble());
        }

        /// <summary>
        /// Test: GetDouble with null value throws InvalidOperationException.
        /// テスト：null 値で GetDouble を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetDouble_NullValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":null}";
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
            Assert.Throws<InvalidOperationException>(() => element.GetDouble());
        }

        /// <summary>
        /// Test: GetDouble with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetDouble を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetDouble_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":3.14}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetDouble());
        }

        #endregion GetDouble
    }
}

namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetInt32 method of Utf8JsonElement.
    /// Utf8JsonElement の GetInt32 メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetInt32

        /// <summary>
        /// Test: GetInt32 with valid positive integer value.
        /// テスト：有効な正の整数値で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_ValidPositiveValue_ReturnsValue()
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(42, result);
        }

        /// <summary>
        /// Test: GetInt32 with valid negative integer value.
        /// テスト：有効な負の整数値で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-42}";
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(-42, result);
        }

        /// <summary>
        /// Test: GetInt32 with valid negative integer value.
        /// テスト：有効な負の文字列で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-42\"}";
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(-42, result);
        }

        /// <summary>
        /// Test: GetInt32 with zero value.
        /// テスト：ゼロ値で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_Zero_ReturnsZero()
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Test: GetInt32 with Int32.MaxValue.
        /// テスト：Int32.MaxValue で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_Int32MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":2147483647}";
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(int.MaxValue, result);
        }

        /// <summary>
        /// Test: GetInt32 with Int32.MinValue.
        /// テスト：Int32.MinValue で GetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_Int32MinValue_ReturnsMinValue()
        {
            // Arrange
            var json = "{\"value\":-2147483648}";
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
            var result = element.GetInt32();

            // Assert
            Assert.Equal(int.MinValue, result);
        }

        /// <summary>
        /// Test: GetInt32 with value exceeding Int32.MaxValue throws FormatException.
        /// テスト：Int32.MaxValue を超過する値で GetInt32 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_OverInt32MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":2147483648}";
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
            Assert.Throws<FormatException>(() => element.GetInt32());
        }

        /// <summary>
        /// Test: GetInt32 with value below Int32.MinValue throws FormatException.
        /// テスト：Int32.MinValue 未満の値で GetInt32 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt32_IntValue_BelowInt32MinValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":-2147483649}";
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
            Assert.Throws<FormatException>(() => element.GetInt32());
        }

        /// <summary>
        /// Test: GetInt32 with non-numeric value throws FormatException.
        /// テスト：数値でない値で GetInt32 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt32_StringValue_InvalidNonNumericValue_ThrowsFormatException()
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
            Assert.Throws<FormatException>(() => element.GetInt32());
        }

        /// <summary>
        /// Test: GetInt32 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で GetInt32 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt32_BoolValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetInt32());
        }

        /// <summary>
        /// Test: GetInt32 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetInt32 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt32_DisposedDocument_ThrowsObjectDisposedException()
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
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => element.GetInt32());
        }

        #endregion GetInt32
    }
}

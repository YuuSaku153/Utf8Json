namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the GetInt16, GetInt64, GetInt128, and GetSByte methods of Utf8JsonElement.
    /// Utf8JsonElement の GetInt16、GetInt64、GetInt128、GetSByte メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementGetValueTests
    {
        #region GetInt64

        /// <summary>
        /// Test: GetInt64 with valid positive value.
        /// テスト：有効な正の値で GetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123456789012345}";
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
            var result = element.GetInt64();

            // Assert
            Assert.Equal(123456789012345L, result);
        }

        /// <summary>
        /// Test: GetInt64 with valid negative value.
        /// テスト：有効な負の値で GetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-123456789012345}";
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
            var result = element.GetInt64();

            // Assert
            Assert.Equal(-123456789012345L, result);
        }

        /// <summary>
        /// Test: GetInt64 with valid negative value.
        /// テスト：有効な負の文字列で GetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-123456789012345\"}";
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
            var result = element.GetInt64();

            // Assert
            Assert.Equal(-123456789012345L, result);
        }

        /// <summary>
        /// Test: GetInt64 with Int64.MaxValue.
        /// テスト：Int64.MaxValue で GetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_Int64MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":9223372036854775807}";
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
            var result = element.GetInt64();

            // Assert
            Assert.Equal(long.MaxValue, result);
        }

        /// <summary>
        /// Test: GetInt64 with Int64.MinValue.
        /// テスト：Int64.MinValue で GetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_Int64MinValue_ReturnsMinValue()
        {
            // Arrange
            var json = "{\"value\":-9223372036854775808}";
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
            var result = element.GetInt64();

            // Assert
            Assert.Equal(long.MinValue, result);
        }

        /// <summary>
        /// Test: GetInt64 with value exceeding Int64.MaxValue throws FormatException.
        /// テスト：Int64.MaxValue を超過する値で GetInt64 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_OverInt64MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":9223372036854775808}";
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
            Assert.Throws<FormatException>(() => element.GetInt64());
        }

        /// <summary>
        /// Test: GetInt64 with value below Int64.MinValue throws FormatException.
        /// テスト：Int64.MinValue 未満の値で GetInt64 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt64_IntValue_BelowInt64MinValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":-9223372036854775809}";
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
            Assert.Throws<FormatException>(() => element.GetInt64());
        }

        /// <summary>
        /// Test: GetInt64 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetInt64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt64_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"value\":\"not a number\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var found = rootElement.TryGetProperty("value"u8, out var element);
            Assert.True(found);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => element.GetInt64());
        }

        /// <summary>
        /// Test: GetInt64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetInt64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt64_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":123456789012345}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetInt64());
        }

        #endregion GetInt64

    }
}

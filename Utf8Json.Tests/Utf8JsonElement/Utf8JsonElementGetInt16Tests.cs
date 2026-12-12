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
        #region GetInt16

        /// <summary>
        /// Test: GetInt16 with valid positive value.
        /// テスト：有効な正の値で GetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":1000}";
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
            var result = element.GetInt16();

            // Assert
            Assert.Equal(1000, result);
        }

        /// <summary>
        /// Test: GetInt16 with valid negative value.
        /// テスト：有効な負の値で GetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-1000}";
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
            var result = element.GetInt16();

            // Assert
            Assert.Equal(-1000, result);
        }

        /// <summary>
        /// Test: GetInt16 with valid negative value.
        /// テスト：有効な負の文字列で GetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-1000\"}";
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
            var result = element.GetInt16();

            // Assert
            Assert.Equal(-1000, result);
        }

        /// <summary>
        /// Test: GetInt16 with Int16.MaxValue.
        /// テスト：Int16.MaxValue で GetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_Int16MaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":32767}";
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
            var result = element.GetInt16();

            // Assert
            Assert.Equal(short.MaxValue, result);
        }

        /// <summary>
        /// Test: GetInt16 with Int16.MinValue.
        /// テスト：Int16.MinValue で GetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_Int16MinValue_ReturnsMinValue()
        {
            // Arrange
            var json = "{\"value\":-32768}";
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
            var result = element.GetInt16();

            // Assert
            Assert.Equal(short.MinValue, result);
        }

        /// <summary>
        /// Test: GetInt16 with value exceeding Int16.MaxValue throws FormatException.
        /// テスト：Int16.MaxValue を超過する値で GetInt16 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_OverInt16MaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":32768}";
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
            Assert.Throws<FormatException>(() => element.GetInt16());
        }

        /// <summary>
        /// Test: GetInt16 with value below Int16.MinValue throws FormatException.
        /// テスト：Int16.MinValue 未満の値で GetInt16 を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt16_IntValue_BelowInt16MinValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":-32769}";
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
            Assert.Throws<FormatException>(() => element.GetInt16());
        }

        /// <summary>
        /// Test: GetInt16 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetInt16 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt16_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetInt16());
        }

        /// <summary>
        /// Test: GetInt16 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetInt16 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt16_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":1000}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetInt16());
        }

        #endregion GetInt16

    }
}

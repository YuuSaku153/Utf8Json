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
        #region GetSByte

        /// <summary>
        /// Test: GetSByte with valid positive value.
        /// テスト：有効な正の値で GetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":100}";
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
            var result = element.GetSByte();

            // Assert
            Assert.Equal(100, result);
        }

        /// <summary>
        /// Test: GetSByte with valid negative value.
        /// テスト：有効な負の値で GetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-100}";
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
            var result = element.GetSByte();

            // Assert
            Assert.Equal(-100, result);
        }

        /// <summary>
        /// Test: GetSByte with valid negative value.
        /// テスト：有効な負の文字列で GetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-100\"}";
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
            var result = element.GetSByte();

            // Assert
            Assert.Equal(-100, result);
        }

        /// <summary>
        /// Test: GetSByte with SByte.MaxValue.
        /// テスト：SByte.MaxValue で GetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_SByteMaxValue_ReturnsMaxValue()
        {
            // Arrange
            var json = "{\"value\":127}";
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
            var result = element.GetSByte();

            // Assert
            Assert.Equal(sbyte.MaxValue, result);
        }

        /// <summary>
        /// Test: GetSByte with SByte.MinValue.
        /// テスト：SByte.MinValue で GetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_SByteMinValue_ReturnsMinValue()
        {
            // Arrange
            var json = "{\"value\":-128}";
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
            var result = element.GetSByte();

            // Assert
            Assert.Equal(sbyte.MinValue, result);
        }

        /// <summary>
        /// Test: GetSByte with value exceeding SByte.MaxValue throws FormatException.
        /// テスト：SByte.MaxValue を超過する値で GetSByte を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_OverSByteMaxValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":128}";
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
            Assert.Throws<FormatException>(() => element.GetSByte());
        }

        /// <summary>
        /// Test: GetSByte with value below SByte.MinValue throws FormatException.
        /// テスト：SByte.MinValue 未満の値で GetSByte を呼び出した場合、FormatException がスローされる。
        /// </summary>
        [Fact]
        public void GetSByte_IntValue_BelowSByteMinValue_ThrowsFormatException()
        {
            // Arrange
            var json = "{\"value\":-129}";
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
            Assert.Throws<FormatException>(() => element.GetSByte());
        }

        /// <summary>
        /// Test: GetSByte with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetSByte を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetSByte_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetSByte());
        }

        /// <summary>
        /// Test: GetSByte with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetSByte を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetSByte_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":100}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetSByte());
        }

        #endregion GetSByte

    }
}

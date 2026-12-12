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
        #region GetInt128

        /// <summary>
        /// Test: GetInt128 with valid positive value.
        /// テスト：有効な正の値で GetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt128_IntValue_ValidPositiveValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":123456789012345678901234567890}";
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
            var result = element.GetInt128();

            // Assert
            var expected = Int128.Parse("123456789012345678901234567890");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetInt128 with valid negative value.
        /// テスト：有効な負の値で GetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt128_IntValue_ValidNegativeValue_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":-123456789012345678901234567890}";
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
            var result = element.GetInt128();

            // Assert
            var expected = Int128.Parse("-123456789012345678901234567890");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetInt128 with valid negative value.
        /// テスト：有効な負の文字列で GetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt128_IntValue_ValidNegativeString_ReturnsValue()
        {
            // Arrange
            var json = "{\"value\":\"-123456789012345678901234567890\"}";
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
            var result = element.GetInt128();

            // Assert
            var expected = Int128.Parse("-123456789012345678901234567890");
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test: GetInt128 with zero value.
        /// テスト：ゼロ値で GetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetInt128_IntValue_Zero_ReturnsZero()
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
            var result = element.GetInt128();

            // Assert
            Assert.Equal(Int128.Zero, result);
        }

        /// <summary>
        /// Test: GetInt128 with non-numeric value throws InvalidOperationException.
        /// テスト：数値でない値で GetInt128 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt128_StringValue_InvalidNonNumericValue_ThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.GetInt128());
        }

        /// <summary>
        /// Test: GetInt128 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetInt128 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetInt128_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"value\":123456789012345678901234567890}";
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
            Assert.Throws<ObjectDisposedException>(() => element.GetInt128());
        }

        #endregion GetInt128

    }
}

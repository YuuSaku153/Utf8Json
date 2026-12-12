namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetInt16, TryGetInt32, TryGetInt64, and TryGetInt128 methods of Utf8JsonElement.
    /// Utf8JsonElement の TryGetInt16、TryGetInt32、TryGetInt64、TryGetInt128 メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetInt16

        /// <summary>
        /// Test: TryGetInt16 with valid Int16 value (0).
        /// テスト：有効な Int16 値 (0) で TryGetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt16_IntValue_Zero_ValidInt16_ReturnsTrueAndZero()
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
            var result = element.TryGetInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetInt16 with MinValue.
        /// テスト：MinValue で TryGetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt16_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{short.MinValue}}}";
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
            var result = element.TryGetInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(short.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetInt16 with MaxValue.
        /// テスト：MaxValue で TryGetInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt16_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{short.MaxValue}}}";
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
            var result = element.TryGetInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(short.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetInt16 with value below MinValue returns false.
        /// テスト：MinValue 未満の値で TryGetInt16 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetInt16_IntValue_BelowMinValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetInt16(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetInt16 with value above MaxValue returns false.
        /// テスト：MaxValue 超過の値で TryGetInt16 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetInt16_IntValue_AboveMaxValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetInt16(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetInt16 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetInt16 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt16_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetInt16(out _));
        }

        /// <summary>
        /// Test: TryGetInt16 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetInt16 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt16_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetInt16(out _));
        }

        #endregion TryGetInt16

        #region TryGetInt32

        /// <summary>
        /// Test: TryGetInt32 with valid Int32 value (0).
        /// テスト：有効な Int32 値 (0) で TryGetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt32_IntValue_Zero_ValidInt32_ReturnsTrueAndZero()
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
            var result = element.TryGetInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetInt32 with MinValue.
        /// テスト：MinValue で TryGetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt32_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{int.MinValue}}}";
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
            var result = element.TryGetInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(int.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetInt32 with MaxValue.
        /// テスト：MaxValue で TryGetInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt32_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{int.MaxValue}}}";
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
            var result = element.TryGetInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(int.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetInt32 with value below MinValue returns false.
        /// テスト：MinValue 未満の値で TryGetInt32 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetInt32_IntValue_BelowMinValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetInt32(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetInt32 with value above MaxValue returns false.
        /// テスト：MaxValue 超過の値で TryGetInt32 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetInt32_IntValue_AboveMaxValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetInt32(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetInt32 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetInt32 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt32_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetInt32(out _));
        }

        /// <summary>
        /// Test: TryGetInt32 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetInt32 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt32_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetInt32(out _));
        }

        #endregion TryGetInt32

        #region TryGetInt64

        /// <summary>
        /// Test: TryGetInt64 with valid Int64 value (0).
        /// テスト：有効な Int64 値 (0) で TryGetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt64_IntValue_Zero_ValidInt64_ReturnsTrueAndZero()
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
            var result = element.TryGetInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0L, value);
        }

        /// <summary>
        /// Test: TryGetInt64 with MinValue.
        /// テスト：MinValue で TryGetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt64_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{long.MinValue}}}";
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
            var result = element.TryGetInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(long.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetInt64 with MaxValue.
        /// テスト：MaxValue で TryGetInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt64_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{long.MaxValue}}}";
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
            var result = element.TryGetInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(long.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetInt64 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetInt64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt64_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetInt64(out _));
        }

        /// <summary>
        /// Test: TryGetInt64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetInt64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt64_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetInt64(out _));
        }

        #endregion TryGetInt64

        #region TryGetInt128

        /// <summary>
        /// Test: TryGetInt128 with valid Int128 value (0).
        /// テスト：有効な Int128 値 (0) で TryGetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt128_IntValue_Zero_ValidInt128_ReturnsTrueAndZero()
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
            var result = element.TryGetInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(Int128.Zero, value);
        }

        /// <summary>
        /// Test: TryGetInt128 with MinValue.
        /// テスト：MinValue で TryGetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt128_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{Int128.MinValue}}}";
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
            var result = element.TryGetInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(Int128.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetInt128 with MaxValue.
        /// テスト：MaxValue で TryGetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt128_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{Int128.MaxValue}}}";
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
            var result = element.TryGetInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(Int128.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetInt128 with large negative value.
        /// テスト：大きな負の値で TryGetInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetInt128_IntValue_LargeNegative_ValidInt128_ReturnsTrueAndValue()
        {
            // Arrange
            var json = "{\"value\":-9999999999999999999}";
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
            var result = element.TryGetInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(Int128.Parse("-9999999999999999999"), value);
        }

        /// <summary>
        /// Test: TryGetInt128 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetInt128 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt128_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetInt128(out _));
        }

        /// <summary>
        /// Test: TryGetInt128 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetInt128 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetInt128_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetInt128(out _));
        }

        #endregion TryGetInt128
    }
}

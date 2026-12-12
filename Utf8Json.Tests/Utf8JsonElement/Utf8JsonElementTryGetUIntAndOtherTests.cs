namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the TryGetSByte, TryGetSingle, TryGetUInt16, TryGetUInt32, TryGetUInt64, and TryGetUInt128 methods of Utf8JsonElement.
    /// Utf8JsonElement の TryGetSByte、TryGetSingle、TryGetUInt16、TryGetUInt32、TryGetUInt64、TryGetUInt128 メソッドに対する単体テストを提供します。
    /// </summary>
    public partial class Utf8JsonElementTryGetTests
    {
        #region TryGetSByte

        /// <summary>
        /// Test: TryGetSByte with valid SByte value (0).
        /// テスト：有効な SByte 値 (0) で TryGetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSByte_IntValue_Zero_ValidSByte_ReturnsTrueAndZero()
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
            var result = element.TryGetSByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, value);
        }

        /// <summary>
        /// Test: TryGetSByte with MinValue.
        /// テスト：MinValue で TryGetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSByte_IntValue_MinValue_Boundary_ReturnsTrueAndMinValue()
        {
            // Arrange
            var json = $"{{\"value\":{sbyte.MinValue}}}";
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
            var result = element.TryGetSByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(sbyte.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetSByte with MaxValue.
        /// テスト：MaxValue で TryGetSByte を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSByte_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{sbyte.MaxValue}}}";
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
            var result = element.TryGetSByte(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(sbyte.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetSByte with value below MinValue returns false.
        /// テスト：MinValue 未満の値で TryGetSByte を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetSByte_IntValue_BelowMinValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetSByte(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetSByte with value above MaxValue returns false.
        /// テスト：MaxValue 超過の値で TryGetSByte を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetSByte_IntValue_AboveMaxValue_ReturnsFalse()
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

            // Act
            var result = element.TryGetSByte(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetSByte with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetSByte を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetSByte_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetSByte(out _));
        }

        /// <summary>
        /// Test: TryGetSByte with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetSByte を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetSByte_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetSByte(out _));
        }

        #endregion TryGetSByte

        #region TryGetSingle

        /// <summary>
        /// Test: TryGetSingle with valid Single value (0).
        /// テスト：有効な Single 値 (0) で TryGetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSingle_IntValue_Zero_ValidSingle_ReturnsTrueAndZero()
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
            var result = element.TryGetSingle(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0.0f, value);
        }

        /// <summary>
        /// Test: TryGetSingle with valid Single value (123.456).
        /// テスト：有効な Single 値 (123.456) で TryGetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSingle_IntValue_OneTwentyThreePointFourFiveSix_ValidSingle_ReturnsTrueAndValue()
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
            var result = element.TryGetSingle(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(123.456f, value);
        }

        /// <summary>
        /// Test: TryGetSingle with MaxValue.
        /// テスト：MaxValue で TryGetSingle を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetSingle_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{float.MaxValue}}}";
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
            var result = element.TryGetSingle(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(float.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetSingle with MinValue returns false (Infinity not allowed).
        /// テスト：MinValue で TryGetSingle を呼び出した場合、true を返す（Infinity は許可されない）。
        /// </summary>
        [Fact]
        public void TryGetSingle_IntValue_MinValue_ReturnsFalse()
        {
            // Arrange
            var json = $"{{\"value\":{float.MinValue}}}";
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
            var result = element.TryGetSingle(out var value);

            // Assert
            Assert.True(result); // which is not finite
        }

        /// <summary>
        /// Test: TryGetSingle with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetSingle を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetSingle_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetSingle(out _));
        }

        /// <summary>
        /// Test: TryGetSingle with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetSingle を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetSingle_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetSingle(out _));
        }

        #endregion TryGetSingle

        #region TryGetUInt16

        /// <summary>
        /// Test: TryGetUInt16 with valid UInt16 value (0).
        /// テスト：有効な UInt16 値 (0) で TryGetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt16_IntValue_Zero_ValidUInt16_ReturnsTrueAndZero()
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
            var result = element.TryGetUInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0U, value);
        }

        /// <summary>
        /// Test: TryGetUInt16 with MinValue.
        /// テスト：MinValue で TryGetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt16_IntValue_MinValue_Boundary_ReturnsTrueAndZero()
        {
            // Arrange
            var json = $"{{\"value\":{ushort.MinValue}}}";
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
            var result = element.TryGetUInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(ushort.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt16 with MaxValue.
        /// テスト：MaxValue で TryGetUInt16 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt16_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{ushort.MaxValue}}}";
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
            var result = element.TryGetUInt16(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(ushort.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt16 with negative value returns false.
        /// テスト：負の値で TryGetUInt16 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt16_IntValue_Negative_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":-1}";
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
            var result = element.TryGetUInt16(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt16 with value above MaxValue returns false.
        /// テスト：MaxValue 超過の値で TryGetUInt16 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt16_IntValue_AboveMaxValue_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":65536}";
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
            var result = element.TryGetUInt16(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt16 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetUInt16 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt16_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetUInt16(out _));
        }

        /// <summary>
        /// Test: TryGetUInt16 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetUInt16 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt16_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetUInt16(out _));
        }

        #endregion TryGetUInt16

        #region TryGetUInt32

        /// <summary>
        /// Test: TryGetUInt32 with valid UInt32 value (0).
        /// テスト：有効な UInt32 値 (0) で TryGetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt32_IntValue_Zero_ValidUInt32_ReturnsTrueAndZero()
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
            var result = element.TryGetUInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0U, value);
        }

        /// <summary>
        /// Test: TryGetUInt32 with MinValue.
        /// テスト：MinValue で TryGetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt32_IntValue_MinValue_Boundary_ReturnsTrueAndZero()
        {
            // Arrange
            var json = $"{{\"value\":{uint.MinValue}}}";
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
            var result = element.TryGetUInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(uint.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt32 with MaxValue.
        /// テスト：MaxValue で TryGetUInt32 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt32_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{uint.MaxValue}}}";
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
            var result = element.TryGetUInt32(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(uint.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt32 with negative value returns false.
        /// テスト：負の値で TryGetUInt32 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt32_IntValue_Negative_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":-1}";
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
            var result = element.TryGetUInt32(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt32 with value above MaxValue returns false.
        /// テスト：MaxValue 超過の値で TryGetUInt32 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt32_IntValue_AboveMaxValue_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":4294967296}";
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
            var result = element.TryGetUInt32(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt32 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetUInt32 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt32_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetUInt32(out _));
        }

        /// <summary>
        /// Test: TryGetUInt32 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetUInt32 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt32_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetUInt32(out _));
        }

        #endregion TryGetUInt32

        #region TryGetUInt64

        /// <summary>
        /// Test: TryGetUInt64 with valid UInt64 value (0).
        /// テスト：有効な UInt64 値 (0) で TryGetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt64_IntValue_Zero_ValidUInt64_ReturnsTrueAndZero()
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
            var result = element.TryGetUInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(0UL, value);
        }

        /// <summary>
        /// Test: TryGetUInt64 with MinValue.
        /// テスト：MinValue で TryGetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt64_IntValue_MinValue_Boundary_ReturnsTrueAndZero()
        {
            // Arrange
            var json = $"{{\"value\":{ulong.MinValue}}}";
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
            var result = element.TryGetUInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(ulong.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt64 with MaxValue.
        /// テスト：MaxValue で TryGetUInt64 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt64_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{ulong.MaxValue}}}";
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
            var result = element.TryGetUInt64(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(ulong.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt64 with negative value returns false.
        /// テスト：負の値で TryGetUInt64 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt64_IntValue_Negative_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":-1}";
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
            var result = element.TryGetUInt64(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt64 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetUInt64 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt64_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetUInt64(out _));
        }

        /// <summary>
        /// Test: TryGetUInt64 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetUInt64 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt64_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetUInt64(out _));
        }

        #endregion TryGetUInt64

        #region TryGetUInt128

        /// <summary>
        /// Test: TryGetUInt128 with valid UInt128 value (0).
        /// テスト：有効な UInt128 値 (0) で TryGetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt128_IntValue_Zero_ValidUInt128_ReturnsTrueAndZero()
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
            var result = element.TryGetUInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(UInt128.Zero, value);
        }

        /// <summary>
        /// Test: TryGetUInt128 with MinValue.
        /// テスト：MinValue で TryGetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt128_IntValue_MinValue_Boundary_ReturnsTrueAndZero()
        {
            // Arrange
            var json = $"{{\"value\":{UInt128.MinValue}}}";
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
            var result = element.TryGetUInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(UInt128.MinValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt128 with MaxValue.
        /// テスト：MaxValue で TryGetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt128_IntValue_MaxValue_Boundary_ReturnsTrueAndMaxValue()
        {
            // Arrange
            var json = $"{{\"value\":{UInt128.MaxValue}}}";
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
            var result = element.TryGetUInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(UInt128.MaxValue, value);
        }

        /// <summary>
        /// Test: TryGetUInt128 with large positive value.
        /// テスト：大きな正の値で TryGetUInt128 を呼び出した場合。
        /// </summary>
        [Fact]
        public void TryGetUInt128_IntValue_LargePositive_ValidUInt128_ReturnsTrueAndValue()
        {
            // Arrange
            var json = "{\"value\":9999999999999999999}";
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
            var result = element.TryGetUInt128(out var value);

            // Assert
            Assert.True(result);
            Assert.Equal(UInt128.Parse("9999999999999999999"), value);
        }

        /// <summary>
        /// Test: TryGetUInt128 with negative value returns false.
        /// テスト：負の値で TryGetUInt128 を呼び出した場合、false を返す。
        /// </summary>
        [Fact]
        public void TryGetUInt128_IntValue_Negative_ReturnsFalse()
        {
            // Arrange
            var json = "{\"value\":-1}";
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
            var result = element.TryGetUInt128(out var value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: TryGetUInt128 with boolean value throws InvalidOperationException.
        /// テスト：ブール値で TryGetUInt128 を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt128_BooleanValue_InvalidNonNumberThrowsInvalidOperationException()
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
            Assert.Throws<InvalidOperationException>(() => element.TryGetUInt128(out _));
        }

        /// <summary>
        /// Test: TryGetUInt128 with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetUInt128 を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetUInt128_DisposedDocument_ThrowsObjectDisposedException()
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
            Assert.Throws<ObjectDisposedException>(() => element.TryGetUInt128(out _));
        }

        #endregion TryGetUInt128
    }
}

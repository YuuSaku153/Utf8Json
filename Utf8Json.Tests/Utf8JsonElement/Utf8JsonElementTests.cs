namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Buffers;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the public members of Utf8JsonElement.
    /// Utf8JsonElement の公開メンバに対する単体テストを提供します。
    /// </summary>
    public class Utf8JsonElementTests
    {
        #region TryGetProperty

        /// <summary>
        /// Test: TryGetProperty with valid property name on object element.
        /// テスト：オブジェクト要素で有効なプロパティ名を指定した場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_ValidPropertyNameOnObject_ElementFound()
        {
            // Arrange
            var json = "{\"name\":\"Alice\",\"age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("name"u8, out var value);

            // Assert
            Assert.True(found);
            Assert.Equal("Alice", value.GetString());
        }

        /// <summary>
        /// Test: TryGetProperty with non-existent property name on object element.
        /// テスト：オブジェクト要素で存在しないプロパティ名を指定した場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_NonExistentPropertyNameOnObject_ElementNotFound()
        {
            // Arrange
            var json = "{\"name\":\"Alice\",\"age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("nonexistent"u8, out var value);

            // Assert
            Assert.False(found);
            Assert.Equal(default, value);
        }

        /// <summary>
        /// Test: TryGetProperty with case-insensitive comparison on object element.
        /// テスト：オブジェクト要素で大文字小文字を区別しない比較を指定した場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_CaseInsensitiveComparison_PropertyFound()
        {
            // Arrange
            var json = "{\"Name\":\"Alice\",\"Age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true,
                PropertyNameCaseInsensitive = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("name"u8, out var value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(found);
            Assert.Equal("Alice", value.GetString());
        }

        /// <summary>
        /// Test: TryGetProperty with case-sensitive comparison on object element.
        /// テスト：オブジェクト要素で大文字小文字を区別する比較を指定した場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_CaseSensitiveComparison_PropertyNotFound()
        {
            // Arrange
            var json = "{\"Name\":\"Alice\",\"Age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true,
                PropertyNameCaseInsensitive = false
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("name"u8, out var value, StringComparison.Ordinal);

            // Assert
            Assert.False(found);
        }

        /// <summary>
        /// Test: TryGetProperty on non-object element throws InvalidOperationException.
        /// テスト：オブジェクトでない要素で TryGetProperty を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetProperty_OnNonObjectElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                arrayElement.TryGetProperty("name"u8, out _);
            });
        }

        /// <summary>
        /// Test: TryGetProperty on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで TryGetProperty を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void TryGetProperty_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                rootElement.TryGetProperty("name"u8, out _);
            });
        }

        /// <summary>
        /// Test: TryGetProperty with escaped quote character in property name.
        /// テスト：プロパティ名にエスケープされたダブルクォート文字が含まれる場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_EscapedQuoteInPropertyName_PropertyFound()
        {
            // Arrange
            var json = "{\"name\\\"quote\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("name\"quote"u8, out var value);

            // Assert
            Assert.True(found);
            Assert.Equal("value", value.GetString());
        }

        /// <summary>
        /// Test: TryGetProperty with escaped backslash character in property name.
        /// テスト：プロパティ名にエスケープされたバックスラッシュ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_EscapedBackslashInPropertyName_PropertyFound()
        {
            // Arrange
            var json = "{\"path\\\\to\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("path\\to"u8, out var value);

            // Assert
            Assert.True(found);
            Assert.Equal("value", value.GetString());
        }

        /// <summary>
        /// Test: TryGetProperty with escaped newline character in property name.
        /// テスト：プロパティ名にエスケープされた改行文字が含まれる場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_EscapedNewlineInPropertyName_PropertyFound()
        {
            // Arrange
            var json = "{\"line1\\nline2\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("line1\nline2"u8, out var value);

            // Assert
            Assert.True(found);
            Assert.Equal("value", value.GetString());
        }

        /// <summary>
        /// Test: TryGetProperty with escaped tab character in property name.
        /// テスト：プロパティ名にエスケープされたタブ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void TryGetProperty_EscapedTabInPropertyName_PropertyFound()
        {
            // Arrange
            var json = "{\"col1\\tcol2\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var found = rootElement.TryGetProperty("col1\tcol2"u8, out var value);

            // Assert
            Assert.True(found);
            Assert.Equal("value", value.GetString());
        }

        #endregion

        #region this[Utf8StringSpan propertyName]

        /// <summary>
        /// Test: Indexer with valid property name on object element.
        /// テスト：オブジェクト要素で有効なプロパティ名を指定した場合。
        /// </summary>
        [Fact]
        public void Indexer_Property_ValidPropertyNameOnObject_PropertyValueReturned()
        {
            // Arrange
            var json = "{\"name\":\"Alice\",\"age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["name"u8];

            // Assert
            Assert.NotNull(value);
            Assert.Equal("Alice", value.Value.GetString());
        }

        /// <summary>
        /// Test: Indexer with non-existent property name on object element returns null.
        /// テスト：オブジェクト要素で存在しないプロパティ名を指定した場合、null を返す。
        /// </summary>
        [Fact]
        public void Indexer_Property_NonExistentPropertyNameOnObject_ReturnsNull()
        {
            // Arrange
            var json = "{\"name\":\"Alice\",\"age\":30}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["nonexistent"u8];

            // Assert
            Assert.Null(value);
        }

        /// <summary>
        /// Test: Indexer on non-object element throws InvalidOperationException.
        /// テスト：オブジェクトでない要素でインデクサを呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Property_OnNonObjectElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                _ = arrayElement["name"u8];
            });
        }

        /// <summary>
        /// Test: Indexer on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントでプロパティインデクサを呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Property_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                _ = rootElement["name"u8];
            });
        }

        /// <summary>
        /// Test: Indexer with escaped quote character in property name.
        /// テスト：プロパティ名にエスケープされたダブルクォート文字が含まれる場合。
        /// </summary>
        [Fact]
        public void Indexer_Property_EscapedQuoteInPropertyName_PropertyValueReturned()
        {
            // Arrange
            var json = "{\"name\\\"quote\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["name\"quote"u8];

            // Assert
            Assert.NotNull(value);
            Assert.Equal("value", value.Value.GetString());
        }

        /// <summary>
        /// Test: Indexer with escaped backslash character in property name.
        /// テスト：プロパティ名にエスケープされたバックスラッシュ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void Indexer_Property_EscapedBackslashInPropertyName_PropertyValueReturned()
        {
            // Arrange
            var json = "{\"path\\\\to\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["path\\to"u8];

            // Assert
            Assert.NotNull(value);
            Assert.Equal("value", value.Value.GetString());
        }

        /// <summary>
        /// Test: Indexer with escaped newline character in property name.
        /// テスト：プロパティ名にエスケープされた改行文字が含まれる場合。
        /// </summary>
        [Fact]
        public void Indexer_Property_EscapedNewlineInPropertyName_PropertyValueReturned()
        {
            // Arrange
            var json = "{\"line1\\nline2\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["line1\nline2"u8];

            // Assert
            Assert.NotNull(value);
            Assert.Equal("value", value.Value.GetString());
        }

        /// <summary>
        /// Test: Indexer with escaped tab character in property name.
        /// テスト：プロパティ名にエスケープされたタブ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void Indexer_Property_EscapedTabInPropertyName_PropertyValueReturned()
        {
            // Arrange
            var json = "{\"col1\\tcol2\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act
            var value = rootElement["col1\tcol2"u8];

            // Assert
            Assert.NotNull(value);
            Assert.Equal("value", value.Value.GetString());
        }

        #endregion

        #region this[int index]

        /// <summary>
        /// Test: Indexer with valid index on array element.
        /// テスト：配列要素で有効なインデックスを指定した場合。
        /// </summary>
        [Fact]
        public void Indexer_Array_ValidIndexOnArray_ElementReturned()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var value = arrayElement[1];

            // Assert
            Assert.Equal("b", value.GetString());
        }

        /// <summary>
        /// Test: Indexer with first index (0) on array element.
        /// テスト：配列要素で最初のインデックス (0) を指定した場合。
        /// </summary>
        [Fact]
        public void Indexer_Array_FirstIndexOnArray_FirstElementReturned()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var value = arrayElement[0];

            // Assert
            Assert.Equal("a", value.GetString());
        }

        /// <summary>
        /// Test: Indexer with last index on array element.
        /// テスト：配列要素で最後のインデックスを指定した場合。
        /// </summary>
        [Fact]
        public void Indexer_Array_LastIndexOnArray_LastElementReturned()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var value = arrayElement[2];

            // Assert
            Assert.Equal("c", value.GetString());
        }

        /// <summary>
        /// Test: Indexer with negative index on array element throws ArgumentOutOfRangeException.
        /// テスト：配列要素で負のインデックスを指定した場合、ArgumentOutOfRangeException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Array_NegativeIndexOnArray_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                _ = arrayElement[-1];
            });
        }

        /// <summary>
        /// Test: Indexer with out-of-range index on array element throws ArgumentOutOfRangeException.
        /// テスト：配列要素で範囲外のインデックスを指定した場合、ArgumentOutOfRangeException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Array_OutOfRangeIndexOnArray_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                _ = arrayElement[5];
            });
        }

        /// <summary>
        /// Test: Indexer on non-array element throws InvalidOperationException.
        /// テスト：配列でない要素でインデクサを呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Array_OnNonArrayElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                _ = objectElement[0];
            });
        }

        /// <summary>
        /// Test: Indexer on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで配列インデクサを呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void Indexer_Array_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                _ = arrayElement[0];
            });
        }

        #endregion

        #region GetArrayLength

        /// <summary>
        /// Test: GetArrayLength on array element with multiple elements.
        /// テスト：複数の要素を持つ配列要素で GetArrayLength を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetArrayLength_ArrayWithMultipleElements_ReturnsCorrectLength()
        {
            // Arrange
            var json = "[\"a\",\"b\",\"c\",\"d\",\"e\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var length = arrayElement.GetArrayLength();

            // Assert
            Assert.Equal(5, length);
        }

        /// <summary>
        /// Test: GetArrayLength on empty array element.
        /// テスト：空の配列要素で GetArrayLength を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetArrayLength_EmptyArray_ReturnsZero()
        {
            // Arrange
            var json = "[]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var length = arrayElement.GetArrayLength();

            // Assert
            Assert.Equal(0, length);
        }

        /// <summary>
        /// Test: GetArrayLength on single element array.
        /// テスト：単一要素の配列で GetArrayLength を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetArrayLength_SingleElementArray_ReturnsOne()
        {
            // Arrange
            var json = "[\"only\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act
            var length = arrayElement.GetArrayLength();

            // Assert
            Assert.Equal(1, length);
        }

        /// <summary>
        /// Test: GetArrayLength on non-array element throws InvalidOperationException.
        /// テスト：配列でない要素で GetArrayLength を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetArrayLength_OnNonArrayElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "{\"name\":\"Alice\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                _ = objectElement.GetArrayLength();
            });
        }

        /// <summary>
        /// Test: GetArrayLength on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetArrayLength を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetArrayLength_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "[1,2,3]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                _ = arrayElement.GetArrayLength();
            });
        }

        #endregion

        #region GetPropertyCount

        /// <summary>
        /// Test: GetPropertyCount on object element with multiple properties.
        /// テスト：複数のプロパティを持つオブジェクト要素で GetPropertyCount を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetPropertyCount_ObjectWithMultipleProperties_ReturnsCorrectCount()
        {
            // Arrange
            var json = "{\"a\":1,\"b\":2,\"c\":3,\"d\":4,\"e\":5}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;

            // Act
            var count = objectElement.GetPropertyCount();

            // Assert
            Assert.Equal(5, count);
        }

        /// <summary>
        /// Test: GetPropertyCount on empty object element.
        /// テスト：空のオブジェクト要素で GetPropertyCount を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetPropertyCount_EmptyObject_ReturnsZero()
        {
            // Arrange
            var json = "{}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;

            // Act
            var count = objectElement.GetPropertyCount();

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Test: GetPropertyCount on object with single property.
        /// テスト：単一プロパティのオブジェクトで GetPropertyCount を呼び出した場合。
        /// </summary>
        [Fact]
        public void GetPropertyCount_SinglePropertyObject_ReturnsOne()
        {
            // Arrange
            var json = "{\"only\":\"value\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;

            // Act
            var count = objectElement.GetPropertyCount();

            // Assert
            Assert.Equal(1, count);
        }

        /// <summary>
        /// Test: GetPropertyCount on non-object element throws InvalidOperationException.
        /// テスト：オブジェクトでない要素で GetPropertyCount を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void GetPropertyCount_OnNonObjectElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "[1,2,3]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                _ = arrayElement.GetPropertyCount();
            });
        }

        /// <summary>
        /// Test: GetPropertyCount on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで GetPropertyCount を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void GetPropertyCount_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "{\"a\":1,\"b\":2}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var objectElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                _ = objectElement.GetPropertyCount();
            });
        }

        #endregion

        #region ValueEquals

        /// <summary>
        /// Test: ValueEquals with matching string value using ordinal comparison.
        /// テスト：順序比較で一致する文字列値を ValueEquals で比較した場合。
        /// </summary>
        [Fact]
        public void ValueEquals_MatchingStringValue_OrdinalComparison_ReturnsTrue()
        {
            // Arrange
            var json = "\"Hello\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            var expectedText = "Hello"u8;

            // Act
            var result = stringElement.ValueEquals(expectedText, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with non-matching string value.
        /// テスト：一致しない文字列値を ValueEquals で比較した場合。
        /// </summary>
        [Fact]
        public void ValueEquals_NonMatchingStringValue_ReturnsFalse()
        {
            // Arrange
            var json = "\"Hello\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            var differentText = "World"u8;

            // Act
            var result = stringElement.ValueEquals(differentText, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: ValueEquals with case-insensitive comparison on matching string (different case).
        /// テスト：大文字小文字を区別しない比較で一致する文字列（大文字小文字が異なる）を比較した場合。
        /// </summary>
        [Fact]
        public void ValueEquals_MatchingStringValue_CaseInsensitiveComparison_ReturnsTrue()
        {
            // Arrange
            var json = "\"Hello\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            var differentCaseText = "hello"u8;

            // Act
            var result = stringElement.ValueEquals(differentCaseText, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with empty string value.
        /// テスト：空の文字列値を ValueEquals で比較した場合。
        /// </summary>
        [Fact]
        public void ValueEquals_EmptyStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            var emptyText = ""u8;

            // Act
            var result = stringElement.ValueEquals(emptyText, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with Japanese string value.
        /// テスト：日本語の文字列値を ValueEquals で比較した場合。
        /// </summary>
        [Fact]
        public void ValueEquals_JapaneseStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"こんにちは\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            var japaneseText = "こんにちは"u8;

            // Act
            var result = stringElement.ValueEquals(japaneseText, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals on non-string element throws InvalidOperationException.
        /// テスト：文字列でない要素で ValueEquals を呼び出した場合、InvalidOperationException がスローされる。
        /// </summary>
        [Fact]
        public void ValueEquals_OnNonStringElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = "123";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var numberElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
            {
                _ = numberElement.ValueEquals("123"u8);
            });
        }

        /// <summary>
        /// Test: ValueEquals on disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで ValueEquals を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public void ValueEquals_OnDisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "\"test\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                _ = stringElement.ValueEquals("test"u8);
            });
        }

        /// <summary>
        /// Test: ValueEquals with escaped quote character in string value.
        /// テスト：文字列値にエスケープされたダブルクォート文字が含まれる場合。
        /// </summary>
        [Fact]
        public void ValueEquals_EscapedQuoteInStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"hello\\\"world\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;

            // Act
            var result = stringElement.ValueEquals("hello\"world"u8, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with escaped backslash character in string value.
        /// テスト：文字列値にエスケープされたバックスラッシュ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void ValueEquals_EscapedBackslashInStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"path\\\\to\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;

            // Act
            var result = stringElement.ValueEquals("path\\to"u8, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with escaped newline character in string value.
        /// テスト：文字列値にエスケープされた改行文字が含まれる場合。
        /// </summary>
        [Fact]
        public void ValueEquals_EscapedNewlineInStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"line1\\nline2\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;

            // Act
            var result = stringElement.ValueEquals("line1\nline2"u8, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with escaped tab character in string value.
        /// テスト：文字列値にエスケープされたタブ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void ValueEquals_EscapedTabInStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"col1\\tcol2\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;

            // Act
            var result = stringElement.ValueEquals("col1\tcol2"u8, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Test: ValueEquals with multiple escaped characters in string value.
        /// テスト：文字列値に複数のエスケープ文字が含まれる場合。
        /// </summary>
        [Fact]
        public void ValueEquals_MultipleEscapedCharsInStringValue_ReturnsTrue()
        {
            // Arrange
            var json = "\"quote\\\"and\\\\backslash\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var stringElement = document.RootElement;

            // Act
            var result = stringElement.ValueEquals("quote\"and\\backslash"u8, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        #endregion

    }
}

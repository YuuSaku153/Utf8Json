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
    public class Utf8JsonElementEnumerateArrayTests
    {
        #region EnumerateArray

        /// <summary>
        /// Test: EnumerateArray with valid array element.
        /// テスト：有効な配列要素を指定した場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_ValidArrayElement_EnumeratesElements()
        {
            // Arrange
            var json = "[\"one\", 2, \"3\"]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            var index = 0;
            foreach (var kvp in arrayElement.EnumerateArray())
            {
                if (index == 0)
                {
                    Assert.Equal(0, kvp.Key);
                    Assert.Equal("one", kvp.Value.GetString());
                }
                else if (index == 1)
                {
                    Assert.Equal(1, kvp.Key);
                    Assert.Equal(2, kvp.Value.GetInt32());
                }
                else if (index == 2)
                {
                    Assert.Equal(2, kvp.Key);
                    Assert.Equal("3", kvp.Value.GetString());
                }
                index++;
            }
            Assert.Equal(3, index);
        }

        /// <summary>
        /// Test: EnumerateArray with empty array element.
        /// テスト：空の配列要素を指定した場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_EmptyArrayElement_NoElementsEnumerated()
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
            var count = 0;
            foreach (var kvp in arrayElement.EnumerateArray())
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Test: EnumerateArray with nested array elements.
        /// テスト：ネストされた配列要素を指定した場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_NestedArrayElements_EnumeratesNestedArrays()
        {
            // Arrange
            var json = "[[1, 2], [3, 4]]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            var index = 0;
            foreach (var kvp in arrayElement.EnumerateArray())
            {
                if (index == 0)
                {
                    Assert.Equal(0, kvp.Key);
                    Assert.True(kvp.Value.ElementType == YuuSaku.Text.Utf8Json.Utf8JsonElementType.Array);
                    var innerCount = 0;
                    foreach (var innerKvp in kvp.Value.EnumerateArray())
                    {
                        innerCount++;
                        Assert.Equal(innerCount - 1, innerKvp.Key);
                    }
                    Assert.Equal(2, innerCount);
                }
                else if (index == 1)
                {
                    Assert.Equal(1, kvp.Key);
                    Assert.True(kvp.Value.ElementType == YuuSaku.Text.Utf8Json.Utf8JsonElementType.Array);
                    var innerCount = 0;
                    foreach (var innerKvp in kvp.Value.EnumerateArray())
                    {
                        innerCount++;
                        Assert.Equal(innerCount - 1, innerKvp.Key);
                    }
                    Assert.Equal(2, innerCount);
                }
                index++;
            }
            Assert.Equal(2, index);
        }

        /// <summary>
        /// Test: EnumerateArray on non-array element.
        /// テスト：配列でない要素を指定した場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_NonArrayElement_ThrowsInvalidOperationException()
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
                _ = objectElement.EnumerateArray();
            });
        }

        /// <summary>
        /// Test: EnumerateArray on disposed document.
        /// テスト：破棄されたドキュメントを指定した場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = "[1, 2, 3]";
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
                _ = arrayElement.EnumerateArray();
            });
        }

        /// <summary>
        /// Test: ArrayEnumerator.MoveNext with valid array.
        /// テスト：有効な配列で MoveNext を呼び出した場合。
        /// </summary>
        [Fact]
        public void ArrayEnumeratorMoveNext_ValidArray_ReturnsTrueForElements()
        {
            // Arrange
            var json = "[1, 2, 3]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            var enumerator = arrayElement.EnumerateArray();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal(0, enumerator.Current.Key);
            Assert.Equal(1, enumerator.Current.Value.GetInt32());

            Assert.True(enumerator.MoveNext());
            Assert.Equal(1, enumerator.Current.Key);
            Assert.Equal(2, enumerator.Current.Value.GetInt32());

            Assert.True(enumerator.MoveNext());
            Assert.Equal(2, enumerator.Current.Key);
            Assert.Equal(3, enumerator.Current.Value.GetInt32());

            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Test: ArrayEnumerator.MoveNext with empty array.
        /// テスト：空の配列で MoveNext を呼び出した場合。
        /// </summary>
        [Fact]
        public void ArrayEnumeratorMoveNext_EmptyArray_ReturnsFalseImmediately()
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
            var enumerator = arrayElement.EnumerateArray();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: ArrayEnumerator.Reset resets to initial position.
        /// テスト：Reset を呼び出した場合、初期位置にリセットされる。
        /// </summary>
        [Fact]
        public void ArrayEnumeratorReset_ResetsToInitialPosition()
        {
            // Arrange
            var json = "[1, 2, 3]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            var enumerator = arrayElement.EnumerateArray();

            // Act: Move to second element
            enumerator.MoveNext();
            enumerator.MoveNext();
            Assert.Equal(1, enumerator.Current.Key);

            // Act: Reset
            enumerator.Reset();

            // Assert: Should be back at first element
            Assert.True(enumerator.MoveNext());
            Assert.Equal(0, enumerator.Current.Key);
            Assert.Equal(1, enumerator.Current.Value.GetInt32());
        }

        /// <summary>
        /// Test: ArrayEnumerator.Current with various element types.
        /// テスト：各種要素タイプで Current を取得した場合。
        /// </summary>
        [Fact]
        public void ArrayEnumeratorCurrent_VariousElementTypes_ReturnsCorrectValues()
        {
            // Arrange
            var json = "[\"string\", 42, true, null, 3.14]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            var enumerator = arrayElement.EnumerateArray();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("string", enumerator.Current.Value.GetString());

            Assert.True(enumerator.MoveNext());
            Assert.Equal(42, enumerator.Current.Value.GetInt32());

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Value.GetBoolean());

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Value.ValueType == Utf8JsonValueType.Null);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(3.14, enumerator.Current.Value.GetDouble());

            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Test: ArrayEnumerator.GetEnumerator returns self.
        /// テスト：GetEnumerator は自身を返す。
        /// </summary>
        [Fact]
        public void ArrayEnumeratorGetEnumerator_ReturnsSelf()
        {
            // Arrange
            var json = "[1, 2, 3]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;
            var enumerator = arrayElement.EnumerateArray();

            // Act
            var result = enumerator.GetEnumerator();

            // Assert
            Assert.True(result.MoveNext());
            Assert.True(enumerator.MoveNext());
            Assert.Equal(enumerator.Current.Key, result.Current.Key);
            Assert.Equal(enumerator.Current.Value.ToString(), result.Current.Value.ToString());
        }

        /// <summary>
        /// Test: ArrayEnumerator with single element array.
        /// テスト：単一要素配列の場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_SingleElementArray_EnumeratesSingleElement()
        {
            // Arrange
            var json = "[42]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            var count = 0;
            foreach (var kvp in arrayElement.EnumerateArray())
            {
                Assert.Equal(0, kvp.Key);
                Assert.Equal(42, kvp.Value.GetInt32());
                count++;
            }
            Assert.Equal(1, count);
        }

        /// <summary>
        /// Test: ArrayEnumerator with large array.
        /// テスト：大きな配列の場合。
        /// </summary>
        [Fact]
        public void EnumerateArray_LargeArray_EnumeratesAllElements()
        {
            // Arrange
            var elements = new int[100];
            for (int i = 0; i < 100; i++)
            {
                elements[i] = i;
            }
            var json = "[" + string.Join(",", elements) + "]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var arrayElement = document.RootElement;

            // Act & Assert
            var index = 0;
            foreach (var kvp in arrayElement.EnumerateArray())
            {
                Assert.Equal(index, kvp.Key);
                Assert.Equal(index, kvp.Value.GetInt32());
                index++;
            }
            Assert.Equal(100, index);
        }

        #endregion
    }
}

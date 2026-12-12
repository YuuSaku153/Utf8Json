namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Buffers;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the public methods of Utf8JsonElement.EnumerateObject.cs.<br/>
    /// Utf8JsonElement.EnumerateObject.cs の公開メソッドに対する単体テストを提供します。
    /// </summary>
    public class Utf8JsonElementEnumerateObjectTests
    {
        #region EnumerateObject

        /// <summary>
        /// Test: EnumerateObject with disposed document should throw ObjectDisposedException.<br/>
        /// テスト：破棄されたドキュメントで EnumerateObject を呼び出した場合、ObjectDisposedException をスローすること。
        /// </summary>
        [Fact]
        public void EnumerateObject_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"name\":\"Alice\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => rootElement.EnumerateObject());
        }

        /// <summary>
        /// Test: EnumerateObject with non-object element should throw InvalidOperationException.<br/>
        /// テスト：オブジェクトでない要素で EnumerateObject を呼び出した場合、InvalidOperationException をスローすること。
        /// </summary>
        [Fact]
        public void EnumerateObject_NonObjectElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("\"string\"");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => rootElement.EnumerateObject());
        }

        /// <summary>
        /// Test: EnumerateObject with array element should throw InvalidOperationException.<br/>
        /// テスト：配列要素で EnumerateObject を呼び出した場合、InvalidOperationException をスローすること。
        /// </summary>
        [Fact]
        public void EnumerateObject_ArrayElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("[1, 2, 3]");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => rootElement.EnumerateObject());
        }

        /// <summary>
        /// Test: EnumerateObject with scalar element should throw InvalidOperationException.<br/>
        /// テスト：スカラー要素で EnumerateObject を呼び出した場合、InvalidOperationException をスローすること。
        /// </summary>
        [Fact]
        public void EnumerateObject_ScalarElement_ThrowsInvalidOperationException()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("42");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => rootElement.EnumerateObject());
        }

        /// <summary>
        /// Test: EnumerateObject with empty object should return enumerator with no properties.<br/>
        /// テスト：空のオブジェクトで EnumerateObject を呼び出した場合、プロパティなしの列挙子を返すこと。
        /// </summary>
        [Fact]
        public void EnumerateObject_EmptyObject_ReturnsEnumeratorWithNoProperties()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act
            var hasMore = enumerator.MoveNext();

            // Assert
            Assert.False(hasMore, "Empty object should have no properties.");
        }

        /// <summary>
        /// Test: EnumerateObject with single property object should return enumerator with one property.<br/>
        /// テスト：単一プロパティのオブジェクトで EnumerateObject を呼び出した場合、1 つのプロパティを持つ列挙子を返すこと。
        /// </summary>
        [Fact]
        public void EnumerateObject_SinglePropertyObject_ReturnsEnumeratorWithOneProperty()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"key\":\"value\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act
            var hasMore = enumerator.MoveNext();

            // Assert
            Assert.True(hasMore, "Single property object should have one property.");
            Assert.True(enumerator.Current.Key.Equals("key"u8));
            Assert.Equal("value", enumerator.Current.Value.GetString());
        }

        /// <summary>
        /// Test: EnumerateObject with multi-property object should enumerate all properties.<br/>
        /// テスト：複数プロパティのオブジェクトで EnumerateObject を呼び出した場合、すべてのプロパティを列挙すること。
        /// </summary>
        [Fact]
        public void EnumerateObject_MultiPropertyObject_EnumeratesAllProperties()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"name\":\"Alice\",\"age\":30,\"active\":true}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert
            Assert.True(enumerator.MoveNext(), "First property should exist.");
            Assert.True(enumerator.Current.Key.Equals("name"u8));

            Assert.True(enumerator.MoveNext(), "Second property should exist.");
            Assert.True(enumerator.Current.Key.Equals("age"u8));

            Assert.True(enumerator.MoveNext(), "Third property should exist.");
            Assert.True(enumerator.Current.Key.Equals("active"u8));

            Assert.False(enumerator.MoveNext(), "No more properties should exist.");
        }

        #endregion

        #region ObjectEnumerator_GetEnumerator

        /// <summary>
        /// Test: ObjectEnumerator.GetEnumerator should return the same enumerator instance.<br/>
        /// テスト：ObjectEnumerator.GetEnumerator は同じ列挙子インスタンスを返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_GetEnumerator_ReturnsSameInstance()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"key\":\"value\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act
            var obtainedEnumerator = enumerator.GetEnumerator();

            // Assert
            Assert.True(obtainedEnumerator.MoveNext());
            Assert.True(enumerator.MoveNext());
            Assert.Equal(enumerator.Current.Key, obtainedEnumerator.Current.Key);
            Assert.Equal(enumerator.Current.Value.ToString(), obtainedEnumerator.Current.Value.ToString());
        }

        #endregion

        #region ObjectEnumerator_MoveNext

        /// <summary>
        /// Test: ObjectEnumerator.MoveNext on empty object should return false.<br/>
        /// テスト：空のオブジェクトで ObjectEnumerator.MoveNext を呼び出した場合、false を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_MoveNext_EmptyObject_ReturnsFalse()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Test: ObjectEnumerator.MoveNext on single property object should return true then false.<br/>
        /// テスト：単一プロパティのオブジェクトで ObjectEnumerator.MoveNext を呼び出した場合、true その後 false を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_MoveNext_SinglePropertyObject_ReturnsTrueThenFalse()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"key\":\"value\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert
            Assert.True(enumerator.MoveNext(), "First call should return true.");
            Assert.False(enumerator.MoveNext(), "Second call should return false.");
        }

        /// <summary>
        /// Test: ObjectEnumerator.MoveNext on multi-property object should return true for each property then false.<br/>
        /// テスト：複数プロパティのオブジェクトで ObjectEnumerator.MoveNext を呼び出した場合、各プロパティに対して true その後 false を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_MoveNext_MultiPropertyObject_ReturnsTrueForEachPropertyThenFalse()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"a\":1,\"b\":2,\"c\":3}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert
            Assert.True(enumerator.MoveNext(), "First property should exist.");
            Assert.True(enumerator.MoveNext(), "Second property should exist.");
            Assert.True(enumerator.MoveNext(), "Third property should exist.");
            Assert.False(enumerator.MoveNext(), "No more properties should exist.");
        }

        #endregion

        #region ObjectEnumerator_Current

        /// <summary>
        /// Test: ObjectEnumerator.Current should return correct key-value pair.<br/>
        /// テスト：ObjectEnumerator.Current は正しいキー/値ペアを返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Current_ReturnsCorrectKeyValuePair()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"name\":\"Alice\",\"age\":30}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.True(current.Key.Equals("name"u8));
            Assert.Equal("Alice", current.Value.GetString());
        }

        /// <summary>
        /// Test: ObjectEnumerator.Current with nested object should return nested object element.<br/>
        /// テスト：ネストされたオブジェクトで ObjectEnumerator.Current を呼び出した場合、ネストされたオブジェクト要素を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Current_NestedObject_ReturnsNestedObjectElement()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"outer\":{\"inner\":\"value\"}}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.True(current.Key.Equals("outer"u8));
            Assert.Equal(Utf8JsonElementType.Object, current.Value.ElementType);
        }

        /// <summary>
        /// Test: ObjectEnumerator.Current with array value should return array element.<br/>
        /// テスト：配列値で ObjectEnumerator.Current を呼び出した場合、配列要素を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Current_ArrayValue_ReturnsArrayElement()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"items\":[1,2,3]}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.True(current.Key.Equals("items"u8));
            Assert.Equal(Utf8JsonElementType.Array, current.Value.ElementType);
        }

        /// <summary>
        /// Test: ObjectEnumerator.Current with null value should return null element.<br/>
        /// テスト：null 値で ObjectEnumerator.Current を呼び出した場合、null 要素を返すこと。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Current_NullValue_ReturnsNullElement()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"key\":null}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.True(current.Key.Equals("key"u8));
            Assert.Equal(Utf8JsonValueType.Null, current.Value.ValueType);
        }

        #endregion

        #region ObjectEnumerator_Reset

        /// <summary>
        /// Test: ObjectEnumerator.Reset should reset enumerator to initial position.<br/>
        /// テスト：ObjectEnumerator.Reset は列挙子を初期位置にリセットすること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Reset_ResetsToInitialPosition()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"a\":1,\"b\":2}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext(); // Move to first property

            // Act
            enumerator.Reset();
            var firstAfterReset = enumerator.MoveNext();
            var keyAfterReset = enumerator.Current.Key.ToString();

            // Assert
            Assert.True(firstAfterReset, "Should be able to move after reset.");
            Assert.Equal("a", keyAfterReset);
        }

        /// <summary>
        /// Test: ObjectEnumerator.Reset on disposed document should throw ObjectDisposedException.<br/>
        /// テスト：破棄されたドキュメントで ObjectEnumerator.Reset を呼び出した場合、ObjectDisposedException をスローすること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Reset_DisposedDocument_ThrowsObjectDisposedException()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"key\":\"value\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            document.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => enumerator.Reset());
        }

        /// <summary>
        /// Test: ObjectEnumerator.Reset should allow full re-iteration.<br/>
        /// テスト：ObjectEnumerator.Reset は完全な再反復を可能にすること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_Reset_AllowsFullReiteration()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"a\":1,\"b\":2,\"c\":3}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert - First iteration
            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("a"u8));

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("b"u8));

            // Reset and iterate again
            enumerator.Reset();

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("a"u8));

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("b"u8));

            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("c"u8));

            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region ObjectEnumerator_IterationWithVariousValueTypes

        /// <summary>
        /// Test: ObjectEnumerator should handle string values correctly.<br/>
        /// テスト：ObjectEnumerator は文字列値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_StringValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"message\":\"Hello World\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act & Assert
            Assert.True(enumerator.Current.Key.Equals("message"u8));
            Assert.Equal("Hello World", enumerator.Current.Value.GetString());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle number values correctly.<br/>
        /// テスト：ObjectEnumerator は数値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_NumberValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"count\":42}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act & Assert
            Assert.True(enumerator.Current.Key.Equals("count"u8));
            Assert.Equal(42, enumerator.Current.Value.GetInt32());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle boolean values correctly.<br/>
        /// テスト：ObjectEnumerator はブール値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_BooleanValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"active\":true,\"inactive\":false}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert - First property
            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("active"u8));
            Assert.True(enumerator.Current.Value.GetBoolean());

            // Act & Assert - Second property
            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("inactive"u8));
            Assert.False(enumerator.Current.Value.GetBoolean());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle Unicode characters in property names correctly.<br/>
        /// テスト：ObjectEnumerator はプロパティ名の Unicode 文字を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_UnicodePropertyName_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"名前\":\"値\",\"メッセージ\":\"こんにちは\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();

            // Act & Assert - First property
            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("名前"u8));
            Assert.Equal("値", enumerator.Current.Value.GetString());

            // Act & Assert - Second property
            Assert.True(enumerator.MoveNext());
            Assert.True(enumerator.Current.Key.Equals("メッセージ"u8));
            Assert.Equal("こんにちは", enumerator.Current.Value.GetString());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle empty string values correctly.<br/>
        /// テスト：ObjectEnumerator は空文字列値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_EmptyStringValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"empty\":\"\"}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act & Assert
            Assert.True(enumerator.Current.Key.Equals("empty"u8));
            Assert.Equal(string.Empty, enumerator.Current.Value.GetString());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle zero value correctly.<br/>
        /// テスト：ObjectEnumerator はゼロ値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_ZeroValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"zero\":0}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act & Assert
            Assert.True(enumerator.Current.Key.Equals("zero"u8));
            Assert.Equal(0, enumerator.Current.Value.GetInt32());
        }

        /// <summary>
        /// Test: ObjectEnumerator should handle negative number values correctly.<br/>
        /// テスト：ObjectEnumerator は負の数値を正しく処理すること。
        /// </summary>
        [Fact]
        public void ObjectEnumerator_NegativeNumberValue_HandlesCorrectly()
        {
            // Arrange
            var json = Encoding.UTF8.GetBytes("{\"negative\":-42}");
            var utf8Json = new Utf8StringMemory(json);
            var options = new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            };
            var parser = new Utf8JsonParserContext(utf8Json, options);
            using var document = parser.Parse();
            var rootElement = document.RootElement;
            var enumerator = rootElement.EnumerateObject();
            enumerator.MoveNext();

            // Act & Assert
            Assert.True(enumerator.Current.Key.Equals("negative"u8));
            Assert.Equal(-42, enumerator.Current.Value.GetInt32());
        }

        #endregion
    }
}

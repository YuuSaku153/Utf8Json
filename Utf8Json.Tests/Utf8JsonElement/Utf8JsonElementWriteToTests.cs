namespace Utf8Json.Tests.Utf8JsonElement
{
    using System;
    using System.Buffers;
    using System.IO;
    using System.Text;
    using YuuSaku.Text;
    using YuuSaku.Text.Utf8Json;

    /// <summary>
    /// Provides unit tests for the WriteToAsync method of Utf8JsonElement.
    /// Utf8JsonElement の WriteToAsync メソッドに対する単体テストを提供します。
    /// </summary>
    public class Utf8JsonElementWriteToTests
    {
        #region WriteToAsync

        /// <summary>
        /// Test: WriteToAsync with valid JSON object writes correct output.
        /// テスト：有効な JSON オブジェクトで WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonObject_ValidObjectJson_WritesCorrectOutput()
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

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{\"name\":\"Alice\",\"age\":30}", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON array writes correct output.
        /// テスト：有効な JSON 配列で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonArray_ValidArrayJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "[1,2,3,\"four\",true]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("[1,2,3,\"four\",true]", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON string writes correct output.
        /// テスト：有効な JSON 文字列で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonString_ValidStringJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "\"Hello, World!\"";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("\"Hello, World!\"", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON number writes correct output.
        /// テスト：有効な JSON 数値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonNumber_ValidNumberJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "42";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("42", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON boolean true writes correct output.
        /// テスト：有効な JSON 真値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonBooleanTrue_ValidTrueJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "true";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("true", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON boolean false writes correct output.
        /// テスト：有効な JSON 偽値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonBooleanFalse_ValidFalseJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "false";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("false", result);
        }

        /// <summary>
        /// Test: WriteToAsync with valid JSON null writes correct output.
        /// テスト：有効な JSON null で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JsonNull_ValidNullJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "null";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("null", result);
        }

        /// <summary>
        /// Test: WriteToAsync with nested JSON object writes correct output.
        /// テスト：ネストされた JSON オブジェクトで WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_NestedJsonObject_ValidNestedObjectJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "{\"person\":{\"name\":\"Alice\",\"address\":{\"city\":\"Tokyo\",\"zip\":\"100-0001\"}}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{\"person\":{\"name\":\"Alice\",\"address\":{\"city\":\"Tokyo\",\"zip\":\"100-0001\"}}}", result);
        }

        /// <summary>
        /// Test: WriteToAsync with nested JSON array writes correct output.
        /// テスト：ネストされた JSON 配列で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_NestedJsonArray_ValidNestedArrayJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "{\"matrix\":[[1,2,3],[4,5,6],[7,8,9]]}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{\"matrix\":[[1,2,3],[4,5,6],[7,8,9]]}", result);
        }

        /// <summary>
        /// Test: WriteToAsync with empty JSON object writes correct output.
        /// テスト：空の JSON オブジェクトで WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_EmptyJsonObject_ValidEmptyObjectJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "{}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{}", result);
        }

        /// <summary>
        /// Test: WriteToAsync with empty JSON array writes correct output.
        /// テスト：空の JSON 配列で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_EmptyJsonArray_ValidEmptyArrayJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "[]";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("[]", result);
        }

        /// <summary>
        /// Test: WriteToAsync with Japanese string writes correct output.
        /// テスト：日本語文字列で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_JapaneseString_ValidJapaneseStringJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "{\"message\":\"こんにちは、世界！\"}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{\"message\":\"こんにちは、世界！\"}", result);
        }

        /// <summary>
        /// Test: WriteToAsync with disposed document throws ObjectDisposedException.
        /// テスト：破棄されたドキュメントで WriteToAsync を呼び出した場合、ObjectDisposedException がスローされる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_DisposedDocument_ThrowsObjectDisposedException()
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

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act & Assert
            var task = rootElement.WriteToAsync(writer);
            await Assert.ThrowsAsync<ObjectDisposedException>(async () => await task);
        }

        /// <summary>
        /// Test: WriteToAsync with large number writes correct output.
        /// テスト：大きな数値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_LargeNumber_ValidLargeNumberJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "123456789012345678901234567890";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("123456789012345678901234567890", result);
        }

        /// <summary>
        /// Test: WriteToAsync with negative number writes correct output.
        /// テスト：負の数値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_NegativeNumber_ValidNegativeNumberJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "-42";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("-42", result);
        }

        /// <summary>
        /// Test: WriteToAsync with decimal number writes correct output.
        /// テスト：小数値で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_DecimalNumber_ValidDecimalNumberJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "3.14159265";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("3.14159265", result);
        }

        /// <summary>
        /// Test: WriteToAsync with complex mixed structure writes correct output.
        /// テスト：複雑な混合構造で WriteToAsync を呼び出した場合、正しい出力が書き込まれる。
        /// </summary>
        [Fact]
        public async Task WriteToAsync_ComplexMixedStructure_ValidComplexStructureJson_WritesCorrectOutput()
        {
            // Arrange
            var json = "{\"users\":[{\"name\":\"Alice\",\"age\":30,\"active\":true},{\"name\":\"Bob\",\"age\":25,\"active\":false}],\"count\":2,\"metadata\":{\"version\":1.0}}";
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
            var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions
            {
                AllowReadingFromString = true
            });
            using var document = parser.Parse();
            var rootElement = document.RootElement;

            using var ms = new MemoryStream();
            using var writer = new System.Text.Json.Utf8JsonWriter(ms, new System.Text.Json.JsonWriterOptions
            {
                SkipValidation = false
            });

            // Act
            await rootElement.WriteToAsync(writer);
            await writer.FlushAsync(TestContext.Current.CancellationToken);

            // Assert
            var result = Encoding.UTF8.GetString(ms.ToArray());
            Assert.Equal("{\"users\":[{\"name\":\"Alice\",\"age\":30,\"active\":true},{\"name\":\"Bob\",\"age\":25,\"active\":false}],\"count\":2,\"metadata\":{\"version\":1.0}}", result);
        }

        #endregion WriteToAsync
    }
}

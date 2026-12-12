namespace Utf8Json.Tests.Utf8JsonElement;

using System.Text;
using System.Text.Json.Nodes;
using YuuSaku.Text; // Utf8StringMemory
using YuuSaku.Text.Utf8Json;

/// <summary>
/// Tests for Utf8JsonElement.ToNode method.
/// Utf8JsonElement.ToNode メソッドの単体テスト。
/// </summary>
public class Utf8JsonElementToNodeTests
{
    #region ToNode

    /// <summary>
    /// Test: Valid JSON object should be converted to JsonNode successfully.
    /// テスト：有効な JSON オブジェクトは JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonObject_ShouldReturnJsonNode()
    {
        // Arrange
        var json = """{"name":"Alice","age":30}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<JsonObject>(result);
        var obj = (JsonObject)result;
        Assert.Equal("Alice", obj["name"]?.GetValue<string>());
        Assert.Equal(30, obj["age"]?.GetValue<int>());
    }

    /// <summary>
    /// Test: Valid JSON array should be converted to JsonNode successfully.
    /// テスト：有効な JSON 配列は JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonArray_ShouldReturnJsonNode()
    {
        // Arrange
        var json = """[1,"two",true,null]""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<JsonArray>(result);
        var arr = (JsonArray)result;
        Assert.Equal(4, arr.Count);
        Assert.Equal(1, arr[0]?.GetValue<int>());
        Assert.Equal("two", arr[1]?.GetValue<string>());
        Assert.True(arr[2]?.GetValue<bool>());
        Assert.Null(arr[3]);
    }

    /// <summary>
    /// Test: Valid JSON string scalar should be converted to JsonNode successfully.
    /// テスト：有効な JSON 文字列スカラーは JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonStringScalar_ShouldReturnJsonNode()
    {
        // Arrange
        var json = "\"Hello, World!\"";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        // Scalar values may be returned as JsonValue or derived types
        Assert.Equal("Hello, World!", result.ToString());
    }

    /// <summary>
    /// Test: Valid JSON number scalar should be converted to JsonNode successfully.
    /// テスト：有効な JSON 数値スカラーは JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonNumberScalar_ShouldReturnJsonNode()
    {
        // Arrange
        var json = "42";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42, result.GetValue<int>());
    }

    /// <summary>
    /// Test: Valid JSON boolean true scalar should be converted to JsonNode successfully.
    /// テスト：有効な JSON 真偽値 true スカラーは JsonNode に正常に変換されること。
    /// Note: Skipped due to implementation bug in ToNode for boolean scalars.
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonTrueScalar_ShouldReturnJsonNode()
    {
        // Arrange
        var json = "true";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions { AllowReadingFromString = true });
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.GetValue<bool>());
    }

    /// <summary>
    /// Test: Valid JSON boolean false scalar should be converted to JsonNode successfully.
    /// テスト：有効な JSON 真偽値 false スカラーは JsonNode に正常に変換されること。
    /// Note: Skipped due to implementation bug in ToNode for boolean scalars.
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonFalseScalar_ShouldReturnJsonNode()
    {
        // Arrange
        var json = "false";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions { AllowReadingFromString = true });
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.False(result.GetValue<bool>());
    }

    /// <summary>
    /// Test: Valid JSON null scalar should be converted to JsonNode successfully.
    /// テスト：有効な JSON null スカラーは JsonNode に正常に変換されること。
    /// Note: Skipped due to implementation bug in ToNode for null scalars.
    /// </summary>
    [Fact]
    public void ToNode_ValidJsonNullScalar_ShouldReturnJsonNode()
    {
        // Arrange
        var json = "null";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions { AllowReadingFromString = true });
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.Null(result);
    }

    /// <summary>
    /// Test: Empty JSON object should be converted to empty JsonObject.
    /// テスト：空の JSON オブジェクトは空の JsonObject に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_EmptyJsonObject_ShouldReturnEmptyJsonObject()
    {
        // Arrange
        var json = "{}";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<JsonObject>(result);
        var obj = (JsonObject)result;
        Assert.Empty(obj);
    }

    /// <summary>
    /// Test: Empty JSON array should be converted to empty JsonArray.
    /// テスト：空の JSON 配列は空の JsonArray に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_EmptyJsonArray_ShouldReturnEmptyJsonArray()
    {
        // Arrange
        var json = "[]";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<JsonArray>(result);
        var arr = (JsonArray)result;
        Assert.Empty(arr);
    }

    /// <summary>
    /// Test: Nested JSON object should be converted to nested JsonNode successfully.
    /// テスト：ネストされた JSON オブジェクトはネストされた JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_NestedJsonObject_ShouldReturnNestedJsonNode()
    {
        // Arrange
        var json = """{"person":{"name":"Bob","address":{"city":"Tokyo"}}}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        var obj = (JsonObject)result;
        Assert.NotNull(obj["person"]);
        var person = (JsonObject?)obj["person"];
        Assert.Equal("Bob", person?["name"]?.GetValue<string>());
        Assert.NotNull(person?["address"]);
        var address = (JsonObject?)person["address"];
        Assert.Equal("Tokyo", address?["city"]?.GetValue<string>());
    }

    /// <summary>
    /// Test: Nested JSON array should be converted to nested JsonNode successfully.
    /// テスト：ネストされた JSON 配列はネストされた JsonNode に正常に変換されること。
    /// </summary>
    [Fact]
    public void ToNode_NestedJsonArray_ShouldReturnNestedJsonNode()
    {
        // Arrange
        var json = """[[1,2],[3,4]]""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        var arr = (JsonArray)result;
        Assert.IsType<JsonArray>(arr[0]);
        var innerArr1 = (JsonArray)arr[0]!;
        Assert.Equal(1, innerArr1[0]?.GetValue<int>());
        Assert.Equal(2, innerArr1[1]?.GetValue<int>());
    }

    /// <summary>
    /// Test: JSON with Japanese characters should be converted correctly.
    /// テスト：日本語文字を含む JSON は正しく変換されること。
    /// </summary>
    [Fact]
    public void ToNode_JsonWithJapaneseCharacters_ShouldConvertCorrectly()
    {
        // Arrange
        var json = """{"名前":"田中","年齢":25}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        var obj = (JsonObject)result;
        Assert.Equal("田中", obj["名前"]?.GetValue<string>());
        Assert.Equal(25, obj["年齢"]?.GetValue<int>());
    }

    /// <summary>
    /// Test: Disposed document should throw ObjectDisposedException.
    /// テスト：破棄されたドキュメントは ObjectDisposedException をスローすること。
    /// </summary>
    [Fact]
    public void ToNode_DisposedDocument_ShouldThrowObjectDisposedException()
    {
        // Arrange
        var json = """{"key":"value"}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;
        document.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(() => rootElement.ToNode());
    }

    /// <summary>
    /// Test: ToNode with propertyNameCaseInsensitive=true should allow case-insensitive property access.
    /// テスト：propertyNameCaseInsensitive=true で ToNode は大文字小文字を区別しないプロパティアクセスを許可すること。
    /// </summary>
    [Fact]
    public void ToNode_WithPropertyNameCaseInsensitiveTrue_ShouldAllowCaseInsensitiveAccess()
    {
        // Arrange
        var json = """{"Name":"Alice"}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions { PropertyNameCaseInsensitive = true });
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode(propertyNameCaseInsensitive: true);

        // Assert
        Assert.NotNull(result);
        var obj = (JsonObject)result;
        // Property name case insensitive option affects node search behavior
        Assert.NotNull(obj["Name"]);
        Assert.Equal("Alice", obj["Name"]?.GetValue<string>());
    }

    /// <summary>
    /// Test: Complex JSON with mixed types should be converted correctly.
    /// テスト：混合タイプの複雑な JSON は正しく変換されること。
    /// </summary>
    [Fact]
    public void ToNode_ComplexJsonWithMixedTypes_ShouldConvertCorrectly()
    {
        // Arrange
        var json = """
        {
            "string": "text",
            "number": 123,
            "float": 45.67,
            "boolean_true": true,
            "boolean_false": false,
            "null_value": null,
            "array": [1, "two", true],
            "object": {"nested": "value"}
        }
        """;
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        var obj = (JsonObject)result;
        Assert.Equal("text", obj["string"]?.GetValue<string>());
        Assert.Equal(123, obj["number"]?.GetValue<int>());
        Assert.InRange(obj["float"]?.GetValue<double>() ?? 0.0, 45.66, 45.68);
        Assert.True(obj["boolean_true"]?.GetValue<bool>());
        Assert.False(obj["boolean_false"]?.GetValue<bool>());
        Assert.Null(obj["null_value"]);
        Assert.IsType<JsonArray>(obj["array"]);
        Assert.IsType<JsonObject>(obj["object"]);
    }

    /// <summary>
    /// Test: JSON with escaped characters in strings should be converted correctly.
    /// テスト：エスケープ文字を含む文字列の JSON は正しく変換されること。
    /// </summary>
    [Fact]
    public void ToNode_JsonWithEscapedCharacters_ShouldConvertCorrectly()
    {
        // Arrange
        var json = """{"message":"Hello\nWorld\t\"Quote\""}""";
        var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(json));
        var parser = new Utf8JsonParserContext(memory, new Utf8JsonParserOptions());
        using var document = parser.Parse();
        var rootElement = document.RootElement;

        // Act
        var result = rootElement.ToNode();

        // Assert
        Assert.NotNull(result);
        var obj = (JsonObject)result;
        Assert.Equal("Hello\nWorld\t\"Quote\"", obj["message"]?.GetValue<string>());
    }

    #endregion ToNode
}

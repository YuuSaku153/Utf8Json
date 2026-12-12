namespace Utf8Json.Tests.Sample
{
    using System.Text;
    using YuuSaku.Text; // Utf8StringMemory, Utf8StringSequence, Utf8StringSpan
    using YuuSaku.Text.Utf8Json; // Utf8JsonParserContext, Utf8JsonDocument, Utf8JsonElement

    public class SampleTests
    {
        [Fact]
        public void SampleTest()
        {
            string[] inputs = ["""
            {
                //comment
                "name": "Alice",
                "age" : 50,
                "message": 
                [
                    "one",
                    2,
                    "3"
                ],
            }
            """,
            """
            {
                "name": "Jennie",
                "age" : 35,
                "message": "おはよう" /*日本語*/
            }
            """];
            var targetOptions = new Utf8JsonParserOptions()
            {
                CommentHandling = Utf8JsonCommentHandling.Skip,
                AllowMultipleValues = true,
                AllowTrailingCommas = true,
                AllowReadingFromString = true,
                PropertyNameCaseInsensitive = true,
            };
            var testOption = new System.Text.Json.JsonDocumentOptions()
            {
                CommentHandling = System.Text.Json.JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            };
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(string.Join('\n', inputs)));
            var parser = new Utf8JsonParserContext(memory, targetOptions);

            for (int i = 0; i < inputs.Length; i++)
            {
                Assert.True(parser.HasNextDocument);

                using Utf8JsonDocument document = parser.Parse();
                Utf8JsonElement rootElement = document.RootElement;
                System.Text.Json.Nodes.JsonNode? targetNode = rootElement.ToNode();
                System.Text.Json.Nodes.JsonNode? testNode = System.Text.Json.Nodes.JsonNode.Parse(inputs[i], null, testOption);

                Assert.True(System.Text.Json.Nodes.JsonNode.DeepEquals(testNode, targetNode));

                if (i == 0)
                {
                    Assert.Equal(Utf8JsonElementType.Object, rootElement.ElementType);

                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["name"u8]?.ElementType);
                    Assert.Equal(Utf8JsonValueType.String, rootElement["name"u8]?.ValueType);
                    Assert.Equal("Alice", rootElement["name"u8]?.GetString());

                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["age"u8]?.ElementType);
                    Assert.Equal(Utf8JsonValueType.Number, rootElement["age"u8]?.ValueType);
                    Assert.Equal(50, rootElement["age"u8]?.GetInt32());

                    Assert.Equal(Utf8JsonElementType.Array, rootElement["message"u8]?.ElementType);
                    Assert.Equal(Utf8JsonValueType.None, rootElement["message"u8]?.ValueType);

                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["message"u8]?[0].ElementType);
                    Assert.Equal(Utf8JsonValueType.String, rootElement["message"u8]?[0].ValueType);
                    Assert.Equal("one", rootElement["message"u8]?[0].GetString());

                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["message"u8]?[1].ElementType);
                    Assert.Equal(Utf8JsonValueType.Number, rootElement["message"u8]?[1].ValueType);
                    Assert.Equal(2, rootElement["message"u8]?[1].GetInt32());

                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["message"u8]?[2].ElementType);
                    Assert.Equal(Utf8JsonValueType.String, rootElement["message"u8]?[2].ValueType);
                    Assert.Equal(3, rootElement["message"u8]?[2].GetInt32());
                    Assert.Equal("3", rootElement["message"u8]?[2].GetString());
                }
                if (i == 1)
                {
                    Assert.Equal(Utf8JsonElementType.Scalar, rootElement["name"u8]?.ElementType);
                    Assert.Equal(Utf8JsonValueType.String, rootElement["name"u8]?.ValueType);
                    Assert.Equal("Jennie", rootElement["name"u8]?.GetString());
                    Assert.Equal(35, rootElement["age"u8]?.GetInt32());
                    Assert.Equal("おはよう", rootElement["message"u8]?.GetString());
                }
            }

            Assert.False(parser.HasNextDocument);
        }
    }
}

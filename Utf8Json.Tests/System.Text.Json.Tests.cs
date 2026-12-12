namespace Utf8Json.Tests.Sample
{
    using System.Text;
    using System.Text.Json;
    using YuuSaku.Text;

    public class SystemTextJsonTests
    {
        #region Large JSON (>4GB)

        /// <summary>
        /// Test: Parsing JSON with large array exceeding 4GB total size.
        /// テスト：合計サイズが 4GB を超える大きな配列を持つ JSON の解析。
        /// </summary>
        [Fact]
        public void Parse_LargeJson_Over1GB_LargeArray_ParsesSuccessfully()
        {
            // Arrange: Create a JSON with a large array (>4GB)
            var largeArraySize = (1L * 1024 * 1024 * 1024) + (512 * 1024 * 1024); // 1.5GB
            var chunkSize = 1024 * 1024; // 1MB chunks

            var builder = new Utf8StringBuilder();

            // Start JSON array
            builder.Append(" {\"array\" : ["u8.ToArray());

            // Append large content in chunks
            var arrayCount = 0;
            var chunk = new byte[chunkSize];
            for (long i = 0; i < largeArraySize; i += chunkSize)
            {
                var remaining = largeArraySize - i;
                var currentChunkSize = Math.Min(chunkSize, remaining);
                var bytesWriten = 0;

                // Fill chunk with pattern
                for (int j = 0; j < currentChunkSize - 10; j += 9)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        chunk[j + k] = (byte)('0' + ((k + 1) % 10)); // Cycle through 0-9
                        bytesWriten++;
                    }
                    chunk[j + 8] = (byte)',';
                    bytesWriten++;
                    arrayCount++;
                }

                builder.Append(new Utf8StringMemory(chunk, 0, bytesWriten));
            }

            // Close JSON array
            builder.Append("],"u8.ToArray());
            builder.Append(" \"value\" : 321 } "u8.ToArray());

            var sequence = builder.AsStringSequence();

            // 解析オプションの設定
            var options = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
                MaxDepth = 128
            };

            // Act & Assert: Should parse without memory issues
            using JsonDocument document = JsonDocument.Parse(sequence, options);
            var objectElement = document.RootElement;
            var arrayElement = objectElement.GetProperty("array"u8);

            // Verify array has content
            var count = 0;
            foreach (var element in arrayElement.EnumerateArray())
            {
                Assert.Equal(12345678, element.GetInt32());
                count++;
            }
            Assert.Equal(arrayCount, count);

            var valueElement = objectElement.GetProperty("value"u8);
            Assert.Equal(321, valueElement.GetInt32());

        }

        #endregion
    }
}

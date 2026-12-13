using System;
using System.Text;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;
using System.Threading.Channels;
using StdJson = System.Text.Json;

namespace YuuSaku.Text.Utf8Json
{

    public readonly partial struct Utf8JsonElement
    {
        /// <summary>
        /// Convert JSON elements to <see cref="System.Text.Json.Nodes.JsonNode"/>.<br/>
        /// JSON 要素を <see cref="System.Text.Json.Nodes.JsonNode"/> に変換する。
        /// </summary>
        /// <returns>System.Text.Json.JsonNode</returns>
        /// <param name="propertyNameCaseInsensitive">Configure `JsonNode` to perform case-insensitive comparisons of property names when searching for nodes.<br/>
        /// ノードを検索するときにプロパティの名前で大文字と小文字が区別されない比較を JsonNode に設定する。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the <see cref="Utf8JsonDocument" /> has been disposed.<br/>
        /// <see cref="Utf8JsonDocument" /> が破棄された場合にスローされます。</exception>
        public StdJson.Nodes.JsonNode? ToNode(bool propertyNameCaseInsensitive = false)
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }

            var stdoption = new StdJson.JsonReaderOptions()
            {
                CommentHandling = StdJson.JsonCommentHandling.Skip,
                AllowMultipleValues = false,
                AllowTrailingCommas = true,
                MaxDepth = int.MaxValue,
            };

            var start = _elementSequence.FirstSpan[0];

            switch (start.InternalType)
            {
                case InternalElementType.ObjectStart:
                case InternalElementType.ArrayStart:
                    {
                        var end = _elementSequence.Slice(_elementSequence.Length - 1).FirstSpan[0];
                        var reader = new StdJson.Utf8JsonReader(_document.GetJsonSequence(start.Position, end.Position - start.Position + 1), stdoption);
                        var nodes = StdJson.Nodes.JsonNode.Parse(ref reader,
                            new StdJson.Nodes.JsonNodeOptions { PropertyNameCaseInsensitive = propertyNameCaseInsensitive });
                        return nodes;
                    }
                case InternalElementType.ScalarNumber:
                case InternalElementType.ScalarString:
                case InternalElementType.ScalarTrue:
                case InternalElementType.ScalarFalse:
                case InternalElementType.ScalarNull:

                    {
                        var reader = new StdJson.Utf8JsonReader(_document.GetJsonSequence(start.Position, start.Length), stdoption);
                        var nodes = StdJson.Nodes.JsonNode.Parse(ref reader,
                            new StdJson.Nodes.JsonNodeOptions { PropertyNameCaseInsensitive = propertyNameCaseInsensitive });
                        return nodes;
                    }

                default:
                    throw new InvalidOperationException();
            }
        }
    }
}

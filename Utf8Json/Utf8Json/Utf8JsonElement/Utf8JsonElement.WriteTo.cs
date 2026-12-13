using System;
using System.Text;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using StdJson = System.Text.Json;

namespace YuuSaku.Text.Utf8Json
{
    public readonly partial struct Utf8JsonElement
    {
        /// <summary>
        /// Writes this element to the specified JSON writer asynchronously.<br/>
        /// 指定された JSON 書き込み手にこの要素を非同期に書き込みます。
        /// </summary>
        /// <param name="writer">The UTF-8 JSON writer to write to.<br/>書き込み先の UTF-8 JSON 書き込み手。</param>
        /// <returns>A task that represents the asynchronous write operation.<br/>非同期書き込み操作を表すタスク。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        public async ValueTask WriteToAsync(StdJson.Utf8JsonWriter writer)
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }

            var helper = new WriteToHelper(writer, new ByteSequenceHelper(this));

            await helper.WriteToAsync(this._elementSequence).ConfigureAwait(false);

            if (writer.BytesPending > 0)
            {
                await writer.FlushAsync().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Provides helper methods for writing JSON elements to a <see cref="StdJson.Utf8JsonWriter"/>.<br/>
        /// <see cref="StdJson.Utf8JsonWriter"/> への JSON 要素の書き込みのためのヘルパーメソッドを提供します。
        /// </summary>
        private struct WriteToHelper
        {
            public StdJson.Utf8JsonWriter _write;
            public ByteSequenceHelper _sequence;
            public Utf8StringSequence _propertyName;

            /// <summary>
            /// Initializes a new instance of the <see cref="WriteToHelper"/> struct.<br/>
            /// <see cref="WriteToHelper"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="writer">The UTF-8 JSON writer to write to.<br/>書き込み先の UTF-8 JSON 書き込み手。</param>
            /// <param name="sequence">The sequence helper for processing byte sequences.<br/>バイトシーケンスの処理に使用するシーケンスヘルパー。</param>
            public WriteToHelper(StdJson.Utf8JsonWriter writer, ByteSequenceHelper sequence)
            {
                _write = writer;
                _sequence = sequence;
                _propertyName = default;
            }

            /// <summary>
            /// Writes the specified element sequence to the JSON writer asynchronously.<br/>
            /// 指定された要素シーケンスを非同期に JSON 書き込み手に書き込みます。
            /// </summary>
            /// <param name="elementSequence">The sequence of JSON elements to write.<br/>書き込む JSON 要素のシーケンス。</param>
            /// <returns>A task that represents the asynchronous write operation.<br/>非同期書き込み操作を表すタスク。</returns>
            public async ValueTask WriteToAsync(ReadOnlySequence<Utf8JsonInternalElement> elementSequence)
            {
                ref readonly var element = ref elementSequence.FirstSpan[0];

                switch (element.InternalType)
                {
                    case InternalElementType.ObjectStart:
                        _write.WriteStartObject();
                        foreach (var (nameseq, eleSeq) in new InternalObjectEnumerator(elementSequence, _sequence))
                        {
                            ref readonly var ele = ref eleSeq.FirstSpan[0];
                            _propertyName = nameseq;
                            if (ele.InternalType
                                is (InternalElementType.ScalarNumber
                                or InternalElementType.ScalarString
                                or InternalElementType.ScalarTrue
                                or InternalElementType.ScalarFalse
                                or InternalElementType.ScalarNull))
                            {
                                ScalarAndNameWriteTo( ele);
                            }
                            else
                            {
                                PropertyNameWriteTo();
                                await WriteToAsync( eleSeq).ConfigureAwait(false);
                            }
                        }
                        _write.WriteEndObject();
                        break;

                    case InternalElementType.ArrayStart:
                        _write.WriteStartArray();
                        foreach (var eleSeq in new InternalArrayEnumerator(elementSequence))
                        {
                            ref readonly var ele = ref eleSeq.FirstSpan[0];
                            if (ele.InternalType
                                is (InternalElementType.ScalarNumber
                                or InternalElementType.ScalarString
                                or InternalElementType.ScalarTrue
                                or InternalElementType.ScalarFalse
                                or InternalElementType.ScalarNull))
                            {
                                ScalarWriteTo(ele);
                            }
                            else
                            {
                                await WriteToAsync(eleSeq).ConfigureAwait(false);
                            }
                        }
                        _write.WriteEndArray();
                        break;

                    case InternalElementType.ScalarNumber:
                    case InternalElementType.ScalarString:
                    case InternalElementType.ScalarTrue:
                    case InternalElementType.ScalarFalse:
                    case InternalElementType.ScalarNull:
                        ScalarWriteTo(element);
                        break;

                    default:
                        throw new InvalidOperationException();
                }

                if (_write.BytesPending > (1024 * 30))
                {
                    await _write.FlushAsync().ConfigureAwait(false);
                }
            }

            /// <summary>
            /// Writes the current property name to the JSON writer.<br/>
            /// 現在のプロパティ名を JSON 書き込み手に書き込みます。
            /// </summary>
            [SkipLocalsInitAttribute]
            private void PropertyNameWriteTo()
            {
                var namelen = (int)_propertyName.Length;
                using var namebuf = new AllocBytes(namelen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                var utf8txt = Common.ReadSequence(_propertyName, namebuf.Span);
                _write.WritePropertyName(utf8txt);
            }

            /// <summary>
            /// Writes the property name and scalar value to the JSON writer.<br/>
            /// プロパティ名とスカラー値を JSON 書き込み手に書き込みます。
            /// </summary>
            /// <param name="element">The JSON element containing the scalar value.<br/>スカラー値を含む JSON 要素。</param>
            [SkipLocalsInitAttribute]
            private void ScalarAndNameWriteTo(in Utf8JsonInternalElement element)
            {
                var namelen = (int)_propertyName.Length;
                using var namebuf = new AllocBytes(namelen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                var utf8txt = Common.ReadSequence(_propertyName, namebuf.Span);

                if (element.InternalType == InternalElementType.ScalarTrue)
                {
                    _write.WriteBoolean(utf8txt, true);
                }
                else if(element.InternalType == InternalElementType.ScalarFalse)
                {
                    _write.WriteBoolean(utf8txt, false);
                }
                else
                {
                    _write.WritePropertyName(utf8txt);
                    _write.WriteRawValue(_sequence.Seek(element.Position).Slice(0, element.Length), true);
                }
            }

            /// <summary>
            /// Writes a scalar value to the JSON writer.<br/>
            /// スカラー値を JSON 書き込み手に書き込みます。
            /// </summary>
            /// <param name="element">The JSON element containing the scalar value.<br/>スカラー値を含む JSON 要素。</param>
            private void ScalarWriteTo(in Utf8JsonInternalElement element)
            {

                if (element.InternalType == InternalElementType.ScalarTrue)
                {
                    _write.WriteBooleanValue(true);
                }
                else if (element.InternalType == InternalElementType.ScalarFalse)
                {
                    _write.WriteBooleanValue(false);
                }
                else
                {
                    _write.WriteRawValue(_sequence.Seek(element.Position).Slice(0, element.Length), true);
                }
            }
        }


    }
}

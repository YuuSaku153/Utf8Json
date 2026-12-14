using System;
using System.Text;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace YuuSaku.Text.Utf8Json
{
    public readonly partial struct Utf8JsonElement
    {
        /// <summary>
        /// Converts the current JSON element to its string representation.<br/>
        /// 現在の JSON 要素を文字列形式に変換します。
        /// </summary>
        /// <returns>A string representation of the JSON element.<br/>JSON 要素の文字列表現。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the <see cref="Utf8JsonDocument" /> has been disposed.<br/>
        /// <see cref="Utf8JsonDocument" /> が破棄された場合にスローされます。</exception>
        public override string ToString()
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }

            var helper = new ToStringHelper(new ByteSequenceHelper(this));
            helper.WriteTo(this._elementSequence);
            return helper._builder.ToString();
        }

        /// <summary>
        /// Lightweight method for debugger display.<br/>
        /// デバッガー表示用の軽量なメソッド
        /// </summary>
        /// <returns></returns>
        private string GetDebuggerDisplay()
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }

            var helper = new ToStringHelper(new ByteSequenceHelper(this), true);
            helper.WriteTo(this._elementSequence);
            return helper._builder.ToString();
        }

        /// <summary>
        /// Represents a helper struct for converting JSON elements to string format.<br/>
        /// JSON 要素を文字列形式に変換するためのヘルパー構造体を表します。
        /// </summary>
        private struct ToStringHelper
        {
            /// <summary>
            /// The StringBuilder used to construct the output string.<br/>
            /// 出力文字列を構築するために使用される StringBuilder。
            /// </summary>
            internal readonly StringBuilder _builder;
            /// <summary>
            /// The helper for accessing byte sequences in the JSON document.<br/>
            /// JSON ドキュメント内のバイトシーケンスにアクセスするためのヘルパー。
            /// </summary>
            private ByteSequenceHelper _sequence;
            /// <summary>
            /// The current property name being processed.<br/>
            /// 現在処理中のプロパティ名。
            /// </summary>
            private Utf8StringSequence _propertyName;
            /// <summary>
            /// DebuggerDisplay
            /// </summary>
            private readonly bool _isDebuggerDisplay;

            /// <summary>
            /// Initializes a new instance of the <see cref="ToStringHelper" /> struct with the specified sequence helper.<br/>
            /// 指定されたシーケンスヘルパーを使用して、<see cref="ToStringHelper" /> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="sequence">The byte sequence helper for accessing JSON data.<br/>JSON データにアクセスするためのバイトシーケンスヘルパー。</param>
            /// <param name="isDebuggerDisplay"/>
            internal ToStringHelper(ByteSequenceHelper sequence, bool isDebuggerDisplay = false)
            {
                _builder = new(128);
                _sequence = sequence;
                _propertyName = default;
                _isDebuggerDisplay = isDebuggerDisplay;
            }

            /// <summary>
            /// Writes the JSON element sequence to the string builder.<br/>
            /// JSON 要素シーケンスを文字列ビルダーに書き込みます。
            /// </summary>
            /// <param name="elementSequence">The sequence of JSON elements to write.<br/>書き込む JSON 要素のシーケンス。</param>
            internal void WriteTo(ReadOnlySequence<Utf8JsonInternalElement> elementSequence)
            {
                bool flag = false;
                ref readonly var element = ref elementSequence.FirstSpan[0];

                if (_isDebuggerDisplay)
                {
                    if (_builder.Length > 1024)
                    {
                        _builder.Append(" ... (omission)");
                        return;
                    }
                }

                switch (element.InternalType)
                {
                    case InternalElementType.ObjectStart:
                        _builder.Append('{');
                        flag = false;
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
                                _builder.Append(':');
                                WriteTo(eleSeq);
                            }
                            _builder.Append(',');
                            flag = true;
                        }
                        if (flag)
                        {
                            _builder.Remove(_builder.Length - 1, 1);
                        }
                        _builder.Append('}');
                        break;

                    case InternalElementType.ArrayStart:
                        _builder.Append('[');
                        flag = false;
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
                                WriteTo(eleSeq);
                            }
                            _builder.Append(',');
                            flag = true;
                        }
                        if (flag)
                        {
                            _builder.Remove(_builder.Length - 1, 1);
                        }
                        _builder.Append(']');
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
            }

            /// <summary>
            /// Writes the current property name to the string builder.<br/>
            /// 現在のプロパティ名を文字列ビルダーに書き込みます。
            /// </summary>
            [SkipLocalsInitAttribute]
            private void PropertyNameWriteTo()
            {
                var namelen = (int)_propertyName.Length;
                using var namebuf = new AllocBytes(namelen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                var utf8txt = Common.ReadSequence(_propertyName, namebuf.Span);
                _builder.Append('"');
                _builder.Append(Encoding.UTF8.GetString(utf8txt));
                _builder.Append('"');
            }

            /// <summary>
            /// Writes the property name and its scalar value to the string builder.<br/>
            /// プロパティ名とそのスカラー値を文字列ビルダーに書き込みます。
            /// </summary>
            /// <param name="element">The JSON element containing the scalar value.<br/>スカラー値を含む JSON 要素。</param>
            [SkipLocalsInitAttribute]
            private void ScalarAndNameWriteTo(in Utf8JsonInternalElement element)
            {
                var namelen = (int)_propertyName.Length;
                using var namebuf = new AllocBytes(namelen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                var utf8txt = Common.ReadSequence(_propertyName, namebuf.Span);

                _builder.Append('"');
                _builder.Append(Encoding.UTF8.GetString(utf8txt));
                _builder.Append('"');
                _builder.Append(':');
                _builder.Append(_sequence.Seek(element.Position).Slice(0, element.Length).ToString());
            }

            /// <summary>
            /// Writes the scalar value to the string builder.<br/>
            /// スカラー値を文字列ビルダーに書き込みます。
            /// </summary>
            /// <param name="element">The JSON element containing the scalar value.<br/>スカラー値を含む JSON 要素。</param>
            private void ScalarWriteTo(in Utf8JsonInternalElement element)
            {
                _builder.Append(_sequence.Seek(element.Position).Slice(0, element.Length).ToString());
            }
        }

    }
}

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
        /// Gets the value of this element as a Boolean.<br/>
        /// この要素の値を Boolean として取得します。
        /// </summary>
        /// <returns>The boolean value of this element.<br/>この要素のブール値。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Boolean.<br/>値の種類が Boolean でない場合にスローされます。</exception>
        public bool GetBoolean()
        {
            if (_document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                switch (_element.InternalType)
                {
                    case InternalElementType.ScalarTrue:
                        return true;
                    case InternalElementType.ScalarFalse:
                        return false;
                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Gets the value of this element as a Byte.<br/>
        /// この要素の値を Byte として取得します。
        /// </summary>
        /// <returns>The byte value of this element.<br/>この要素のバイト値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a byte.<br/>値をバイトとして解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public byte GetByte()
        {
            if (TryGetByte(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a byte array decoded from Base64.<br/>
        /// この要素の値を Base64 からデコードされたバイト配列として取得します。
        /// </summary>
        /// <returns>The decoded byte array.<br/>デコードされたバイト配列。</returns>
        /// <exception cref="FormatException">Thrown when the Base64 text is invalid.<br/>Base64 テキストが無効の場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public Memory<byte> GetBytesFromBase64()
        {
            if (TryGetBytesFromBase64(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException("base64 text is invalid");
            }
        }

        /// <summary>
        /// Gets the value of this element as a DateTime.<br/>
        /// この要素の値を DateTime として取得します。
        /// </summary>
        /// <returns>The date and time value of this element.<br/>この要素の日時値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a DateTime.<br/>値を DateTime として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public DateTime GetDateTime()
        {
            if (TryGetDateTime(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a DateTimeOffset.<br/>
        /// この要素の値を DateTimeOffset として取得します。
        /// </summary>
        /// <returns>The date and time offset value of this element.<br/>この要素の日時オフセット値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a DateTimeOffset.<br/>値を DateTimeOffset として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public DateTimeOffset GetDateTimeOffset()
        {
            if (TryGetDateTimeOffset(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a decimal.<br/>
        /// この要素の値を decimal として取得します。
        /// </summary>
        /// <returns>The decimal value of this element.<br/>この要素の decimal 値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a decimal.<br/>値を decimal として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public decimal GetDecimal()
        {
            if (TryGetDecimal(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a double.<br/>
        /// この要素の値を double として取得します。
        /// </summary>
        /// <returns>The double value of this element.<br/>この要素の double 値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a double.<br/>値を double として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public double GetDouble()
        {
            if (TryGetDouble(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a Guid.<br/>
        /// この要素の値を Guid として取得します。
        /// </summary>
        /// <returns>The Guid value of this element.<br/>この要素の Guid 値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a Guid.<br/>値を Guid として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public Guid GetGuid()
        {
            if (TryGetGuid(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 16-bit integer.<br/>
        /// この要素の値を 16 ビット整数として取得します。
        /// </summary>
        /// <returns>The 16-bit integer value of this element.<br/>この要素の 16 ビット整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 16-bit integer.<br/>値を 16 ビット整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public short GetInt16()
        {
            if (TryGetInt16(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 32-bit integer.<br/>
        /// この要素の値を 32 ビット整数として取得します。
        /// </summary>
        /// <returns>The 32-bit integer value of this element.<br/>この要素の 32 ビット整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 32-bit integer.<br/>値を 32 ビット整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public int GetInt32()
        {
            if (TryGetInt32(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 64-bit integer.<br/>
        /// この要素の値を 64 ビット整数として取得します。
        /// </summary>
        /// <returns>The 64-bit integer value of this element.<br/>この要素の 64 ビット整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 64-bit integer.<br/>値を 64 ビット整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public long GetInt64()
        {
            if (TryGetInt64(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 128-bit integer.<br/>
        /// この要素の値を 128 ビット整数として取得します。
        /// </summary>
        /// <returns>The 128-bit integer value of this element.<br/>この要素の 128 ビット整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 128-bit integer.<br/>値を 128 ビット整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public Int128 GetInt128()
        {
            if (TryGetInt128(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as an 8-bit signed integer.<br/>
        /// この要素の値を 8 ビット符号付き整数として取得します。
        /// </summary>
        /// <returns>The 8-bit signed integer value of this element.<br/>この要素の 8 ビット符号付き整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as an 8-bit signed integer.<br/>値を 8 ビット符号付き整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public sbyte GetSByte()
        {
            if (TryGetSByte(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }


        /// <summary>
        /// Gets the value of this element as a single-precision floating-point number.<br/>
        /// この要素の値を単精度浮動小数点数として取得します。
        /// </summary>
        /// <returns>The single-precision floating-point value of this element.<br/>この要素の単精度浮動小数点数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a single-precision floating-point number.<br/>値を単精度浮動小数点数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public float GetSingle()
        {
            if (TryGetSingle(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a string.<br/>
        /// この要素の値を文字列として取得します。
        /// </summary>
        /// <returns>The string value of this element.<br/>この要素の文字列値。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public string GetString()
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (element.ValueType != Utf8JsonValueType.String)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    var strlen = element.Length - 2;
                    var sequence = document.GetJsonSequence(element.Position + 1, strlen);
                    using var strbuf = new AllocBytes(strlen, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                    var utf8txt = Common.Unescape(sequence, strbuf.Span);
                    return Encoding.UTF8.GetString(utf8txt);
                }
            }
        }

        /// <summary>
        /// Gets the raw text value of this element.<br/>
        /// この要素の生テキスト値を取得します。
        /// </summary>
        /// <returns>The raw text value of this element.<br/>この要素の生テキスト値。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public string GetRawText()
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                var start = _elementSequence.FirstSpan[0];

                switch (start.InternalType)
                {
                    case InternalElementType.ObjectStart:
                    case InternalElementType.ArrayStart:
                        {
                            var end = _elementSequence.Slice(_elementSequence.Length - 1).FirstSpan[0];
                            var sequence = document.GetJsonSequence(start.Position, end.Position - start.Position + 1);
                            using var strbuf = new AllocBytes(checked((int)sequence.Length), stackalloc byte[AllocBytes.BytesStackAllocLength]);
                            var utf8txt = Common.ReadSequence(sequence, strbuf.Span);
                            return Encoding.UTF8.GetString(utf8txt);
                        }
                    case InternalElementType.ScalarNumber:
                    case InternalElementType.ScalarString:
                    case InternalElementType.ScalarTrue:
                    case InternalElementType.ScalarFalse:
                    case InternalElementType.ScalarNull:
                        {
                            var sequence = document.GetJsonSequence(start.Position, start.Length);
                            using var strbuf = new AllocBytes(start.Length, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                            var utf8txt = Common.ReadSequence(sequence, strbuf.Span);
                            return Encoding.UTF8.GetString(utf8txt);
                        }

                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Gets the value of this element as a 16-bit unsigned integer.<br/>
        /// この要素の値を 16 ビット符号なし整数として取得します。
        /// </summary>
        /// <returns>The 16-bit unsigned integer value of this element.<br/>この要素の 16 ビット符号なし整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 16-bit unsigned integer.<br/>値を 16 ビット符号なし整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public ushort GetUInt16()
        {
            if (TryGetUInt16(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }
        /// <summary>
        /// Gets the value of this element as a 32-bit unsigned integer.<br/>
        /// この要素の値を 32 ビット符号なし整数として取得します。
        /// </summary>
        /// <returns>The 32-bit unsigned integer value of this element.<br/>この要素の 32 ビット符号なし整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 32-bit unsigned integer.<br/>値を 32 ビット符号なし整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public uint GetUInt32()
        {
            if (TryGetUInt32(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 64-bit unsigned integer.<br/>
        /// この要素の値を 64 ビット符号なし整数として取得します。
        /// </summary>
        /// <returns>The 64-bit unsigned integer value of this element.<br/>この要素の 64 ビット符号なし整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 64-bit unsigned integer.<br/>値を 64 ビット符号なし整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public ulong GetUInt64()
        {
            if (TryGetUInt64(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }

        /// <summary>
        /// Gets the value of this element as a 128-bit unsigned integer.<br/>
        /// この要素の値を 128 ビット符号なし整数として取得します。
        /// </summary>
        /// <returns>The 128-bit unsigned integer value of this element.<br/>この要素の 128 ビット符号なし整数値。</returns>
        /// <exception cref="FormatException">Thrown when the value cannot be parsed as a 128-bit unsigned integer.<br/>値を 128 ビット符号なし整数として解析できない場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the element is not an array.<br/>要素が配列でない場合にスローされます。</exception>
        public UInt128 GetUInt128()
        {
            if (TryGetUInt128(out var result))
            {
                return result;
            }
            else
            {
                throw new FormatException();
            }
        }
 
    }
}

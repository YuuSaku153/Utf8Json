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
        /// Tries to get the value of this element as a Byte.<br/>
        /// この要素の値を Byte として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the byte value if successful.<br/>このメソッドが正常に実行された場合、バイト値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a byte; otherwise, <see langword="false"/>.<br/>値をバイトに変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetByte(out byte value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return byte.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return byte.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a byte array decoded from Base64.<br/>
        /// この要素の値を Base64 からデコードされたバイト配列として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the decoded byte array if successful.<br/>このメソッドが正常に実行された場合、デコードされたバイト配列を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a byte array from Base64; otherwise, <see langword="false"/>.<br/>値を Base64 からバイト配列に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetBytesFromBase64([NotNullWhen(true)] out Memory<byte> value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (ValueType != Utf8JsonValueType.String)
            {
                throw new InvalidOperationException();
            }
            else
            {
                ref readonly var element = ref _element;
                var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);

                if (sequence.Length == 0)
                {
                    value = default;
                    return true;
                }

                int maxBytes = checked((int)((sequence.Length * 3 + 3) / 4));
                var outbuffer = new byte[maxBytes];
                var output = new Span<byte>(outbuffer);
                var outlen = 0;

                var inbuffer = (stackalloc byte[StackBufferLength]);
                var reader = new SequenceReader<byte>(sequence);
                var length = (int)Math.Min(reader.Remaining, inbuffer.Length);
                var status = OperationStatus.InvalidData;

                while (!reader.End && reader.TryCopyTo(inbuffer.Slice(0, length)))
                {
                    status = System.Buffers.Text.Base64.DecodeFromUtf8(inbuffer.Slice(0, length),
                        output, out int bytesConsumed, out int bytesWritten,
                        reader.Remaining == length);

                    if (status != OperationStatus.InvalidData)
                    {
                        outlen += bytesWritten;
                        output = output.Slice(bytesWritten);
                        reader.Advance(bytesConsumed);
                        length = (int)Math.Min(reader.Remaining, inbuffer.Length);
                    }
                    else
                    {
                        value = default;
                        return false;
                    }
                }

                if (status == OperationStatus.Done)
                {
                    value = new Memory<byte>(outbuffer, 0, outlen);
                    return true;
                }

                value = default;
                return false;
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a DateTime.<br/>
        /// この要素の値を DateTime として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the date and time value if successful.<br/>このメソッドが正常に実行された場合、日時値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a DateTime; otherwise, <see langword="false"/>.<br/>値を DateTime に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetDateTime(out DateTime value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (ValueType != Utf8JsonValueType.String)
            {
                throw new InvalidOperationException();
            }
            else
            {
                ref readonly var element = ref _element;
                var length = element.Length - 2;
                using var bytesBuffer = new AllocBytes(length, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                using var charsBuffer = new AllocChars(length, stackalloc char[AllocChars.CharsStackAllocLength]);
                var sequence = document.GetJsonSequence(element.Position + 1, length);
                var bytes = Common.ReadSequence(sequence, bytesBuffer.Span);
                var bytesWritten = Encoding.UTF8.GetChars(bytes, charsBuffer.Span);
                return DateTime.TryParse(charsBuffer.Span.Slice(0, bytesWritten), CultureInfo.InvariantCulture, out value);
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a DateTimeOffset.<br/>
        /// この要素の値を DateTimeOffset として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the date and time offset value if successful.<br/>このメソッドが正常に実行された場合、日時オフセット値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a DateTimeOffset; otherwise, <see langword="false"/>.<br/>値を DateTimeOffset に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetDateTimeOffset(out DateTimeOffset value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (ValueType != Utf8JsonValueType.String)
            {
                throw new InvalidOperationException();
            }
            else
            {
                ref readonly var element = ref _element;
                var length = element.Length - 2;
                using var bytesBuffer = new AllocBytes(length, stackalloc byte[AllocBytes.BytesStackAllocLength]);
                using var charsBuffer = new AllocChars(length, stackalloc char[AllocChars.CharsStackAllocLength]);
                var sequence = document.GetJsonSequence(element.Position + 1, length);
                var bytes = Common.ReadSequence(sequence, bytesBuffer.Span);
                var bytesWritten = Encoding.UTF8.GetChars(bytes, charsBuffer.Span);
                return DateTimeOffset.TryParse(charsBuffer.Span.Slice(0, bytesWritten), CultureInfo.InvariantCulture, out value);
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a decimal.<br/>
        /// この要素の値を decimal として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the decimal value if successful.<br/>このメソッドが正常に実行された場合、decimal 値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a decimal; otherwise, <see langword="false"/>.<br/>値を decimal に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetDecimal(out decimal value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return decimal.TryParse(buffer, style, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return decimal.TryParse(buffer, style, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a double.<br/>
        /// この要素の値を double として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the double value if successful.<br/>このメソッドが正常に実行された場合、double 値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a double; otherwise, <see langword="false"/>.<br/>値を double に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetDouble(out double value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return double.TryParse(buffer, style, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return double.TryParse(buffer, style, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a Guid.<br/>
        /// この要素の値を Guid として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the Guid value if successful.<br/>このメソッドが正常に実行された場合、Guid 値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a Guid; otherwise, <see langword="false"/>.<br/>値を Guid に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not String.<br/>値の種類が String でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetGuid(out Guid value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else if (ValueType != Utf8JsonValueType.String)
            {
                throw new InvalidOperationException();
            }
            else
            {
                ref readonly var element = ref _element;
                var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                return Guid.TryParse(buffer, out value);
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 16-bit integer.<br/>
        /// この要素の値を 16 ビット整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 16-bit integer value if successful.<br/>このメソッドが正常に実行された場合、16 ビット整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 16-bit integer; otherwise, <see langword="false"/>.<br/>値を 16 ビット整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetInt16(out short value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return short.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return short.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 32-bit integer.<br/>
        /// この要素の値を 32 ビット整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 32-bit integer value if successful.<br/>このメソッドが正常に実行された場合、32 ビット整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 32-bit integer; otherwise, <see langword="false"/>.<br/>値を 32 ビット整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetInt32(out int value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return int.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return int.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 64-bit integer.<br/>
        /// この要素の値を 64 ビット整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 64-bit integer value if successful.<br/>このメソッドが正常に実行された場合、64 ビット整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 64-bit integer; otherwise, <see langword="false"/>.<br/>値を 64 ビット整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetInt64(out long value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return long.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return long.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 128-bit integer.<br/>
        /// この要素の値を 128 ビット整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 128-bit integer value if successful.<br/>このメソッドが正常に実行された場合、128 ビット整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 128-bit integer; otherwise, <see langword="false"/>.<br/>値を 128 ビット整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetInt128(out Int128 value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return Int128.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return Int128.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as an 8-bit signed integer.<br/>
        /// この要素の値を 8 ビット符号付き整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 8-bit signed integer value if successful.<br/>このメソッドが正常に実行された場合、8 ビット符号付き整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to an 8-bit signed integer; otherwise, <see langword="false"/>.<br/>値を 8 ビット符号付き整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetSByte(out sbyte value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return sbyte.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return sbyte.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a single-precision floating-point number.<br/>
        /// この要素の値を単精度浮動小数点数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the single-precision floating-point value if successful.<br/>このメソッドが正常に実行された場合、単精度浮動小数点数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a single-precision floating-point number; otherwise, <see langword="false"/>.<br/>値を単精度浮動小数点数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetSingle(out float value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return float.TryParse(buffer, style, CultureInfo.InvariantCulture, out value) && float.IsFinite(value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    return float.TryParse(buffer, style, CultureInfo.InvariantCulture, out value) && float.IsFinite(value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 16-bit unsigned integer.<br/>
        /// この要素の値を 16 ビット符号なし整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 16-bit unsigned integer value if successful.<br/>このメソッドが正常に実行された場合、16 ビット符号なし整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 16-bit unsigned integer; otherwise, <see langword="false"/>.<br/>値を 16 ビット符号なし整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetUInt16(out ushort value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return ushort.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return ushort.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 32-bit unsigned integer.<br/>
        /// この要素の値を 32 ビット符号なし整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 32-bit unsigned integer value if successful.<br/>このメソッドが正常に実行された場合、32 ビット符号なし整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 32-bit unsigned integer; otherwise, <see langword="false"/>.<br/>値を 32 ビット符号なし整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetUInt32(out uint value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return uint.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return uint.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 64-bit unsigned integer.<br/>
        /// この要素の値を 64 ビット符号なし整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 64-bit unsigned integer value if successful.<br/>このメソッドが正常に実行された場合、64 ビット符号なし整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 64-bit unsigned integer; otherwise, <see langword="false"/>.<br/>値を 64 ビット符号なし整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetUInt64(out ulong value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return ulong.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return ulong.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

        /// <summary>
        /// Tries to get the value of this element as a 128-bit unsigned integer.<br/>
        /// この要素の値を 128 ビット符号なし整数として取得しようとします。
        /// </summary>
        /// <param name="value">When this method returns, contains the 128-bit unsigned integer value if successful.<br/>このメソッドが正常に実行された場合、128 ビット符号なし整数値を格納します。</param>
        /// <returns><see langword="true"/> if the value can be converted to a 128-bit unsigned integer; otherwise, <see langword="false"/>.<br/>値を 128 ビット符号なし整数に変換できる場合は <see langword="true"/>、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the document is disposed.<br/>ドキュメントが破棄された場合にスローされます。</exception>
        /// <exception cref="InvalidOperationException">Thrown when the value kind is not Number.<br/>値の種類が Number でない場合にスローされます。</exception>
        [SkipLocalsInitAttribute]
        public bool TryGetUInt128(out UInt128 value)
        {
            var document = _document;
            if (document.IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Utf8JsonDocument));
            }
            else
            {
                ref readonly var element = ref _element;

                if (document.AllowReadingFromString && element.ValueType == Utf8JsonValueType.String)
                {
                    var sequence = document.GetJsonSequence(element.Position + 1, element.Length - 2);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return UInt128.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else if (element.ValueType == Utf8JsonValueType.Number)
                {
                    var sequence = document.GetJsonSequence(element.Position, element.Length);
                    var buffer = Common.ReadSequence(sequence, (stackalloc byte[StackBufferLength]));
                    return UInt128.TryParse(buffer, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
        }

    }
}

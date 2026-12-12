using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    internal static class Common
    {
        internal static byte[] ToBytesArray(Utf8StringSequence src)
        {
            var buffer = new byte[src.Length];
            var reader = new SequenceReader<byte>(src);
            if (reader.TryCopyTo(buffer))
            {
                return buffer;
            }
            throw new InvalidOperationException();
        }

        internal static Span<byte> ReadSequence(Utf8StringSequence src, Span<byte> dest)
        {
            var bytesWritten = (int)src.Length;
            dest = dest.Slice(0, bytesWritten);
            var reader = new SequenceReader<byte>(src);
            if (reader.TryCopyTo(dest))
            {
                return dest;
            }
            throw new InvalidOperationException();
        }

        internal static Span<byte> Unescape(Utf8StringSequence src, Span<byte> dest)
        {
            var save = dest;
            int bytesWritten = 0;

            if (src.Length > dest.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(dest));
            }

            var buffer = (stackalloc byte[4]);
            var reader = new SequenceReader<byte>(src);
            long startConsumed = reader.Consumed;

            // エスケープ の手前までのデータを取得し、ポジションは エスケープ の次に進める
            // extractedData には エスケープ手前まで が入る（エスケープ は含まれない）
            while (reader.TryReadTo(out ReadOnlySequence<byte> extractedData, (byte)'\\', advancePastDelimiter: true))
            {
                int w = 0;
                int advancedBytes = (int)(reader.Consumed - startConsumed - 1);

                // エスケープ手前までをコピー
                extractedData.CopyTo(dest);
                dest = dest.Slice(advancedBytes);
                bytesWritten += advancedBytes;

                // エスケープの次の文字を取得
                if (!reader.TryRead(out byte c))
                {
                    throw new FormatException("Trailing backslash is incomplete");
                }

                // エスケープの次の文字を判定
                switch ((char)c)
                {
                    case '"': dest[w++] = (byte)'"'; break;
                    case '\\': dest[w++] = (byte)'\\'; break;
                    case '/': dest[w++] = (byte)'/'; break;
                    case 'b': dest[w++] = (byte)'\b'; break;
                    case 'f': dest[w++] = (byte)'\f'; break;
                    case 'n': dest[w++] = (byte)'\n'; break;
                    case 'r': dest[w++] = (byte)'\r'; break;
                    case 't': dest[w++] = (byte)'\t'; break;
                    case 'u':

                        for (int i = 0; i < buffer.Length; i++)
                        {
                            if (!reader.TryRead(out buffer[i]))
                            {
                                throw new FormatException("Insufficient digits for \\u");
                            }
                        }

                        if (!ushort.TryParse(buffer, System.Globalization.NumberStyles.AllowHexSpecifier, null, out ushort code))
                        {
                            throw new FormatException("\\u is not a hexadecimal number");
                        }

                        Rune rune;
                        if (char.IsHighSurrogate((char)code))
                        {
                            if ((reader.TryPeek(0, out c) && c == '\\')
                             && (reader.TryPeek(1, out c) && c == 'u'))
                            {
                                reader.TryRead(out c);
                                reader.TryRead(out c);

                                for (int i = 0; i < buffer.Length; i++)
                                {
                                    if (!reader.TryRead(out buffer[i]))
                                    {
                                        throw new FormatException("Insufficient digits for \\u");
                                    }
                                }

                                if (!ushort.TryParse(buffer, System.Globalization.NumberStyles.AllowHexSpecifier, null, out ushort low))
                                {
                                    throw new FormatException("\\u is not a hexadecimal number");
                                }

                                rune = new Rune((char)code, (char)low);
                            }
                            else
                            {
                                rune = new Rune(code);
                            }
                        }
                        else if (char.IsLowSurrogate((char)code))
                        {
                            rune = new Rune(code);
                        }
                        else
                        {
                            rune = new Rune(code); // BMP の通常文字
                        }

                        w += rune.EncodeToUtf8(dest.Slice(w));

                        break;

                    default:
                        dest[w++] = c;
                        //throw new FormatException($"Invalid escape sequence: \\{(char)c}");
                        break;
                }

                if (w > 0)
                {
                    dest = dest.Slice(w);
                    bytesWritten += w;
                }

                startConsumed = reader.Consumed;
            }

            if (reader.TryCopyTo(dest.Slice(0, (int)(reader.Length - reader.Consumed))))
            {
                reader.Advance(reader.Length - reader.Consumed);
                int advancedBytes = (int)(reader.Consumed - startConsumed);
                bytesWritten += advancedBytes;
            }

            if (!reader.End)
            {
                throw new InvalidOperationException();
            }

            return save.Slice(0, bytesWritten);
        }
    }
}

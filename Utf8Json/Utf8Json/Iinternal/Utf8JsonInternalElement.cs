using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text.Utf8Json
{
    /// <summary>
    /// Represents an internal JSON element for efficient UTF-8 JSON processing.<br/>
    /// 効率的な UTF-8 JSON 処理のための内部 JSON 要素を表します。
    /// </summary>
    internal struct Utf8JsonInternalElement() : IEquatable<Utf8JsonInternalElement>
    {
        [InlineArray(6)]
        private struct FixedBuffer6
        {
            private byte _element0;
        }

        [InlineArray(4)]
        private struct FixedBuffer4
        {
            private byte _element0;
        }

        private FixedBuffer6 _position;
        private FixedBuffer4 _length;


        /// <summary>
        /// Gets or sets the element internal type.<br/>
        /// 内部要素タイプを取得または設定します。
        /// </summary>
        public InternalElementType InternalType
        {
            get => (InternalElementType)(_position[5] & 0x0F);
            set => _position[5] = (byte)((_position[5] & 0xF0) | ((byte)value & 0x0F));
        }

        /// <summary>
        /// Gets or sets the element type.<br/>
        /// 要素タイプを取得または設定します。
        /// </summary>
        public Utf8JsonElementType ElementType
        {
            get => InternalType switch
            {
                InternalElementType.ObjectStart => Utf8JsonElementType.Object,
                InternalElementType.ArrayStart => Utf8JsonElementType.Array,
                InternalElementType.ScalarNumber => Utf8JsonElementType.Scalar,
                InternalElementType.ScalarString => Utf8JsonElementType.Scalar,
                InternalElementType.ScalarTrue => Utf8JsonElementType.Scalar,
                InternalElementType.ScalarFalse => Utf8JsonElementType.Scalar,
                InternalElementType.ScalarNull => Utf8JsonElementType.Scalar,
                _ => Utf8JsonElementType.None,
            };
        }

        /// <summary>
        /// Gets or sets the value type indicating the JSON value type.<br/>
        /// JSON 値タイプを示す値の型を取得または設定します。
        /// </summary>
        public Utf8JsonValueType ValueType
        {
            get => InternalType switch
            {
                InternalElementType.ScalarNumber => Utf8JsonValueType.Number,
                InternalElementType.ScalarString => Utf8JsonValueType.String,
                InternalElementType.ScalarTrue => Utf8JsonValueType.Boolean,
                InternalElementType.ScalarFalse => Utf8JsonValueType.Boolean,
                InternalElementType.ScalarNull => Utf8JsonValueType.Null,
                _ => Utf8JsonValueType.None,
            };
        }

        /// <summary>
        /// Gets or sets the position in the JSON document.<br/>
        /// JSON ドキュメント内の位置を取得または設定します。
        /// </summary>
        /// <exception cref="IndexOutOfRangeException">Thrown when the position value is out of valid range (0 to 0xFFFFFFFFFFFF).<br/>
        /// 位置値が有効な範囲 (0 から 0xFFFFFFFFFFFF) を外れた場合に発生します。</exception>
        public long Position
        {
            get
            {
                return ((long)BinaryPrimitives.ReadUInt32LittleEndian(_position) << 12) + ((long)_position[4] << 4) + (_position[5] >> 4);
            }
            set
            {
                if (0 <= value && value <= 0xFFFFFFFFFFF)
                {
                    BinaryPrimitives.WriteUInt32LittleEndian(_position, (uint)((ulong)value >> 12));
                    _position[4] = (byte)((ulong)value >> 4);
                    _position[5] = (byte)(((uint)value << 4) | (uint)(_position[5] & 0x0F));
                }
                else
                {
                    throw new IndexOutOfRangeException();
                }
            }
        }

        /// <summary>
        /// Gets or sets the length of the JSON element.<br/>
        /// JSON 要素の長さを取得または設定します。
        /// </summary>
        public int Length
        {
            get
            {
                return BinaryPrimitives.ReadInt32LittleEndian(_length);
            }
            set
            {
                BinaryPrimitives.WriteInt32LittleEndian(_length, value);
            }
        }

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8JsonInternalElement"/>.<br/>
        /// このインスタンスが別の <see cref="Utf8JsonInternalElement"/> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The other <see cref="Utf8JsonInternalElement"/> to compare.<br/>
        /// 比較する他の <see cref="Utf8JsonInternalElement"/>。</param>
        /// <returns>true if the objects are equal; otherwise, false.<br/>
        /// オブジェクトが等しい場合は true。それ以外の場合は false。</returns>
        public bool Equals(Utf8JsonInternalElement other)
        {
            return this.Position == other.Position
                && this.InternalType == other.InternalType;
        }
    }

}

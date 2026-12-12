using System;
using System.Buffers;
using System.Collections.Generic;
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
        internal InternalElementType InternalType = InternalElementType.None;
        private byte _flags = 0;
        private ushort _positionHi;
        private uint _positionLo;
        private int _length;

        /// <summary>
        /// Gets or sets the internal element type.<br/>
        /// 内部要素タイプを取得または設定します。
        /// </summary>
        public Utf8JsonElementType ElementType
        {
            get
            {
                return (Utf8JsonElementType)(_flags & 0b00000111);
            }
            set
            {
                _flags = (byte)((_flags & ~0b00000111) | (byte)value);
            }
        }

        /// <summary>
        /// Gets or sets the value type indicating the JSON value type.<br/>
        /// JSON 値タイプを示す値の型を取得または設定します。
        /// </summary>
        public Utf8JsonValueType ValueType
        {
            get
            {
                return (Utf8JsonValueType)((_flags & 0b01111000) >> 3);
            }
            set
            {
                _flags = (byte)((_flags & ~0b01111000) | ((byte)value << 3));
            }
        }

        /// <summary>
        /// Gets or sets the boolean value flag stored in the flags.<br/>
        /// フラグに格納されたブール値フラグを取得または設定します。
        /// </summary>
        public bool ValueOfBoolean
        {
            get
            {
                return (_flags & 0b10000000) != 0 ? true : false;
            }
            set
            {
                _flags = (byte)((_flags & ~0b10000000) | ((value ? 1 : 0) << 7));
            }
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
                return ((long)_positionHi << 32) + _positionLo;
            }
            set
            {
                if (0 <= value && value <= 0xFFFFFFFFFFFF)
                {
                    _positionHi = (ushort)(value >> 32);
                    _positionLo = (uint)value;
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
                return _length;
            }
            set
            {
                _length = value;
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

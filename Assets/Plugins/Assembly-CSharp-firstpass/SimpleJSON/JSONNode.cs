using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace SimpleJSON
{
	public abstract class JSONNode
	{
		public struct Enumerator
		{
			private enum Type
			{
				None = 0,
				Array = 1,
				Object = 2
			}

			private Type type;

			private Dictionary<string, JSONNode>.Enumerator m_Object;

			private List<JSONNode>.Enumerator m_Array;

			public bool IsValid => false;

			public KeyValuePair<string, JSONNode> Current => default;

			public Enumerator(List<JSONNode>.Enumerator aArrayEnum)
			{
				type = Type.None;
				m_Object = default;
				m_Array = default;
			}

			public Enumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
			{
				type = Type.None;
				m_Object = default;
				m_Array = default;
			}

			public bool MoveNext()
			{
				return false;
			}
		}

		public struct ValueEnumerator
		{
			private Enumerator m_Enumerator;

			public JSONNode Current => null;

			public ValueEnumerator(List<JSONNode>.Enumerator aArrayEnum)
			{
				m_Enumerator = default;
			}

			public ValueEnumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
			{
				m_Enumerator = default;
			}

			public ValueEnumerator(Enumerator aEnumerator)
			{
				m_Enumerator = default;
			}

			public bool MoveNext()
			{
				return false;
			}

			public ValueEnumerator GetEnumerator()
			{
				return default;
			}
		}

		public struct KeyEnumerator
		{
			private Enumerator m_Enumerator;

			public string Current => null;

			public KeyEnumerator(List<JSONNode>.Enumerator aArrayEnum)
			{
				m_Enumerator = default;
			}

			public KeyEnumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
			{
				m_Enumerator = default;
			}

			public KeyEnumerator(Enumerator aEnumerator)
			{
				m_Enumerator = default;
			}

			public bool MoveNext()
			{
				return false;
			}

			public KeyEnumerator GetEnumerator()
			{
				return default;
			}
		}

		public class LinqEnumerator : IEnumerator<KeyValuePair<string, JSONNode>>, IEnumerator, IDisposable, IEnumerable<KeyValuePair<string, JSONNode>>, IEnumerable
		{
			private JSONNode m_Node;

			private Enumerator m_Enumerator;

			public KeyValuePair<string, JSONNode> Current => default;

			object IEnumerator.Current => null;

			internal LinqEnumerator(JSONNode aNode)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Dispose()
			{
			}

			public IEnumerator<KeyValuePair<string, JSONNode>> GetEnumerator()
			{
				return null;
			}

			public void Reset()
			{
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static bool forceASCII;

		public static bool longAsString;

		public static bool allowLineComments;

		[ThreadStatic]
		private static StringBuilder m_EscapeBuilder;

		public static byte Color32DefaultAlpha;

		public static float ColorDefaultAlpha;

		public static JSONContainerType VectorContainerType;

		public static JSONContainerType QuaternionContainerType;

		public static JSONContainerType RectContainerType;

		public static JSONContainerType ColorContainerType;

		public abstract JSONNodeType Tag { get; }

		public virtual JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual int Count => 0;

		public virtual bool IsNumber => false;

		public virtual bool IsString => false;

		public virtual bool IsBoolean => false;

		public virtual bool IsNull => false;

		public virtual bool IsArray => false;

		public virtual bool IsObject => false;

		public virtual bool Inline
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual IEnumerable<JSONNode> Children
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<JSONNode> DeepChildren
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<KeyValuePair<string, JSONNode>> Linq => null;

		public KeyEnumerator Keys => default;

		public ValueEnumerator Values => default;

		public virtual double AsDouble
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public virtual int AsInt
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual float AsFloat
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual bool AsBool
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual long AsLong
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public virtual ulong AsULong
		{
			get
			{
				return 0uL;
			}
			set
			{
			}
		}

		public virtual JSONArray AsArray => null;

		public virtual JSONObject AsObject => null;

		internal static StringBuilder EscapeBuilder => null;

		public virtual decimal AsDecimal
		{
			get
			{
				return 0m;
			}
			set
			{
			}
		}

		public virtual char AsChar
		{
			get
			{
				return '\0';
			}
			set
			{
			}
		}

		public virtual uint AsUInt
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public virtual byte AsByte
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual sbyte AsSByte
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual short AsShort
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual ushort AsUShort
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual DateTime AsDateTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public virtual TimeSpan AsTimeSpan
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public virtual Guid AsGuid
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public virtual byte[] AsByteArray
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual List<byte> AsByteList
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual string[] AsStringArray
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual List<string> AsStringList
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual void Add(string aKey, JSONNode aItem)
		{
		}

		public virtual void Add(JSONNode aItem)
		{
		}

		public virtual JSONNode Remove(string aKey)
		{
			return null;
		}

		public virtual JSONNode Remove(int aIndex)
		{
			return null;
		}

		public virtual JSONNode Remove(JSONNode aNode)
		{
			return null;
		}

		public virtual void Clear()
		{
		}

		public virtual JSONNode Clone()
		{
			return null;
		}

		public virtual bool HasKey(string aKey)
		{
			return false;
		}

		public virtual JSONNode GetValueOrDefault(string aKey, JSONNode aDefault)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public virtual string ToString(int aIndent)
		{
			return null;
		}

		internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode);

		public abstract Enumerator GetEnumerator();

		public static implicit operator JSONNode(string s)
		{
			return null;
		}

		public static implicit operator string(JSONNode d)
		{
			return null;
		}

		public static implicit operator JSONNode(double n)
		{
			return null;
		}

		public static implicit operator double(JSONNode d)
		{
			return 0.0;
		}

		public static implicit operator JSONNode(float n)
		{
			return null;
		}

		public static implicit operator float(JSONNode d)
		{
			return 0f;
		}

		public static implicit operator JSONNode(int n)
		{
			return null;
		}

		public static implicit operator int(JSONNode d)
		{
			return 0;
		}

		public static implicit operator JSONNode(long n)
		{
			return null;
		}

		public static implicit operator long(JSONNode d)
		{
			return 0L;
		}

		public static implicit operator JSONNode(ulong n)
		{
			return null;
		}

		public static implicit operator ulong(JSONNode d)
		{
			return 0uL;
		}

		public static implicit operator JSONNode(bool b)
		{
			return null;
		}

		public static implicit operator bool(JSONNode d)
		{
			return false;
		}

		public static implicit operator JSONNode(KeyValuePair<string, JSONNode> aKeyValue)
		{
			return null;
		}

		public static bool operator ==(JSONNode a, object b)
		{
			return false;
		}

		public static bool operator !=(JSONNode a, object b)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		internal static string Escape(string aText)
		{
			return null;
		}

		private static JSONNode ParseElement(string token, bool quoted)
		{
			return null;
		}

		public static JSONNode Parse(string aJSON)
		{
			return null;
		}

		public abstract void SerializeBinary(BinaryWriter aWriter);

		public void SaveToBinaryStream(Stream aData)
		{
		}

		public void SaveToCompressedStream(Stream aData)
		{
		}

		public void SaveToCompressedFile(string aFileName)
		{
		}

		public string SaveToCompressedBase64()
		{
			return null;
		}

		public void SaveToBinaryFile(string aFileName)
		{
		}

		public string SaveToBinaryBase64()
		{
			return null;
		}

		public static JSONNode DeserializeBinary(BinaryReader aReader)
		{
			return null;
		}

		public static JSONNode LoadFromCompressedFile(string aFileName)
		{
			return null;
		}

		public static JSONNode LoadFromCompressedStream(Stream aData)
		{
			return null;
		}

		public static JSONNode LoadFromCompressedBase64(string aBase64)
		{
			return null;
		}

		public static JSONNode LoadFromBinaryStream(Stream aData)
		{
			return null;
		}

		public static JSONNode LoadFromBinaryFile(string aFileName)
		{
			return null;
		}

		public static JSONNode LoadFromBinaryBase64(string aBase64)
		{
			return null;
		}

		public static implicit operator JSONNode(decimal aDecimal)
		{
			return null;
		}

		public static implicit operator decimal(JSONNode aNode)
		{
			return 0m;
		}

		public static implicit operator JSONNode(char aChar)
		{
			return null;
		}

		public static implicit operator char(JSONNode aNode)
		{
			return '\0';
		}

		public static implicit operator JSONNode(uint aUInt)
		{
			return null;
		}

		public static implicit operator uint(JSONNode aNode)
		{
			return 0u;
		}

		public static implicit operator JSONNode(byte aByte)
		{
			return null;
		}

		public static implicit operator byte(JSONNode aNode)
		{
			return 0;
		}

		public static implicit operator JSONNode(sbyte aSByte)
		{
			return null;
		}

		public static implicit operator sbyte(JSONNode aNode)
		{
			return 0;
		}

		public static implicit operator JSONNode(short aShort)
		{
			return null;
		}

		public static implicit operator short(JSONNode aNode)
		{
			return 0;
		}

		public static implicit operator JSONNode(ushort aUShort)
		{
			return null;
		}

		public static implicit operator ushort(JSONNode aNode)
		{
			return 0;
		}

		public static implicit operator JSONNode(DateTime aDateTime)
		{
			return null;
		}

		public static implicit operator DateTime(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator JSONNode(TimeSpan aTimeSpan)
		{
			return null;
		}

		public static implicit operator TimeSpan(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator JSONNode(Guid aGuid)
		{
			return null;
		}

		public static implicit operator Guid(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator JSONNode(byte[] aByteArray)
		{
			return null;
		}

		public static implicit operator byte[](JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(List<byte> aByteList)
		{
			return null;
		}

		public static implicit operator List<byte>(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(string[] aStringArray)
		{
			return null;
		}

		public static implicit operator string[](JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(List<string> aStringList)
		{
			return null;
		}

		public static implicit operator List<string>(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(int? aValue)
		{
			return null;
		}

		public static implicit operator int?(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(float? aValue)
		{
			return null;
		}

		public static implicit operator float?(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(double? aValue)
		{
			return null;
		}

		public static implicit operator double?(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(bool? aValue)
		{
			return null;
		}

		public static implicit operator bool?(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(long? aValue)
		{
			return null;
		}

		public static implicit operator long?(JSONNode aNode)
		{
			return null;
		}

		public static implicit operator JSONNode(short? aValue)
		{
			return null;
		}

		public static implicit operator short?(JSONNode aNode)
		{
			return null;
		}

		private static JSONNode GetContainer(JSONContainerType aType)
		{
			return null;
		}

		public static implicit operator JSONNode(Vector2 aVec)
		{
			return null;
		}

		public static implicit operator JSONNode(Vector3 aVec)
		{
			return null;
		}

		public static implicit operator JSONNode(Vector4 aVec)
		{
			return null;
		}

		public static implicit operator JSONNode(Color aCol)
		{
			return null;
		}

		public static implicit operator JSONNode(Color32 aCol)
		{
			return null;
		}

		public static implicit operator JSONNode(Quaternion aRot)
		{
			return null;
		}

		public static implicit operator JSONNode(Rect aRect)
		{
			return null;
		}

		public static implicit operator JSONNode(RectOffset aRect)
		{
			return null;
		}

		public static implicit operator Vector2(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Vector3(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Vector4(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Color(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Color32(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Quaternion(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator Rect(JSONNode aNode)
		{
			return default;
		}

		public static implicit operator RectOffset(JSONNode aNode)
		{
			return null;
		}

		public Vector2 ReadVector2(Vector2 aDefault)
		{
			return default;
		}

		public Vector2 ReadVector2(string aXName, string aYName)
		{
			return default;
		}

		public Vector2 ReadVector2()
		{
			return default;
		}

		public JSONNode WriteVector2(Vector2 aVec, string aXName = "x", string aYName = "y")
		{
			return null;
		}

		public Vector3 ReadVector3(Vector3 aDefault)
		{
			return default;
		}

		public Vector3 ReadVector3(string aXName, string aYName, string aZName)
		{
			return default;
		}

		public Vector3 ReadVector3()
		{
			return default;
		}

		public JSONNode WriteVector3(Vector3 aVec, string aXName = "x", string aYName = "y", string aZName = "z")
		{
			return null;
		}

		public Vector4 ReadVector4(Vector4 aDefault)
		{
			return default;
		}

		public Vector4 ReadVector4()
		{
			return default;
		}

		public JSONNode WriteVector4(Vector4 aVec)
		{
			return null;
		}

		public Color ReadColor(Color aDefault)
		{
			return default;
		}

		public Color ReadColor()
		{
			return default;
		}

		public JSONNode WriteColor(Color aCol)
		{
			return null;
		}

		public Color32 ReadColor32(Color32 aDefault)
		{
			return default;
		}

		public Color32 ReadColor32()
		{
			return default;
		}

		public JSONNode WriteColor32(Color32 aCol)
		{
			return null;
		}

		public Quaternion ReadQuaternion(Quaternion aDefault)
		{
			return default;
		}

		public Quaternion ReadQuaternion()
		{
			return default;
		}

		public JSONNode WriteQuaternion(Quaternion aRot)
		{
			return null;
		}

		public Rect ReadRect(Rect aDefault)
		{
			return default;
		}

		public Rect ReadRect()
		{
			return default;
		}

		public JSONNode WriteRect(Rect aRect)
		{
			return null;
		}

		public RectOffset ReadRectOffset(RectOffset aDefault)
		{
			return null;
		}

		public RectOffset ReadRectOffset()
		{
			return null;
		}

		public JSONNode WriteRectOffset(RectOffset aRect)
		{
			return null;
		}

		public Matrix4x4 ReadMatrix()
		{
			return default;
		}

		public JSONNode WriteMatrix(Matrix4x4 aMatrix)
		{
			return null;
		}
	}
}

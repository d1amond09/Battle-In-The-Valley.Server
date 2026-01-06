using System;
using System.Collections.Generic;
using System.Text;

namespace Battle_In_The_Valley.Shared.Models
{
	public class Packet : IDisposable
	{
		private List<byte> _buffer;
		private int _readPos;
		private bool _disposed = false;

		public Packet()
		{
			_buffer = new List<byte>();
			_readPos = 0;
		}

		public Packet(int id) : this()
		{
			Write(id);
		}

		public Packet(byte[] data)
		{
			_buffer = new List<byte>(data);
			_readPos = 0;
		}

		public byte[] ToArray() => _buffer.ToArray();
		public int Length() => _buffer.Count;
		public int UnreadLength() => Length() - _readPos;

		public void Reset()
		{
			_buffer.Clear();
			_readPos = 0;
		}

		public void Trim()
		{
			if (_readPos > 0)
			{
				_buffer.RemoveRange(0, _readPos);
				_readPos = 0;
			}
		}

		public void Write(byte value) => _buffer.Add(value);
		public void Write(byte[] value) => _buffer.AddRange(value);
		public void Write(int value) => _buffer.AddRange(BitConverter.GetBytes(value));
		public void Write(float value) => _buffer.AddRange(BitConverter.GetBytes(value));
		public void Write(bool value) => _buffer.AddRange(BitConverter.GetBytes(value));

		public void Wrap()
		{
			_buffer.InsertRange(0, BitConverter.GetBytes(_buffer.Count));
		}

		public void Write(string value)
		{
			Write(value.Length);
			_buffer.AddRange(Encoding.ASCII.GetBytes(value));
		}
		public void Write(NetVector3 value)
		{
			Write(value.X);
			Write(value.Y);
			Write(value.Z);
		}

		public void WriteLength()
		{
			_buffer.InsertRange(0, BitConverter.GetBytes(_buffer.Count));
		}

		public byte ReadByte(bool moveReadPos = true)
		{
			if (_buffer.Count > _readPos)
			{
				byte value = _buffer[_readPos];
				if (moveReadPos) _readPos += 1;
				return value;
			}
			throw new Exception("Could not read value of type 'byte'!");
		}

		public byte[] ReadBytes(int length, bool moveReadPos = true)
		{
			if (_buffer.Count - _readPos >= length)
			{
				byte[] value = _buffer.GetRange(_readPos, length).ToArray();
				if (moveReadPos) _readPos += length;
				return value;
			}
			throw new Exception("Could not read value of type 'byte[]'!");
		}

		public int ReadInt(bool moveReadPos = true)
		{
			if (_buffer.Count - _readPos >= 4)
			{
				int value = BitConverter.ToInt32(_buffer.ToArray(), _readPos);
				if (moveReadPos) _readPos += 4;
				return value;
			}
			throw new Exception("Could not read value of type 'int'!");
		}

		public float ReadFloat(bool moveReadPos = true)
		{
			if (_buffer.Count - _readPos >= 4)
			{
				float value = BitConverter.ToSingle(_buffer.ToArray(), _readPos);
				if (moveReadPos) _readPos += 4;
				return value;
			}
			throw new Exception("Could not read value of type 'float'!");
		}

		public bool ReadBool(bool moveReadPos = true)
		{
			if (_buffer.Count - _readPos >= 1)
			{
				bool value = BitConverter.ToBoolean(_buffer.ToArray(), _readPos);
				if (moveReadPos) _readPos += 1;
				return value;
			}
			throw new Exception("Could not read value of type 'bool'!");
		}

		public string ReadString(bool moveReadPos = true)
		{
			try
			{
				int length = ReadInt();
				string value = Encoding.ASCII.GetString(_buffer.ToArray(), _readPos, length);
				if (moveReadPos && length > 0) _readPos += length;
				return value;
			}
			catch
			{
				throw new Exception("Could not read value of type 'string'!");
			}
		}

		public NetVector3 ReadVector3(bool moveReadPos = true)
		{
			return new NetVector3(ReadFloat(moveReadPos), ReadFloat(moveReadPos), ReadFloat(moveReadPos));
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_buffer = null;
				_readPos = 0;
				_disposed = true;
			}
			GC.SuppressFinalize(this);
		}
	}
}
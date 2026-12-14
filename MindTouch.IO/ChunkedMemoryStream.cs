using System;
using System.IO;

namespace MindTouch.IO;

public class ChunkedMemoryStream : Stream
{
	public const int DefaultChunkSize = 16384;

	private long _length;

	private long _position;

	private byte[] _buffer;

	private readonly int _bufferIndex;

	private int _bufferCount;

	private byte[][] _chunks;

	private bool _closed;

	private readonly bool _fixed;

	private readonly bool _readonly;

	private readonly bool _publiclyVisible;

	public static int ChunkSize { get; set; }

	public override bool CanRead => !_closed;

	public override bool CanSeek => !_closed;

	public override bool CanWrite
	{
		get
		{
			if (!_closed)
			{
				return !_readonly;
			}
			return false;
		}
	}

	public long Capacity
	{
		get
		{
			int num = _bufferCount;
			if (_chunks != null)
			{
				num += _chunks.Length * ChunkSize;
			}
			return num;
		}
		set
		{
			if (value != Capacity)
			{
				if (_fixed)
				{
					throw new NotSupportedException("Cannot expand this ChunkedMemoryStream");
				}
				if (value < _length)
				{
					throw new ArgumentOutOfRangeException("value", $"New capacity cannot be negative or less than the current length {value} {_length}");
				}
				ConsolidateChunks(value);
			}
		}
	}

	public override long Length
	{
		get
		{
			EnsureOpen();
			return _length;
		}
	}

	public override long Position
	{
		get
		{
			EnsureOpen();
			return _position;
		}
		set
		{
			EnsureOpen();
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_position = value;
		}
	}

	static ChunkedMemoryStream()
	{
		ChunkSize = 16384;
	}

	public ChunkedMemoryStream()
		: this(0)
	{
	}

	public ChunkedMemoryStream(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		_buffer = new byte[capacity];
		_publiclyVisible = true;
	}

	public ChunkedMemoryStream(byte[] buffer)
		: this(buffer, writable: true)
	{
	}

	public ChunkedMemoryStream(byte[] buffer, bool writable)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		_buffer = buffer;
		_bufferIndex = 0;
		_bufferCount = buffer.Length;
		_length = _bufferCount;
		_fixed = true;
		_readonly = !writable;
	}

	public ChunkedMemoryStream(byte[] buffer, int index, int count)
		: this(buffer, index, count, writable: true, publiclyVisible: false)
	{
	}

	public ChunkedMemoryStream(byte[] buffer, int index, int count, bool writable)
		: this(buffer, index, count, writable, publiclyVisible: false)
	{
	}

	public ChunkedMemoryStream(byte[] buffer, int index, int count, bool writable, bool publiclyVisible)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (index < 0 || index >= buffer.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (count < 0 || index >= buffer.Length - count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		_buffer = buffer;
		_bufferIndex = index;
		_bufferCount = count;
		_length = _bufferCount - _bufferIndex;
		_fixed = true;
		_readonly = !writable;
		_publiclyVisible = publiclyVisible;
	}

	public override void Flush()
	{
		EnsureOpen();
	}

	public byte[] GetBuffer()
	{
		if (!_publiclyVisible)
		{
			throw new UnauthorizedAccessException();
		}
		if (_chunks != null)
		{
			ConsolidateChunks(Capacity);
		}
		return _buffer;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		EnsureOpen();
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count > buffer.Length - offset)
		{
			throw new ArgumentException("count exceeds remaining bytes in buffer", "count");
		}
		if (_position >= _length || count == 0)
		{
			return 0;
		}
		int chunkIndex = GetChunkIndex(_position, out var offset2);
		int result = (count = Math.Min(count, (int)(_length - _position)));
		_position += count;
		while (count > 0)
		{
			byte[] chunk = GetChunk(chunkIndex++, out var count2);
			int num = Math.Min(count2 - offset2, count);
			Array.Copy(chunk, offset2, buffer, offset, num);
			count -= num;
			offset += num;
			offset2 = 0;
		}
		return result;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		EnsureOpen();
		long num = origin switch
		{
			SeekOrigin.Begin => offset, 
			SeekOrigin.Current => _position + offset, 
			SeekOrigin.End => _length + offset, 
			_ => throw new NotImplementedException($"unknown SeekOrigin.{origin}"), 
		};
		if (num < 0)
		{
			throw new ArgumentException("final offset cannot be negative", "offset");
		}
		return _position = num;
	}

	public override void SetLength(long value)
	{
		EnsureOpen();
		if (_fixed && value > Capacity)
		{
			throw new NotSupportedException("Expanding this ChunkedMemoryStream is not supported");
		}
		if (_readonly)
		{
			throw new NotSupportedException("Cannot write to this ChunkedMemoryStream");
		}
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		EnsureCapacity(value);
		int num = GetChunkIndex(value, out var offset);
		if (_chunks != null && num < _chunks.Length)
		{
			if (offset > 0)
			{
				byte[] array = _chunks[num];
				if (array != null)
				{
					Array.Clear(array, offset, ChunkSize - offset);
				}
				num++;
			}
			for (int i = num; i < _chunks.Length; i++)
			{
				_chunks[i] = null;
			}
		}
		_length = value;
		_position = Math.Min(_position, _length);
	}

	public byte[] ToArray()
	{
		EnsureOpen();
		byte[] array = new byte[Length];
		long position = _position;
		Position = 0L;
		Read(array, 0, array.Length);
		Position = position;
		return array;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		EnsureOpen();
		if (_readonly)
		{
			throw new NotSupportedException("Stream is not writable");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count > buffer.Length - offset)
		{
			throw new ArgumentException("count exceeds remaining bytes in buffer", "count");
		}
		EnsureCapacity(_position + count);
		int chunkIndex = GetChunkIndex(_position, out var offset2);
		_position += count;
		_length = Math.Max(_length, _position);
		while (count > 0)
		{
			byte[] chunk = GetChunk(chunkIndex++, out var count2);
			int num = Math.Min(count2 - offset2, count);
			Array.Copy(buffer, offset, chunk, offset2, num);
			count -= num;
			offset += num;
			offset2 = 0;
		}
	}

	public void WriteTo(Stream stream)
	{
		long num = _length;
		int num2 = 0;
		while (num > 0)
		{
			byte[] chunk = GetChunk(num2++, out var count);
			int num3 = (int)Math.Min(num, count);
			stream.Write(chunk, 0, num3);
			num -= num3;
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				_buffer = null;
				_chunks = null;
				_closed = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private void ConsolidateChunks(long capacity)
	{
		byte[] buffer = new byte[capacity];
		long position = _position;
		Position = 0L;
		Read(buffer, 0, (int)_length);
		Position = position;
		_buffer = buffer;
		_chunks = null;
	}

	private void EnsureCapacity(long requested)
	{
		long capacity = Capacity;
		if (requested > capacity)
		{
			if (_fixed)
			{
				throw new NotSupportedException("Cannot expand this ChunkedMemoryStream");
			}
			if (requested < 256)
			{
				requested = 256L;
			}
			if (requested < capacity * 2)
			{
				requested = capacity * 2;
			}
			if (requested > ChunkSize)
			{
				requested = ChunkSize;
			}
			if (_buffer.Length != requested)
			{
				Array.Resize(ref _buffer, (int)requested);
				_bufferCount = _buffer.Length - _bufferIndex;
			}
		}
	}

	private void EnsureOpen()
	{
		if (_closed)
		{
			throw new ObjectDisposedException("stream has already been closed or disposed");
		}
	}

	private byte[] GetChunk(int index, out int count)
	{
		if (index == 0)
		{
			count = _bufferCount;
			return _buffer;
		}
		index--;
		if (_chunks == null)
		{
			int num;
			for (num = 1; num <= index; num *= 2)
			{
			}
			_chunks = new byte[num][];
		}
		else if (index >= _chunks.Length)
		{
			int num2;
			for (num2 = _chunks.Length * 2; num2 <= index; num2 *= 2)
			{
			}
			Array.Resize(ref _chunks, num2);
		}
		byte[] result = _chunks[index] ?? (_chunks[index] = new byte[ChunkSize]);
		count = ChunkSize;
		return result;
	}

	private int GetChunkIndex(long position, out int offset)
	{
		if (position < _buffer.Length - _bufferIndex)
		{
			offset = (int)position + _bufferIndex;
			return 0;
		}
		position -= _buffer.Length;
		int num = (int)(position / ChunkSize);
		offset = (int)(position % ChunkSize);
		return num + 1;
	}
}

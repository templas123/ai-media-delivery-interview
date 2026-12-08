namespace MediaDelivery.Api.Runtime;

// Presents one open media item as a Stream.
internal sealed class RuntimeMediaStream(MediaRuntime runtime, IntPtr handle) : Stream
{
    private IntPtr _handle = handle;

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override int Read(byte[] buffer, int offset, int count)
    {
        if (_handle == IntPtr.Zero)
            return 0;

        var chunk = offset == 0 ? buffer : new byte[count];
        var status = runtime.Read(_handle, chunk, out var read);
        if (status != MediaRuntime.Ok)
            throw new IOException("Media read failed");

        if (!ReferenceEquals(chunk, buffer))
            Array.Copy(chunk, 0, buffer, offset, read);
        return Math.Min(read, count);
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Read(buffer, offset, count));
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        var temp = new byte[buffer.Length];
        var read = Read(temp, 0, temp.Length);
        temp.AsSpan(0, read).CopyTo(buffer.Span);
        return ValueTask.FromResult(read);
    }

    protected override void Dispose(bool disposing)
    {
        if (_handle != IntPtr.Zero)
        {
            runtime.Close(_handle);
            _handle = IntPtr.Zero;
        }

        base.Dispose(disposing);
    }

    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

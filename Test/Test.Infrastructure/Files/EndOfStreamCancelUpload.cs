using Common.Application.Files;

namespace Test.Infrastructure.Files
{
    internal sealed class EndOfStreamCancelUpload : IUploadedFile
    {
        private readonly byte[] _bytes;
        private readonly CancellationTokenSource _source;
        public string FileName { get; }
        public long Length => _bytes.Length;
        public Stream? OpenedStream { get; private set; }

        public EndOfStreamCancelUpload(string fileName, byte[] bytes, CancellationTokenSource source)
        {
            FileName = fileName;
            _bytes = bytes;
            _source = source;
        }

        public Stream OpenReadStream() => OpenedStream = new CancelAtEndStream(_bytes, _source);

        private sealed class CancelAtEndStream : MemoryStream
        {
            private readonly CancellationTokenSource _source;
            public CancelAtEndStream(byte[] bytes, CancellationTokenSource source) : base(bytes) => _source = source;

            public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                // A producer may return EOF while cancellation races with the final read.
                if (Position == Length)
                {
                    _source.Cancel();
                    return ValueTask.FromResult(0);
                }
                return base.ReadAsync(buffer, cancellationToken);
            }
        }
    }
}

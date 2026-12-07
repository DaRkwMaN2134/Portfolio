namespace ShortUrl.Application.Interfaces
{
    public interface IBackgroundChannelTask<T>
    {
        public ValueTask ChannelWriteAsync(T task, CancellationToken cancellationToken);
        public IAsyncEnumerable<T> ChannelReadAsync();
        public bool CloseChannel();
    }
}

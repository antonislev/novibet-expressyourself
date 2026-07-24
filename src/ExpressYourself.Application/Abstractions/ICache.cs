namespace ExpressYourself.Application.Abstractions
{
    public interface ICache
    {
        bool TryGet<T>(string key, out T? Value);
        void Set<T>(string key, T value, TimeSpan? ttl = null);
        void Remove(string key);
    }
}

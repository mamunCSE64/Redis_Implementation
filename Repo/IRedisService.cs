namespace Project2.Repo
{
    public interface IRedisService
    {
        Task SetAsync(string key, string value);
        Task<string?> GetAsync(string key);
        Task RemoveAsync(string key);
    }
}

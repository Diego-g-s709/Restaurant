namespace Restaurant.Extensions
{
    using Microsoft.AspNetCore.Http;
    using System.Text.Json;

    public static class SessionExtensions
    {
        // Voor ophalen
        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }

        // Voor opslaan
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }
    }
}
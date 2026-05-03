using hw.Helper;
using System.Net.Http;

namespace Faktor.ApiLoader.Model;

public static class Extension
{
    static readonly HttpClient HttpClient = new();

    extension(string fileName)
    {
        public string UrlString => HttpClient.GetStringAsync(fileName).GetAwaiter().GetResult();

        public void JsonizeToFile<T>(T target)
            where T : class
            => fileName.ToSmbFile().String = target.Jsonize();

        public T? DejsonizeFromFile<T>()
            where T : class
            => fileName.ToSmbFile().String?.Dejsonize<T>();

        public T? DejsonizeFromUrl<T>()
            where T : class
            => fileName.UrlString.Dejsonize<T>();
    }

    extension<T>(T target)
    {
        public string Jsonize() => JsonSerializer.Serialize(target);
    }

    extension(string text)
    {
        public T Dejsonize<T>(params JsonConverter[] converters)
        {
            var options = new JsonSerializerOptions();
            foreach(var converter in converters)
                options.Converters.Add(converter);
            return JsonSerializer.Deserialize<T>(text, options)!;
        }

        public object Dejsonize(Type resultType, params JsonConverter[] converters)
        {
            var options = new JsonSerializerOptions();
            foreach(var converter in converters)
                options.Converters.Add(converter);
            return JsonSerializer.Deserialize(text, resultType, options)!;
        }
    }
}
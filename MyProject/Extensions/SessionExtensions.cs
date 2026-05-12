using Newtonsoft.Json;
using System.Text.Json;

namespace MyProject;
//core MVC 沒有如Web Form的物件方法，所以要用擴充方法來實現Session的功能，參考：SessionExtensions.cs
public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        var settings = new JsonSerializerSettings
        {
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };
        session.SetString(key, JsonConvert.SerializeObject(value, settings)); //把物件序列化成字串，存進Session
    }

    public static T? Get<T>(this ISession session, string key)
    {
        string? value = session.GetString(key);
        return value == null ? default : JsonConvert.DeserializeObject<T>(value); //反序列化成物件
    }
}

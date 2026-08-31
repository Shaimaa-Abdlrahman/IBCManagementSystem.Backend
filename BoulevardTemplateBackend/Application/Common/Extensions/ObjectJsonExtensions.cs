using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Application.Common.Models.Versioning;
using Application.Utilities;
using Newtonsoft.Json;
using SharpCompress.Writers;

namespace Application.Common.Extensions
{
    public static class ObjectJsonExtensions
    {
        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static object FromJson(this string json, Type type)
        {
            return JsonConvert.DeserializeObject(json, type);
        }
        /// <summary>
        /// Get the state of object(Generic object) by Serialize it, then Deserialize it, it is useful to get exact state of object whatever its properties has been changed 
        /// </summary>
        /// <typeparam name="T">The object Type</typeparam>
        /// <param name="input">The object to be copy</param>
        /// <returns>Copy of the object itself</returns>
        public static T DeepCopyJsonDotNet<T>(this T input)
        {
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                PreserveReferencesHandling = PreserveReferencesHandling.Objects
            };
            var serialized = Newtonsoft.Json.JsonConvert.SerializeObject(input, jsonSerializerSettings);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(serialized);
        }

        public static object? DeepGetVersionEntity(this string obj)
        {
            if (obj == "")
                return null;

            var jsonObject = System.Text.Json.JsonSerializer.Deserialize<object>(obj);

            return jsonObject;

        }
    }
}

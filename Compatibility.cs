using System;
using System.Collections.Specialized;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace System.Web
{
    public static class HttpUtility
    {
        public static string HtmlEncode(string value)
        {
            return WebUtility.HtmlEncode(value ?? string.Empty);
        }

        public static string HtmlAttributeEncode(string value)
        {
            return WebUtility.HtmlEncode(value ?? string.Empty);
        }

        public static string JavaScriptStringEncode(string value)
        {
            string json = JsonSerializer.Serialize(value ?? string.Empty);
            return json.Length >= 2 ? json.Substring(1, json.Length - 2) : string.Empty;
        }

        public static NameValueCollection ParseQueryString(string query)
        {
            NameValueCollection values = new NameValueCollection();
            if (string.IsNullOrEmpty(query))
            {
                return values;
            }

            string input = query;
            if (input.StartsWith("?", StringComparison.Ordinal))
            {
                input = input.Substring(1);
            }

            string[] pairs = input.Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string pair in pairs)
            {
                int separatorIndex = pair.IndexOf('=');
                string key = separatorIndex >= 0 ? pair.Substring(0, separatorIndex) : pair;
                string rawValue = separatorIndex >= 0 ? pair.Substring(separatorIndex + 1) : string.Empty;
                values.Add(WebUtility.UrlDecode(key), WebUtility.UrlDecode(rawValue));
            }

            return values;
        }

        public static string UrlEncode(string value)
        {
            return WebUtility.UrlEncode(value ?? string.Empty);
        }
    }
}

namespace System.Web.Script.Serialization
{
    public class JavaScriptSerializer
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = null,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public int MaxJsonLength { get; set; }

        public int RecursionLimit { get; set; }

        public T Deserialize<T>(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default(T);
            }

            return JsonSerializer.Deserialize<T>(input, _options);
        }

        public object DeserializeObject(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }

            return JsonSerializer.Deserialize<object>(input, _options);
        }

        public string Serialize(object obj)
        {
            if (obj == null)
            {
                return "null";
            }

            return JsonSerializer.Serialize(obj, _options);
        }
    }
}

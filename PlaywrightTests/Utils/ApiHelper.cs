using RestSharp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using System.Collections.Generic;

namespace PlaywrightTests.Utils
{
    public class ApiHelper
    {
        private RestClient _client;
        private RestRequest _request;
        private RestResponse _response;
        private readonly Dictionary<string, string> _headers;
        private readonly Dictionary<string, string> _queryParams;
        private readonly Dictionary<string, object> _savedValues;
        private string _requestBody;

        public ApiHelper()
        {
            _headers = new Dictionary<string, string>();
            _queryParams = new Dictionary<string, string>();
            _savedValues = new Dictionary<string, object>();
            _requestBody = string.Empty;
        }

        public void SetBaseUrl(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public void SetHeader(string key, string value)
        {
            _headers[key] = value;
        }

        public void SetQueryParam(string key, string value)
        {
            _queryParams[key] = value;
        }

        public void SetRequestBody(string body)
        {
            _requestBody = body;
        }

        public void SetRequestBodyFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Request body file not found: {filePath}");
            }
            _requestBody = File.ReadAllText(filePath);
        }

        public void SetRequestBodyFromObject(object obj)
        {
            _requestBody = JsonConvert.SerializeObject(obj, Formatting.Indented);
        }

        public async Task<RestResponse> SendRequestAsync(string method, string endpoint)
        {
            _request = new RestRequest(endpoint, GetMethod(method));

            // Add headers
            foreach (var header in _headers)
            {
                _request.AddHeader(header.Key, header.Value);
            }

            // Add query parameters
            foreach (var param in _queryParams)
            {
                _request.AddQueryParameter(param.Key, param.Value);
            }

            // Add body if present
            if (!string.IsNullOrEmpty(_requestBody))
            {
                _request.AddStringBody(_requestBody, ContentType.Json);
            }

            _response = await _client.ExecuteAsync(_request);
            return _response;
        }

        public RestResponse GetResponse() => _response;

        public int GetStatusCode() => (int)_response.StatusCode;

        public string GetResponseBody() => _response.Content ?? string.Empty;

        public JObject GetResponseBodyAsJson()
        {
            if (string.IsNullOrEmpty(_response.Content))
                return new JObject();
            
            return JObject.Parse(_response.Content);
        }

        public JArray GetResponseBodyAsJsonArray()
        {
            if (string.IsNullOrEmpty(_response.Content))
                return new JArray();
            
            return JArray.Parse(_response.Content);
        }

        public string GetResponseHeader(string headerName)
        {
            var header = _response.Headers?.FirstOrDefault(h => 
                h.Name?.Equals(headerName, StringComparison.OrdinalIgnoreCase) == true);
            return header?.Value?.ToString() ?? string.Empty;
        }

        public bool ResponseBodyContains(string text)
        {
            return GetResponseBody().Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        public bool ResponseBodyJsonPathExists(string jsonPath)
        {
            try
            {
                var json = GetResponseBodyAsJson();
                var token = json.SelectToken(jsonPath);
                return token != null;
            }
            catch
            {
                return false;
            }
        }

        public string GetResponseBodyJsonPathValue(string jsonPath)
        {
            var json = GetResponseBodyAsJson();
            var token = json.SelectToken(jsonPath);
            return token?.ToString() ?? string.Empty;
        }

        public void SaveJsonPathValue(string key, string jsonPath)
        {
            var value = GetResponseBodyJsonPathValue(jsonPath);
            _savedValues[key] = value;
        }

        public string GetSavedValue(string key)
        {
            return _savedValues.ContainsKey(key) ? _savedValues[key].ToString() ?? string.Empty : string.Empty;
        }

        public bool ValidateJsonSchema(string schemaFilePath)
        {
            if (!File.Exists(schemaFilePath))
            {
                throw new FileNotFoundException($"Schema file not found: {schemaFilePath}");
            }

            var schemaJson = File.ReadAllText(schemaFilePath);
            var schema = JSchema.Parse(schemaJson);
            var json = JObject.Parse(GetResponseBody());

            return json.IsValid(schema, out IList<string> errors);
        }

        public void ClearHeaders()
        {
            _headers.Clear();
        }

        public void ClearQueryParams()
        {
            _queryParams.Clear();
        }

        public void ClearRequestBody()
        {
            _requestBody = string.Empty;
        }

        public void ResetAll()
        {
            _headers.Clear();
            _queryParams.Clear();
            _savedValues.Clear();
            _requestBody = string.Empty;
        }

        public string ReplaceVariables(string text)
        {
            foreach (var kvp in _savedValues)
            {
                text = text.Replace($"{{{kvp.Key}}}", kvp.Value.ToString());
            }
            return text;
        }

        private Method GetMethod(string method)
        {
            return method.ToUpper() switch
            {
                "GET" => Method.Get,
                "POST" => Method.Post,
                "PUT" => Method.Put,
                "DELETE" => Method.Delete,
                "PATCH" => Method.Patch,
                "HEAD" => Method.Head,
                "OPTIONS" => Method.Options,
                _ => throw new ArgumentException($"Unsupported HTTP method: {method}")
            };
        }
    }
}


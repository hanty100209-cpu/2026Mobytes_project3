using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace _KTH._02_Scripts.Data
{
    [Serializable]
    public class SaveData
    {
        [JsonProperty]
        private Dictionary<string, JToken> dataMap = new();

        public void Set<T>(string key, T value)
        {
            dataMap[key] = JToken.FromObject(value);
        }

        public T Get<T>(string key, T defaultValue = default)
        {
            if (dataMap.TryGetValue(key, out JToken token))
                return token.ToObject<T>();

            return defaultValue;
        }

        // 데이터 존재 여부 확인
        public bool Has(string key) => dataMap.ContainsKey(key);
    }
}
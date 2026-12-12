using System;
using System.Collections.Generic;
using csiimnida.CSILib.SoundManager.RunTime;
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
            return dataMap.TryGetValue(key, out var token) ? token.ToObject<T>() : defaultValue;
        }

        public bool Has(string key) => dataMap.ContainsKey(key);

        public void Remove(string key) => dataMap.Remove(key);

        public string ToJson() => JsonConvert.SerializeObject(this);
        public static SaveData FromJson(string json) => JsonConvert.DeserializeObject<SaveData>(json);
    }
}
using Benner.CadastroApp.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;


namespace Benner.CadastroApp.Services
{
    public class JsonStorageService : IStorageService
    {
        private readonly string _basePath = "Data";

        public List<T> Load<T>(string fileName)
        {
            var path = Path.Combine(_basePath, fileName);

            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);

            if (!File.Exists(path))
            {
                File.WriteAllText(path, "[]");
                return new List<T>();
            }

            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<T>>(json);
        }

        public void Save<T>(string fileName, List<T> data)
        {
            var path = Path.Combine(_basePath, fileName);
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}

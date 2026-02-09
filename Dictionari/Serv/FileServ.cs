using System.IO;
using System.Text.Json;
using System.Collections.Generic;
namespace Dictionaries.Serv
{
    public class FileServ
    {
        private string dataFolder = "Data";
        public FileServ()
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);
        }
        private string DictPath => Path.Combine(dataFolder, "dict.json");
        public void Save(Dictionary<string, List<string>> data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(DictPath, json);
        }
        public Dictionary<string, List<string>> Load()
        {
            if (!File.Exists(DictPath))
                return new Dictionary<string, List<string>>();

            var json = File.ReadAllText(DictPath);
            return JsonSerializer.Deserialize<
                Dictionary<string, List<string>>>(json);
        }
        public void ExportWord(string word, List<string> translations)
        {
            var path = Path.Combine(dataFolder, "export.txt");
            File.AppendAllText(path,
                word + " : " +
                string.Join(", ", translations) +
                "\n");
        }
    }
}
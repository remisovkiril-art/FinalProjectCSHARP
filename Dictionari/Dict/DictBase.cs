using Dictionaries.Intf;
using System.Collections.Generic;
namespace Dictionaries.Dict
{
    public abstract class DictBase : IDict
    {
        protected Dictionary<string, List<string>> words =
            new Dictionary<string, List<string>>();
        public abstract string Name { get; }
        public void AddWord(string word, string translation)
        {
            if (!words.ContainsKey(word))
                words[word] = new List<string>();

            words[word].Add(translation);
        }
        public void ReplaceTranslation(string word, string oldValue, string newValue)
        {
            if (!words.ContainsKey(word)) return;

            int index = words[word].IndexOf(oldValue);
            if (index >= 0)
                words[word][index] = newValue;
        }
        public void RemoveWord(string word)
        {
            words.Remove(word);
        }
        public void RemoveTranslation(string word, string translation)
        {
            if (!words.ContainsKey(word)) return;

            if (words[word].Count > 1)
                words[word].Remove(translation);
        }
        public List<string> Search(string word)
        {
            return words.ContainsKey(word)
                ? words[word]
                : new List<string>();
        }
        public Dictionary<string, List<string>> GetAll()
        {
            return words;
        }
        public void SetAll(Dictionary<string, List<string>> data)
        {
            words = data;
        }
    }
}
using System.Collections.Generic;
namespace Dictionaries.Intf
{
    public interface IDict
    {
        void AddWord(string word, string translation);
        void ReplaceTranslation(string word, string oldValue, string newValue);
        void RemoveWord(string word);
        void RemoveTranslation(string word, string translation);
        List<string> Search(string word);
    }
}

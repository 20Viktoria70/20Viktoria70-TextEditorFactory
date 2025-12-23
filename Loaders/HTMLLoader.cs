using System.IO;
using System.Text.RegularExpressions;

namespace TextEditorFactory.Loaders
{
    public class HTMLLoader : ILoader
    {
        public string Load(string path)
        {
            string html = File.ReadAllText(path);
            return Regex.Replace(html, "<[^>]+>", "");
        }
    }
}

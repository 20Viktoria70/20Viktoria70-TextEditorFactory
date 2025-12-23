using System.IO;

namespace TextEditorFactory.Loaders
{
    public class TXTLoader : ILoader
    {
        public string Load(string path)
        {
            return File.ReadAllText(path);
        }
    }
}

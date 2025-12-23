using System.IO;

namespace TextEditorFactory.Savers
{
    public class HTMLSaver : ISaver
    {
        public void Save(string path, string text)
        {
            File.WriteAllText(path, text);
        }
    }
}

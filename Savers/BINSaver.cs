using System.IO;
using System.Text;

namespace TextEditorFactory.Savers
{
    public class BINSaver : ISaver
    {
        public void Save(string path, string text)
        {
            File.WriteAllBytes(path, Encoding.UTF8.GetBytes(text));
        }
    }
}

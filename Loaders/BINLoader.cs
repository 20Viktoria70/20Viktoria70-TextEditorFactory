using System.IO;
using System.Text;

namespace TextEditorFactory.Loaders
{
    public class BINLoader : ILoader
    {
        public string Load(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            return Encoding.UTF8.GetString(data);
        }
    }
}

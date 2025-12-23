using TextEditorFactory.Loaders;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Factories
{
    public class BINFactory : IFileFactory
    {
        public ILoader CreateLoader() => new BINLoader();
        public ISaver CreateSaver() => new BINSaver();
    }
}

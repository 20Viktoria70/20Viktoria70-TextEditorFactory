using TextEditorFactory.Loaders;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Factories
{
    public class HTMLFactory : IFileFactory
    {
        public ILoader CreateLoader() => new HTMLLoader();
        public ISaver CreateSaver() => new HTMLSaver();
    }
}

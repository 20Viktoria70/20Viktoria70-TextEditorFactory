using TextEditorFactory.Loaders;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Factories
{
    public class TXTFactory : IFileFactory
    {
        public ILoader CreateLoader() => new TXTLoader();
        public ISaver CreateSaver() => new TXTSaver();
    }
}

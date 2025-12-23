using TextEditorFactory.Loaders;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Factories
{
    public interface IFileFactory
    {
        ILoader CreateLoader();
        ISaver CreateSaver();
    }
}

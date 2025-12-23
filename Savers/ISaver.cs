namespace TextEditorFactory.Savers
{
    public interface ISaver
    {
        void Save(string path, string text);
    }
}

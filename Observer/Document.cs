using System.Collections.Generic;
using System.Text.RegularExpressions;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Observer
{
    public class Document
    {
        private readonly List<IObserver> observers = new();
        private readonly ISaver saver;
        private readonly string path;
        private string text = "";

        public Document(ISaver saver, string path)
        {
            this.saver = saver;
            this.path = path;
        }

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        private void Notify(string msg)
        {
            foreach (var o in observers)
                o.Update(msg);
        }

        public void AddParagraph(string paragraph)
        {
            text += paragraph + "\n";

            if (Regex.IsMatch(paragraph,
                @"https?:\/\/\S+\.(edu\.ua|net\.ua|com\.ua|in\.ua|org\.ua)"))
            {
                Notify("🌐 Виявлено інтернет-адресу з дозволеної доменної зони");
            }

            saver.Save(path, text);
            Notify("💾 Дані у файлі оновлено");
        }
    }
}

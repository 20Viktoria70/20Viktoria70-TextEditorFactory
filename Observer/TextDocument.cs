using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TextEditorFactory.Savers;

namespace TextEditorFactory.Observer
{
    public class TextDocument
    {
        private readonly List<IObserver> observers = new();
        private readonly ISaver saver;
        private readonly string path;
        private string text = "";

        public TextDocument(ISaver saver, string path)
        {
            this.saver = saver;
            this.path = path;
        }

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        private void Notify(string message)
        {
            foreach (var observer in observers)
                observer.Update(message);
        }

        public void AddParagraph(string paragraph)
        {
            text += paragraph + "\n";

            // 🔹 Виводимо весь текст
            Notify("📄 Поточний текст файлу:\n" + paragraph);

            // 🔹 Знаходимо домени з потрібних зон
            var matches = Regex.Matches(
                paragraph,
                @"https?:\/\/\S+\.(edu\.ua|net\.ua|com\.ua|in\.ua|org\.ua)|\b\S+\.(edu\.ua|net\.ua|com\.ua|in\.ua|org\.ua)\b"
            );

            if (matches.Count > 0)
            {
                Notify("🌐 Виявлені домени:");
                foreach (Match m in matches)
                {
                    Notify("   " + m.Value);
                }
            }

            // 🔹 Автозбереження
            saver.Save(path, text);
            Notify("💾 Дані у файлі оновлено");
        }
    }
}

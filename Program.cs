using System;
using System.IO;
using System.Text;
using TextEditorFactory.Factories;
using TextEditorFactory.Observer;

namespace TextEditorFactory
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files");

            string[] files =
            {
                Path.Combine(folder, "example.txt"),
                Path.Combine(folder, "example.html"),
                Path.Combine(folder, "example.bin")
            };

            Console.WriteLine("Оберіть файл:");
            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {Path.GetFileName(files[i])}");
            }

            int choice = 0;
            while (choice < 1 || choice > files.Length)
            {
                Console.Write("Ваш вибір (1-3): ");
                int.TryParse(Console.ReadLine(), out choice);
            }

            string path = files[choice - 1];

            if (!File.Exists(path))
            {
                Console.WriteLine($"❌ Файл не знайдено: {path}");
                return;
            }

            string extension = Path.GetExtension(path);

            IFileFactory factory = extension switch
            {
                ".html" => new HTMLFactory(),
                ".txt" => new TXTFactory(),
                ".bin" => new BINFactory(),
                _ => throw new Exception("Невідомий формат файлу")
            };

            var loader = factory.CreateLoader();
            var saver = factory.CreateSaver();

            string text = loader.Load(path);

            TextDocument document = new TextDocument(saver, path);
            UserNotifier notifier = new UserNotifier();
            document.Attach(notifier);

            document.AddParagraph(text);

            Console.WriteLine("✔ Файл відкрито, оброблено та збережено");
        }
    }
}

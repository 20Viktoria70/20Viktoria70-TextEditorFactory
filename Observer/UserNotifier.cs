using System;

namespace TextEditorFactory.Observer
{
    public class UserNotifier : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine(message);
        }
    }
}

using System.Windows.Forms;

namespace HotelSim
{
    // Выводит сообщения моделирования в список на форме
    public class FormLogger : ILogger
    {
        private readonly ListBox _box;

        public FormLogger(ListBox box)
        {
            _box = box;
        }

        public void Log(string message)
        {
            // сообщение может состоять из нескольких строк, добавляем каждую отдельно
            foreach (string line in message.Split('\n'))
            {
                _box.Items.Add(line.TrimEnd('\r'));
            }

            // прокрутка вниз
            _box.SelectedIndex = _box.Items.Count - 1;
        }
    }
}

using System.Runtime.InteropServices;

namespace ConsoleApp5
{
    class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        private const int WM_COPYDATA = 0x004A;
        private const int WM_USER_CHANGE_TITLE = 0x0400 + 100;
        private const int WM_USER_CUSTOM_MSG = 0x0400 + 101;
        private const uint WM_CLOSE = 0x0010;

        static void Main(string[] args)
        {
            Console.WriteLine("Управление WPF приложением\n");
            Console.Write("Введите заголовок окна: ");
            string title = Console.ReadLine();
            Console.WriteLine($"Поиск окна с заголовком: {title}");
            IntPtr hWnd = FindWindow(null, title);

            if (hWnd == IntPtr.Zero)
            {
                Console.WriteLine("Окно не найдено..");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Окно найдено! HWND: {hWnd}");
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 - Изменить заголовок окна");
            Console.WriteLine("2 - Отправить сообщение");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите новый заголовок: ");
                    string newTitle = Console.ReadLine();
                    SendCopyDataMessage(hWnd, WM_USER_CHANGE_TITLE, newTitle);
                    Console.WriteLine($"Команда на изменение заголовка на '{newTitle}' отправлена");
                    break;
                case "2":
                    Console.Write("Введите сообщение для отправки: ");
                    string customMsg = Console.ReadLine();
                    SendCopyDataMessage(hWnd, WM_USER_CUSTOM_MSG, customMsg);
                    Console.WriteLine($"Cообщение '{customMsg}' отправлено");
                    break;

                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static void SendCopyDataMessage(IntPtr hWnd, int messageType, string text)
        {
            byte[] bytes = System.Text.Encoding.Unicode.GetBytes(text);
            int size = bytes.Length;

            IntPtr pData = Marshal.AllocHGlobal(size);
            Marshal.Copy(bytes, 0, pData, size);
            COPYDATASTRUCT cds = new COPYDATASTRUCT
            {
                dwData = (IntPtr)messageType,
                cbData = size,
                lpData = pData
            };
            IntPtr pCds = Marshal.AllocHGlobal(Marshal.SizeOf(cds));
            Marshal.StructureToPtr(cds, pCds, false);
            SendMessage(hWnd, WM_COPYDATA, IntPtr.Zero, pCds);
               
        }
    }
}

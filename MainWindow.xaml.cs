using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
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
        private const int WM_CLOSE = 0x0010;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var source = PresentationSource.FromVisual(this) as HwndSource;
            source?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            switch (msg)
            {
                case WM_COPYDATA:
                    COPYDATASTRUCT cds = (COPYDATASTRUCT)Marshal.PtrToStructure(lParam, typeof(COPYDATASTRUCT));

                    string receivedData = Marshal.PtrToStringUni(cds.lpData, cds.cbData / 2);

                    if (cds.dwData.ToInt32() == WM_USER_CHANGE_TITLE)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            this.Title = receivedData;
                            CurrentTitleText.Text = receivedData;
                            LastMessageText.Text = $"Изменён заголовок на: {receivedData}";
                            StatusText.Text = $"Изменение заголовка";
                        });
                    }
                    else if (cds.dwData.ToInt32() == WM_USER_CUSTOM_MSG)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            LastMessageText.Text = $"Получено сообщение: {receivedData}";
                            StatusText.Text = $"Получено сообщение: {receivedData}";
                        });
                    }
                    handled = true;
                    break;
            }
            return IntPtr.Zero;
        }
    }
}
using System.Windows;
using System.Windows.Input;

namespace CustomWindowInterface
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Логика кнопки "Свернуть"
        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            // Устанавливаем состояние окна в Minimized (свернуто в панель задач)
            this.WindowState = WindowState.Minimized;
        }

        // Логика кнопки "Развернуть / Восстановить"
        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем текущее состояние: если развернуто -- возвращаем в норму, иначе -- разворачиваем
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
                BtnMaximize.Content = "[ ]"; // Меняем иконку на квадратик
            }
            else
            {
                this.WindowState = WindowState.Maximized;
                BtnMaximize.Content = "❐"; // Меняем иконку на два окошка
            }
        }

        // Логика кнопки Закрыть
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            // Полностью закрываем приложение
            Application.Current.Shutdown();
        }

        // Логика перетаскивания окна
        // Срабатывает при нажатии левой кнопки мыши на верхнюю панель
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Проверяем, что нажата именно левая кнопка
            if (e.ChangedButton == MouseButton.Left)
            {
                // Встроенный метод WPF, позволяющий перетаскивать окно за любой элемент
                this.DragMove();
            }
        }
    }
}
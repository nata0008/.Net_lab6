using System.Windows;

namespace lab_6._1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainFrame.Navigate(new Page1()); // відкриваємо сторінку
        }
    }
}
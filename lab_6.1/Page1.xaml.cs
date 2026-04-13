using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab_6._1
{
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double a = double.Parse(txtSide.Text);

                double area = a * a;
                double perimeter = 4 * a;

                txtArea.Text = $"S = a * a = {a} * {a} = {area}";
                txtPerimeter.Text = $"P = a * 4 = {a} * 4 = {perimeter}";
            }
            catch
            {
                MessageBox.Show("Введіть коректне число!");
            }
        }
    }
}

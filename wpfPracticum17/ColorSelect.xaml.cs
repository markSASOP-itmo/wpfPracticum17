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

namespace wpfPracticum17
{
    /// <summary>
    /// Логика взаимодействия для ColorSelect.xaml
    /// </summary>
    public partial class ColorSelect : UserControl
    {
        public ColorSelect()
        {
            InitializeComponent();
        }

        private void red_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (rect?.Fill is SolidColorBrush brush)
            {
                Color color = brush.Color;
                byte newRed = (byte)e.NewValue;
                Color newColor = Color.FromRgb(newRed, color.G, color.B);
                brush.Color = newColor;

            }
        }

        private void green_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (rect?.Fill is SolidColorBrush brush)
            {
                Color color = brush.Color;
                byte newGreen = (byte)e.NewValue;
                Color newColor = Color.FromRgb(color.R, newGreen, color.B);
                brush.Color = newColor;

            }
        }

        private void blue_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (rect?.Fill is SolidColorBrush brush)
            {
                Color color = brush.Color;
                byte newBlue = (byte)e.NewValue;
                Color newColor = Color.FromRgb(color.R, color.G, newBlue);
                brush.Color = newColor;

            }
        }
    }
}

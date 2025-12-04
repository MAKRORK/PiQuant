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

namespace Pixel_quantizer
{
    public partial class TopControlPanel : UserControl
    {
        private Window? window = null;
        public TopControlPanel()
        {
            InitializeComponent();
        }

        public void setWindow(Window w)
        {
            window = w;
        }
        public void setWithCollapseButton(bool with)
        {
            if (with)
            {
                Collapse.Visibility = Visibility.Visible;
                Collapse.IsEnabled = true;
            }
            else
            {
                Collapse.Visibility = Visibility.Collapsed;
                Collapse.IsEnabled = false;
            }
        }
        
        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border)
            {
                Border b = (Border)sender;
                if (b.Child is Viewbox)
                {
                    Viewbox vb = (Viewbox)b.Child;
                    if (vb.Child is System.Windows.Shapes.Path)
                    {
                        System.Windows.Shapes.Path pt = (System.Windows.Shapes.Path)vb.Child;
                        SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#c6cde3"));
                        pt.Stroke = sb;
                        if (pt.Fill != null)
                            pt.Fill = sb;
                        if (b == Collapse)
                        {
                            b.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#080a10"));
                        }
                        else if (b == Close)
                        {
                            b.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#db304d"));
                        }
                    }
                }
            }
        }

        private void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border)
            {
                Border b = (Border)sender;
                if (b.Child is Viewbox)
                {
                    Viewbox vb = (Viewbox)b.Child;
                    if (vb.Child is System.Windows.Shapes.Path)
                    {
                        System.Windows.Shapes.Path pt = (System.Windows.Shapes.Path)vb.Child;
                        SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#080a10"));
                        pt.Stroke = sb;
                        if (pt.Fill != null)
                            pt.Fill = sb;
                        b.Background = Brushes.Transparent;
                    }
                }
            }
        }

        private void Collapse_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (window != null)
                window.WindowState = WindowState.Minimized;
        }

        private void Close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (window != null)
            {
                if (window is ChoosePreviewWindow)
                {
                    ChoosePreviewWindow cpw = (ChoosePreviewWindow)window;
                    cpw.closed();
                }
                window.Close();
            }
        }

        private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (window != null)
                window.DragMove();
        }
    }
}

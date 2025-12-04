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
    public partial class TopSettingsPanel : UserControl
    {
        public TopSettingsPanel()
        {
            InitializeComponent();
        }
        bool sizeLinked = false;
        double aspect = 1.0;
        private bool _isInternalUpdate = false;
        MainWindow? mainWindow = null;
        SolidColorBrush linkedBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9faacf"));
        SolidColorBrush unlinkedBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#28314f"));
        SolidColorBrush hoverBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#37446e"));
        
        public void setMainWindow(MainWindow mw)
        {
            mainWindow = mw;
        }

        public void setNewSize(Size s) {
            aspect = s.Width / s.Height;
            SizeXText.Text = s.Width.ToString();
            SizeYText.Text = s.Height.ToString();
        }
        public void clearSize()
        {
            SizeXText.Text = "";
            SizeYText.Text = "";
            aspect = 1.0;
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
                        pt.Stroke = hoverBrush;
                        if (pt.Fill != null)
                            pt.Fill = hoverBrush;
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
                        if (sizeLinked)
                            pt.Stroke = linkedBrush;
                        else
                            pt.Stroke = unlinkedBrush;
                        if (pt.Fill != null) {
                            if (sizeLinked)
                                pt.Fill = linkedBrush;
                            else
                                pt.Fill = unlinkedBrush;
                        }
                            
                    }
                }
            }
        }

        private void LinkSizes_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            sizeLinked = !sizeLinked;
            Viewbox vb = (Viewbox)LinkSizes.Child;
            System.Windows.Shapes.Path pt = (System.Windows.Shapes.Path)vb.Child;
            if (sizeLinked)
               pt.Stroke = linkedBrush;
            else
                pt.Stroke = unlinkedBrush;
            if (pt.Fill != null)
            {
                if (sizeLinked)
                    pt.Fill = linkedBrush;
                else
                    pt.Fill = unlinkedBrush;
            }
        }

        private void SizeXText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isInternalUpdate) return;
            if (sizeLinked)
            {
                if (double.TryParse(SizeXText.Text, out double newX))
                {
                    double newY = newX / aspect;
                    _isInternalUpdate = true;
                    SizeYText.Text = ((int)newY).ToString();
                    _isInternalUpdate = false;
                }
            }
        }

        private void SizeYText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isInternalUpdate) return;
            if (sizeLinked)
            {
                if (double.TryParse(SizeYText.Text, out double newY))
                {
                    double newX = newY * aspect;
                    _isInternalUpdate = true;
                    SizeXText.Text = ((int)newX).ToString();
                    _isInternalUpdate = false;
                }
            }
        }

        private void SizeYText_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void SizeYText_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!text.All(char.IsDigit))
                    e.CancelCommand();
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Size newSize = new Size();
            newSize.Width = double.TryParse(SizeXText.Text, out double w) ? w : 1;
            newSize.Height = double.TryParse(SizeYText.Text, out double h) ? h : 1;
            if (mainWindow != null)
                mainWindow.imageResized(newSize);
        }
    }
}

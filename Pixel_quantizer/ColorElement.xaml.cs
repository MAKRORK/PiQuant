using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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
    /// <summary>
    /// Логика взаимодействия для ColorElement.xaml
    /// </summary>
    public partial class ColorElement : UserControl
    {
       
        public ColorElement()
        {
            InitializeComponent();
        }
        
        private Color previuslyColor = Colors.White;
        private Color currentColor = Colors.White;
        private ColorPanel? ownerList = null;
        public void setOwnerList(ColorPanel? owner)
        {
            ownerList = owner;
        }

        public void setNewColor(Color color)
        {
            previuslyColor = currentColor;
            currentColor = color;
            ColorPreview.Background = new SolidColorBrush(currentColor);
        }
        public void setTmpColor(Color color)
        {
            currentColor = color;
            ColorPreview.Background = new SolidColorBrush(currentColor);
        }
        public Color getCurrentColor()
        {
            return currentColor;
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
                        SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4d5f9a"));
                        pt.Stroke = sb;
                        if (pt.Fill != null)
                            pt.Fill = sb;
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
                        SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9faacf"));
                        pt.Stroke = sb;
                        if (pt.Fill != null)
                            pt.Fill = sb;
                    }
                }
            }
        }

        public void ApplyButtonDisable()
        {
            Apply.IsEnabled = false;
            Apply.Visibility = Visibility.Hidden;
            Edit.IsEnabled = true;
            Edit.Visibility = Visibility.Visible;
        }

        private void Edit_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Edit.IsEnabled = false;
            Edit.Visibility = Visibility.Hidden;
            Apply.IsEnabled = true;
            Apply.Visibility = Visibility.Visible;
            previuslyColor = currentColor;
            if (ownerList != null)
                setTmpColor(ownerList.getCurrentColorFromColorWheel());
            if (ownerList != null)
                ownerList.setSelectedColorElement(this);
        }

        private void Reset_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ApplyButtonDisable();
            if (ownerList != null)
                ownerList.setSelectedColorElement(null);
            currentColor = previuslyColor;
            ColorPreview.Background = new SolidColorBrush(currentColor);
        }

        private void Delete_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (ownerList != null)
                ownerList.removeItem(this);
        }

        private void Apply_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ApplyButtonDisable();
            if (ownerList != null)
                ownerList.setSelectedColorElement(null);
        }
    }
}

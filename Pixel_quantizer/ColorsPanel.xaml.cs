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
  
    public partial class ColorPanel : UserControl
    {

        
        public ColorPanel()
        {
            InitializeComponent();
        }
        ColorElement? selectedColorElement = null;
        MainWindow? mainWindow = null;

        public void setMainWindow(MainWindow window)
        {
            mainWindow = window;
        }

        public Color getCurrentColorFromColorWheel()
        {
            if (mainWindow != null)
            {
                return mainWindow.getCurrentColorFromColorWheel();
            }
            return Colors.White;
        }

        private void ViewboxButton_MouseEnter(object sender, MouseEventArgs e)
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

        private void ViewboxButton_MouseLeave(object sender, MouseEventArgs e)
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
                    }
                }
            }
        }

        public void setSelectedColor(Color color)
        {
            if (selectedColorElement != null)
            {
                selectedColorElement.setTmpColor(color);
            }
        }

        public void setSelectedColorElement(ColorElement? ce)
        {
            if (selectedColorElement != null)
                selectedColorElement.ApplyButtonDisable();
            selectedColorElement = ce;
        }
        public void removeItem(ColorElement ce)
        {
            ColorsListBox.Items.Remove(ce);
        }
        private void clearItems()
        {
            ColorsListBox.Items.Clear();
        }
        public List<Color> getColorsList()
        {
            List<Color> colors = new List<Color>();
            foreach (var item in ColorsListBox.Items)
            {
                if (item is ColorElement)
                {
                    ColorElement ce = (ColorElement)item;
                    colors.Add(ce.getCurrentColor());
                }
            }
            return colors;
        }
        private void AddToPallete_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ColorElement ce = new ColorElement();
            ce.setOwnerList(this);
            ce.setNewColor(getCurrentColorFromColorWheel());
            ColorsListBox.Items.Add(ce);
            if (selectedColorElement != null)
            {
                selectedColorElement.ApplyButtonDisable();
                selectedColorElement = null;
            }
        }

        private void FromImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            clearItems();
        }

        private void UploadPallete_MouseDown(object sender, MouseButtonEventArgs e)
        {
            clearItems();
        }

        private void ClearPallete_MouseDown(object sender, MouseButtonEventArgs e)
        {
            clearItems();
        }

        private void RemoveFromPallete_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var items = ColorsListBox.Items;
            if (items.Count > 0)
                items.RemoveAt(items.Count - 1);
        }
    }
}

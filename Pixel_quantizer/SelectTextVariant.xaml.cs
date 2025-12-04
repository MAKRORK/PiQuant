using System;
using System.IO;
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
    /// <summary>
    /// Логика взаимодействия для SelectTextVariant.xaml
    /// </summary>
    public partial class SelectTextVariant : UserControl
    {
        public SelectTextVariant()
        {
            InitializeComponent();
        }
        bool choosed = false;
        string path = "";
        ChoosePreviewWindow? owner = null;

        public void setOwner(ChoosePreviewWindow window)
        {
            owner = window;
        }
        public void setText(string text)
        {
            path = text;
            VariantLabel.Content = System.IO.Path.GetFileName(text);
        }
        public string getText()
        {
            return path;
        }
        public void setChoosed(bool state)
        {
            choosed = state;
            if (choosed)
            {
                VariantBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#c6cde3"));
            }
            else
            {
                VariantBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#080a10"));
            }
            return;
        }

        private void VariantBorder_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!choosed)
            {
                VariantBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4d5f9a"));
            }
        }

        private void VariantBorder_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!choosed)
            {
                VariantBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#080a10"));
            }
        }

        private void VariantBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!choosed) {
                setChoosed(true);
                if (owner != null)
                {
                    owner.setSelectedVariant(this);
                }
            }
        }
    }
}

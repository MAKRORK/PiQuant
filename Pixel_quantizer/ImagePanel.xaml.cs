using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    public partial class ImagePanel : UserControl
    {
        BitmapImage? bitmap = null;
        WriteableBitmap? wBitmap = null;
        MainWindow? mainWindow = null;
        Size mainImageSize = new Size(0,0);


        public ImagePanel()
        {
            InitializeComponent();
            
        }

        List<string> files = new List<string>();
        string mainFile = "";

        public void setMainWindow(MainWindow mw)
        {
            mainWindow = mw;
        }

        public WriteableBitmap? getWBitmap()
        {
            return wBitmap;
        }

        private void BrowseFile_MouseEnter(object sender, MouseEventArgs e)
        {
            if (BrowseFile.Child is Viewbox)
            {
                Viewbox vb = (Viewbox)BrowseFile.Child;
                if (vb.Child is System.Windows.Shapes.Path)
                {
                    System.Windows.Shapes.Path pt = (System.Windows.Shapes.Path)vb.Child;
                    SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4d5f9a"));
                    pt.Stroke = sb;
                    BrowseFile.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#181e30"));
                }
            }
        }

        private void BrowseFile_MouseLeave(object sender, MouseEventArgs e)
        {
            if (BrowseFile.Child is Viewbox)
            {
                Viewbox vb = (Viewbox)BrowseFile.Child;
                if (vb.Child is System.Windows.Shapes.Path)
                {
                    System.Windows.Shapes.Path pt = (System.Windows.Shapes.Path)vb.Child;
                    SolidColorBrush sb = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#080a10"));
                    pt.Stroke = sb; 
                    BrowseFile.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9faacf"));
                }
            }
        }

        public void resizeImageDisplay(Size s)
        {
            if (wBitmap != null && bitmap != null)
            {
                TransformedBitmap tb = new TransformedBitmap(bitmap, new ScaleTransform(s.Width / bitmap.PixelWidth, s.Height / bitmap.PixelHeight));
                wBitmap = new WriteableBitmap(tb);
                ImageDisplay.Source = wBitmap;
                mainImageSize = s;
            }
        }

        private void openMainFile(string path)
        {
            if (bitmap != null) { 
                bitmap = null;
                wBitmap = null;
                ImageDisplay.Source = null;
            }
            mainFile = path;
            ImageBackground.Visibility = Visibility.Visible;
            bitmap = new BitmapImage();
            
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            wBitmap = new WriteableBitmap(bitmap);
            mainImageSize = new Size(bitmap.PixelWidth, bitmap.PixelHeight);
            if (mainWindow != null)
            {
                mainWindow.imageOpened(mainImageSize);
            }
            ImageDisplay.Source = wBitmap;
        }

        private void BrowseFile_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;)|*.png;*.jpg;*.jpeg;*.bmp;|All files (*.*)|*.*";
            dialog.Multiselect = true;
            dialog.Title = "Choose Files";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                files.Clear();
                foreach (var file in dialog.FileNames)
                {
                    files.Add(file);
                }
                if (files.Count > 1)
                {
                    string? fileResult = ChoosePreviewWindow.Show(files);
                    if (fileResult != null)
                    {
                        FilePath.Text = fileResult;
                        openMainFile(fileResult);
                    }
                }
                else if (files.Count == 1)
                {
                    FilePath.Text = files[0];
                    openMainFile(files[0]);
                }
            }
        }
        

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Click OK");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Click OK");
        }

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Click OK");
        }
    }
}

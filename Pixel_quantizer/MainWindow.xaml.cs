using System.Text;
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
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ColorWheel.setMainWindow(this);
            ColorsPanel.setMainWindow(this);
            TopPanel.setWindow(this);
            SettingsPanel.setMainWindow(this);
            ImagePreview.setMainWindow(this);
        }

        public void imageOpened(Size s)
        {
            SettingsPanel.setNewSize(s);
        }

        public void imageClosed()
        {
            SettingsPanel.clearSize();
        }

        public void imageResized(Size s)
        {
            ImagePreview.resizeImageDisplay(s);
        }

        public void colorWheelUpdated(Color color) {
            ColorsPanel.setSelectedColor(color);
        }
        public Color getCurrentColorFromColorWheel() {
            return ColorWheel.getCurrentColor();
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            ColorWheel.onMouseGlobalMove(e);
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ColorWheel.onMouseGlobalUp();
        }

        private void Window_MouseLeave(object sender, MouseEventArgs e)
        {
            ColorWheel.onMouseGlobalUp();
        }

        private void QuantizeButton_Click(object sender, RoutedEventArgs e)
        {
            List<Color> colors = ColorsPanel.getColorsList();
            WriteableBitmap? wb = ImagePreview.getWBitmap();
            if (wb != null)
            {
                Quantizer.quantize(wb, colors);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
    public partial class ColorPicker : UserControl
    {
        Color rgbColor = new Color();
        double hue = 0;
        double saturation = 0;
        double value = 1.0;
        bool drugStarted = false;
        Size colorSpectrumSize;
        Size cursorSize;
        private bool _isInternalUpdate = false;
        private MainWindow? mainWindow = null;

        public void setMainWindow(MainWindow window)
        {
            mainWindow = window;
        }
        public Color getCurrentColor()
        {
            return rgbColor;
        }

        public static Color HsvToRgb(double h, double s, double v)
        {
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = v - c;

            double r1 = 0, g1 = 0, b1 = 0;

            if (0 <= h && h < 60)
                (r1, g1, b1) = (c, x, 0);
            else if (60 <= h && h < 120)
                (r1, g1, b1) = (x, c, 0);
            else if (120 <= h && h < 180)
                (r1, g1, b1) = (0, c, x);
            else if (180 <= h && h < 240)
                (r1, g1, b1) = (0, x, c);
            else if (240 <= h && h < 300)
                (r1, g1, b1) = (x, 0, c);
            else if (300 <= h && h <= 360)
                (r1, g1, b1) = (c, 0, x);

            byte r = (byte)((r1 + m) * 255);
            byte g = (byte)((g1 + m) * 255);
            byte b = (byte)((b1 + m) * 255);

            return Color.FromRgb(r, g, b);
        }
        public static void RgbToHsv(Color color, out double h, out double s, out double v)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            if (delta == 0)
                h = 0;
            else if (max == r)
                h = 60 * (((g - b) / delta) % 6);
            else if (max == g)
                h = 60 * (((b - r) / delta) + 2);
            else
                h = 60 * (((r - g) / delta) + 4);

            if (h < 0)
                h += 360;

            s = (max == 0) ? 0 : delta / max;

            v = max;
        }

        public bool stringToColor(string str, out Color color)
        {
            var parts = str.Split(',');
            if (parts.Length != 3) return false;

            if (!byte.TryParse(parts[0].Trim(), out byte r)) return false;
            if (!byte.TryParse(parts[1].Trim(), out byte g)) return false;
            if (!byte.TryParse(parts[2].Trim(), out byte b)) return false;
            color = Color.FromRgb(r, g, b);
            return true;
        }

        public ColorPicker()
        {
            InitializeComponent();
            ValueSlider.Value = value;
            RedSlider.Value = 255;
            GreenSlider.Value = 255;
            BlueSlider.Value = 255;

            CursorCanvas.SizeChanged += (s, e) =>
            {
                colorSpectrumSize = new Size(CursorCanvas.ActualWidth, CursorCanvas.ActualHeight);
                cursorSize = new Size(Cursor.ActualWidth, Cursor.ActualHeight);
                Canvas.SetLeft(Cursor, colorSpectrumSize.Width / 2 - cursorSize.Width / 2);
                Canvas.SetTop(Cursor, colorSpectrumSize.Height / 2 - cursorSize.Height / 2);
            };
        }
        public void colorChanged()
        {
            if (mainWindow != null)
            {
                mainWindow.colorWheelUpdated(rgbColor);
            }
        }


        private void updateColorPreview()
        {
            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb((byte)rgbColor.R, (byte)rgbColor.G, (byte)rgbColor.B));
            ColorPreviewRectangle.Fill = brush;
        }

        private void updateColorTextBoxes()
        {
            _isInternalUpdate = true;
            RGBTextBox.Text = $"{(int)rgbColor.R}, {(int)rgbColor.G}, {(int)rgbColor.B}";
            HexTextBox.Text = $"#{((int)rgbColor.R):x2}{((int)rgbColor.G):x2}{((int)rgbColor.B):x2}";
            _isInternalUpdate = false;
        }

        private void updateRGBSliders()
        {
            _isInternalUpdate = true;
            RedSlider.Value = rgbColor.R;
            GreenSlider.Value = rgbColor.G;
            BlueSlider.Value = rgbColor.B;
            _isInternalUpdate = false;
        }

        private void updateHSV()
        {
            RgbToHsv(rgbColor, out hue, out saturation, out value);
            _isInternalUpdate = true;
            ValueSlider.Value = value;
            _isInternalUpdate = false;
            Point pos = new Point();
            double radius = (colorSpectrumSize.Width / 2.0) * saturation;
            double angleRad = ((hue - 180.0) / 360.0) * 2 * Math.PI;
            pos.X = radius * Math.Cos(angleRad) + colorSpectrumSize.Width / 2.0;
            pos.Y = radius * Math.Sin(angleRad) + colorSpectrumSize.Height / 2.0;
            Canvas.SetLeft(Cursor, pos.X - cursorSize.Width / 2);
            Canvas.SetTop(Cursor, pos.Y - cursorSize.Height / 2);
        }

        private void ValueSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInternalUpdate)
            {
                VLabel.Content = $"{value:F2}";
                return;
            }
            value = ValueSlider.Value;
            VLabel.Content = $"{value:F2}";
            rgbColor = HsvToRgb(hue, saturation, value);
            updateColorPreview();
            updateColorTextBoxes();
            updateRGBSliders();
            colorChanged();

        }

        private void RedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInternalUpdate)
            {
                RLabel.Content = ((int)rgbColor.R).ToString();
                return;
            }
            rgbColor.R = (byte)RedSlider.Value;
            RLabel.Content = ((int)rgbColor.R).ToString();
            updateColorPreview();
            updateColorTextBoxes();
            updateHSV();
            colorChanged();
        }

        private void GreenSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInternalUpdate)
            {
                GLabel.Content = ((int)rgbColor.G).ToString();
                return;
            }
            rgbColor.G = (byte)GreenSlider.Value;
            GLabel.Content = ((int)rgbColor.G).ToString();
            updateColorPreview();
            updateColorTextBoxes();
            updateHSV();
            colorChanged();
        }

        private void BlueSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInternalUpdate)
            {
                BLabel.Content = ((int)rgbColor.B).ToString();
                return;
            }
            rgbColor.B = (byte)BlueSlider.Value;
            BLabel.Content = ((int)rgbColor.B).ToString();
            updateColorPreview();
            updateColorTextBoxes();
            updateHSV();
            colorChanged();
        }

        private void HSUpdated(Point pos)
        {
            pos.X = Math.Clamp(pos.X, 0.0, colorSpectrumSize.Width);
            pos.Y = Math.Clamp(pos.Y, 0.0, colorSpectrumSize.Height);
            pos.X -= colorSpectrumSize.Width / 2.0;
            pos.Y -= colorSpectrumSize.Height / 2.0;
            hue = (Math.Atan2(pos.Y, pos.X) / (2 * Math.PI) + 0.5) * 360.0;
            saturation = Math.Sqrt(pos.X * pos.X + pos.Y * pos.Y) / (colorSpectrumSize.Width / 2.0);
            saturation = Math.Clamp(saturation, 0.0, 1.0);
            double radius = (colorSpectrumSize.Width / 2.0) * saturation;
            double angleRad = ((hue - 180.0) / 360.0) * 2 * Math.PI;
            pos.X = radius * Math.Cos(angleRad) + colorSpectrumSize.Width / 2.0;
            pos.Y = radius * Math.Sin(angleRad) + colorSpectrumSize.Width / 2.0;
            Canvas.SetLeft(Cursor, pos.X - cursorSize.Width / 2);
            Canvas.SetTop(Cursor, pos.Y - cursorSize.Height / 2);
            rgbColor = HsvToRgb(hue, saturation, value);
            updateColorPreview();
            updateColorTextBoxes();
            updateRGBSliders();
            colorChanged();
        }

        private void ColorSpectrumImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            drugStarted = true;
            Point pos = e.GetPosition(ColorSpectrumImage);
            HSUpdated(pos);
        }

        public void onMouseGlobalMove(MouseEventArgs e)
        {
            if (drugStarted == true)
            {
                Point pos = e.GetPosition(ColorSpectrumImage);
                HSUpdated(pos);
            }
        }

        public void onMouseGlobalUp()
        {
            drugStarted = false;
        }

        private void HexTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void RGBTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
           
        }

        private void RGBTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_isInternalUpdate)
                return;
            if (stringToColor(RGBTextBox.Text, out Color color))
            {
                rgbColor = color;
                updateColorPreview();
                updateHSV();
                updateRGBSliders();
                updateColorTextBoxes();
                colorChanged();
            }
            else
            {
                _isInternalUpdate = true;
                RGBTextBox.Text = $"{(int)rgbColor.R}, {(int)rgbColor.G}, {(int)rgbColor.B}";
                _isInternalUpdate = false;
            }
        }

        private void HexTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_isInternalUpdate)
                return;
            try
            {
                rgbColor = (Color)ColorConverter.ConvertFromString(HexTextBox.Text);
                updateColorPreview();
                updateHSV();
                updateRGBSliders();
                updateColorTextBoxes();
                colorChanged();
            }
            catch
            {
                _isInternalUpdate = true;
                HexTextBox.Text = $"#{((int)rgbColor.R):x2}{((int)rgbColor.G):x2}{((int)rgbColor.B):x2}";
                _isInternalUpdate = false;
            }
        }
    }
}

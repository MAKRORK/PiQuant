using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Pixel_quantizer
{
    class LABColor
    {
        public double L;
        public double A;
        public double B;
        public LABColor() { }
        public LABColor(double l, double a, double b)
        {
            L = l;
            A = a;
            B = b;
        }
        public void fromRGB(Color color)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            r = (r > 0.04045) ? Math.Pow((r + 0.055) / 1.055, 2.4) : r / 12.92;
            g = (g > 0.04045) ? Math.Pow((g + 0.055) / 1.055, 2.4) : g / 12.92;
            b = (b > 0.04045) ? Math.Pow((b + 0.055) / 1.055, 2.4) : b / 12.92;

            double X = r * 0.4124564 + g * 0.3575761 + b * 0.1804375;
            double Y = r * 0.2126729 + g * 0.7151522 + b * 0.0721750;
            double Z = r * 0.0193339 + g * 0.1191920 + b * 0.9503041;

            double xr = X / 0.95047;   // Xn = 95.047 → 0.95047 (т.к. XYZ здесь приведены к 0..1)
            double yr = Y / 1.00000;   // Yn = 100.0  → 1.0
            double zr = Z / 1.08883;   // Zn = 108.883 → 1.08883

            double fx = (xr > 0.008856) ? Math.Pow(xr, 1.0 / 3.0) : (7.787 * xr) + 16.0 / 116.0;
            double fy = (yr > 0.008856) ? Math.Pow(yr, 1.0 / 3.0) : (7.787 * yr) + 16.0 / 116.0;
            double fz = (zr > 0.008856) ? Math.Pow(zr, 1.0 / 3.0) : (7.787 * zr) + 16.0 / 116.0;

            this.L = (116.0 * fy) - 16.0;
            this.A = 500.0 * (fx - fy);
            this.B = 200.0 * (fy - fz);
        }

        public void fromRGB(byte r, byte g, byte b)
        {
            fromRGB(Color.FromArgb(255, r, g, b));
        }
        public Color getRGB()
        {
            double y = (L + 16) / 116.0;
            double x = A / 500.0 + y;
            double z = y - B / 200.0;

            double x3 = x * x * x;
            double y3 = y * y * y;
            double z3 = z * z * z;

            x = (x3 > 0.008856) ? x3 : (x - 16.0 / 116.0) / 7.787;
            y = (y3 > 0.008856) ? y3 : (y - 16.0 / 116.0) / 7.787;
            z = (z3 > 0.008856) ? z3 : (z - 16.0 / 116.0) / 7.787;

            x *= 0.95047;
            y *= 1.00000;
            z *= 1.08883;
            
            double r = 3.2404542 * x + (-1.5371385) * y + (-0.4985314) * z;
            double g = (-0.9692660) * x + 1.8760108 * y + 0.0415560 * z;
            double b = 0.0556434 * x + (-0.2040259) * y + 1.0572252 * z;

            Func<double, double> gamma = c =>
                (c <= 0.0031308) ? (12.92 * c) : (1.055 * Math.Pow(c, 1.0 / 2.4) - 0.055);

            r = gamma(r);
            g = gamma(g);
            b = gamma(b);

            r = Math.Min(Math.Max(r, 0), 1);
            g = Math.Min(Math.Max(g, 0), 1);
            b = Math.Min(Math.Max(b, 0), 1);
            return Color.FromArgb(255, (byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
        }
    }
}

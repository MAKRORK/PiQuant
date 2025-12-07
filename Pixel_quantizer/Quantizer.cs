using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Pixel_quantizer
{
    class Quantizer
    {
        public Quantizer() { }
        public static double DeltaE2000(LABColor lab1, LABColor lab2)
        {
            double kL = 1, kC = 1, kH = 1;

            double L1 = lab1.L;
            double a1 = lab1.A;
            double b1 = lab1.B;

            double L2 = lab2.L;
            double a2 = lab2.A;
            double b2 = lab2.B;

            double avgLp = (L1 + L2) / 2.0;

            double C1 = Math.Sqrt(a1 * a1 + b1 * b1);
            double C2 = Math.Sqrt(a2 * a2 + b2 * b2);
            double avgC = (C1 + C2) / 2.0;

            double G = 0.5 * (1 - Math.Sqrt(Math.Pow(avgC, 7) / (Math.Pow(avgC, 7) + Math.Pow(25.0, 7))));

            double a1p = a1 * (1 + G);
            double a2p = a2 * (1 + G);

            double C1p = Math.Sqrt(a1p * a1p + b1 * b1);
            double C2p = Math.Sqrt(a2p * a2p + b2 * b2);

            double h1p = Math.Atan2(b1, a1p);
            if (h1p < 0) h1p += 2 * Math.PI;
            double h2p = Math.Atan2(b2, a2p);
            if (h2p < 0) h2p += 2 * Math.PI;

            double dLp = L2 - L1;

            double dCp = C2p - C1p;

            double dhp;
            if (C1p * C2p == 0)
                dhp = 0;
            else
            {
                double diff = h2p - h1p;
                if (Math.Abs(diff) <= Math.PI)
                    dhp = diff;
                else if (diff > Math.PI)
                    dhp = diff - 2 * Math.PI;
                else
                    dhp = diff + 2 * Math.PI;
            }

            double dHp = 2 * Math.Sqrt(C1p * C2p) * Math.Sin(dhp / 2.0);

            double avgLp_ = (L1 + L2) / 2.0;
            double avgCp_ = (C1p + C2p) / 2.0;

            double avgHp;
            if (C1p * C2p == 0)
                avgHp = h1p + h2p;
            else
            {
                double diff = Math.Abs(h1p - h2p);
                if (diff <= Math.PI)
                    avgHp = (h1p + h2p) / 2.0;
                else
                    avgHp = (h1p + h2p + (h1p + h2p < 2 * Math.PI ? 2 * Math.PI : -2 * Math.PI)) / 2.0;
            }

            double T =
                1
                - 0.17 * Math.Cos(avgHp - Math.PI / 6)
                + 0.24 * Math.Cos(2 * avgHp)
                + 0.32 * Math.Cos(3 * avgHp + Math.PI / 30)
                - 0.20 * Math.Cos(4 * avgHp - (63 * Math.PI / 180));

            double deltaTheta = (30 * Math.PI / 180) *
                Math.Exp(-Math.Pow((avgHp * 180 / Math.PI - 275) / 25, 2));

            double Rc = 2 * Math.Sqrt(Math.Pow(avgCp_, 7) / (Math.Pow(avgCp_, 7) + Math.Pow(25.0, 7)));

            double Rt = -Rc * Math.Sin(2 * deltaTheta);

            double Sl = 1 + (0.015 * Math.Pow(avgLp_ - 50, 2)) / Math.Sqrt(20 + Math.Pow(avgLp_ - 50, 2));
            double Sc = 1 + 0.045 * avgCp_;
            double Sh = 1 + 0.015 * avgCp_ * T;

            double dE = Math.Sqrt(
                Math.Pow(dLp / (kL * Sl), 2) +
                Math.Pow(dCp / (kC * Sc), 2) +
                Math.Pow(dHp / (kH * Sh), 2) +
                Rt * (dCp / (kC * Sc)) * (dHp / (kH * Sh))
            );

            return dE;
        }
        public static void quantize(WriteableBitmap wb, List<Color> colors)
        {
            List<LABColor> labColors = new List<LABColor>();
            foreach (var color in colors)
            {
                LABColor lab = new LABColor();
                lab.fromRGB(color);
                labColors.Add(lab);
            }
            wb.Lock();
            unsafe
            {
                int width = wb.PixelWidth;
                int height = wb.PixelHeight;
                int stride = wb.BackBufferStride;
                byte* buffer = (byte*)wb.BackBuffer.ToPointer();

                for (int y = 0; y < height; y++)
                {
                    byte* row = buffer + y * stride;

                    for (int x = 0; x < width; x++)
                    {
                        byte b = row[x * 4 + 0];
                        byte g = row[x * 4 + 1];
                        byte r = row[x * 4 + 2];
                        byte a = row[x * 4 + 3];

                        LABColor pixelLab = new LABColor();
                        pixelLab.fromRGB(r, g, b);
                        double minDeltaE = double.MaxValue;
                        int bestIndex = 0;
                        for (int i = 0; i < labColors.Count; i++)
                        {
                            double deltaE = DeltaE2000(pixelLab, labColors[i]);
                            if (deltaE < minDeltaE)
                            {
                                minDeltaE = deltaE;
                                bestIndex = i;
                            }
                        }
                        Color bestColor = colors[bestIndex];
                        row[x * 4 + 2] = bestColor.R;
                        row[x * 4 + 1] = bestColor.G;
                        row[x * 4 + 0] = bestColor.B;
                        
                    }
                }
            }
            wb.AddDirtyRect(new Int32Rect(0, 0, wb.PixelWidth, wb.PixelHeight));
            wb.Unlock();
        }
    }
}

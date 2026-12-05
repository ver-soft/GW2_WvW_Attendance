using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace GW2_WvW_Attendance_Uploader
{
    public static class IconBuilder
    {
        public static void SaveAsMultiSizeIco(string pngPath, string icoPath)
        {
            int[] sizes = { 16, 32, 48, 256 };
            byte[][] pngBuffers = new byte[sizes.Length][];

            using (var source = new Bitmap(pngPath))
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    int size = sizes[i];
                    using var resized = new Bitmap(size, size, PixelFormat.Format32bppArgb);
                    using (var g = Graphics.FromImage(resized))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(source, 0, 0, size, size);
                    }

                    using var ms = new MemoryStream();
                    resized.Save(ms, ImageFormat.Png);
                    pngBuffers[i] = ms.ToArray();
                }
            }

            using var fs = new FileStream(icoPath, FileMode.Create);
            using var bw = new BinaryWriter(fs);

            // ICO Header (6 bytes)
            bw.Write((short)0);              // Reserved
            bw.Write((short)1);              // Type: 1 = Icon
            bw.Write((short)sizes.Length);   // Image count

            int offset = 6 + (16 * sizes.Length);

            // Directory Entries (16 bytes each)
            for (int i = 0; i < sizes.Length; i++)
            {
                bw.Write((byte)(sizes[i] == 256 ? 0 : sizes[i])); // Width (0 = 256)
                bw.Write((byte)(sizes[i] == 256 ? 0 : sizes[i])); // Height (0 = 256)
                bw.Write((byte)0);                                // Color palette
                bw.Write((byte)0);                                // Reserved
                bw.Write((short)1);                               // Color planes
                bw.Write((short)32);                              // Bits per pixel
                bw.Write(pngBuffers[i].Length);                   // Image byte size
                bw.Write(offset);                                 // Offset in file
                offset += pngBuffers[i].Length;
            }

            // Write Image Payloads
            for (int i = 0; i < sizes.Length; i++)
            {
                bw.Write(pngBuffers[i]);
            }
        }
    }

}

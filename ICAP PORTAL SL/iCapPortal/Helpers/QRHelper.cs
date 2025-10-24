using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing;

namespace iCapPortal.Helpers
{
    public class QRHelper 
    {
        // GET: QRHelper
        public string GenerateQRCode(string qrcodeText)
        {
            string folderPath = "\\Images";
            string imagePath = "\\Images\\QrCode" + DateTime.Now.ToString("YYYYMMdd_hhmmss") + ".jpg";
            // If the directory doesn't exist then create it.
            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + folderPath))
            {
                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + folderPath);
            }

            var barcodeWriter = new BarcodeWriter();
            barcodeWriter.Options = new ZXing.Common.EncodingOptions { Height = 150, Width = 150 };
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            var result = barcodeWriter.Write(qrcodeText);

            string barcodePath = AppDomain.CurrentDomain.BaseDirectory + imagePath;
            var barcodeBitmap = new Bitmap(result);
            using (MemoryStream memory = new MemoryStream())
            {
                using (FileStream fs = new FileStream(barcodePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    barcodeBitmap.Save(memory, ImageFormat.Jpeg);
                    byte[] bytes = memory.ToArray();
                    fs.Write(bytes, 0, bytes.Length);
                }
            }
            return AppDomain.CurrentDomain.BaseDirectory + imagePath;
        }
    }
}
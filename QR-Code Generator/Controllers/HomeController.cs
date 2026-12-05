using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using QR_Code_Generator.Models;
using QRCoder;
using static QRCoder.PayloadGenerator;

namespace QR_Code_Generator.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult CreateQRCode()
        {
            return View(new QRCodeModel());
        }

        [HttpPost]
        public ActionResult CreateQRCode(QRCodeModel qrCodeModel)
        {
            Payload payload = new Url(qrCodeModel.QRCodeText);

            QRCodeGenerator codeGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = codeGenerator.CreateQrCode(payload);

            QRCoder.PngByteQRCode pngByte = new PngByteQRCode(qrCodeData);
            var QrByte = pngByte.GetGraphic(20);

            string base64url = Convert.ToBase64String(QrByte);
            qrCodeModel.QRImageUrl = "data:image/png;base64," + base64url;
            return View("CreateQRCode", qrCodeModel);
        }
    }
}
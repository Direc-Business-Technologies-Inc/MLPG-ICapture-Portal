
using iCapPortal.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    public class QRGeneratorController : ApiController
    {
        // GET: QRGenerator
        public QRHelper qrh = new QRHelper();

        [System.Web.Http.Route("~/api/qr")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetQRCode(string textname)
        {
            string filePath = qrh.GenerateQRCode(textname);
            byte[] buffer = System.IO.File.ReadAllBytes(filePath);
            MemoryStream ms = new MemoryStream(buffer);
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new StreamContent(ms);
            response.Content.Headers.ContentType = new
            System.Net.Http.Headers.MediaTypeHeaderValue("image/png");

            //DELETE temporary image before sending response
            File.Delete(filePath);
            //send response of image/png type
            return response;
        }
    }
}
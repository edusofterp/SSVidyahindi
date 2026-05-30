<%@ WebHandler Language="C#" Class="FileUploadHandler" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

public class FileUploadHandler : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        System.Diagnostics.Debug.WriteLine("Reached Backend FileUploadHandler");
        string Result = "Error";

        try
        {
            if (context.Request.Files.Count > 0)
            {
                string staffId = context.Request.Form["staffId"]; // <-- Get staffId from form
                HttpFileCollection httpfile = context.Request.Files;

                for (int i = 0; i < httpfile.Count; i++)
                {
                    string Dname = context.Server.MapPath("\\Images\\Staff\\");
                    if (!Directory.Exists(Dname))
                    {
                        Directory.CreateDirectory(Dname);
                    }

                    // ✅ Always save as <staffId>.jpg
                    string strFileName = staffId + ".jpg";
                    string strSaveLocation = Path.Combine(Dname, strFileName);

                    using (var img = System.Drawing.Image.FromStream(httpfile[i].InputStream))
                    {
                        // 🔑 Get JPEG encoder
                        ImageCodecInfo jpgEncoder = GetEncoder(System.Drawing.Imaging.ImageFormat.Jpeg);

                        // 🔑 Set compression level (0 = max compression, 100 = best quality)
                        EncoderParameters encoderParams = new EncoderParameters(1);
                        encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L); // 75% quality

                        // Save compressed JPG
                        img.Save(strSaveLocation, jpgEncoder, encoderParams);
                    }

                    Result = strFileName;
                    System.Diagnostics.Debug.WriteLine("Generated Image Path: " + Result);
                }
            }
            else
            {
                Result = "NoFileUploaded";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("File upload error: " + ex);
            Result = "Error: " + ex.Message;
        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(Result);
    }

    // ✅ Helper function to get the JPEG encoder
    private static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }

    //    public void ProcessRequest(HttpContext context)
    //{
    //    System.Diagnostics.Debug.WriteLine("Reached Backend FileUploadHandler");
    //    string Result = "Error";

    //    try
    //    {
    //        if (context.Request.Files.Count > 0)
    //        {
    //            string staffId = context.Request.Form["staffId"]; // <-- Get staffId from form
    //            HttpFileCollection httpfile = context.Request.Files;

    //            for (int i = 0; i < httpfile.Count; i++)
    //            {
    //                string Dname = context.Server.MapPath("\\Images\\Staff\\");
    //                if (!Directory.Exists(Dname))
    //                {
    //                    Directory.CreateDirectory(Dname);
    //                }

    //                // ✅ Always save as <staffId>.jpg (no double extensions)
    //                string strFileName = staffId + ".jpg";
    //                string strSaveLocation = Path.Combine(Dname, strFileName);

    //                // Convert uploaded file to JPG
    //                using (var img = System.Drawing.Image.FromStream(httpfile[i].InputStream))
    //                {
    //                    img.Save(strSaveLocation, System.Drawing.Imaging.ImageFormat.Jpeg);
    //                }

    //                Result = strFileName;
    //                System.Diagnostics.Debug.WriteLine("Generated Image Path: " + Result);
    //            }
    //        }
    //        else
    //        {
    //            Result = "NoFileUploaded";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        System.Diagnostics.Debug.WriteLine("File upload error: " + ex);
    //        Result = "Error: " + ex.Message;
    //    }

    //    context.Response.ContentType = "text/plain";
    //    context.Response.Write(Result);
    //}

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}
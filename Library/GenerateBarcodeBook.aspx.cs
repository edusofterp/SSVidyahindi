using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Text;
using System.IO;

public partial class Library_GenerateBarcodeBook : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        
        string sql = string.Format(@"Select distinct a.BookCode,c.categoryname,a.Author,a.BookTitle,a.status,a.RackNumber from  tblbookmaster a, tblbooktypemaster c
where   BookCode Like '%{0}%'", AccessionNo);

        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString() + " | " + row["categoryname"].ToString() + " | " + row["Author"].ToString()
                + " | " + row["BookTitle"].ToString() + " | " + row["status"].ToString() + " | " + row["RackNumber"].ToString());
        }

        return ilist;
    }
  


    [WebMethod]
    public static string GetBooks(string Start, string End) 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable dt;
        dt = operation.GetTable4Command(string.Format(@"Select BookCode,BookTitle  from tblbookmaster where BookCode between '{0}' and '{1}'", Start, End));
        CreateHtml(dt);
        return strResult;
    }

    public static void CreateHtml(DataTable dt)
    {
        StringBuilder sb=new StringBuilder();
        string FileName = "BooksBarcode";
        int rt = 5, rx = 0, rp = 0, vs = 10;
        for (int xy = 0; xy < dt.Rows.Count; xy++)
        {
            if (xy == rp)
            {
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>");
                sb.Append(".divs {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<div class='divs' style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                sb.Append("<Table border='0' cellspacing='3' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%; background:white; margin:0px auto;'>");
                rp = rp + 10;
            }
            if (xy == rx)
            {
                sb.Append("<tr style='width:20%;'>");
                rx = rx + 2;
            }
            sb.Append("<td style='width:20%; padding:0.3em; padding-top:10px;'>");

            sb.AppendFormat(@"<table  style='width:350px;height:150px; border: 1px dotted black;padding:1px;' border='0' >
<tr><td style='width:200px;font-family:IDAutomationHC39M;text-align:center;'>{0}</td></table>",
Convert.ToString(dt.Rows[xy]["BookCode"]));

            if (xy == rt)
            {
                sb.Append("</tr><tr > <td style='height:5px;'></td></tr>");
                rt = rt + 4;
            }
            if ((rp - 1) == xy)
            {
                sb.Append("</Table>");
                sb.Append("</div>");

                if (Convert.ToInt32(dt.Rows.Count) > vs)
                {
                    sb.Append("<p style='page-break-after:always'></p>");
                    vs += 10;
                }
            }
        }


        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
        if (ff1.Exists)
            ff1.Delete();
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();
        sb = null;
    }





}
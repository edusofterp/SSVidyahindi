using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_GenerateOfferLetter : System.Web.UI.Page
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
    public static string GenerateOfferLetter(int ID)
    {

        string strResult1 = string.Empty;
        string FullName = string.Empty;
        List<string> ilist = new List<string>();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = "";

        OperationClass operation = new OperationClass();
        qry = string.Format(@"select a.Id,a.Post,a.Gender,a.MarritalStatus,a.Name,convert(varchar ,a.Interview_Date,103)Interview_Date,
        CONVERT(varchar,b.Joining_Date,103)Joining_Date,b.Timing,c.OrgName,c.Address,c.trust 
from tbl_HRInterviewMaster a,tbl_HROfferLatter b ,tblorgmaster c  where a.id=b.Id and a.Id='{0}'", ID, HttpContext.Current.Session["Year"]);
        dt = operation.GetTable4Command(qry);
        foreach (DataRow row in dt.Rows)
        {
            if (row["Gender"].ToString() == "1")
            {
                FullName = "Mr. " + row["Name"].ToString().ToLower();
                dt.Rows[0]["Name"] = FullName;
            }
            else
            {
                if (row["MarritalStatus"].ToString() == "1")
                {
                    FullName = "Mrs. " + row["Name"].ToString().ToLower();
                    dt.Rows[0]["Name"] = FullName;
                }
                else
                {
                    FullName = "Miss. " + row["Name"].ToString().ToLower();
                    dt.Rows[0]["Name"] = FullName;
                }
            }
        }

        strResult1 = operation.ConvertDataTableTojSonString(dt);
        return strResult1;

    }

    [WebMethod]
    public static string DownloadAppointmentLetter(string Id)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@" SELECT  Name FROM tbl_HRInterviewMaster ORDER BY Name;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Drawing;
using System.Web.Script.Serialization;
using System.IO;

public partial class Master_PhotouploadMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentdetails(string student, string batchcode, string Radio, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            if (HttpContext.Current.Session["Year"] == null || Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            string condition = "";

            if (!string.IsNullOrEmpty(batchcode) && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += " and a.batch_code='" + batchcode.Replace("'", "''") + "'";

            if (!string.IsNullOrEmpty(ClassID) && ClassID != "0" && ClassID.ToLower() != "select")
                condition += " and a.class_name='" + ClassID.Replace("'", "''") + "'";

            if (!string.IsNullOrEmpty(Division) && Division != "0" && Division.ToLower() != "select")
                condition += " and a.division='" + Division.Replace("'", "''") + "'";

            if (!string.IsNullOrEmpty(student) && student != "0" && student.ToLower() != "yyy")
                condition += " and applicant_type='" + student.Replace("'", "''") + "'";

            if (Radio == "1" && student.ToLower() == "yyy")
                condition += " and (imagepath = '../Images/Student/NoPhoto.jpg' OR imagepath IS NULL OR imagepath = '')";
            else if (Radio == "2" && student.ToLower() == "yyy")
                condition += " and imagepath NOT IN ('../Images/Student/NoPhoto.jpg', '') AND imagepath IS NOT NULL";

            // ✅ FIXED: Added Roll_Number to SELECT list for ORDER BY
            string sqlstatement = string.Format(@"
            SELECT DISTINCT 
                a.Applicant_type, 
                a.Receipt_No, 
                UPPER(ISNULL(a.Surname,'') + ' ' + ISNULL(a.Name,'') + ' ' + ISNULL(a.Father_Name,'')) AS Name, 
                ISNULL(a.Roll_Number, 0) AS Roll_Number,
                ISNULL(b.Roman_Keyword,'') + '/' + ISNULL(a.Division,'') AS Std, 
                ISNULL(a.imagepath, '../Images/Student/NoPhoto.jpg') AS imagepath
            FROM tbladmissionfeemaster a
            INNER JOIN tblclassmaster b ON a.Class_name = b.Class_Name 
                AND a.Acadmic_Year = b.Acadmic_year
            WHERE LOWER(ISNULL(a.Applicant_type,'')) != 'new' 
                AND a.Acadmic_Year = {0} 
                AND ISNULL(a.iscancelled, 0) = 0 
                {1}
            ORDER BY ISNULL(a.Roll_Number, 0)",  // ✅ FIXED: Use selected column alias
                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                condition);

            DataTable dta = operation.GetTable4Command(sqlstatement);

            if (dta != null && dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = row["Applicant_type"] != null ? row["Applicant_type"].ToString() : "";
                    business.ReceiptNo = row["Receipt_No"] != null ? Convert.ToInt32(row["Receipt_No"]) : 0;
                    business.Name = row["Name"] != null ? row["Name"].ToString() : "";
                    business.RollNumber = row["Roll_Number"] != null ? Convert.ToInt32(row["Roll_Number"]) : 0;
                    business.strClass = row["Std"] != null ? row["Std"].ToString() : "";
                    business.Imagepath = row["imagepath"] != null ? row["imagepath"].ToString() : "../Images/Student/NoPhoto.jpg";

                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetStudentdetails Error: " + ex.Message);
        }

        return ilist;
    }


    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string sqlDebug = ""; // ✅ For error logging

        try
        {
            if (ilist == null || ilist.Count < 2 || string.IsNullOrEmpty(ilist[0]) || string.IsNullOrEmpty(ilist[1]))
                return "50";

            if (HttpContext.Current.Session["Year"] == null || Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operationclass.AcadmicYear();

            string studentCode = ilist[0].Replace("'", "''");
            string imagePath = ilist[1].Replace("'", "''");
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);

            // ✅ SINGLE SQL - Works perfectly with ExecuteScalar4Command
            sqlDebug = string.Format(@"
            IF EXISTS(SELECT 1 FROM tbladmissionfeemaster 
                      WHERE Acadmic_Year={2} AND Applicant_type='{0}' AND ISNULL(IsCancelled,0)=0)
            BEGIN
                UPDATE tbladmissionfeemaster 
                SET imagepath='{1}' 
                WHERE Acadmic_Year={2} AND Applicant_type='{0}' AND ISNULL(IsCancelled,0)=0;
                SELECT CASE WHEN @@ROWCOUNT > 0 THEN 'UPDATED' ELSE 'NO_UPDATE' END;
            END
            ELSE
                SELECT 'INSERTED'",
                studentCode, imagePath, year);

            string result = operationclass.ExecuteScalar4Command(sqlDebug).ToString().Trim().ToUpper();

            // ✅ Clear status messages
            if (result == "UPDATED")
                return "UPDATED";
            else if (result == "INSERTED")
                return "INSERTED";
            else
                return "EXISTS";
        }
        catch (Exception ex)
        {
            // ✅ FIXED: sqlDebug variable (not updateSql)
            System.Diagnostics.Debug.WriteLine("InsertupdateDetails Error: " + ex.Message + " | SQL: " + sqlDebug);
            return "Error";
        }
    }


}
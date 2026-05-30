using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;

public partial class ParentsLogin_Notes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getmotidetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {                      
            DataTable dta = operation.GetTable4Command(string.Format(@"select * from tbladmissionfeemaster where acadmic_year={0} and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]),Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string a= DateTime.Today.ToString("dd/MM/yyyy");
            details = string.Format(@"select * from notesentry where --date='{0}' and 
batch_code='{1}' and  class_id='{2}' and division='{3}' and acadmic_year={4}",a, dta.Rows[0]["Batch_Code"], dta.Rows[0]["Class_Name"], dta.Rows[0]["Division"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(details);
            //DataTable dt1 = operation.GetTable4Command(string.Format(@"select Active from tbl_MasterNews where Acadmic_Year={0}", HttpContext.Current.Session["Year"]));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    BusinessEntities bus = new BusinessEntities();
                    bus.StuAge = Convert.ToInt32(row["id"]);
                    bus.AadharNo = row["date"].ToString();
                    bus.AC = row["Batch_Code"].ToString();
                    bus.AC1 = row["Class_ID"].ToString();
                    bus.Acadmicyear = row["Division"].ToString();
                    bus.Access = row["BookName"].ToString();
                    bus.Confirm = row["topic"].ToString();
                    bus.EnqDate = row["notes"].ToString();
                    bus.Stdand = row["imagepath"].ToString();
                    bus.ParentName = row["pdf"].ToString();
                    bus.EnyStuName = row["Video"].ToString();
                    ilist.Add(bus);
                    
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Enquiry_CourseMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
    public static string Insertupdate(string Course, string ID, string Radioval)
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();

        if (Radioval == "1")
        {
            statement = string.Format(@"if not exists (Select * from tblcoursemasters where Course_name='{0}')begin insert into tblcoursemasters
(Course_name,created_on,created_by) values ('{0}',getDate(),'{1}') select 100 end else begin select -100 end", Course, HttpContext.Current.Session["UserID"]);
        }
        else
        {
            statement = string.Format(@"if exists (Select * from tblcoursemasters where ID='{2}')begin update tblcoursemasters set 
Course_name='{0}',modifie_on=getDate(),modified_by='{1}' where ID='{2}' select 200 end else begin select -200 end", Course, HttpContext.Current.Session["UserID"], ID);
        }
        strResult = operation.ExecuteScalar4Command(statement);
        return strResult;
    }


    [WebMethod]
    public static string Getstandard()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"Select distinct ID,Upper(Course_name)Course_name from tblcoursemasters");
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string GetDelete(int Id)
    {
        string strresult = "", statement = "";
        OperationClass op = new OperationClass();
        statement = string.Format(@"delete from tblcoursemasters where ID={0}", Id);
        strresult = op.ExecuteScalar4Command(statement);
        return strresult;
    }


}
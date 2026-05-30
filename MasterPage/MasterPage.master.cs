using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", true);
        }
        if (Session["Name"] == null)
        {
            Response.Redirect("~/frmlogin.aspx");
        }
        ////create a cookie
        //HttpCookie myCookie = new HttpCookie("myCookie");

        ////Add key-values in the cookie
        //myCookie.Values.Add("UName", HttpContext.Current.Session["UserName"].ToString());
        //myCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());

        //myCookie.Values.Add("UI", HttpContext.Current.Session["UserID"].ToString());
        //myCookie.Values.Add("Name", HttpContext.Current.Session["Name"].ToString());
        //myCookie.Values.Add("GroupID", HttpContext.Current.Session["GroupID"].ToString());
        //myCookie.Values.Add("GroupName", HttpContext.Current.Session["GroupName"].ToString());

        //myCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
        //myCookie.Values.Add("Sname", HttpContext.Current.Session["Sname"].ToString());
        //myCookie.Values.Add("trust", HttpContext.Current.Session["trust"].ToString());



        ////set cookie expiry date-time. Made it to last for next 12 hours.
        //// myCookie.Expires = DateTime.MaxValue;

        //myCookie.Expires.AddDays(1);

        ////Most important, write the cookie to client.
        //HttpContext.Current.Response.Cookies.Add(myCookie);

    }   
    
}

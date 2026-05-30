using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class HOSTEL_Room_Master : System.Web.UI.Page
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
    public static string InsertData(string RoomNo, string Date, string MaxStd, string BoysFees, string GirlsFees, string SecurityDeposite, string Total, string Val, string TotalGirl)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        if (Val == "1")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"if not exists(select * from tblBoarding_RoomMaster where RoomNo='{0}' and Academic_year='{8}') begin   INSERT INTO tblBoarding_RoomMaster
       (RoomNo, Date, MaximumStudent, BoysFees, GirlsFees, SecurityDeposite,Total, Created_On, Created_by,Academic_year, Vacant , booked,TotalGirlFee)
VALUES('{0}', '{1}', {2},  {3}, {4}, {5}, {6}, GETDATE(),'{7}',{8},   {2}  ,  0, {9});
SELECT @@IDENTITY end else begin select -2 end;",
                    RoomNo,
                    Date,
                    MaxStd,
                    BoysFees,
                    GirlsFees,
                    SecurityDeposite,
                    Total,
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    TotalGirl
                    );
        }

        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }


    [WebMethod]
    public static string DisplayRoomInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,Fees,Duration,SecurityDeposite,Total from tblBoarding_RoomMaster");
        qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,BoysFees,GirlsFees,SecurityDeposite,Total,TotalGirlFee from tblBoarding_RoomMaster where Academic_year='{0}'",Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditRoomInfo3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,Fees,Duration,SecurityDeposite,Total from tblBoarding_RoomMaster where ID='{0}';", ID);
        qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,BoysFees,GirlsFees,SecurityDeposite,Total,TotalGirlFee from tblBoarding_RoomMaster where ID='{0}' and Academic_year='{1}'", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateRoomInfo(string RoomNo, string Date, string MaxStd, string BoysFees, string GirlsFees, string SecurityDeposite, string Total, string Val, string ID,string TotalGirl)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {

         //   Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"update tblBoarding_RoomMaster set Date='{0}',RoomNo={1}, MaximumStudent={2}, BoysFees={3}, GirlsFees={4}, SecurityDeposite={5}, Total={6},Academic_year='{7}',Modified_by={8},Modified_on=GETDATE(),TotalGirlFee={10} where ID='{9}';
	SELECT '200';", Date, RoomNo, MaxStd, BoysFees, GirlsFees, SecurityDeposite, Total, Convert.ToInt32(HttpContext.Current.Session["Year"]),
         Convert.ToInt32(HttpContext.Current.Session["UserID"]), ID,TotalGirl);
            dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}
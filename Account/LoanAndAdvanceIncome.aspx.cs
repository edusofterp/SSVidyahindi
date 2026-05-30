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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_LoanAndAdvanceIncome : System.Web.UI.Page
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
    public static string InsertLoanAcount(string Date, string Name, string ContactNo, string Description, string EmailId, string LoanDate, string LoanAmount, string radiobutton, string LoanAccountNno)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string selectStatement = "";
        string strResult = "";
        string insertstatement = "";

        try
        {
            selectStatement = string.Format(@"Select isnull(max(LoanAcountNo),0)+1 LoanAcountNo from tblLoanAccountIncomeMaster", HttpContext.Current.Session["Year"]);
            string LoanAcountNo = operation.ExecuteScalar4Command(selectStatement);

            if (radiobutton == "1")
            {
                insertstatement = string.Format(@"if not exists(Select * from tblLoanAccountIncomeMaster where LoanAcountNo='{1}')begin insert into tblLoanAccountIncomeMaster
(Date,LoanAcountNo,Name,ContactNo ,Address, Loandate,LoanAmount,Created_On ,Created_by,EmailId) 
VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}',getdate(),{7},'{8}') Select 100 end else begin select -100 end",
        Date, LoanAcountNo, Name, ContactNo, Description, LoanDate, LoanAmount, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()), EmailId);
            }
            else
            {
                insertstatement = string.Format(@"if  exists(Select * from tblLoanAccountIncomeMaster where LoanAcountNo='{8}')begin update  tblLoanAccountIncomeMaster
set Date='{0}',Name='{1}',ContactNo='{2}',Address='{3}', Loandate='{4}',LoanAmount='{5}',Modified_on=getdate() ,Modified_by={6},EmailId='{7}' where LoanAcountNo='{8}' Select 200 end else begin select -200 end",
Date, Name, ContactNo, Description, LoanDate, LoanAmount, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()), EmailId, LoanAccountNno);
            }
            strResult = operation.ExecuteScalar4Command(insertstatement);

            if (strResult == "100")
            {
                strResult = LoanAcountNo;
            }

        }
        catch (Exception ex)
        {

        }
        return strResult;
    }



    [WebMethod]
    public static List<BusinessEntities> DisplayAccountInformation()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        try
        {
            qry = string.Format(@"select LoanAcountNo,Name,Address,ContactNo,LoanAmount from tblLoanAccountIncomeMaster");
            dt = operation.GetTable4Command(qry);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.LocalAddress = Convert.ToString(row["LoanAcountNo"]);
                business.Name = Convert.ToString(row["Name"]);
                business.Address = Convert.ToString(row["Address"]);
                business.ContactNo = Convert.ToString(row["ContactNo"]);
                business.Amount = Convert.ToDecimal(row["LoanAmount"]);
                ilist.Add(business);
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string EditAccount2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Date,LoanAcountNo,Name,ContactNo,Address,Loandate,LoanAmount,EmailId from tblLoanAccountIncomeMaster where LoanAcountNo={0};", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}
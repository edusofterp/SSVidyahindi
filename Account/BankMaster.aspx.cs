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

public partial class Account_BankMaster : System.Web.UI.Page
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
    public static string GetBankList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT ID, BANKNAME FROM TBL_ACCOUNTBANKLIST ORDER BY BANKNAME;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string NewBankEntry(string BankName)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        string qry = string.Format(@"IF NOT EXISTS(SELECT ID FROM TBL_ACCOUNTBANKLIST WHERE BANKNAME = '{0}')
BEGIN
    INSERT INTO TBL_ACCOUNTBANKLIST (BANKNAME, CREATEDON, CREATEDBY)
    VALUES('{0}', GETDATE(), '{1}');
    SELECT @@IDENTITY;
END
ELSE
BEGIN
    SELECT '-1';
END", BankName.ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

    [WebMethod]
    public static string NewBankMasterEntry(string BankName, string Branch, string Address, string ContactNumber, string val)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        // string insertstatment = "";
        try
        {


           //Address = Address.Replace("'", "''");
            if (val == "-1")
            {
                strResult = "-1";

            }
            else if (val == "1")
            {
                Int32 year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
                Int32 id = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
                qry = string.Format(@"IF NOT EXISTS
(SELECT Id FROM tbl_AccountBankMaster WHERE BankName = '{0}' AND Branch = '{1}')
BEGIN
	INSERT INTO TBL_ACCOUNTBANKMASTER 
	(BankName, Branch, Address, ContactNumber, Created_On,Created_By, Acadmic_year)
	VALUES ('{0}', '{1}', '{2}', '{3}',GETDATE(),'{4}','{5}');	
    SELECT @@IDENTITY;
END
ELSE
BEGIN
	SELECT '-1';
END", BankName, Branch.ToUpper(), Address.ToUpper(), ContactNumber.ToUpper(), id, year);
            }
            else if (val == "2")
            {
                qry = string.Format(@"IF NOT EXISTS(SELECT id FROM tbl_AccountBankMaster WHERE BankName = '{0}')
BEGIN
    UPDATE tbl_AccountBankMaster SET bankName = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
    SELECT '200';
END
ELSE
BEGIN
	SELECT '-1';
END", BankName,
    Branch.ToUpper(),
    Address.ToUpper(),
    ContactNumber.ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
    Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()));
            }
            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception e)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayBranchInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id, b.BankName,branch,address,contactnumber from tbl_AccountBankMaster a,tbl_accountBankList b where b.Id=a.BankName order by BankName;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string EditBranch2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select id, bankName,branch,address,contactnumber from tbl_AccountBankMaster where id={0};", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string UpdateBank(string BankName, string Branch, string Address, string ContactNumber, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        OperationClass operation = new OperationClass();


        qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_AccountBankMaster WHERE BankName = '{0}' )
BEGIN
	UPDATE tbl_AccountBankMaster
	SET Branch = '{1}', Address = '{2}', ContactNumber = '{3}', Modified_On = GETDATE(), Modified_By = '{5}', Acadmic_year = '{4}'
	WHERE Id = {6};
	SELECT '200';
END
ELSE
BEGIN
	SELECT '-1';
END", BankName, Branch, Address, ContactNumber, Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

     [WebMethod]
    public static string Deletebatch(string Id)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbl_AccountBankMaster where id={0} ", Id));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}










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

public partial class Accounts_AccountMaster : System.Web.UI.Page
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
    public static string NewAccountEntry(string BankId, string Branch, string AccountNo,string Address,string AccountHolderName, string BankMobile, string BankEmail, string AccountType, string IFSCCode, string DateOfOpening, string OpeningBalance, string IsSelected, string val)
    {
        string strResult = string.Empty; string strResult11 = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        //DateTime dtOpeningDate = new DateTime();
        //dtOpeningDate = DateTime.ParseExact(DateOfOpening, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        //DateOfOpening = dtOpeningDate.ToString("MM/dd/yyyy");

        if (val == "-1")
        {
            strResult = "-1";

        }
        else if (val == "1")
        {

            qry = string.Format(@"IF NOT EXISTS
(SELECT Id,convert(decimal(10,2), mainbalance),convert(decimal(10,2),OpeningBalance) FROM tbl_AccountBankAccount WHERE BankId = '{0}' AND Branch = '{1}' and AccountNo='{2}')
BEGIN
	INSERT INTO tbl_AccountBankAccount 
	(BankId, Branch, AccountNo,Address,AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening,mainbalance,IsSelected,Created_On, Created_By,OpeningBalance,TransactionType,chkDepositeDate)
	VALUES ('{0}', '{1}', '{2}', '{3}','{4}','{5}','{6}','{7}','{8}','{9}',{10},'{11}', GETDATE(), '{12}',{13},1,'{9}')	
    SELECT @@IDENTITY
END
ELSE
BEGIN 
	SELECT '-1'
END",
  BankId,
  Branch.ToUpper(),
  AccountNo.ToUpper(),
  Address.ToUpper(),
  AccountHolderName.ToUpper(),
  BankMobile.ToUpper(),
  BankEmail,
  AccountType,
  IFSCCode,
  DateOfOpening,
  OpeningBalance == "" ? "0" : OpeningBalance,
  IsSelected,

  Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
  OpeningBalance == "" ? "0" : OpeningBalance);
            #region
            //            if (OpeningBalance!="0")
//            {
//                string qry1 = string.Format(@"INSERT INTO tbl_AccountBankAccount 
//	(BankId, Branch, AccountNo,Address,AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening, OpeningBalance,IsSelected,Created_On, Created_By)
//	VALUES ('{0}', '{1}', '{2}', '{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}', GETDATE(), '{12}')	
//    SELECT @@IDENTITY
//END
//ELSE
//BEGIN 
//	SELECT '-1'
//END",
//      BankId,
//      Branch.ToUpper(),
//      AccountNo.ToUpper(),
//      Address.ToUpper(),
//      AccountHolderName.ToUpper(),
//      BankMobile.ToUpper(),
//      BankEmail,
//      AccountType,
//      IFSCCode,
//      dtOpeningDate,
//      OpeningBalance == "" ? "0" : OpeningBalance,
//      IsSelected,

//      Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
//            }
            //            strResult11 = operation.ExecuteScalar4Command(qry1);

            #endregion

        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_AccountBankAccount WHERE BankId = '{0}')
BEGIN
    UPDATE tbl_AccountBankAccount SET BankId = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END", BankId,
Branch.ToUpper(),
AccountNo.ToUpper(),
AccountHolderName.ToUpper(),
BankMobile.ToUpper(),
BankEmail,
AccountType.ToUpper(),
IFSCCode.ToUpper(),
DateOfOpening,
OpeningBalance.ToUpper(),

Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), OpeningBalance.ToUpper());

        }
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }




    [WebMethod]
    public static string DisplayAccountInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        qry = string.Format(@"select a.Id, b.BankName,c.Id,c.Branch,AccountNo,accountholdername,
case when AccountType=1 then 'SAVING' when AccountType=2 then 'CURRENT'  end AccountType,
 cast (mainbalance as decimal(10,2)) as OpeningBalance  from tbl_AccountBankAccount a,tbl_accountBankList b ,tbl_accountBankMaster c
where b.Id=a.BankId and c.Id=a.Branch");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string EditAccount2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, BankId, Branch, AccountNo, Address, AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode,isnull(convert(varchar,DateOfOpening,103),'')DateOfOpening, MainBalance,IsSelected from tbl_AccountBankAccount where id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string UpdateAccount(string BankId, string Branch, string AccountNo, string AccountHolderName, string BankMobile, string BankEmail, string AccountType, string IFSCCode, string DateOfOpening, string OpeningBalance, string IsSelected, string val, string Id, string Address)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";


        OperationClass operation = new OperationClass();


        qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_AccountBankAccount WHERE BankId = '{0}' )
BEGIN
	UPDATE tbl_AccountBankAccount
	SET BankId = '{0}', Branch = '{1}', AccountNo = '{2}', AccountHolderName = '{3}', BankMobile = '{4}', BankEmail = '{5}', AccountType = {6}, IFSCCode = '{7}', DateOfOpening ='{8}', OpeningBalance = {9}, IsSelected = {10},Modified_On = GETDATE(), Modified_By = '{11}', MainBalance={13}, Address='{14}' 
	WHERE Id = {12};
	SELECT '200';
END
ELSE
BEGIN
	SELECT '-1';
END", BankId, Branch, AccountNo, AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening, OpeningBalance, IsSelected,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id, OpeningBalance, Address);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string DropdownlistForBranch(string Id)
   {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select distinct a.Id,branch from tbl_AccountBankMaster a,tbl_accountBankList b
            where b.Id=a.BankName and b.Id='{0}';", Id);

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
            strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbl_AccountBankAccount where id={0} ", Id));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }


    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry order by id ASC;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}


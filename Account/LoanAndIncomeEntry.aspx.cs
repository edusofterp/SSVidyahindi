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
public partial class Account_LoanAndIncomeEntry : System.Web.UI.Page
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
    public static List<string> GetDetailsOnStudentCode1(string ID)
    {
        string selectStatement = "";
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();


        //        selectStatement = string.Format(@"select a.LoanAcountNo ,a.Name,a.LoanAmount,b.ReceivedAmount from 
        //tblLoanAccountIncomeMaster a, tblLoanAccountIncomeentry b where a.Id=b.id
        // and  a.LoanAcountNo={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);



        string Alteadypresent = operation.ExecuteScalar4Command(string.Format(@"  select top 1 ReceivedAmount
 from tblLoanAccountIncomeentry where  LoanAcountNo={1} order by id desc ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID));

        string lastpayment = "", lastlabance = "";

        if (Alteadypresent == "")//first time
        {
            selectStatement = string.Format(@"select LoanAcountNo ,Name,LoanAmount from 
        tblLoanAccountIncomeMaster   where 
          LoanAcountNo={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
            lastpayment = ""; lastlabance = "";

        }
        else
        { //paying instaments



            selectStatement = string.Format(@"select LoanAcountNo ,Name,LoanAmount from 
        tblLoanAccountIncomeMaster   where 
          LoanAcountNo={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);


            lastpayment = operation.ExecuteScalar4Command(string.Format(@"select top 1 ReceivedAmount
 from tblLoanAccountIncomeentry where  LoanAcountNo={1} order by id desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID));

            lastlabance = operation.ExecuteScalar4Command(string.Format(@"select top 1 Balance
 from tblLoanAccountIncomeentry where  LoanAcountNo={1} order by id desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID));

        }

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                // ilist.Add(row["a.LoanAcountNo"].ToString() + " | " + row["a.Name"].ToString() + " | " + row["a.LoanAmount"].ToString() + " | " + row["b.ReceivedAmount"].ToString());
                ilist.Add(row["LoanAcountNo"].ToString() + " | " + row["Name"].ToString() + " | " + row["LoanAmount"].ToString() + " | " + lastpayment.ToString() + " | " + lastlabance.ToString());
            }
        }

        return ilist;
    }


    [WebMethod]
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = {0};", BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }


    [WebMethod]
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch = {1};", BankId, BranchId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    //insert company details
    [WebMethod]
    public static string InsertInputData(List<string> ilist)
    {
        string strResult = "";
        string maibalance = "";
        string insertstatement = "";
        OperationClass operationclass = new OperationClass();
        string AccountHolderName = operationclass.ExecuteScalar4Command(string.Format(@"select AccountHolderName from tbl_AccountBankAccount where AccountNo='{0}';", ilist[10]));
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            if (ilist[4] == "") { ilist[4] = "0"; }


            if (ilist[14] == "1")
            {


                insertstatement = string.Format(@"if  exists(select * from tblLoanAccountIncomeMaster where LoanAcountNo={1}) 
begin insert into tblLoanAccountIncomeentry 
(Date,LoanAcountNo,Name,Amount,PreviousReceived,ReceivedAmount,Balance, PaymentMode,BankName,Branch,AccountNumber,ChequeNo,Created_On,Created_by,Description,PettyCashType,AccountHolderName)
  values('{0}','{1}','{2}',{3},{4},{5},{6},'{7}','{8}','{9}','{10}','{11}',getdate(),{12},'{13}','{14}','{15}')
  select 100 end else begin select 150 end",
     ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
      HttpContext.Current.Session["UserID"], ilist[12], ilist[13], AccountHolderName);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanAccountIncomeentry where ID={16}) 
    begin update tblLoanAccountIncomeentry  
    set Date = '{0}', LoanAcountNo='{1}',Name='{2}',Amount={3},PreviousReceived={4},ReceivedAmount={5},Balance={6},PaymentMode= '{7}',BankName='{8}',
        Branch='{9}',AccountNumber='{10}',ChequeNo='{11}',Modified_on=GETDATE(),Modified_by={12},Description='{13}',PettyCashType='{14}', AccountHolderNamewhere='{17}' id={16} select 50 end else begin select 150 end",
ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
HttpContext.Current.Session["UserID"], ilist[12], ilist[13], ilist[14], ilist[15], AccountHolderName);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

            decimal convertamount = Convert.ToDecimal(ilist[5]);
            // string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_accountbankaccount where bankid='{0}' and branch='{1}' and Account_No='{2}'", ilist[7], ilist[8], ilist[9]));
            if (ilist[8] != "--SELECT--" && ilist[9] != "--SELECT--" && ilist[10] != "--SELECT--")
            {
                string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select openingbalance
from tbl_accountbankaccount where  bankid in (select  id from tbl_accountBankList where BankName='{0}')  and AccountNo='{2}'
  and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}')", ilist[8], ilist[9], ilist[10]));

                string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_accountbankaccount set openingbalance={0}+{3} 
where bankid in (select  id from tbl_accountBankList where BankName='{4}') and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}') and AccountNo='{2}'"
    , checkprevopenbalance, ilist[9], ilist[10], convertamount, ilist[8]));
            }
            if (ilist[13] != "0")
            {
                string dtadmission1 = operationclass.ExecuteScalar4Command(string.Format(@"  select isnull(SUM(Amount),0)-isnull(sum(ExpenseAmount),0) as BalanceAmount,b.PettyCashType as PettyCashType
from tblpettycashtransaction a, tbl_PettyCashEntry b  where b.PettyCashType='{0}'and a.PettyCashType=b.PettyCashType group by b.PettyCashType , b.ID", ilist[13]));
                //                string updatecashbalance = operationclass.ExecuteScalar4Command(string.Format(@"update tblpettycashtransaction set openingbalance={0}-{3} 
                //where bankid in (select  id from tbl_accountBankList where BankName='{4}') and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}') and AccountNo='{2}'"
                //                    , dtadmission1, ilist[9], ilist[10], convertamount, ilist[8]));   
            }
        }

        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string GetTypeList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry order by id ASC;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = string.Format(@"select b.id,a.LoanAcountNo,b.DATE,a.NAME,Amount ,ReceivedAmount,Balance,PaymentMode,PettyCashType,
BankName,Branch,AccountNumber,Description from tblLoanAccountIncomeMaster a,tblLoanAccountIncomeentry b  where a.LoanAcountNo=b.LoanAcountNo order by a.LoanAcountNo ",
 Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                int cnt = 0;
                foreach (DataRow row in dt.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ID = Convert.ToInt16(row["id"]);
                    bussiness.CollgCode = Convert.ToString(row["LoanAcountNo"]);
                    bussiness.Address = Convert.ToString(row["DATE"]);
                    bussiness.Name = Convert.ToString(row["NAME"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Amount"]);
                    bussiness.SurName = Convert.ToString(row["ReceivedAmount"]);
                    bussiness.GRNumber = Convert.ToString(row["Description"]);
                    bussiness.FormNumber = Convert.ToString(row["Balance"]);
                    bussiness.CreatedDate = Convert.ToString(row["PaymentMode"]);
                    bussiness.ChequeDate = Convert.ToString(row["PettyCashType"]);
                    bussiness.DueDate = Convert.ToString(row["BankName"]);
                    bussiness.BankName = Convert.ToString(row["Branch"]);
                    bussiness.AccountType = Convert.ToString(row["AccountNumber"]);
                    bussiness.BranchName = Convert.ToString(row["Description"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetails(string LoanAcountNo, int Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select  b.id,a.LoanAcountNo,b.DATE,a.NAME,ChequeNo,Amount ,PreviousReceived,ReceivedAmount,Balance,PaymentMode,PettyCashType,
BankName,Branch,AccountNumber,Description from tblLoanAccountIncomeMaster a,tblLoanAccountIncomeentry b  where a.LoanAcountNo=b.LoanAcountNo and b.id={0} and b.LoanAcountNo={1}", Id, LoanAcountNo,
 Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                int cnt = 0;
                foreach (DataRow row in dt.Rows)
                {
                    cnt += 1;
                    // string checkprevopenbalance = opration.ExecuteScalar4Command(string.Format(@"select openingbalance
                    //from tbl_accountbankaccount where  bankid in (select  id from tbl_accountBankList where BankName='{0}')  and AccountNo='{2}'
                    //  and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}')", Convert.ToString(row["bank_name"]), Convert.ToString(row["branch_name"]), Convert.ToString(row["account"])));
                    // string updateopenbalance = opration.ExecuteScalar4Command(string.Format(@"update tbl_accountbankaccount set openingbalance={0}+{3} where bankid in (select  id from tbl_accountBankList where BankName='{4}') and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}') and AccountNo='{2}'", checkprevopenbalance, Convert.ToString(row["branch_name"]), Convert.ToString(row["account"]), Convert.ToString(row["Amount"]), Convert.ToString(row["bank_name"])));
                    string checkprevopenbalance = opration.ExecuteScalar4Command(string.Format(@"select openingbalance
                    from tbl_accountbankaccount where  bankid in (select  id from tbl_accountBankList where BankName='{0}')  and AccountNo='{2}'
                      and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}')", Convert.ToString(row["BankName"]), Convert.ToString(row["Branch"]), Convert.ToString(row["AccountNumber"])));
                    string updateopenbalance = opration.ExecuteScalar4Command(string.Format(@"update tbl_accountbankaccount set openingbalance={0}+{3} where bankid in (select  id from tbl_accountBankList where BankName='{4}') 
                    and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}') and AccountNo='{2}'", checkprevopenbalance, Convert.ToString(row["Branch"]), Convert.ToString(row["AccountNumber"]), Convert.ToString(row["ReceivedAmount"]), Convert.ToString(row["BankName"])));
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ID = Convert.ToInt16(row["id"]);
                    bussiness.CollgCode = Convert.ToString(row["LoanAcountNo"]);
                    bussiness.Address = Convert.ToString(row["DATE"]);
                    bussiness.Name = Convert.ToString(row["NAME"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Amount"]);
                    bussiness.FatherMail = Convert.ToString(row["PreviousReceived"]);
                    bussiness.SurName = Convert.ToString(row["ReceivedAmount"]);
                    bussiness.FormNumber = Convert.ToString(row["Balance"]);
                    bussiness.CreatedDate = Convert.ToString(row["PaymentMode"]);
                    bussiness.ChequeDate = Convert.ToString(row["PettyCashType"]);
                    bussiness.DueDate = Convert.ToString(row["BankName"]);
                    bussiness.BankName = Convert.ToString(row["Branch"]);
                    bussiness.AccountType = Convert.ToString(row["AccountNumber"]);
                    bussiness.BranchName = Convert.ToString(row["Description"]);
                    bussiness.cheque = Convert.ToString(row["ChequeNo"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}
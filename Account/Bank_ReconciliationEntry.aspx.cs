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


public partial class Bank_ReconciliationEntry : System.Web.UI.Page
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
    public static string DropdownlistForAcademic()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode ,acadmicyear from tblcompanymaster order by isselected desc;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }








    [WebMethod]
    public static string GetAccountsDetails(string startdate, string enddate, string BankId, string BranchId, string AccountId, string isupdate)
    {
        string strResult = string.Empty;

        string openingbalance1 = string.Empty;
        string qry = string.Empty;

        string PreviMainBalance = string.Empty;
        DataTable dt = new DataTable();
        DataTable data1 = new DataTable();
        OperationClass operation = new OperationClass();
        string condition = "", orderClause = "";
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        DateTime staretdate12 = new DateTime();
        string date2 = startdate + "-" + enddate;
        HttpContext.Current.Session["date"] = date2;

        Decimal TotalPreviousBalacne2 = 0;
        if (startdate != "" && enddate == "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

            orderClause = " order by a.created_on asc";
        }
        if (startdate != "" && enddate != "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");
            //condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + enddate + "')>=0";
        }

        string Startdate1 = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where ID={0}", AccountId));
        staretdate12 = DateTime.ParseExact(Startdate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        // string ss = staretdate12.ToString("MM/dd/yyyy");
        if (isupdate == "1")
        {
            if (staretdate12.Date < datestart.Date)
            {
                string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where Id={0}", AccountId));
                //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //previousStartdate = datestart.ToString("MM/dd/yyyy");
                string previousEndDate1 = "";
                DateTime time = new DateTime();
                 previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
                 previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where Id={2} )", startdate, enddate, AccountId, BankId, BranchId));

                 if (previousEndDate1!="")
                 {
                     time = DateTime.Parse(Convert.ToString(previousEndDate1)); 
                 }
               
                var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
                string mainbalance = "";
                string creditbalance = "";
                string creditbalance1 = "";
                string creditbalance2 = "";
                string debitbalance = "";
                string expencebalance = "";
                mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where ID={2} and BankId={0} and Branch={1}", BankId, BranchId, AccountId));
                creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Income Amount of Donation
                creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                //Total Deposite Amount of tblBankIntrestEntry
                creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from  tblExpenditure_Entry where Acadmic_year={5} and account in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                //------------------------------------------------------------

                //Total Expense Amount of tbl_AccountTransaction -
                string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction +
                string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction -
                string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction +
                string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
                Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
                TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);



                qry = string.Format(@"
      SELECT  distinct AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate',  SectionName, Amount, 
a.TransactionType, a.TransactionMode,  convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate ,  
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch  and a.chkDepositeDate is null  
union all 
select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is null  
union all 
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',a.AccountHolderName as Discriptions, Amount,null as TransactionType
,null as TransactionMode , convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null and Acadmic_year={0} and account in (select AccountNo from tbl_accountbankaccount where ID={5} ) 
and  DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0  and   
b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is null  
 union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is  null
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName  as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is  null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is  null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4})
order by ranjeet,ranjeet1,ranjeet2,Created_On asc

", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

                dt = operation.GetTable4Command(qry);
                Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                dt.Rows[0]["totalamountpp"] = sum;


            }
            else
            {


                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', SectionName, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2 
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is  null
union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
 convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is null 
union all 
select   AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'-') as ChequeNo, null as date,Created_On as 'Created_On',null as totalamountpp,chkDepositeDate,datepart(year,chkDepositeDate) as ranjeet,datepart(month,chkDepositeDate) as ranjeet1 ,datepart(day,chkDepositeDate) as ranjeet2  
from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
union all 
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',a.AccountHolderName as Discriptions, a.Amount,null as TransactionType
,null as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null and Acadmic_year={0} and account in (select AccountNo from tbl_accountbankaccount where ID={5} )
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is  null
  union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is  null
and BankName in (   select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is  null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is  null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4})
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On asc 

", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
                dt = operation.GetTable4Command(qry);



            }
        }

        else
        {

            if (staretdate12.Date < datestart.Date)
            {
                string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where ID={0}", AccountId));
                //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //previousStartdate = datestart.ToString("MM/dd/yyyy");
                string previousEndDate1 = "";
                DateTime time = new DateTime();
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where Id={2} )", startdate, enddate, AccountId, BankId, BranchId));

                if (previousEndDate1 != "")
                {
                    time = DateTime.Parse(Convert.ToString(previousEndDate1));
                }
                var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
                string mainbalance = "";
                string creditbalance = "";
                string creditbalance1 = "";
                string debitbalance = "";
                string expencebalance = "";
                string creditbalance2 = "";
                mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where ID={2} and BankId={0} and Branch={1}", BankId, BranchId, AccountId));
                creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Income Amount of Donation
                creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));



                //Total Deposite Amount of tblBankIntrestEntry
                creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));



                debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from  tblExpenditure_Entry where Acadmic_year={5} and account in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                //------------------------------------------------------------

                // -
                string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // -
                string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
                Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
                TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);




                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', SectionName, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
  AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not null
union all 
select AccountNo ,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode,convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is not null  
union all
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',a.AccountHolderName as Discriptions, Amount,null as TransactionType
,null as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null and Acadmic_year={0} and account in (select AccountNo from tbl_accountbankaccount where ID={5} ) 
  and  DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0  and   
  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not null 
  union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is not null
and BankName in (   select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode,  ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is  not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4})
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4})
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On asc 




", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

                dt = operation.GetTable4Command(qry);
                Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                dt.Rows[0]["totalamountpp"] = sum;
            }
            #region update
            else
            {

                qry = string.Format(@"
      SELECT  distinct AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate',  SectionName , Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2 
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not  null 
union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is not  null 
union all 
select   AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'-') as ChequeNo, null as date,Created_On as 'Created_On',null as totalamountpp,chkDepositeDate,datepart(year,DateOfOpening) as ranjeet,datepart(month,DateOfOpening) as ranjeet1 ,datepart(day,DateOfOpening) as ranjeet2 
from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
union all 
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',a.AccountHolderName as Discriptions, a.Amount,null as TransactionType
,null as TransactionMode ,convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null and Acadmic_year={0} and account in (select AccountNo from tbl_accountbankaccount where ID={5} )
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null 
  union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is not null
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
  union all
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not  null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   AccountHolderName   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4})
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'04/01/2020')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'02/02/2021')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On asc 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
                dt = operation.GetTable4Command(qry);
            }
            #endregion 

        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        // bs.TermFee=Convert.ToString("Amount");
        //  bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "SectionName", "AccountNo", "ChequeNo", "TransactionType", "TransactionMode");
        HttpContext.Current.Session["dtmain"] = data1;

        return strResult;

    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "", condition = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

      // if (ilist[1]!='0')
      // {
      //   condition += "cheque_no='" + ilist[1] + "'";
      //}
        //ilist[7] = ilist[7] + ".00";

        ilist[7] = Convert.ToDecimal(ilist[7]).ToString();
        

        try
        {
            string insertstatement = "";   

          string chk = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblExpenditure_Entry a, tblExpenditureMaster b where Expenditure_Date='{0}' and   cheque_no={1} and account='{2}' and  Expenditure_Name='{3}' and Amount={4}) select 0  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk1 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from DonationPaymet_Entry  where Expenditure_Date='{0}' and  cheque_no={1} and AccountNo='{2}' and  Discriptions='{3}' and amount={4}) select 1  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk2 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblBankIntrestEntry  where Intrest_Date='{0}' and AccountNo='{2}' and  Discriptions='{3}' and amount={4}) select 2  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk3 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanaaccountentry  where Date='{0}' and AccountNumber='{2}' and ChequeNo={1} and   Description='{3}' and ReceivedAmount={4}) select 3  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk4 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanAccountIncomeentry  where Date='{0}' and AccountNumber='{2}' and ChequeNo={1} and   Description='{3}' and ReceivedAmount={4}) select 4  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk5 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblPaymentEntry a, tblBillEntry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
and AccountNo='{2}' and  Particulars='{3}' and Cheque_Amount={4} and a.Bill_EntryNo=b.Bill_Id) select 5  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

          string chk6 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblSalePaymentEntry a, tblsalesentry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
and AccountNo='{2}' and  Particulars='{3}' and Cheque_Amount={4} and a.Bill_EntryNo=b.Bill_Id) select 6  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));



            if (chk == "0")
            {
                insertstatement = string.Format(@"if exists(select * from tblExpenditure_Entry a,tblExpenditureMaster b  where Expenditure_Date='{1}' and cheque_no={2} and account='{3}' and amount={5} and b.Expenditure_Code=a.Expenditure_type and Expenditure_Name='{4}'  )
begin update tblExpenditure_Entry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where cheque_no={2} and account='{3}' and Expenditure_Date='{1}' and amount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3],ilist[7],ilist[8]);

            }
           else if (chk1 == "1")
            {
                insertstatement = string.Format(@"if exists(select * from DonationPaymet_Entry  where Expendituer_Date='{1}' and   cheque_no={2} and AccountNo='{3}' and amount={5})
begin update DonationPaymet_Entry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where cheque_no={2} and AccountNo='{3}' and Expenditure_Date='{1}' and amount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3],ilist[7],ilist[8]);

            }
            else if (chk2 == "2")
            {
                insertstatement = string.Format(@"if exists(select * from tblBankIntrestEntry  where Intrest_Date='{1}' and  AccountNo='{3}' and Amount={5})
begin update tblBankIntrestEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where  AccountNo='{3}' and Intrest_Date='{1}' and Amount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3],ilist[7],ilist[8]);

            }
            else if (chk3 == "3")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanaaccountentry  where Date='{1}' and  AccountNumber='{3}' and ReceivedAmount={5})
begin update tblLoanaaccountentry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo={2} and  AccountNumber='{3}' and Date='{1}' and ReceivedAmount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chk4 == "4")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanaaccountentry  where Date='{1}' and  AccountNumber='{3}' and ReceivedAmount={5})
begin update tblLoanAccountIncomeentry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo={2} and  AccountNumber='{3}' and Date='{1}' and ReceivedAmount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
            }

            else if (chk5 == "5")
            {
                insertstatement = string.Format(@"if exists(select * from tblPaymentEntry  where  convert(varchar(50),Cheque_Date,103)='{1}' and  AccountNo='{3}' and Cheque_Amount={5})
begin update tblPaymentEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={1} where ChequeNo={2} and  AccountNo='{3}' and convert(varchar(50),Cheque_Date,103)='{1}' and Cheque_Amount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
            }


            else if (chk6 == "6")
            {
                insertstatement = string.Format(@"if exists(select * from tblSalePaymentEntry  where  convert(varchar(50),Cheque_Date,103)='{1}' and  AccountNo='{3}' and Cheque_Amount={5})
begin update tblSalePaymentEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={1} where ChequeNo={2} and  AccountNo='{3}' and convert(varchar(50),Cheque_Date,103)='{1}' and Cheque_Amount={5}
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
            }


            else
            {
                insertstatement = string.Format(@"if exists(select * from tbl_AccountTransaction where convert(decimal(11,2),amount)={7} and  ChequeNo='{2}' and AccountId in (select id from tbl_AccountBankAccount where AccountNo='{3}') and TransactionType={5} and TransactionMode={6})
begin update tbl_AccountTransaction set chkDepositeDate='{8}',ModifiedOn=getdate(),
ModifiedBy={0} where  ChequeNo='{2}' and AccountId in (select id from tbl_AccountBankAccount where AccountNo='{3}') and TransactionType={5} and TransactionMode={6} and convert(decimal(11,2),amount)={7}
select {0}
end else begin select -3 end",
                               Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3],ilist[5],ilist[6],ilist[7],ilist[8]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }





}
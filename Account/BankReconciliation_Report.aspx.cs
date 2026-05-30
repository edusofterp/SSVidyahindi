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


public partial class Account_BankReconciliation_Report : System.Web.UI.Page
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
    public static string GetAccountsDetails(string startdate, string enddate, string BankId, string BranchId, string AccountId)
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
      

            if (staretdate12.Date < datestart.Date)
            {
                string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where ID={0}", AccountId));
                //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //previousStartdate = datestart.ToString("MM/dd/yyyy");

                string previousEndDate1 = "";
                DateTime time = new DateTime();
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '08/01/2020')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where Id={2} )", startdate, enddate, AccountId, BankId, BranchId));
                if (previousEndDate1 != "")
                {
                    time = DateTime.Parse(Convert.ToString(previousEndDate1));
                }


                var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
                string mainbalance = "";
                string creditbalance = "";
                string debitbalance = "";
                string expencebalance = "";
                string creditbalance1 = "";
                string creditbalance2 = "";

                mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where ID={2} and BankId={0} and Branch={1}", BankId, BranchId, AccountId));
                creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Income Amount of Donation
                creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                //Total Deposite Amount of tblBankIntrestEntry
                creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from  tblExpenditure_Entry where  account in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //------------------------------------------------------------
                //-
                string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //-
                string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


            Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
            Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
            TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);




                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', SectionName as Description, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet,datepart(month,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet1 ,datepart(day,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet2 FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where   DATEDIFF(d,convert(datetime,a.chkDepositeDate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.chkDepositeDate,103),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not NULL
union all 
select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is null 
union all 
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',b.Expenditure_Name as Discriptions, a.Amount,null as TransactionType
,null as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet,datepart(month,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet1 ,datepart(day,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null  and account in (select AccountNo from tbl_accountbankaccount where ID={5} ) 
  and  DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0  and   
  b.Expenditure_Code=a.Expenditure_type and  a.chkDepositeDate is not NULL 
  union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblBankIntrestEntry where    DATEDIFF(d,convert(varchar,Created_On,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_On,101),'{2}')>=0   
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is not null
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode,ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On asc
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

                dt = operation.GetTable4Command(qry);
                Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                dt.Rows[0]["totalamountpp"] = sum;


            }

            else
            {

                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', ISNULL(SectionName,'-') as Description, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2  
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
where   DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not  null 
union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as Created_On,null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is null 
union all
select  AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'-') as ChequeNo, null as date,Created_On as Created_On,null as totalamountpp,chkDepositeDate,datepart(year,DateOfOpening) as ranjeet,datepart(month,DateOfOpening) as ranjeet1 ,datepart(day,DateOfOpening) as ranjeet2 
from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
union all 
select distinct account as AccountNo,Expenditure_Date AS 'TransactionDate',b.Expenditure_Name as Discriptions, a.Amount,isnull(null,'2') as TransactionType
,isnull(null,'2') as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,
a.chkDepositeDate,datepart(year,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet,datepart(month,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet1 ,datepart(day,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null  and account in (select AccountNo from tbl_accountbankaccount where ID={5} )
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null
  union all
select   AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblBankIntrestEntry where    DATEDIFF(d,convert(varchar,Created_On,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_On,101),'{2}')>=0   
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and  chkDepositeDate is not null
and BankName in (   select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2
from tblLoanaaccountentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all 
select   AccountNumber as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2
from tblLoanAccountIncomeentry where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID={5})and  chkDepositeDate is not null 
and BankName in (select BankName from  tbl_accountBankList where ID={3})  and Branch in (select Branch from tbl_AccountBankMaster where ID={4}) 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On asc
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
                dt = operation.GetTable4Command(qry);
            }
        strResult = operation.ConvertDataTableTojSonString(dt);
        // bs.TermFee=Convert.ToString("Amount");
        //  bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "Description", "AccountNo", "ChequeNo","TransactionMode", "TransactionType", "Amount");
        HttpContext.Current.Session["dt"] = data1;

        return strResult;

    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "", condition = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            string insertstatement = "";

            string chk = "";

            chk = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblExpenditure_Entry a, tblExpenditureMaster b where  cheque_no={1} and account='{2}' and  Expenditure_Name='{3}') select 0  else select 2", ilist[0], ilist[1], ilist[2], ilist[3]));

            if (chk == "0")
            {
                insertstatement = string.Format(@"if exists(select * from tblExpenditure_Entry  where  cheque_no={2} and account='{3}')
begin update tblExpenditure_Entry set chkDepositeDate='{1}',Modified_on=getdate(),
Modified_by={0} where cheque_no={2} and account='{3}'
select {0}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3]);

            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tbl_AccountTransaction where  ChequeNo={2} and AccountId in (select id from tbl_AccountBankAccount where AccountNo='{3}' ))
begin update tbl_AccountTransaction set chkDepositeDate='{2}',ModifiedOn=getdate(),
ModifiedBy={0} where  ChequeNo={2} and AccountId in (select id from tbl_AccountBankAccount where AccountNo='{3}')
select {0}
end else begin select -3 end",
                               Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3]);

            }



            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtview1 = (DataTable)HttpContext.Current.Session["bus"];
            //DataTable dtview2 = (DataTable)HttpContext.Current.Session["dance"];
            Account_BankReconciliation_Report pr = new Account_BankReconciliation_Report();
            //operation.CreatePaidfeeinhtml(dtview, "OtherPaidfeeRegister", "Other Paid Fee Register", 0, feetype);
            pr.Createdancepaidfeeinhtml(dtview, "BusPaidfeeRegister", "Bank Reconciliation Report", 0);
        }
        catch (Exception ex)
        {

        }
    }

    public void Createdancepaidfeeinhtml(DataTable dt, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal busfee = 0, totalbussfee = 0, closingBalance = 0, DebitTotal = 0, CreditTotal = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:70%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + 1 + "'>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeaderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Date</B></Td>");
                sb.Append("<Td align='center'><B>Description</B></Td>");
                sb.Append("<Td align='center'><B>Account No</B></Td>");
                sb.Append("<Td align='center'><B>Cheque</B></Td>");
               sb.Append("<Td align='center'><B>PaymentMode</B></Td>");
                sb.Append("<Td align='center'><B>Debit</B></Td>");
                sb.Append("<Td align='center'><B>Credit</B></Td>");
                sb.Append("<Td align='center'><B>Amount</B></Td>");
                sb.Append("</TR>");


                var count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'><b>" + count++ + "</b>");
                    sb.Append("<Td align='center'><b>" + row["TransactionDate"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Description"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["AccountNo"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["ChequeNo"] + "</b>");
                    if (row["TransactionMode"].ToString()=="1")
                    {
                        sb.Append("<Td align='left'><b>By Cash</b>");
                        
                    }
                    else if (row["TransactionMode"].ToString()=="2")
                    {
                        sb.Append("<Td align='left'><b>BY Cheque</b>");
                    }
                    else if (row["TransactionMode"].ToString() == "3")
                    {
                        sb.Append("<Td align='left'><b>By Online</b>");
                    }

                    else if (row["TransactionMode"].ToString() == "4")
                    {
                        sb.Append("<Td align='left'><b>By Pay Order</b>");
                    }
                    else  
                    {
                        sb.Append("<Td align='center'><b>-</b>");
                    }
                    if (row["TransactionType"].ToString() == "1")
                    {
                        sb.Append("<Td align='center'><b>-</b>");
                    }   
                    else
                    {
                        sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                        closingBalance -= Convert.ToDecimal( row["Amount"]);
                        DebitTotal += Convert.ToDecimal(row["Amount"]);
                    }
                    if (row["TransactionType"].ToString() == "1")
                    {
                        sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                        closingBalance += Convert.ToDecimal(row["Amount"]);
                        CreditTotal += Convert.ToDecimal(row["Amount"]);
                    }
                    else 
                    {
                        sb.Append("<Td align='center'><b>-</b>");
                    }
                   // sb.Append("<Td align='center'><b>" + row["TransactionMode"] + "</b>");
                    sb.Append("<Td align='right'><b>" + closingBalance + "</b>");

                    //closingBalance += Convert.ToDecimal(row["Amount"]);
                    //busfee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    //sb.Append("<Td align='right'><b>" + busfee + "</b>");
                    sb.Append("</TR>");
                }
            }
            totalbussfee = CreditTotal - DebitTotal;
           // totalbussfee = CreditTotal;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='3'><b>Total</b></Td>");
            sb.Append("<Td align='right' colspan='3'><b></b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + DebitTotal + "</b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + CreditTotal + "</b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + totalbussfee + "</b></Td>");

            sb.Append("</TR>");

            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();


            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {
        }
    }






}
using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
public partial class Account_SalesEntry : System.Web.UI.Page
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
    public static string getrate(string rate)
    {
        string strresult = "";
        string qry = "";
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            qry = string.Format(@"select ISNULL(rate,0)rate from tblCompanyIncomeMaster where CompanyIncome_Name='{0}'", rate);

            dt = operation.GetTable4Command(qry);
            strresult = operation.ConvertDataTableTojSonString(dt);
        }
        catch
        {
            Exception ex;
        }
        return strresult;

    }

    [WebMethod]
    public static string InsertupdateBillEntryDetails(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        try
        {
            DateTime date = new DateTime();
            if (ilist[4] != "null" && ilist[2] != "" && ilist[4] != "dd/MM/yyyy" && ilist[4] != null)
            {
                date = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[4] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[4] = null;
            }

            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operationclass.AcadmicYear();

            string insertstatement = "", deletestatement = "";

            string Company_Expense_Code = operationclass.ExecuteScalar4Command(string.Format(@"select distinct CompanyIncome_Code  from tblCompanyIncomeMaster where lower(rtrim(ltrim(CompanyIncome_Code )))='{0}' ", ilist[11].ToString().Trim().ToLower(), ilist[16]));
            string Expenditure_Code = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Expenditure_Code from tblExpenditureMaster where lower(rtrim(ltrim(Expenditure_Name)))='{0}' ", ilist[8].ToString().Trim().ToLower(), ilist[16]));


            string isbillpaid_unpaid = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Is_BillPaid_UnPaid from tblsalesentry where SUBSTRING(bill_invoice_no, PATINDEX('%[^0 ]%', bill_invoice_no + ' '), LEN(bill_invoice_no))='{0}' and Acadamic_Year={1}", ilist[3].ToString().TrimStart(new Char[] { '0' }), ilist[16]));
            string myQuery = string.Format(@"if exists(select * FROM tblsalesentry 
             where SUBSTRING(bill_invoice_no, PATINDEX('%[^0 ]%', bill_invoice_no + ' '), LEN(bill_invoice_no)) = lower('{0}')) 
                begin select 200 end else begin select 100 end", ilist[3].ToString().TrimStart(new Char[] { '0' }));
            string myresult = operationclass.ExecuteScalar4Command(myQuery);

            // string Bill_Id = operationclass.ExecuteScalar4Command(string.Format(@"select distinct Bill_Id from tblsalesentry a,tblCompanyIncomeMaster b where lower(rtrim(ltrim(b.CompanyIncome_Code)))='{0}' and a.Acadamic_Year={1}", ilist[0].ToString().Trim().ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string lastBillNo = operationclass.ExecuteScalar4Command(string.Format(@"select distinct   isnull(max(bill_id),0)+1  from tblsalesentry where acadamic_year={0}
                                                                     ", Convert.ToInt32(HttpContext.Current.Session["Year"])));


          


            if (ilist[10] == "1")
            {

                if (myresult == "200")
                {
                    if ((isbillpaid_unpaid).Trim() == "0")
                    {
                        strResult = "0";
                    }
                    else
                    {
                        strResult = "-10";
                    }

                }
                else
                {


                    //                    insertstatement = string.Format(@"insert into tblsalesentry(
                    //Company_Expense_Code,
                    //Bill_Invoice_No,
                    //Date,
                    //For_College_School,
                    //Particulars,AmountToPay,
                    //Expenditure_Code,
                    //Is_BillPaid_UnPaid,
                    //Acadamic_Year,
                    //Created_On,
                    //Created_By,
                    //Balance_Amount,BillAmount,cgst,sgst,Amountoftds, RateTDS,istdspaid_unpaid) 
                    //values({0},'{1}','{2}','{3}','{4}',{5},{6},{7},{8},getdate(),{9},{10},{11},{12},{13},{14},{15},0) select 999", 
                    //Company_Expense_Code, ilist[3].ToUpper(), ilist[4].ToUpper(), ilist[5], ilist[6].ToUpper(), Convert.ToDecimal(ilist[7]), Expenditure_Code, ilist[9],
                    //ilist[16], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToDecimal(ilist[7]), ilist[17], ilist[18], ilist[19], ilist[21], ilist[20]);




                    insertstatement = string.Format(@"   SET IDENTITY_INSERT tblsalesentry ON;  insert into tblsalesentry(
Company_Expense_Code,
Bill_Invoice_No,
Date,
For_College_School,
Particulars,
AmountToPay,
Expenditure_Code,
Is_BillPaid_UnPaid,
Acadamic_Year,
Created_On,
Created_By,
Balance_Amount,billamount,CGST,SGST,Amountoftds,bill_id,RateTDS)
values({0},'{1}','{2}','{3}','{4}',{5},{6},{7},{8},getdate(),{9},{10},'{11}','{12}','{13}','{14}','{15}','{16}') select '{15}'", Company_Expense_Code, ilist[3].ToUpper(),
ilist[4].ToUpper(), ilist[5], ilist[6].ToUpper(), Convert.ToDecimal(ilist[7]), Expenditure_Code, ilist[9], Convert.ToInt32(HttpContext.Current.Session["Year"]),
Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToDecimal(ilist[7]),
                        //ilist[16],
ilist[17],
ilist[18],
ilist[19],
ilist[21],
lastBillNo, ilist[20]);






                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    //string billID = operationclass.ExecuteScalar4Command(string.Format(@"Select isnull(max(bill_id),0) from tblsalesentry"));
                    //if (strResult == "999")
                    //{
                    //    strResult = billID;
                    //}
                }
            }
            else if (ilist[10] == "2")
            {

                if (ilist[9] == "0")
                {
                    insertstatement = string.Format(@"update tblsalesentry SET Company_Expense_Code='{0}',Bill_Invoice_No='{1}',Date='{2}',For_College_School='{3}',Particulars='{4}',AmountToPay={5},Expenditure_Code='{6}',Is_BillPaid_UnPaid={7},
                    Acadamic_Year={8},Modified_On=GETDATE(),Modified_By={9},balance_amount={5},BillAmount={11},cgst={12},sgst={13},RateTDS={14},Amountoftds={15} where Bill_id={10} and Acadamic_Year={8} select 2",
                    Company_Expense_Code, ilist[3].ToUpper(), ilist[4], ilist[5].ToUpper(), ilist[6].ToUpper(), Convert.ToDecimal(ilist[7]), Expenditure_Code, ilist[9], ilist[16], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1], ilist[17], ilist[18], ilist[19], ilist[20], ilist[21]);
                }
                else
                {
                    insertstatement = string.Format(@"update tblsalesentry SET Company_Expense_Code='{0}',Bill_Invoice_No='{1}',Date='{2}',For_College_School='{3}',Particulars='{4}',AmountToPay={5},Expenditure_Code='{6}',Is_BillPaid_UnPaid={7},
                    Acadamic_Year={8},Modified_On=GETDATE(),Modified_By={9},BillAmount={11},cgst={12},sgst={13},RateTDS={14},Amountoftds={15} where Bill_id={10} and Acadamic_Year={8} select 2",
                    Company_Expense_Code, ilist[3].ToUpper(), ilist[4], ilist[5].ToUpper(), ilist[6].ToUpper(), Convert.ToDecimal(ilist[7]), Expenditure_Code, ilist[9], ilist[16], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1], ilist[17], ilist[18], ilist[19], ilist[20], ilist[21]);
                }

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string sql = string.Format(@"select Bill_Invoice_No,bill_entryno,chequeno,cheque_amount,cash_amount,ecs_amount
from tblpaymententry where bill_entryno={0} and Acadamic_Year={1} ", ilist[1], ilist[16]);
                DataTable dt = operationclass.GetTable4Command(sql);

                if (dt.Rows.Count == 0)
                {

                    if (ilist[9] == "0")
                    {
                        deletestatement = string.Format(@"Delete from tblsalesentry where Bill_Id={0} and Is_BillPaid_UnPaid={1} and Acadamic_Year={2} select 3",
                            ilist[1], ilist[9], ilist[16]);

                        strResult = operationclass.ExecuteScalar4Command(deletestatement);
                    }

                }
                else
                {
                    strResult = "5";
                }


            }

        }

        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetExistingBillNoDetails(string Bill_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Id,b.Bill_Invoice_No,c.CompanyIncome_Code ,c.CompanyIncome_Name ,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 

from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Bill_Id like '{0}%'", Bill_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToString(row["Bill_id"]) + "|" + (Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyIncome_Code"]) + "|" + (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
(row["AmountToPay"]) + "|" + Convert.ToString(row["Expenditure_Code"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Expenditure_Name"]));
                    //+ "|" + Convert.ToString(row["BillAmount"]) + "|" + Convert.ToString(row["cgst"]) + "|" + Convert.ToString(row["sgst"]) + "|" + Convert.ToString(row["Amountoftds"]) + "|" +
                    //                         Convert.ToString(row["RateTDS"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingBillInvoiceDetails(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name ,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid
from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
and e.Expenditure_Code=b.Expenditure_Code and b.Bill_Invoice_No like '{0}%'", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" +
                        Convert.ToInt32(row["CompanyIncome_Code"]) + "|" +
                        (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Date"]) + "|" +
                        Convert.ToString(row["For_College_School"]) + "|" +
                        Convert.ToString(row["Particulars"]) + "|" +
                        Convert.ToDouble(row["AmountToPay"]) + "|" +
                        Convert.ToString(row["Expenditure_Code"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Bill_id"]) + "|" +
                        Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                        Convert.ToString(row["Expenditure_Name"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingBillInvoiceDetails1(string Bill_Invoice_No)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid 
from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
 and  b.Acadamic_Year={1} and e.Expenditure_Code=b.Expenditure_Code and b.Is_BillPaid_UnPaid=0 and b.Bill_Invoice_No like '{0}[0-9]%'", Bill_Invoice_No, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Invoice_No"])).ToUpper() + "|" + Convert.ToInt32(row["CompanyIncome_Code"]) + "|" + (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" + Convert.ToString(row["Date"]) + "|" + Convert.ToString(row["For_College_School"]) + "|" + Convert.ToString(row["Particulars"]) + "|" + Convert.ToDouble
(row["AmountToPay"]) + "|" + Convert.ToString(row["Expenditure_Code"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Bill_id"]) + "|" + Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" + Convert.ToString(row["Expenditure_Name"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingBillEntryDetails(string Bill_Invoice_No, string CompanyIncome_Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            sql = string.Format(@"select distinct Company_Expense_Code,Bill_Invoice_No,CompanyIncome_Name,Date,For_College_School,
Particulars,AmountToPay,Expenditure_Code,Is_BillPaid_UnPaid from 
tblsalesentry where Bill_Invoice_No={0} and Company_Expense_Code={1}", Bill_Invoice_No, CompanyIncome_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //  DataSet ds = opration.GetDataSet4Command(sql);
            DataTable dt = opration.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Bill_Invoice_No = Convert.ToString(row["Bill_Invoice_No"]);
                bussiness.Company_Expense_Code = Convert.ToInt32(row["Company_Expense_Code"]);
                //bussiness.CompanyIncome_Name = Convert.ToString(row["CompanyIncome_Name"]);
                bussiness.Date = Convert.ToString(row["Date"]);
                bussiness.For_College_School = Convert.ToString(row["For_College_School"]);
                bussiness.Particulars = Convert.ToString(row["Particulars"]);
                bussiness.AmountToPay = Convert.ToDouble(row["AmountToPay"]);
                bussiness.Expenditure_Code = Convert.ToString(row["Expenditure_Code"]);
                bussiness.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

                ilist.Add(bussiness);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]

    public static List<string> GetCompany_NamewithDetails2(string CompanyIncome_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"SELECT distinct CompanyIncome_Code,UPPER(CompanyIncome_Name) 
CompanyIncome_Name,UPPER(CompanyIncome_Address)CompanyIncome_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyIncome_PhoneNo,
CompanyIncome_FaxNo,CompanyIncome_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,
UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyIncomeMaster 
", Convert.ToInt32(HttpContext.Current.Session["Year"]));// changes
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyIncome_Code"]) + "|" + Convert.ToString(rows["CompanyIncome_Name"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetExistingExpenditureDetails(string Expenditure_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblExpenditureMaster where lower(ltrim(rtrim(Expenditure_Name))) like '{0}%' and Is_Cancel_Expenditure!=1 ", Expenditure_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" +
                        (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Is_Cancel_Expenditure"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetExistingBillIdDetails(string Bill_Id, string Year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select distinct b.Bill_Invoice_No,c.CompanyIncome_Code,c.CompanyIncome_Name,
CONVERT(VARCHAR(10),b.Date, 103)AS Date,b.bill_id,b.For_College_School,e.Expenditure_Name,
b.Particulars,b.AmountToPay,b.Expenditure_Code,b.Is_BillPaid_UnPaid,b.BillAmount,b.cgst,b.sgst,b.Amountoftds,c.Rate 
from tblsalesentry b,tblCompanyIncomeMaster c ,tblExpenditureMaster e
where b.Company_Expense_Code=c.CompanyIncome_Code
and e.Expenditure_Code=b.Expenditure_Code and b.bill_id like '{0}%' and b.Acadamic_Year='{1}' order by bill_id;", Bill_Id, Year);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add((Convert.ToString(row["Bill_Id"])).ToUpper() + "|" +
                         Convert.ToInt32(row["CompanyIncome_Code"]) + "|" +
                         (Convert.ToString(row["CompanyIncome_Name"])).ToUpper() + "|" +
                         Convert.ToString(row["Date"]) + "|" +
                         Convert.ToString(row["For_College_School"]) + "|" +
                         Convert.ToString(row["Particulars"]) + "|" +
                         Convert.ToInt32(row["AmountToPay"]) + "|" +
                         Convert.ToString(row["Expenditure_Code"]) + "|" +
                         Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                         Convert.ToString(row["Bill_Invoice_No"]) + "|" +
                         Convert.ToString(row["Is_BillPaid_UnPaid"]) + "|" +
                         Convert.ToString(row["Expenditure_Name"]) + "|" +
                          Convert.ToString(row["BillAmount"]) + "|" +
                          Convert.ToString(row["cgst"]) + "|" +
                          Convert.ToString(row["sgst"]) + "|" +
                          Convert.ToString(row["Amountoftds"]) + "|" +
                          Convert.ToString(row["Rate"])
                         );

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster 
order by acadmicyear desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string GetDayName(string Date, string Year)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        DateTime dateAttendence = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string FormatDate = dateAttendence.ToString("MM/dd/yyyy");

        string MonthWisedate = dateAttendence.ToString("MM/dd/yyyy");

        string checkRange = string.Format(@"if exists(Select Financial_start,Financial_end,* from tblcompanymaster where '{0}'>=Financial_start and '{0}'<=Financial_end and CompanyCode='{1}' )
begin Select 100  end else begin select -100 end", MonthWisedate, Year);

        strResult = operation.ExecuteScalar4Command(checkRange);



        return strResult;
    }
}
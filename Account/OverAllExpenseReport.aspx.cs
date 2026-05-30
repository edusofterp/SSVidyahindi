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
public partial class Account_OverAllExpenseReport : System.Web.UI.Page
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
    public static string GetExpList()
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"SELECT DISTINCT Expenditure_Code, Expenditure_Name FROM tblExpenditureMaster ORDER BY Expenditure_Name;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string startdate, string enddate, string BankName, string Section)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            string dt = "";
            //DataTable bankid = new DataTable();
            // DataTable dtadmission = new DataTable(); 



            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                // condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

                //orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
            }











            if (BankName == "--All--" && Section == "--All--")
            {
                dt = string.Format(@"select  max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(Amount,0))Amount ,MAX(AccountHolderName)AccountHolderName
from
(
select max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(ExpenseAmount,0))Amount, max(PettyCashType)AccountHolderName
from tblpettycashtransaction
 where DATEDIFF (d,convert(datetime,Date,103),'{0}')<=0 and  DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0 and Expenditure_type is not null 
 group by Expenditure_type
union all 
select B.Expenditure_Name,  sum (convert(decimal(10,2),a.Amount))Amount,max(c.AccountHolderName)AccountHolderName
from tblExpenditure_Entry a,tblExpenditureMaster b,tbl_AccountBankAccount c
 where 
 b.Expenditure_Code=a.Expenditure_type and a.Account=c.AccountNo and
DATEDIFF (d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0 
 GROUP BY Expenditure_Name   
 )as fdsgfhj   GROUP BY Expenditure_type ", startdate, enddate);
            }
            else if (BankName == "--All--" && Section != "--All--")
            {
                dt = string.Format(@"select  max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(Amount,0))Amount ,MAX(AccountHolderName)AccountHolderName
from
(
select max(b.AccountHolderName)  as Expenditure_type, sum(convert(decimal (10,2),Amount))as Amount,max(b.AccountHolderName) as AccountHolderName 
from tbl_accounttransaction a,tbl_AccountBankAccount b
 where   a.AccountId=b.id and b.AccountHolderName='{3}' and 
  DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 
  and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0 and a.TransactionType in (2,3)
union all 
select max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(ExpenseAmount,0))Amount, max(PettyCashType)AccountHolderName
from tblpettycashtransaction
 where DATEDIFF (d,convert(datetime,Date,103),'{0}')<=0 and  DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0 and Expenditure_type is not null
  and PettyCashType='{3}'
 group by Expenditure_type
union all 
select B.Expenditure_Name,  sum (convert(decimal(10,2),a.Amount))Amount,max(c.AccountHolderName)AccountHolderName
from tblExpenditure_Entry a,tblExpenditureMaster b,tbl_AccountBankAccount c
 where 
 b.Expenditure_Code=a.Expenditure_type and a.Account=c.AccountNo and
DATEDIFF (d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0 
and c.AccountHolderName='{3}'
 GROUP BY Expenditure_Name   
 )as fdsgfhj   GROUP BY Expenditure_type  ", startdate, enddate, BankName, Section);
            }
            else if (BankName != "--All--" && Section != "--All--")
            {
                dt = string.Format(@"select  max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(Amount,0))Amount ,MAX(AccountHolderName)AccountHolderName
from
(
select max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(ExpenseAmount,0))Amount, max(PettyCashType)AccountHolderName
from tblpettycashtransaction
 where DATEDIFF (d,convert(datetime,Date,103),'{0}')<=0 and  DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0 and Expenditure_type is not null
  and PettyCashType='{3}' and Expenditure_type='{2}'
 group by Expenditure_type
union all 
select B.Expenditure_Name,  sum (convert(decimal(10,2),a.Amount))Amount,max(c.AccountHolderName)AccountHolderName
from tblExpenditure_Entry a,tblExpenditureMaster b,tbl_AccountBankAccount c
 where 
 b.Expenditure_Code=a.Expenditure_type and a.Account=c.AccountNo and
DATEDIFF (d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0 
and c.AccountHolderName='{3}' and Expenditure_Name='{2}'
 GROUP BY Expenditure_Name   
 )as fdsgfhj   GROUP BY Expenditure_type  ", startdate, enddate, BankName, Section);
            }
            DataTable dtadmission = operation.GetTable4Command(dt);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.CollgCode = Convert.ToString(row["Expenditure_type"]);
                    bussiness.Amount = Convert.ToDecimal(row["Amount"]);
                    bussiness.Name = Convert.ToString(row["AccountHolderName"]);
                   GrandPaidFee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    bussiness.TotalFee = GrandPaidFee;
                    ilist.Add(bussiness);
                   HttpContext.Current.Session["TotalAmount"] = GrandPaidFee;
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dtview1 = (DataTable)HttpContext.Current.Session["bus"];
            DataTable dtview2 = (DataTable)HttpContext.Current.Session["dance"];
            Account_OverAllExpenseReport pr = new Account_OverAllExpenseReport();

            //operation.CreatePaidfeeinhtml(dtview, "OtherPaidfeeRegister", "Other Paid Fee Register", 0, feetype);

            pr.Createdancepaidfeeinhtml(dtview, "DancePaidfeeRegister", "Account Over All ExpenseReport", 0);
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
            decimal busfee = 0, totalbussfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + 1 + "'>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeaderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Expense Type</B></Td>");
                sb.Append("<Td align='center'><B>Section Name</B></Td>");
                sb.Append("<Td align='center'><B>Amount</B></Td>");

                sb.Append("</TR>");
                var count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'><b>" + count++ + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Expenditure_type"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["AccountHolderName"] + "</b>");
                    sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                    busfee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    //sb.Append("<Td align='right'><b>" + busfee + "</b>");
                    sb.Append("</TR>");
                }
            }
            totalbussfee = busfee;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='3'><b>Total</b></Td>");
            sb.Append("<Td align='right'><b>" + totalbussfee + "</b></Td>");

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




    [WebMethod]
    public static string GetExpList1()
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry order by id ASC;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);
        return strResult;
    }




}
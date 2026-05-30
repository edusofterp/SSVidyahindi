using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_StaffRetrivalDetails : System.Web.UI.Page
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

        string StaffID = "";
        if (Request.QueryString["StaffRetrivalID"] != null)
        {
            StaffID = Request.QueryString["StaffRetrivalID"].ToString();
        }
        //GetDetails(StaffID);
        Session["StaffDetailsID"] = StaffID;
    }

    [WebMethod]
    public static string GetDetails(string StaffID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectstatement = string.Format(@"Select a.Name,a.Address,a.ContactNo,case when a.Gender=1 then 'Male' when a.Gender=2 then 'Female'  when a.Gender=3 then 'Other' end as Gender,
a.Email,a.Reference,a.Post,a.Experience,a.Education,case when a.MarritalStatus=1 then 'Married' when a.MarritalStatus=2 then 'UnMarried' end as MarritalStatus,a.Appointmentmode,IsActive,
b.bloodgroup,Convert(varchar(10),b.DOB,103) as DOB from  tbl_HRinterviewmaster a,tbl_HRStaff b where a.id=b.staff_id and a.id='{0}' ", StaffID);

        DataTable dt = operation.GetTable4Command(selectstatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetSalary(string StaffID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"Select a.StaffSalaryID,Name,Post,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,
ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal from  tbl_HRStaffSalary a,tbl_HRInterviewMaster b where a.StaffSalaryID=b.ID and a.StaffSalaryID='{0}' ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetLeave(string StaffID) 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"Select * from tbl_HRLeave where StaffID='{0}' ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static IList<BusinessEntities> GetPaySlip(string StaffID) 
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = string.Format(@"Select TotalDays,Present,Absent,Granted,Payble,Gross,NetPayble,
case 
when SalaryMonth=1 then 'JANUARY' when SalaryMonth=2 then 'FEBRUARY'
when SalaryMonth=3 then 'MARCH' when SalaryMonth=4 then 'APRIL'
when SalaryMonth=5 then 'MAY' when SalaryMonth=6 then 'JUNE'
when SalaryMonth=7 then 'JULY' when SalaryMonth=8 then 'AUGUST'
when SalaryMonth=9 then 'SEPTEMBER' when SalaryMonth=10 then 'OCTOBER'
when SalaryMonth=11 then 'NOVEMBER' when SalaryMonth=12 then 'DECEMBER'
end MonthName,
SalaryMonth from tbl_HRStaffSalaryReceipt where StaffID='{0}'
order by SalaryMonth desc ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.ContactNo = Convert.ToString(row["TotalDays"]);
                business.MotherOccupation = Convert.ToString(row["Present"]);
                business.MotherName = Convert.ToString(row["Absent"]);
                business.AccountNo = Convert.ToString(row["Granted"]);
                business.StudentCode = Convert.ToString(row["Payble"]);
                business.calenderfee = Convert.ToDecimal(row["Gross"]);
                business.monthfee = Convert.ToDecimal(row["NetPayble"]);
                business.FatherName = Convert.ToString(row["MonthName"]);
                ilist.Add(business);
            }
        }

        return ilist;
    }

}
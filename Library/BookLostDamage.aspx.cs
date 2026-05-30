using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Library_BookLostDamage : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

    [WebMethod]
    public static List<string> GetDetailsOnStudentCode(string studentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();


        string sql = string.Format(@"Select distinct Applicant_type,Surname+' '+Name+' '+Father_Name as Name,b.BatchCode,b.Batch_ID  from tbladmissionfeemaster a,tblbatchmaster	b where a.Class_Name=b.Batch_for and applicant_type like '{0}%'
 and a.acadmic_year={1} and a.acadmic_year=b.acadmic_year ", studentCode, HttpContext.Current.Session["year"]);
        DataTable dt = operation.GetTable4Command(sql);
        
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString());
        }
        return ilist;

    }
    [WebMethod]
    public static List<string> GetDetailsOnStudentCodeAru(string studentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"Select distinct Applicant_type,Surname+' '+Name+' '+Father_Name as Name,b.BatchCode,b.Batch_ID  from tbladmissionfeemaster a,tblbatchmaster	b where a.Class_Name=b.Batch_for and applicant_type='{0}'
 and a.acadmic_year={1} and a.acadmic_year=b.acadmic_year ", studentCode, HttpContext.Current.Session["year"]);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString());
        }
        return ilist;

    }
    [WebMethod]
    public static IList<BusinessEntities> GetBookAutotable(string ID, string RadioVal)
    {
        string strResult = "";
        string selectStatement = "";
        string confition = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (RadioVal == "1")
            {
                confition += "and studentcode='"+ID+"'";
            }
            else if (RadioVal == "2")
            {
                confition += "and StaffId='" + ID + "'";
            }

            selectStatement = string.Format(@"Select   AccessionNo,Rate as noofbooktaken,Category_Name,BookTitle,Author,Convert(varchar(10),Issuedate,103)Issuedate,
Convert(varchar(10),DueDate,103)DueDate  from tbl_Libraryentry a,tblbookmaster b inner join tblbookcategorymaster on Book_category=BookCategoryID
where Active=1 and a.AccessionNo=b.BookCode {0}", confition);

            DataTable dt = operation.GetTable4Command(selectStatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Applicant = Convert.ToString(row["AccessionNo"]);
                    business.StudentCode = Convert.ToString(row["noofbooktaken"]);
                    business.Name1 = Convert.ToString(row["Category_Name"]);
                    business.Name = Convert.ToString(row["BookTitle"]);
                    business.FatherName = Convert.ToString(row["Author"]);
                    business.Date = Convert.ToString(row["Issuedate"]);
                    business.DueDate = Convert.ToString(row["DueDate"]);
                    ilist.Add(business);
                }
            }
       
        }
        catch (Exception acc)
        { 
        }
        return ilist;
    }




    [WebMethod]
    public static string ReturnBooks(string ID, string RadioVal, string Fine, string Books, string BatchID,string TotalAmount)
    {
        string strResult = "200";
        string UpdateStatement = ""; 
        string confition = "";
        string BookAmount = "0";
        string cond = "null";
        OperationClass operation = new OperationClass();
        try
        {
            if (RadioVal == "1")
            {
                confition += "and studentcode='" + ID + "'";
            }
            else if (RadioVal == "2")
            {
                confition += "and StaffId='" + ID + "'";                
            }
            BookAmount = Convert.ToString(Convert.ToDecimal(TotalAmount) - Convert.ToDecimal(Fine));
            string[] booksarr = Books.Split(',');
            //int m = booksarr.Length();

            for (int i = 0; i < booksarr.Length; i++)
            {
                if (strResult == "200")
                {
                    UpdateStatement = string.Format(@"if not exists(select * from tbl_Libraryentry where AccessionNo='-10' )
begin Update tbl_Libraryentry set Active='0' where AccessionNo in ('{0}') {1}  Select '200'
End Else begin Select '-200' End", booksarr[i], confition);

                    strResult = operation.ExecuteScalar4Command(UpdateStatement);
                }
                else
                {
                    strResult = "-200";
                }

            }
            if (strResult == "200" && Fine!= "0" )
            {
                string InsertFine = string.Format(@"if not exists(Select * from tbl_LibraryBookLostDamage where FineAmount='-10') begin insert into tbl_LibraryBookLostDamage
(StudentCode,BatchID,AcadmicYear,FineAmount,Books,CreatedOn,CreatedBy,Staff_id,UserType,BookAmount,TotalAmount)values('{0}','{1}','{2}','{3}','{4}',getDate(),'{5}','{6}','{7}','{8}','{9}') select '200' end else begin
select -200 end", RadioVal == "1" ? ID : "", BatchID, HttpContext.Current.Session["Year"], Fine, Books, HttpContext.Current.Session["UserID"], RadioVal == "2" ? ID : "", RadioVal, BookAmount, TotalAmount);

                strResult = operation.ExecuteScalar4Command(InsertFine);
            }
           
        }
        catch (Exception acc)
        { 
            strResult="-10";
        }


        return strResult;
    }



 
}
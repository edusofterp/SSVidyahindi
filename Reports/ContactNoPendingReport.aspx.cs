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
using System.Web.Services;
using System.Collections.Generic;
using System.IO;

public partial class Reports_ContactNoPendingReport : System.Web.UI.Page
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
    public static List<string> GetStudentCodeAutocomplete(string name)
   {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,b.batch_code,
Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a ,tbladmissionfeemaster b
where (CONVERT(varchar,Student_Code)='{0}')  and Applicant_type=CONVERT(varchar,Student_Code) and b.acadmic_year={1} order by Student_Code", name.ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "|" +
                        Convert.ToString(rows["Name"]).ToUpper() + "|" +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "|" +
                        Convert.ToString(rows["Roll_number"]).ToUpper() + "|" +
                        Convert.ToString(rows["Student_Code"]) + "|" +
                        Convert.ToString(rows["Batch_Code"]));

                }
            }


        }
        catch (Exception ex)
        {

        }


        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudents(string batchcode, string studentcode, string batchid, string studentm, string fatherm, string motherm, string studentemail, string standard, string division)
    {

        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();

        try
        {
            string studentmobsql = "", fathermobsql = "", mothermobsql = "", studentemailsql = "", condition = "", condition1 = "", orderclause = "", selectstatment = "";

            if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && batchcode.ToUpper() != "YYY")
                condition = condition + " and b.batch_code in (select batch_code from tblbatchmaster where batchcode like '" + batchcode.ToLower().Trim() + "%'  and acadmic_year=" + HttpContext.Current.Session["Year"] + ")";
            if (studentcode.ToLower() != "yyy" && studentcode.ToUpper() != "YYY")
                condition1 = " and a.student_code='" + studentcode + "'";
            if (division != "" && division != "Select" && division.ToUpper() != "YYY")
                condition += "and b.division= '" +division +"'";
            if (studentm == "1")
                studentmobsql = "(a.Self_Moblie_Number is null or len(a.Self_Moblie_Number) < 5)";
            if (standard != "null" && standard != "Select" && standard != "0" && standard.ToUpper() != "YYY")
                condition += " and b.class_name='" + standard +"'";

            if (fatherm == "1")
            {
                if (studentmobsql == "")
                    fathermobsql = "  a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5";
                else
                    fathermobsql = " (a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5)";
            }
            else
            {
                if (studentmobsql == "")
                    fathermobsql = "  a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5";
                else
                    fathermobsql = " (a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5)";
            }

            if (motherm == "1")
            {
                if (studentmobsql == "" || fathermobsql == "")
                    mothermobsql = "a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5";
                else
                    mothermobsql = "(a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5)";
            }
            else
            {
                if (studentmobsql == "" || fathermobsql == "")
                    mothermobsql = "a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5";
                else
                    mothermobsql = "(a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5)";
            }
            if (studentemail == "1")
            {
                if (studentmobsql == "" || fathermobsql == "" || mothermobsql == "")
                    studentemailsql = " a.Father_Email_Address is null or len(a.Father_Email_Address) < 5";
                else
                    studentemailsql = " and (a.Father_Email_Address is null or len(a.Father_Email_Address) < 5)";
            }
            else 
            {
                if (studentmobsql == "" || fathermobsql == "" || mothermobsql == "")
                    studentemailsql = " a.Father_Email_Address is null or len(a.Father_Email_Address) < 5";
                else
                    studentemailsql = " and (a.Father_Email_Address is null or len(a.Father_Email_Address) < 5)";
            }
//            selectstatment = string.Format(@"select row_number()over(order by Student_Code) as sr, Student_Code,UPPER(ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'')) as name,
//roman_keyword+'/'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,replace(a.Father_Mobile_number,0,'') as Father_Mobile_number,
//replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
//from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
//where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
//and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
//and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and ({2}{3}{4}{5}) {7} {8} and Res_Address =''
//order by b.Batch_Code,b.class_name,b.Division,Roll_Number", 
//          studentcode,Convert.ToInt32(HttpContext.Current.Session["Year"]),studentmobsql, fathermobsql, mothermobsql, 
//          studentemailsql, condition, condition1, orderclause);


            selectstatment = string.Format(@" select distinct  '' as'sr',Student_Code,UPPER(ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'')) as name,
            roman_keyword+'-'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,Father_Mobile_number,
            replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
            from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
            where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
            and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
            and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and ({2}  {3}and {4} and {5}) {7} {8} and Res_Address =''",
          studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), studentmobsql, fathermobsql, mothermobsql,
          studentemailsql, condition, condition1, orderclause);


//            selectstatment = string.Format(@" select distinct Student_Code,UPPER(ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'')) as name,
//roman_keyword+'/'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,as Father_Mobile_number,
//replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
//from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
//where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
//and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
//and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and ({2}  {3}and {4} and {5}) {7} {8} and Res_Address =''",
//          studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), studentmobsql, fathermobsql, mothermobsql,
//          studentemailsql, condition, condition1, orderclause);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BatchCode"]).ToUpper() + "|" + Convert.ToString(rows["Name"]).ToUpper()
                       + "|" + Convert.ToString(rows["Student_Code"]).ToUpper() + "|" + Convert.ToString(rows["std"]).ToUpper()
                       + "|" +  Convert.ToString(rows["Roll_Number"])  + "|" + Convert.ToString(rows["Self_Moblie_Number"])
                       + "|" + Convert.ToString(rows["Father_Mobile_number"]) + "|" +
                       Convert.ToString(rows["Mother_Mobile_Number"]).ToUpper() + "|" + (Convert.ToString(rows["Res_Address"]) == "NULL" ? "" : Convert.ToString(rows["Res_Address"]) == null ? "" : Convert.ToString(rows["Res_Address"]) == "0" ? "" : Convert.ToString(rows["Res_Address"]).Trim().ToLower()));
                }
                DataTable dispalaytable = dt;
                //chnage column name
                dispalaytable.Columns["sr"].ColumnName = "Sr.";
                dispalaytable.Columns["Student_Code"].ColumnName = "StudentCode";
                dispalaytable.Columns["Roll_Number"].ColumnName = "Roll NO";
                dispalaytable.Columns["name"].ColumnName = "Student Name";
                dispalaytable.Columns["Self_Moblie_Number"].ColumnName = "Student Mobile";
                dispalaytable.Columns["Father_Mobile_number"].ColumnName = "Father Mobile";
                dispalaytable.Columns["Mother_Mobile_Number"].ColumnName = "Mother Mobile";
               // dispalaytable.Columns["Father_Email_Address"].ColumnName = "Student EmailID";
                //condition

                dispalaytable.Columns.Add("ChkCounter");
                for (int i = 0; i < dispalaytable.Rows.Count; i++)
                    dispalaytable.Rows[i]["ChkCounter"] = 0;
                dispalaytable.Columns.Remove("BatchCode");
                dispalaytable.Columns.Remove("Batch_For");
                if (studentm == "0")
                    dispalaytable.Columns.Remove("Student Mobile");
                if (fatherm == "0")
                    dispalaytable.Columns.Remove("Father Mobile");
                if (motherm == "0")
                    dispalaytable.Columns.Remove("Mother Mobile");
                //if (studentemail == "0")
                //    dispalaytable.Columns.Remove("Student EmailID");

                HttpContext.Current.Session["ContactDetails1"] = dispalaytable;
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
       
        DataTable dt = (DataTable)HttpContext.Current.Session["ContactDetails1"];

        for (int j = 0; j < dt.Rows.Count; j++)
        {
            dt.Rows[j]["sr."] = (j + 1);
        }
        int ChkCounter = 0;
        string batchcode = "";
        if (Convert.ToString(dt.Rows[0]["ChkCounter"]) == "1")
        {
            batchcode = Convert.ToString(dt.Rows[0]["BatchCode"]);
            dt.Columns.Remove("BatchCode");
            ChkCounter = 1;
        }
        dt.Columns.Remove("ChkCounter");

        //Create a dummy GridView
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            // GridView1.CaptionAlign = "TOP";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ContactNo_" + System.DateTime.Now + ".doc");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();

            OperationClass operation = new OperationClass();
            string trustname = operation.ExecuteScalar4Command("select upper(trust) from tblorgmaster ");
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
     
            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");

            sw.WriteLine("<Td align='center'><font style='font-size:10.0pt; font-family:algerian;'>" + trustname + "</font><br/><font style='color:blue;font-size:12.0pt; font-family:Cooper Black;'>" + CollegeName + "</font></td>");
            sw.WriteLine("<Tr><Td align='center' style='color:blue;'>" + address + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<table width='100%'><tr>");
            if (ChkCounter == 1)
                sw.WriteLine("<td  align='center'>Batch Code : " + batchcode + "</td>");

            sw.WriteLine("<td align='center'>Date : " + System.DateTime.Now.Date.ToString("dd/MM/yyyy") + "</td></tr></table>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            //   Response.Output.WriteLine("<p style='color:red;'>suhas</p>");
            GridView1.RenderControl(hw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        ExportToWord(sender, e);
    }

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
}

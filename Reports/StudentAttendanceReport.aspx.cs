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
using System.Text;
using System.IO;

using System.Globalization;



public partial class Reports_StudentAttendanceReport : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Student Attendance Report")
            normalexcelfilestudentlist("0");
        else if (Request.QueryString["Name"] == "Student Attendance Report")
            normalexcelfilestudentlist("0");
    }

    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
              DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
              string st = (string)HttpContext.Current.Session["stdate"];
              string et = (string)HttpContext.Current.Session["eddate"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=StudentAttendanceReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family: book antiqua;color:Black'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + st + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (row[i] == "9")
                            {
                                context.Response.Write("<Td colspan='10'  style='width:50px;'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            else
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


    [WebMethod]
    public static List<BusinessEntities> fnshowDetails(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();

        DataTable Data = new DataTable();
        decimal totalAdmission = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable();
        DataRow dr = dtmain.NewRow();
        string startdate1 = "";
        string CheckAbsent = "";
        try
        {
            string condition = "", condition1 = "", orderClause = "", conn = "", conn1 = "", conn2 = "", condition2 = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string stdate = "", eddate = "";
            enddate = startdate;
            HttpContext.Current.Session["stdate"] = startdate;
            HttpContext.Current.Session["eddate"] = enddate;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            else if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                conn = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + enddate + "')>=0";
                conn2 = condition + " and  DATEDIFF(d,convert(varchar,d.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,d.created_on,101),'" + enddate + "')>=0";
                conn1 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 = condition1 + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and convert(varchar,d.class_name) in (select distinct Roman_Keyword from tblclassmaster where Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "and  rtrim(ltrim(lower(class_name)))='" + ClassID + "')";
                condition1 += " and b.class_id='" + ClassID + "'";
                condition2 = " and Class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
                condition2 += " and Division='" + Division + "'";
            }

            dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("RollNo"), 
                    new DataColumn("Studentcode"),
                    new DataColumn("StudentName"),                    
                    new DataColumn("Status"),                
                    new DataColumn("Intime"),  
                    new DataColumn("Outtime"),
                    new DataColumn("STD/Div"),
                    //new DataColumn("Division")
                   }
                   );

            DataTable studentcount = operation.GetTable4Command(string.Format(@"select * from tbladmissionfeemaster where acadmic_year={1} and isnull(iscancelled,0)!=1
and upper(isnull(applicant_type,'NEW'))!='NEW' {0}
  order by roll_number",/* ClassID, Division, */ condition2, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (student.ToUpper() == "YYY")
            {
                for (int i = 0; i < studentcount.Rows.Count; i++)
                {
                    CheckAbsent = operation.ExecuteScalar4Command(string.Format(@"select top(1) day_status from tblstudentattendencedetails where convert(varchar(50), studentcode)='{1}' and acadmic_year='{2}' and 
Convert(varchar,AttendenceDate,101)='{0}'", enddate, studentcount.Rows[i]["applicant_type"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"])));



                    if (CheckAbsent != null && CheckAbsent != "")
                    {
                        // present

                        DataTable dtadmission = operation.GetTable4Command(
                                string.Format(@"select distinct  isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Student_Code) as code,
b.Surname +' '+b.Name+' '+ b.Father_Name as 'Name',upper('{1}') batchcode,b.GR_Number,c.class_name+'/'+c.division as Class_Name,--Day_status,
Convert(varchar(5),Day_status) +'/'+present AS Day_status,
(select top(1)Convert(varchar(10),CAST(intime AS TIME),0)as intime from tblstudentattendencedetails where 
Convert(varchar,AttendenceDate,101)='{5}' and studentcode='{2}' ) as 'intime',

(select top(1)Convert(varchar(10),CAST(outtime AS TIME),0)as outtime from tblstudentattendencedetails where 
Convert(varchar,AttendenceDate,101)='{5}' and studentcode='{2}')as 'outtime',present

from tblstudentAttendencedetails a,tblstudentmaster b, tbladmissionfeemaster c where  a.studentcode = b.student_code and
a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} and   rtrim(ltrim(lower(a.batch_code)))='{1}'  ) 
and a.acadmic_year={0} and a.class_name=c.class_name and a.division=c.division and Student_Code='{2}'  and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'{6}')<=0 and
DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'{6}')>=0   and a.division='{3}' and a.class_name='{4}'"
     , Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode, studentcount.Rows[i]["applicant_type"].ToString(), Division, ClassID, enddate, enddate));


                        DataRow row = dtmain.NewRow();

                        row[0] = studentcount.Rows[i]["Roll_number"].ToString();
                        row[1] = studentcount.Rows[i]["Applicant_type"].ToString();
                        row[2] = studentcount.Rows[i]["Name"].ToString() + " " + studentcount.Rows[i]["Father_name"].ToString() + " " + studentcount.Rows[i]["Surname"].ToString();

                        if (dtadmission.Rows[0]["Day_status"].ToString() == "1/P")
                        {
                            row[3] = "WORKING DAY/P";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "1/A")
                        {
                            row[3] = "WORKING DAY/A";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "2/H")
                        {
                            row[3] = "HOLIDAY/H";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "2/P")
                        {
                            row[3] = "HOLIDAY/P";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        } 
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "3")
                        {
                            row[3] = "UN-INSTRUCTIONAL DAY";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "4/S")
                        {
                            row[3] = "SUNDAY/S";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "4/P")
                        {
                            row[3] = "SUNDAY/S";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        }                        
                        row[6] = dtadmission.Rows[0]["Class_Name"].ToString();
                        dtmain.Rows.Add(row);




                    }
                    else
                    {
                        // absent

                        DataRow row = dtmain.NewRow();

                        row[0] = studentcount.Rows[i]["Roll_number"].ToString();
                        row[1] = studentcount.Rows[i]["Applicant_type"].ToString();
                        row[2] = studentcount.Rows[i]["Name"].ToString() + " " + studentcount.Rows[i]["Father_name"].ToString() + " " + studentcount.Rows[i]["Surname"].ToString();
                        row[3] = "Absent";
                        row[4] = "-";
                        row[5] = "-";
                        row[6] = studentcount.Rows[i]["Class_Name"].ToString() + "/" + studentcount.Rows[i]["Division"].ToString();
                        //  row[7] = studentcount.Rows[i]["Division"].ToString();
                        dtmain.Rows.Add(row);

                    }
                }
               // HttpContext.Current.Session["dt"] = dtmain;

                if (dtmain.Rows.Count > 0)
                { 
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();


                        bussiness.RollNumber = Convert.ToInt32(row["RollNo"]);
                        bussiness.StudentCode = Convert.ToString(row["Studentcode"]);
                        bussiness.Name = Convert.ToString(row["StudentName"]).ToUpper();
                        bussiness.BatchCode = Convert.ToString(row["Status"]);

                        if (row["Status"] == "WORKING DAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else if (row["Status"] == "HOLIDAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else if (row["Status"] == "SUNDAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else
                        {
                            bussiness.subject1 = "-";
                            bussiness.subject2 = "-";
                        }
                        bussiness.subject3 = Convert.ToString(row["STD/Div"]);
                        // bussiness.subject4 = Convert.ToString(row["Division"]);

                        ilist.Add(bussiness);
                       // HttpContext.Current.Session["dt"] = dtmain;
                        HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "RollNo", "Studentcode", "StudentName", "STD/Div", "Intime", "Outtime");
                    }
                   
                    HttpContext.Current.Session["stdate"] = startdate;
                    HttpContext.Current.Session["eddate"] = enddate;
                }
            }
            if (student.ToUpper() != "YYY")
            {
                DataTable moti = operation.GetTable4Command(string.Format(@"select * from tbladmissionfeemaster where acadmic_year={3} and iscancelled=0 
and class_name='{0}' and division='{2}' and applicant_type='{1}' order by roll_number", ClassID, student, Division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < moti.Rows.Count; i++)
                {
                    CheckAbsent = operation.ExecuteScalar4Command(string.Format(@"select top(1) day_status from tblstudentattendencedetails where studentcode='{1}' and acadmic_year='{2}' and 
Convert(varchar,AttendenceDate,101)='{0}'", enddate, studentcount.Rows[i]["applicant_type"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"])));



                    if (CheckAbsent != null && CheckAbsent != "")
                    {
                        // present

                        DataTable dtadmission = operation.GetTable4Command(
                                string.Format(@"select distinct  isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Student_Code) as code,
b.Surname +' '+b.Name+' '+ b.Father_Name as 'Name',upper('{1}') batchcode,b.GR_Number,c.class_name+'/'+c.division as Class_Name,--Day_status,
Convert(varchar(5),Day_status) +'/'+present AS Day_status,
(select top(1)Convert(varchar(10),CAST(intime AS TIME),0)as intime from tblstudentattendencedetails where 
Convert(varchar,AttendenceDate,101)='{5}' and studentcode='{2}' ) as 'intime',

(select top(1)Convert(varchar(10),CAST(outtime AS TIME),0)as outtime from tblstudentattendencedetails where 
Convert(varchar,AttendenceDate,101)='{5}' and studentcode='{2}')as 'outtime'

from tblstudentAttendencedetails a,tblstudentmaster b, tbladmissionfeemaster c where  a.studentcode = b.student_code and
a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} and   rtrim(ltrim(lower(a.batch_code)))='{1}'  ) 
and a.acadmic_year={0} and a.class_name=c.class_name and a.division=c.division and Student_Code='{2}'  and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'{6}')<=0 and
DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'{6}')>=0   and a.division='{3}' and a.class_name='{4}'"
     , Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode, moti.Rows[i]["applicant_type"].ToString(), Division, ClassID, enddate, enddate));


                        DataRow row = dtmain.NewRow();

                        row[0] = moti.Rows[i]["Roll_number"].ToString();
                        row[1] = moti.Rows[i]["Applicant_type"].ToString();
                        row[2] = moti.Rows[i]["Name"].ToString() + " " + studentcount.Rows[i]["Father_name"].ToString() + " " + studentcount.Rows[i]["Surname"].ToString();

                        if (dtadmission.Rows[0]["Day_status"].ToString() == "1/P")
                        {
                            row[3] = "WORKING DAY/P";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "1/A")
                        {
                            row[3] = "WORKING DAY/A";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "2/H")
                        {
                            row[3] = "HOLIDAY/H";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "2/P")
                        {
                            row[3] = "HOLIDAY/P";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "3")
                        {
                            row[3] = "UN-INSTRUCTIONAL DAY";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "4/S")
                        {
                            row[3] = "SUNDAY/S";
                            row[4] = "-";
                            row[5] = "-";
                        }
                        else if (dtadmission.Rows[0]["Day_status"].ToString() == "4/P")
                        {
                            row[3] = "SUNDAY/P";
                            row[4] = dtadmission.Rows[0]["intime"].ToString();
                            row[5] = dtadmission.Rows[0]["outtime"].ToString();
                        }                                                
                        row[6] = dtadmission.Rows[0]["Class_Name"].ToString();
                        dtmain.Rows.Add(row);




                    }
                    else
                    {
                        // absent

                        DataRow row = dtmain.NewRow();

                        row[0] = moti.Rows[i]["Roll_number"].ToString();
                        row[1] = moti.Rows[i]["Applicant_type"].ToString();
                        row[2] = moti.Rows[i]["Name"].ToString() + " " + studentcount.Rows[i]["Father_name"].ToString() + " " + studentcount.Rows[i]["Surname"].ToString();
                        row[3] = "Absent";
                        row[4] = "-";
                        row[5] = "-";
                        row[6] = moti.Rows[i]["Class_Name"].ToString() + "/" + moti.Rows[i]["Division"].ToString();
                        dtmain.Rows.Add(row);

                    }
                }

                if (dtmain.Rows.Count > 0)
                {
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();


                        bussiness.RollNumber = Convert.ToInt32(row["RollNo"]);
                        bussiness.StudentCode = Convert.ToString(row["Studentcode"]);
                        bussiness.Name = Convert.ToString(row["StudentName"]).ToUpper();
                        bussiness.BatchCode = Convert.ToString(row["Status"]);
                        if (row["Status"] == "WORKING DAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else if (row["Status"] == "HOLIDAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else if (row["Status"] == "SUNDAY/P")
                        {
                            bussiness.subject1 = Convert.ToString(row["Intime"]);
                            bussiness.subject2 = Convert.ToString(row["Outtime"]);
                        }
                        else
                        {
                            bussiness.subject1 = "-";
                            bussiness.subject2 = "-";
                        }
                        bussiness.subject3 = Convert.ToString(row["STD/Div"]);
                        // bussiness.subject4 = Convert.ToString(row["Division"]);


                        ilist.Add(bussiness);
                        //HttpContext.Current.Session["dt"] = dtmain;
                        HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "RollNo", "Studentcode", "StudentName", "STD/Div", "Intime", "Outtime");
                    }
                   
                    HttpContext.Current.Session["stdate"] = startdate;
                    HttpContext.Current.Session["eddate"] = enddate;
                }
            }

        }

        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}
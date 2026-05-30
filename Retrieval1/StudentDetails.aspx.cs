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
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;

public partial class RecordRetrieval_StudentDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["ReceiptNo"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    var data = Convert.ToString(Request.QueryString["ReceiptNo"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                    hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
                    hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);

                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Request.QueryString["ReceiptNo"]) + ");", true);
                }
            }
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["StudentCode"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:ViewAcadmicyeardetails(" + Convert.ToString(Request.QueryString["StudentCode"]) + ");", true);
                }
            }
        }
    }

    // ------------- Personal REmark ------------

    [WebMethod]
    public static List<BusinessEntities> getPersonalRemarks(string studentCode, string AcadmicCode)
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            details = string.Format(@"
 select Id,convert(varchar,issuedate,103) as 'Date','0' as Timing,notice as Subject,DATENAME(dw, issuedate) AS [Weekday],isactive Active
  from tblstudentnotice where Acadmic_Year={0} order by Id desc", HttpContext.Current.Session["Year"], studentCode);
            DataTable dt = operation.GetTable4Command(details);


            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(rows["Active"]) == "1")
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Subject = Convert.ToString(rows["Subject"]);
                        buss.School = Convert.ToString(rows["Weekday"]);
                        ilist.Add(buss);
                    }
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }

    // ------------- Personal REmark End ------------

    //---------------- Attendence ------------------


    #region Commented NK
    
//    [WebMethod]
//    public static List<BusinessEntities> Totalpresent(string studentCode, string AcadmicCode)
//    {
//        string strResult = "";
//        string selectStatement = "";
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        OperationClass opration = new OperationClass();

//        string jan = "";
//            //, feb = "february", mar = "march", apr = "april", may = "may", june = "june", july = "july", aug = "august", sep = "september", oct = "october", nov = "november", dec = "december";
//        BusinessEntities business = new BusinessEntities();
//        for (int i = 1; i <= 12; i++)
//        {
//            if (i == 7)
//            {
//                 jan = "july"; 
//            }
//            else if (i == 8)
//            {
//                jan = "august"; 
//            }
//            else if (i == 9)
//            {
//                jan = "september";
//            }
//            else if (i == 10)
//            {
//                jan = "october";
//            }
//            else if (i == 11)
//            {
//                jan = "november";
//            }
//            else if (i == 12)
//            {
//                jan = "december";
//            }
//            else if (i == 1)
//            {
//                jan = "january";
//            }
//            else if (i == 2)
//            {
//                jan = "february";
//            }
//            else if (i == 3)
//            {
//                jan = "march";
//            }
//            else if (i == 4)
//            {
//                jan = "april";
//            }
//            else if (i == 5)
//            {
//                jan = "may";
//            }
//            else if (i == 6)
//            {
//                jan = "june";
//            }

//            selectStatement = string.Format(@"
//select count(present) {3} 
//from tblstudentattendencedetails 
//where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='{3}'
//and DATEPART(MM,AttendenceDate)='{2}'
//group by Present  ", studentCode, AcadmicCode, i, jan);


//            DataTable dt = opration.GetTable4Command(selectStatement);

//            if (dt.Rows.Count > 0)
//            {
//                foreach (DataRow row in dt.Rows)
//                {
                  
//                    if (i == 7) {
//                        business.CompanyAddress = Convert.ToString(dt.Rows[0]["july"]).ToString();
//                    }
//                    else if (i == 8)
//                    {
//                        business.CollgCode = Convert.ToString(dt.Rows[0]["august"]).ToString();
//                    }
//                    else if (i == 9)
//                    {
//                        business.DD = Convert.ToString(dt.Rows[0]["september"]).ToString();
//                    }
//                    else if (i == 10)
//                    {
//                        business.FatherMail = Convert.ToString(dt.Rows[0]["october"]).ToString();
//                    }
//                    else if (i == 11)
//                    {
//                        business.Arrival_AMPM = Convert.ToString(dt.Rows[0]["november"]).ToString();
//                    }
//                    else if (i == 12)
//                    {
//                        business.Classname = Convert.ToString(dt.Rows[0]["december"]).ToString();
//                    }
//                    else if (i == 1)
//                    {
//                        business.Expenditure_Type = Convert.ToString(dt.Rows[0]["january"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["january"] );
//                        //Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i] == "" ? "0" : row[i]);
//                    }
//                    else if (i == 2)
//                    {
//                        business.EndTime = Convert.ToString(dt.Rows[0]["february"]).ToString();
//                    }
//                    else if (i == 3)
//                    {
//                        business.Monday = Convert.ToString(dt.Rows[0]["march"]).ToString();
//                    }
//                    else if (i == 4)
//                    {
//                        business.Tuesday = Convert.ToString(dt.Rows[0]["april"]).ToString();
//                    }
//                    else if (i == 5)
//                    {
//                        business.Wednesday = Convert.ToString(dt.Rows[0]["may"]).ToString();
//                    }
//                    else if (i == 6)
//                    {
//                        business.Thursday = Convert.ToString(dt.Rows[0]["june"]).ToString();
//                    }
//                    //business.Date = Convert.ToString(row["Date"]);
//                    //business.Name = Convert.ToString(row["present"]);
//                    ilist.Add(business);
//                }

//            }

//        }

       

////        string selectStatement = string.Format(@"select count(present) january 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='january'
////group by Present   
////
////select count(present) february 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='february'
////group by Present   
////
////select count(present) march 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='march'
////group by Present   
////
////select count(present) april 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='april'
////group by Present   
////
////select count(present) may 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='may'
////group by Present   
////
////select count(present) june 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='june'
////group by Present   
////
////select count(present) july 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='july'
////group by Present   
////
////select count(present) august 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='august'
////group by Present   
////
////select count(present) september 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='september'
////group by Present   
////
////select count(present) ocober 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='ocober'
////group by Present   
////
////select count(present) november 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1}  and Present='P'and AttendenceMonth='november'
////group by Present   
////
////select count(present) december 
////from tblstudentattendencedetails 
////where StudentCode={0} and Acadmic_year={1} and Present='P'and AttendenceMonth='december'
////group by Present  ", studentCode, AcadmicCode);

//        //DataTable dt = opration.GetTable4Command(selectStatement);

//        //if (dt.Rows.Count > 0)
//        //{
//        //    foreach (DataRow row in dt.Rows)
//        //    {
//        //        BusinessEntities business = new BusinessEntities();
//        //        business.Date = Convert.ToString(row["Date"]);
//        //        business.Name = Convert.ToString(row["present"]);
//        //        ilist.Add(business);
//        //    }

//        //}

//        return ilist;
//    }

    #endregion Commented NK


    #region Code NK
    [WebMethod]
    //public static List<BusinessEntities> Totalpresent(string studentCode, string AcadmicCode)
    public static string AllAttendence(string studentCode, string AcadmicCode)
    {
        string selectStatement="";
        String strResult = "";
        //List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration=new OperationClass();

        DataTable dtmain = new DataTable();

        for(int i=1;i<=12;i++)
        {
            selectStatement = string.Format(@"
select count(present)Total,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present='P' and DATEPART(MM,AttendenceDate)='{2}')Present,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present='A' and DATEPART(MM,AttendenceDate)='{2}')Absent
from tblstudentattendencedetails 
where StudentCode={0} and Acadmic_year={1} 
and DATEPART(MM,AttendenceDate)='{2}' ", studentCode, AcadmicCode, i);

            DataTable dt = opration.GetTable4Command(selectStatement);
            dtmain.Merge(dt);
        }

        strResult = opration.ConvertDataTableTojSonString(dtmain);

        //foreach (DataRow row in dtmain.Rows)
        //{
        //    BusinessEntities bs = new BusinessEntities();
        //    bs.subject1 = Convert.ToString(row["Total"]);
        //    bs.subject2 = Convert.ToString(row["Present"]);
        //    bs.subject3 = Convert.ToString(row["Absent"]);
        //    ilist.Add(bs);
        //}
        

        return strResult;
    }

    #endregion Code NK

    #region Present

    [WebMethod]
    public static List<BusinessEntities> getPresent(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        //string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        //string[] year = acadmicyear.Split('-');
        //acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present='P'
and datepart(MM,AttendenceDate)='{0}' ", id, studentcode, year);

        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]).ToUpper();
                ilist.Add(business);
            }

        }

        return ilist;
    }

    #endregion Present

    #region Absent

    [WebMethod]
    public static List<BusinessEntities> getAbsent(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        //string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        //string[] year = acadmicyear.Split('-');
        //acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present='A'
and datepart(MM,AttendenceDate)='{0}' ", id, studentcode, year );

        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]).ToUpper();
                ilist.Add(business);
            }

        }

        return ilist;
    }

    #endregion Absent

    #region TotalAttendence

    [WebMethod]
    public static List<BusinessEntities> getTotalAttendence(int id, string studentcode, string year)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        //string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        //string[] year = acadmicyear.Split('-');
        //acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and datepart(MM,AttendenceDate)='{0}' ", id, studentcode, year);

        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]).ToUpper();
                ilist.Add(business);
            }

        }

        return ilist;
    }

    #endregion TotalAttendence



    #region gradecard

    [WebMethod]
    public static List<BusinessEntities> GetResultDetailsJunior(string studentCode, string AcadmicCode, string semester)
    {
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dtgreensheet = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string sql = "", condition = "";
        try
        {
            string standard = opration.ExecuteScalar4Command(string.Format(@"select distinct Class_Id from  tblstudentMarksDetails where StudentCode={0}", studentCode));
            string division = opration.ExecuteScalar4Command(string.Format(@"select distinct Division from  tblstudentMarksDetails where StudentCode={0}", studentCode));
            string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct Batch_Code from  tblstudentMarksDetails where StudentCode={0}", studentCode));
            string BatchId = opration.ExecuteScalar4Command(string.Format(@"select distinct Batch_ID from tblbatchmaster where BatchCode='{0}' and Batch_for='{1}' and Acadmic_Year={2}", batchcode, standard, HttpContext.Current.Session["Year"]));
            //Int32 stand=opration.ExecuteScalar4Command(string.Format(@""));
            //            string reopen
            if (studentCode != "" && studentCode != "YYY")
                condition = " and student_code=" + studentCode;
            if (BatchId != "")
                condition += " and a.batch_Code='" + batchcode + "'";
            if (standard != "" && standard != "0")
                condition += " and a.class_id=ltrim(rtrim('" + standard + "'))";
            if (division != "")
                condition += " and a.division='" + division + "'";
            if (semester != "")
                condition += " and a.semester=" + semester;
            sql = string.Format(@"SELECT Student_Code,upper(Batch_for) Batch_for,upper(d.subjectcode) subjectcode,rtrim(ltrim(upper(SURNAME)))+' '+rtrim(ltrim(UPPER(Name)))+' '+rtrim(ltrim(UPPER(FATHER_NAME))) as 'name',
ltrim(rtrim(UPPER(FATHER_NAME))) FATHER_NAME,upper(a.Marks) Marks,a.exam,upper(d.title) title,acadmicyear,upper(e.address) address,gr_number,upper(CompanyName) CompanyName ,Roman_Keyword Std,a.Division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,
Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN 
FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode 
and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} {1} and batch_for=a.class_Id and batch_for=d.class_name
group by Student_Code,c.BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            dtgreensheet = opration.GetTable4Command(sql);
            if (dtgreensheet.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {                                     
                    new DataColumn("Batch_for"),                
                    new DataColumn("Name"),             new DataColumn("acadmicyear"),
                    new DataColumn("std"),              new DataColumn("Division"),
                    new DataColumn("Student_Code"),     new DataColumn("GRNumber"),
                    new DataColumn("FatherName"),       new DataColumn("fatheroccu"),
                    new DataColumn("MotherName"),       new DataColumn("motheroccu"),//10
                    new DataColumn("Mother_Tongue"),    new DataColumn("BirthDate"),                    
                    new DataColumn("SelfMobileNumber"), new DataColumn("ResidentialAddress"),            
                    new DataColumn("email"),            new DataColumn("height"),
                    new DataColumn("weight"),           new DataColumn("Exam"),
                    new DataColumn("subjectcode"),      new DataColumn("subjecttitle"),//20

                    new DataColumn("UNMMinMarks"),  new DataColumn("UNMMaxMarks"),
                    new DataColumn("BHRMinMarks"),   new DataColumn("BHRMaxMarks"),
                    new DataColumn("SBMMinMarks"),   new DataColumn("SBMMaxMarks"),
                    new DataColumn("ATDMinMarks"),   new DataColumn("ATDMaxMarks"),
                    new DataColumn("PRACMinMarks"),  new DataColumn("PRACMaxMarks"),
                    new DataColumn("WRTMinMarks"),  new DataColumn("WRTMaxMarks"),
                    new DataColumn("ORALMinMarks"),  new DataColumn("ORALMaxMarks"),//34
                                  
                    new DataColumn("UNM"),          new DataColumn("BHR"),
                    new DataColumn("SBM"),           new DataColumn("ATD"),
                    new DataColumn("PRAC"),          new DataColumn("WRT"),
                    new DataColumn("ORAL"),        //41
                    new DataColumn("RN"),
                });
                DataView dvfilter = new DataView(dtgreensheet);
                DataTable dt = dvfilter.ToTable(true, "student_code", "subjectcode");
                foreach (DataRow rows in dt.Rows)
                {
                    string sqlminmax = string.Format(@"select minmarks,maxmarks,exam from tblcoursemaster where 
semester={0} and batchCode='{1}'  and subjectCode='{2}' and class_name=ltrim(rtrim('{3}'))", semester, batchcode, Convert.ToString(rows["subjectcode"]), standard);
                    DataTable dtMinMax = opration.GetTable4Command(sqlminmax);
                    DataView dvstudentwise = new DataView(dtgreensheet, "Student_Code=" + Convert.ToString(rows["Student_Code"]) + " and subjectcode='" + Convert.ToString(rows["subjectcode"]) + "'", "exam", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Batch_for"];
                        row[1] = rr["Name"]; row[2] = rr["acadmicyear"];
                        row[3] = rr["std"]; row[4] = rr["division"];
                        row[5] = rr["Student_Code"]; row[6] = rr["gr_number"];
                        row[7] = rr["Father_Name"]; row[8] = rr["father_occupation"];
                        row[9] = rr["Mother_Name"]; row[10] = rr["Mother_Occupation"];
                        row[11] = rr["Mother_Tounge"]; row[12] = rr["Birth_date"];
                        row[13] = rr["Self_Moblie_Number"]; row[14] = rr["Res_Address"];
                        row[15] = rr["Email_Address"]; row[16] = rr["Height"];
                        row[17] = rr["Weight"]; row[18] = rr["exam"];
                        row[19] = rr["subjectcode"]; row[20] = rr["title"];
                        row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0;
                        row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0;
                        if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                        {
                            foreach (DataRow rowsa in dtMinMax.Rows)
                            {
                                switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = rowsa["MinMarks"]; row[22] = rowsa["MaxMarks"];
                                        break;
                                    case "9":
                                        row[23] = rowsa["MinMarks"]; row[24] = rowsa["MaxMarks"];
                                        break;
                                    case "10":
                                        row[25] = rowsa["MinMarks"]; row[26] = rowsa["MaxMarks"];
                                        break;
                                    case "11":
                                        row[27] = rowsa["MinMarks"]; row[28] = rowsa["MaxMarks"];
                                        break;
                                    case "12":
                                        row[29] = rowsa["MinMarks"]; row[30] = rowsa["MaxMarks"];
                                        break;
                                    case "13":
                                        row[31] = rowsa["MinMarks"]; row[32] = rowsa["MaxMarks"];
                                        break;
                                    case "14":
                                        row[33] = rowsa["MinMarks"]; row[34] = rowsa["MaxMarks"];
                                        break;
                                }
                            }
                        }
                        row[42] = rr["RN"];
                        switch (Convert.ToString(rr["Exam"]))
                        {
                            case "8":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[35] = rr["Marks"];
                                else
                                    row[35] = "0";

                                break;
                            case "9":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[36] = rr["Marks"];
                                else
                                    row[36] = "0";

                                break;
                            case "10":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[37] = rr["Marks"];
                                else
                                    row[37] = "0";
                                break;
                            case "11":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[38] = rr["Marks"];
                                else
                                    row[38] = "0";

                                break;
                            case "12":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[39] = rr["Marks"];
                                else
                                    row[39] = "0";

                                break;
                            case "13":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[40] = rr["Marks"];
                                else
                                    row[40] = "0";

                                break;
                            case "14":
                                if (Convert.ToString(rr["Marks"]) != "" && Convert.ToString(rr["Marks"]) != "null" && Convert.ToString(rr["Marks"]).ToUpper() != "A" && Convert.ToString(rr["Marks"]).ToLower() != "na")
                                    row[41] = rr["Marks"];
                                else
                                    row[41] = "0";

                                break;
                        }
                    }
                    if (Convert.ToString(row[35]) == "")
                        row[35] = "0";
                    if (Convert.ToString(row[36]) == "")
                        row[36] = "0";
                    if (Convert.ToString(row[37]) == "")
                        row[37] = "0";
                    if (Convert.ToString(row[38]) == "")
                        row[38] = "0";
                    if (Convert.ToString(row[39]) == "")
                        row[39] = "0";
                    if (Convert.ToString(row[40]) == "")
                        row[40] = "0";
                    if (Convert.ToString(row[41]) == "")
                        row[41] = "0";

                    dtmain.Rows.Add(row);
                }
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["FatherName"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                    bussiness.Title = Convert.ToString(row["subjecttitle"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);
                    bussiness.UNM = Convert.ToString(row["UNM"]);
                    bussiness.BHR = Convert.ToString(row["BHR"]);
                    bussiness.SBM = Convert.ToString(row["SBM"]);
                    bussiness.ATD = Convert.ToString(row["ATD"]);
                    bussiness.PRACT = Convert.ToString(row["PRAC"]);
                    bussiness.WRT = Convert.ToString(row["WRT"]);
                    bussiness.ORAL = Convert.ToString(row["ORAL"]);

                    Decimal Marks = 0, MaxMarks = 0;
                    Marks = Convert.ToDecimal(
                        Convert.ToDecimal(row["UNM"].ToString() == "-" ? "0" : row["UNM"].ToString() == "" ? "0" : row["UNM"].ToString() == "null" ? "0" : row["UNM"].ToString().ToUpper() == "NA" ? "0" : row["UNM"]) +
Convert.ToDecimal(row["BHR"].ToString() == "-" ? "0" : row["BHR"].ToString() == "" ? "0" : row["BHR"].ToString() == "null" ? "0" : row["BHR"].ToString().ToUpper() == "NA" ? "0" : row["BHR"]) +
Convert.ToDecimal(row["SBM"].ToString() == "-" ? "0" : row["SBM"].ToString() == "" ? "0" : row["SBM"].ToString() == "null" ? "0" : row["SBM"].ToString().ToUpper() == "NA" ? "0" : row["SBM"]) +
Convert.ToDecimal(row["ATD"].ToString() == "-" ? "0" : row["ATD"].ToString() == "" ? "0" : row["ATD"].ToString() == "null" ? "0" : row["ATD"].ToString().ToUpper() == "NA" ? "0" : row["ATD"]) +
Convert.ToDecimal(row["PRAC"].ToString() == "-" ? "0" : row["PRAC"].ToString() == "" ? "0" : row["PRAC"].ToString() == "null" ? "0" : row["PRAC"].ToString().ToUpper() == "NA" ? "0" : row["PRAC"]) +
Convert.ToDecimal(row["WRT"].ToString() == "-" ? "0" : row["WRT"].ToString() == "" ? "0" : row["WRT"].ToString() == "null" ? "0" : row["WRT"].ToString().ToUpper() == "NA" ? "0" : row["WRT"]) +
Convert.ToDecimal(row["ORAL"].ToString() == "-" ? "0" : row["ORAL"].ToString() == "" ? "0" : row["ORAL"].ToString() == "null" ? "0" : row["ORAL"].ToString().ToUpper() == "NA" ? "0" : row["ORAL"])
);
                    MaxMarks = Convert.ToDecimal(
   Convert.ToDecimal(row["UNMMaxMarks"].ToString() == "" ? "0" : row["UNMMaxMarks"].ToString() == "null" ? "0" : row["UNMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["UNMMaxMarks"]) +
   Convert.ToDecimal(row["BHRMaxMarks"].ToString() == "" ? "0" : row["BHRMaxMarks"].ToString() == "null" ? "0" : row["BHRMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["BHRMaxMarks"]) +
   Convert.ToDecimal(row["SBMMaxMarks"].ToString() == "" ? "0" : row["SBMMaxMarks"].ToString() == "null" ? "0" : row["SBMMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["SBMMaxMarks"]) +
   Convert.ToDecimal(row["ATDMaxMarks"].ToString() == "" ? "0" : row["ATDMaxMarks"].ToString() == "null" ? "0" : row["ATDMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ATDMaxMarks"]) +
   Convert.ToDecimal(row["PRACMaxMarks"].ToString() == "" ? "0" : row["PRACMaxMarks"].ToString() == "null" ? "0" : row["PRACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PRACMaxMarks"]) +
   Convert.ToDecimal(row["WRTMaxMarks"].ToString() == "" ? "0" : row["WRTMaxMarks"].ToString() == "null" ? "0" : row["WRTMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["WRTMaxMarks"]) +
   Convert.ToDecimal(row["ORALMaxMarks"].ToString() == "" ? "0" : row["ORALMaxMarks"].ToString() == "null" ? "0" : row["ORALMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ORALMaxMarks"])
   );
                    bussiness.Marks = Marks.ToString();
                    bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;
                    ilist.Add(bussiness);
                }
                //CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrePrimaryResult", batchcode);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }


    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrade");
            if (percent == 0)
            {
                if (outofmarks != 0)
                    percent = Convert.ToDecimal(total / outofmarks) * 100;
                else
                    percent = -1;
            }
            if (outofmarks != 0)
            {
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["Grades"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "F";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "F";
                    }
                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception)
        {
            return null;
        }
        return Grade;
    }

    #endregion gradecard

    //    [WebMethod]
//    public static List<BusinessEntities> getAttendence(string id)
//    {
//        string strResult = "";

//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        OperationClass opration = new OperationClass();

//        string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
//        string[] year = acadmicyear.Split('-');
//        acadmicyear = year[0];

//        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
//as Date ,present from tblstudentattendencedetails where StudentCode='{0}'
//and datepart(MM,AttendenceDate)='{1}' and datepart(yyyy,AttendenceDate)='{2}'", HttpContext.Current.Session["StudentCode"], id, acadmicyear);
              

//        DataTable dt = opration.GetTable4Command(selectStatement);

//        if (dt.Rows.Count > 0)
//        {
//            foreach (DataRow row in dt.Rows)
//            {
//                BusinessEntities business = new BusinessEntities();
//                business.Date = Convert.ToString(row["Date"]);
//                business.Name = Convert.ToString(row["present"]);
//                ilist.Add(business);
//            }

//        }

//        return ilist;
//    }

    //---------------- Attendence ------------------

    [WebMethod]
    public static List<BusinessEntities> FeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',Discount_Fee,convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',isbounced 'Cheque Bounced',TrustDiscount 'IsDiscount' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00'  and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1} order by a.created_on asc
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',(isnull(Fee_Paid,0)-((ISNULL(BOOK_FEE,0))+(ISNULL(UNIFORM_FEE,0)))) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,103) 'Date',(isnull(latefees,0))'Latefee',case when isnull(isdiscount,0)=0 then 'AF'
when isnull(isdiscount,0)=1 then 'RTE' end 'Fee Type',
b.BatchCode,a.class_name std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,isnull(No_Month_Fees,0) 'noofmonth',
isnull(a.noofcomputermonth,0) 'Nofocompmonth' ,
1 Fee_Type,a.id,a.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',Isbounced 'Cheque Bounced',TrustDiscount 'Isdiscount',isnull(isdiscount,0) 'discnt' 
,a.paymentmode
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and b.acadmic_year=d.Acadmic_year  and a.class_name=d.class_name and b.acadmic_year={0} and applicant_type='{1}' and batch_for=a.class_name 
union all
select distinct a.receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,f.surname+' '+f.name+' '+f.father_name as 'Name',(receipt_amount-(isnull(latefee,0))) 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',(isnull(latefee,0))'Latefee',
case
    when Fee_Type=3 then 'COMPUTER' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=9 then 'FEE' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
        when Fee_Type=13 then 'EF'
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,a.class_id std,upper(a.division),a.created_on, 0 istransfer,a.Acadmic_Year,isnull(a.No_month_fees,0) 'noofmonth',
isnull(a.Nofocompmonth,0) 'Nofocompmonth' ,
Fee_Type,a.id,f.total_fee 'Total Fee',Discount as 'Discount Amount',a.Cheque_DD_No 'Cheque No',isnull(a.IsBounced,0) 'Cheque Bounced',0 'Isdiscount',0 'discnt' 
,a.paymentmode
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e,tbladmissionfeemaster f
where Fee_Type!=2 and Fee_Type!=10 and Fee_Type!=7 and Fee_Type!=11 and Fee_Type!=14 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  
 and a.Acadmic_Year=c.Acadmic_Year and a.acadmic_year=e.acadmic_year and a.class_id=e.class_name and a.uniform_fee is null and a.book_fee is null and dance_fee is null and bus_fee is null and a.other_fee is null and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.acadmic_year=f.acadmic_year and convert(varchar,a.applicant_no)=f.Applicant_type order by a.Created_On asc", AcadmicCode, studentCode);
            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            DataTable dtincome = new DataTable();
            dtincome.Columns.Add("SrNo");
            dtincome.Columns.Add("Total");
            dtincome.Columns.Add("DiscountAmount");
            dtincome.Columns.Add("TotalAmount");
            dtincome.Columns.Add("ReceivedAmount");
            dtincome.Columns.Add("Latefees");
            dtincome.Columns.Add("PaymentMode");
            dtincome.Columns.Add("Date");
            dtincome.Columns.Add("ReceiptNo");
            dtincome.Columns.Add("Type");
            dtincome.Columns.Add("Month");
           dtincome.Columns.Add("Balance");
            //dtincome.Columns.Add("AcadmicYear");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfees;
                int count = 1;
                int paymentmode = 0;
                decimal totalAmount = 0, discountamount = 0, balanceamount = 0, balanceamount2 = 0, balanceamount3 = 0;
                int Bounced = 0;
                decimal balanceamount1 = 0;
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);

                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                        bussiness.Acadmicyear = "-";
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);

                    if (j == 0)
                        bussiness.strClass = div;
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                        bussiness.strClass = "-";
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);

                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                        bussiness.GRNumber = "-";
                    else
                        bussiness.GRNumber = rollno;

                    decimal totalyearlyfees = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                    if (j == 0)
                        bussiness.TotalFeeNEW = totalyearlyfees;
                    else if (totalyearlyfees == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                        bussiness.TotalFeeNEW = 0;
                    else
                        bussiness.TotalFeeNEW = totalyearlyfees;

                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                        bussiness.Name = "-";
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();

                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                        bussiness.StudentCode = "-";
                    else
                        bussiness.StudentCode = studentcode;
                    string Month = ""; //---- int ChequeNumber = 0;
                    string ChequeNumber = "0";
                    if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                    {
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);

                        bussiness.LateFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        discountamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"])));
                        decimal discountamount2 = discountamount;
                        decimal discountamount1 = discountamount;

                        if (j == 0)
                            bussiness.Amount = discountamount;
                        else if (discountamount == discountamount1)
                            bussiness.Amount = 0;
                        else
                            bussiness.Amount = discountamount;
                        decimal discount = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]));

                        if (j == 0)
                            bussiness.DiscountFee = discount;
                        else if (discount == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j - 1]["Discount Amount"])))
                            bussiness.DiscountFee = 0;
                        else
                            bussiness.DiscountFee = discount;

                        if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 2)
                        {
                            balanceamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                            balanceamount1 = balanceamount;
                        }
                        else
                        {
                            if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                                balanceamount = discountamount - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            else
                                balanceamount = balanceamount1 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) - discount;//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                            balanceamount1 = balanceamount;
                        }
                        bussiness.BalanceFee = balanceamount;
                        //---- ChequeNumber = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"] == DBNull.Value ? 0 : dtfees.Rows[j]["Cheque No"] == "" ? 0 : dtfees.Rows[j]["Cheque No"]));
                        ChequeNumber = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"] == DBNull.Value ? 0 : dtfees.Rows[j]["Cheque No"] == "" ? 0 : dtfees.Rows[j]["Cheque No"]));
                        ///---bussiness.ChequeNo = ChequeNumber;   //  SeatNumber
                        bussiness.SeatNumber = ChequeNumber;
                        if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                            Bounced = 1;
                        else
                            Bounced = 0;

                        if (Bounced == 1)
                        {
                            bussiness.Category = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                            bussiness.BalanceFee = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500 + discount;
                            balanceamount1 = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + discount;

                        }
                            

                        //else if (ChequeNumber == "0")
                        //    bussiness.Category = "CASH";
                        //else
                        //    bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
                        //bussiness.TotalFee = totalAmount;

                        //---- Paymentmode ----
                        
                        //int paymentmode = 0;
                        paymentmode = Convert.ToInt32(dtfees.Rows[j]["paymentmode"] == DBNull.Value ? "1" : dtfees.Rows[j]["paymentmode"] == "0" ? "1" : dtfees.Rows[j]["paymentmode"]);
                        if (paymentmode == 1)
                        {
                            bussiness.Category = "CASH";
                        }
                        if (paymentmode == 2)
                        {
                            bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 3)
                        {
                            bussiness.Category = "Online" + "-" + ChequeNumber;
                        }


                        //---- Paymentmode ----
                        #region //1
                        if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            Month = operation.GetMonth(6);
                            if (intMonth != 0)
                            {
                                for (int i = 0; i < intMonth; i++)
                                {
                                    if (i == intMonth - 1)
                                        if (intMonth < 6)
                                        {
                                            if ((i + 6) != 6)
                                                Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                }
                            }
                            else
                            {
                                Month = "-";
                            }
                        }
                        #endregion
                        #region //3
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "3")
                        {
                            #region oldcomp
                            //                            string previousmonth = operation.ExecuteScalar4Command(
                            //    string.Format(@"select isnull(No_Month_Fees,0)
                            // from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and  student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            //                            string previousmonth1 = operation.ExecuteScalar4Command(
                            //    string.Format(@"select isnull(c.Noofcomputermonth,0)
                            // from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                            //                            Int32 CMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(previousmonth1 == "" ? "0" : previousmonth1);

                            //                            string NoofMonth_fee = operation.ExecuteScalar4Command(
                            //        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=3 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            //                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            //                            Int32 PMonth = CMonth + NMonth;

                            // Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            //if (intMonth <= 6)
                            //{
                            //    Month = operation.GetMonth(PMonth + 6);
                            //    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                            //        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            //}
                            //else
                            //{
                            //    intMonth = PMonth + 6;
                            //    if (intMonth <= 6)
                            //    {
                            //        Month = operation.GetMonth(PMonth + 6);
                            //        if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                            //            Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            //    }
                            //    else
                            //    {
                            //        Month = operation.GetMonth(intMonth);
                            //        int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                            //        for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                            //        {
                            //            if (i == (MonthNew + intMonth) - 1)
                            //            {
                            //                if (i > 12)
                            //                    Month = Month + "-" + operation.GetMonth(i - 12);
                            //                else
                            //                    Month = Month + "-" + operation.GetMonth(i);

                            //            }
                            //        }
                            //    }
                            //}


                            //   Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            //    Month = operation.GetMonth(6);
                            //    if (intMonth != 0)
                            //    {
                            //        for (int i = 0; i < intMonth; i++)
                            //        {
                            //            if (i == intMonth - 1)
                            //                if (intMonth < 6)
                            //                {
                            //                    if ((i + 6) != 6)
                            //                        Month = Month + "-" + operation.GetMonth(i + 6);
                            //                }
                            //                else
                            //                    Month = Month + "-" + operation.GetMonth(i - 6);
                            //        }
                            //    }
                            //    else
                            //    {
                            //        Month = "-";
                            //    }
                            //}
                            #endregion oldcomp

                            //------------COMPUTER----------------------
                            //{
                            string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(noofcomputermonth,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dtfees.Rows[j]["Studentcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(Nofocompmonth) from  tblfeemaster where applicant_no={0} and fee_type=3 and acadmic_year={1} and id<{2}", Convert.ToInt32(dtfees.Rows[j]["Studentcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["ID"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1);
                            }


                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"]))) - 1);
                                }


                                else
                                {
                                    if (intMonth > 12)
                                        Month = operation.GetMonth(intMonth - 12);
                                    else
                                        Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["Nofocompmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }

                                    }
                                }
                            }

                            // }
                            if (Month.Length == 6)
                                Month = Month.Remove(0, 1);
                        }
                            //------------COMPUTER----------------------

                        #endregion
                        #region //9
                        #region oldwrkin
//                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "9")
//                        {
//                            string previousmonth = operation.ExecuteScalar4Command(
//    string.Format(@"select isnull(No_Month_Fees,0)
// from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


//                            string NoofMonth_fee = operation.ExecuteScalar4Command(
//        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
//                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

//                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;

//                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

//                            if (intMonth <= 6 && intMonth != 0)
//                            {
//                                Month = operation.GetMonth(PMonth + 6);
//                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
//                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
//                            }
//                            else if (intMonth > 6 && intMonth != 0)
//                            {
//                                intMonth = PMonth + 6;
//                                if (intMonth <= 6)
//                                {
//                                    Month = operation.GetMonth(PMonth + 6);
//                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
//                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
//                                }
//                                else
//                                {
//                                    Month = operation.GetMonth(intMonth);
//                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
//                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
//                                    {
//                                        if (i == (MonthNew + intMonth) - 1)
//                                        {
//                                            if (i > 12)
//                                                Month = Month + "-" + operation.GetMonth(i - 12);
//                                            else
//                                                Month = Month + "-" + operation.GetMonth(i);

//                                        }
//                                    }
//                                }
//                            }
//                        }
                        #endregion oldwrkin
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "9")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            //old--  if (intMonth <= 6 && intMonth != 0)
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            //old --- else if (intMonth > 6 && intMonth != 0)
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    if (intMonth > 12)
                                        Month = operation.GetMonth(intMonth - 12);
                                    else
                                        Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }

                                    }
                                }
                            }
                        }

                        #endregion
                        #region //10
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //11
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //12
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "12")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=12 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);
                                        }
                                    }
                                }
                            }
                        }
                        #endregion

                        #region //7
                        if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "7")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            Month = operation.GetMonth(6);
                            if (intMonth != 0)
                            {
                                for (int i = 0; i < intMonth; i++)
                                {
                                    if (i == intMonth - 1)
                                        if (intMonth < 6)
                                        {
                                            if ((i + 6) != 6)
                                                Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                }
                            }
                            else
                            {
                                Month = "-";
                            }
                        }
                        #endregion
                        bussiness.Remark1 = Month.ToUpper();
                    }
                    else
                    {
                        bussiness.PaidFee = 0; bussiness.BalanceFee = 0;
                        bussiness.Remark1 = ""; bussiness.Category = "";
                    }
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["StudentName"] = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    HttpContext.Current.Session["Standard"] = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]); ;
                    HttpContext.Current.Session["RollNo"] = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    HttpContext.Current.Session["Acadmicyear"] = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    HttpContext.Current.Session["StudentCode"] = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    try
                    {
                        DataRow dr1 = dtincome.NewRow();
                        dr1["SRNo"] = count;
                        decimal totalyearlyfees1 = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                        if (j == 0)
                            dr1["Total"] = totalyearlyfees1;
                        else if (totalyearlyfees1 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                            dr1["Total"] = "";
                        else
                            dr1["Total"] = totalyearlyfees1;
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);

                        if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                        {
                            decimal discount2 = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]));
                            if (j == 0)
                                dr1["DiscountAmount"] = discount2;
                            else if (discount2 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j - 1]["Discount Amount"])))
                                dr1["DiscountAmount"] = "";
                            else
                                dr1["DiscountAmount"] = discount2;
                            decimal discountamount3 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"])));
                            decimal discountamount5 = discountamount3;
                            decimal discountamount4 = discountamount3;
                            if (j == 0)
                                dr1["TotalAmount"] = discountamount3;
                            else if (discountamount3 == discountamount4)
                                dr1["TotalAmount"] = "";
                            else
                                dr1["TotalAmount"] = discountamount3;

                            dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            dr1["Latefees"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);

                            if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"] == DBNull.Value ? 0 : dtfees.Rows[j]["Isdiscount"]) == 2)
                            {
                                balanceamount2 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"] == DBNull.Value ? "0" : dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                                balanceamount3 = balanceamount2;
                            }
                            else
                            {
                                if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                                    balanceamount2 = discountamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                                else
                                    balanceamount2 = balanceamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) - discount2;//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                                balanceamount3 = balanceamount2;
                            }
                            dr1["Balance"] = balanceamount2;
                            //--- int ChequeNumber1 = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
                            string ChequeNumber1 = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
                            if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                                Bounced = 1;
                            else
                                Bounced = 0;

                            if (Bounced == 1)
                            {
                                dr1["PaymentMode"] = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                                dr1["Balance"] = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500;
                                balanceamount3 = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);

                            }
                            //else if (ChequeNumber == "0")
                            //    dr1["PaymentMode"] = "CASH";
                            //else
                            //    dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            //---- mode----
                            if (paymentmode == 1)
                            {
                                dr1["PaymentMode"] = "CASH";
                            }
                            if (paymentmode == 2)
                            {
                                dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 3)
                            {
                                dr1["PaymentMode"] = "ONLINE" + "-" + ChequeNumber;
                            }

                            //---- mode----

                            dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                            dr1["Month"] = Month.ToUpper();
                        }
                        else
                        {
                            dr1["DiscountAmount"] = 0; dr1["PaymentMode"] = "";
                            dr1["ReceivedAmount"] = 0; dr1["Balance"] = "";
                            dr1["Balance"] = 0;
                            dr1["Type"] = "RTE";
                            dr1["Month"] = 0;

                        }
                        dtincome.Rows.Add(dr1);
                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["FeeDetails1"] = dtincome;
        }

        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> AdditionalFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        RecordRetrieval_StudentDetails addbus = new RecordRetrieval_StudentDetails();
        try
        {
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1}
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                DataTable dtuniform_book = operation.GetTable4Command(string.Format(@"select uniform_fee,book_fee from tbladmissionfeemaster where applicant_type='{0}' and receipt_no={1} and Acadmic_Year={2} and applicant_type!='NEW'", studentCode, ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if ((Convert.ToInt32(dtuniform_book.Rows[0]["uniform_fee"]) != null && Convert.ToInt32(dtuniform_book.Rows[0]["uniform_fee"]) != 0) || (Convert.ToInt32(dtuniform_book.Rows[0]["book_fee"]) != null && Convert.ToInt32(dtuniform_book.Rows[0]["book_fee"]) != 0))
                {

                    selectstatement = string.Format(@"select distinct(a.Receipt_No)'Receipt No',a.Roll_Number 'Roll No',a.GR_number 'GR No',
convert(varchar,a.applicant_type) Studentcode,
a.surname+' '+a.name+' '+a.father_name as 'Name',(a.uniform_fee)'Amount',b.AcadmicYear 'Year',convert(varchar,a.Created_On,103)'Date',
(select 'UF') 'Fee Type',a.Batch_Code 'BatchCode',a.class_name std,upper(a.division) 'division',
a.created_on,a.istransfer,a.Acadmic_Year,
isnull(a.No_month_fees,0) 'noofmonth',a.uniform_type 'Fee_Type',a.id,a.total_fee 'Total Fee' 
from tbladmissionfeemaster a, tblcompanymaster b
where  a.acadmic_year={0} and a.applicant_type='{1}' and a.Acadmic_Year=b.CompanyCode and a.applicant_type!='NEW' and a.uniform_fee!=0.00
UNION ALL
select distinct(a.Receipt_No)'Receipt No',a.Roll_Number 'Roll No',a.GR_number 'GR No',convert(varchar,a.applicant_type) Studentcode,
a.surname+' '+a.name+' '+a.father_name as 'Name',(a.book_fee)'Amount',b.AcadmicYear 'Year',convert(varchar,a.Created_On,103)'Date',
(select 'BKF') 'Fee Type',a.Batch_Code 'BatchCode',a.class_name std,upper(a.division) 'division',
a.created_on,a.istransfer,a.Acadmic_Year,
isnull(a.No_month_fees,0) 'noofmonth',a.Book_type 'Fee_Type',a.id,a.total_fee 'Total Fee' 
from tbladmissionfeemaster a, tblcompanymaster b
where  a.acadmic_year={0} and a.applicant_type='{1}' and a.Acadmic_Year=b.CompanyCode and a.applicant_type!='NEW' and a.book_fee!=0.00
UNION ALL
select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name
", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentCode);
                }
                else
                {

                    selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
,startmonth registrationdate
,f.startmonth,f.endmonth
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e ,tblStudentRegisterforBus f
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4  and Fee_Type!=6 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and a.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.Acadmic_Year=e.Acadmic_year and a.Acadmic_Year=c.Acadmic_Year
and a.Acadmic_Year=f.Acadmic_year and a.Batch_Code=f.batch_code and a.Class_ID=f.class_name and a.Division=f.division and a.Applicant_No=f.applicant_type
order by a.Receipt_No", AcadmicCode, studentCode);
                }
            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            //DataSet ds1 = new DataSet();
            //ds1 = new AdditionalFeeDetails();
            DataTable dtExpence = new DataTable();
            dtExpence.Columns.Add("SrNo");
            //dtExpence.Columns.Add("Standard");
            //dtExpence.Columns.Add("RollNo");
            //dtExpence.Columns.Add("StudentCode");
            //dtExpence.Columns.Add("Name");
            dtExpence.Columns.Add("ReceivedAmount");
            dtExpence.Columns.Add("Date");
            dtExpence.Columns.Add("ReceiptNo");
            dtExpence.Columns.Add("Type");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                // save datatable for download
                HttpContext.Current.Session["dt"] = dtfees;
                // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                int count = 1;
                decimal totalAmount1 = 0;
                string regmonth = "", endmonth = "";
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)//(DataRow dtfees.Rows[j] in dtfees.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                    {
                        bussiness.Acadmicyear = "-";
                    }
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    //bussiness.Acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    if (j == 0)
                        bussiness.strClass = div;// Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                    {
                        bussiness.strClass = "-";
                    }
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                    {
                        bussiness.GRNumber = "-";
                    }
                    else
                        bussiness.GRNumber = rollno;

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                    totalAmount1 += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);

                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();

                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                    {
                        bussiness.Name = "-";
                    }
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                    {
                        bussiness.StudentCode = "-";
                    }
                    else
                        bussiness.StudentCode = studentcode;

                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);
                    bussiness.TotalFee = totalAmount1;
                    string Month = "";

                    if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);


                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                    {
                        //string regmonth = "";
                        //regmonth = Convert.ToString(dtfees.Rows[j]["registrationdate"]);
                        regmonth = Convert.ToString(dtfees.Rows[j]["startmonth"]);
                        endmonth = Convert.ToString(dtfees.Rows[j]["endmonth"]);

    //                    string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

    //                    Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


    //                    Int32 PMonth = NMonth;


    //                    Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                        string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(no_month_fees) from  tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", Convert.ToInt32(dtfees.Rows[j]["studentcode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["ID"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        //-=-=  Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 PMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                        if (intMonth >= Convert.ToInt32(regmonth))
                        {
                            Month = addbus.GetMonth(PMonth + Convert.ToInt32(regmonth));
                            if (((PMonth + Convert.ToInt32(regmonth)) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + Convert.ToInt32(regmonth))
                                Month = Month + "-" + addbus.GetMonth(PMonth + Convert.ToInt32(regmonth) + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + Convert.ToInt32(regmonth);
                            //--=- if (intMonth <= Convert.ToInt32(regmonth))
                            if (intMonth >= Convert.ToInt32(regmonth))
                            {
                                Month = addbus.GetMonth(PMonth + Convert.ToInt32(regmonth));
                                if (((PMonth + Convert.ToInt32(regmonth)) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + Convert.ToInt32(regmonth))
                                    Month = Month + "-" + addbus.GetMonth(PMonth + Convert.ToInt32(regmonth) + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > Convert.ToInt32(endmonth))
                                    Month = addbus.GetMonth(intMonth - Convert.ToInt32(endmonth));
                                else
                                    Month = addbus.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > Convert.ToInt32(endmonth))
                                            Month = Month + "-" + addbus.GetMonth(i - Convert.ToInt32(endmonth));
                                        else
                                            Month = Month + "-" + addbus.GetMonth(i);

                                    }
                                }
                            }
                        }
                        //if (intMonth <= Convert.ToInt32(regmonth))
                        //{
                        //    Month = operation.GetMonth(PMonth + Convert.ToInt32(regmonth));
                        //    if (((PMonth + Convert.ToInt32(regmonth)) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + Convert.ToInt32(regmonth))
                        //        Month = Month + "-" + operation.GetMonth(PMonth + Convert.ToInt32(regmonth) + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        //}
                        //else
                        //{
                        //    intMonth = PMonth + Convert.ToInt32(regmonth);
                        //    if (intMonth <= Convert.ToInt32(regmonth))
                        //    {
                        //        Month = operation.GetMonth(PMonth + Convert.ToInt32(regmonth));
                        //        if (((PMonth + Convert.ToInt32(regmonth)) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + Convert.ToInt32(regmonth))
                        //            Month = Month + "-" + operation.GetMonth(PMonth + Convert.ToInt32(regmonth) + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        //    }
                        //    else
                        //    {
                        //        Month = operation.GetMonth(intMonth);
                        //        int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                        //        for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //        {
                        //            if (i == (MonthNew + intMonth) - 1)
                        //            {
                        //                if (i > 12)
                        //                    Month = Month + "-" + operation.GetMonth(i - 12);
                        //                else
                        //                    Month = Month + "-" + operation.GetMonth(i);

                        //            }
                        //        }
                        //    }
                        //}
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "7")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=7 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "13")
                    {
                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=13 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = NMonth;

                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    bussiness.Remark1 = Month.ToUpper();
                    ilist.Add(bussiness);
                    try
                    {
                        DataRow dr1 = dtExpence.NewRow();
                        dr1["SRNo"] = count;
                        dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                        dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                        dtExpence.Rows.Add(dr1);

                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["AdditionalFeeDetails1"] = dtExpence;
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    public string GetMonth(Int32 month)
    {
        string strmonth = "";
        switch (month)
        {
            case 8:
                strmonth = "Jan";
                break;
            case 9:
                strmonth = "Feb";
                break;
            case 10:
                strmonth = "Mar";
                break;
            case 11:
                strmonth = "Apr";
                break;
            case 12:
                strmonth = "May";
                break;
            case 1:
                strmonth = "Jun";
                break;
            case 2:
                strmonth = "Jul";
                break;
            case 3:
                strmonth = "Aug";
                break;
            case 4:
                strmonth = "Sep";
                break;
            case 5:
                strmonth = "Oct";
                break;
            case 6:
                strmonth = "Nov";
                break;
            case 7:
                strmonth = "Dec";
                break;
        }
        return strmonth;
    }

    [WebMethod]
    public static List<BusinessEntities> ViewStudentAcadmicyeardetails(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'  order by acadmicYear desc", StudentCode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["ReceiptNo"]);
                    //business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.StudentCode = Convert.ToString(rows["Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.Acadmicyear = Convert.ToString(rows["Year"]);
                    business.AccountId = Convert.ToInt32(rows["Acadmic Year"]);
                    business.Remark1 = Convert.ToInt32(rows["Acadmic Year"]) + "_" + Convert.ToInt32(rows["ReceiptNo"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtIncome = new DataTable();
        DataTable dtExpence = new DataTable();

        dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
        dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

        Double dtIncomevalue = 0;
        Double dtExpencevalue = 0;
        OperationClass operation = new OperationClass();
        for (int i = 0; i < dtIncome.Rows.Count; i++)
        {
            dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
        }
        for (int i = 0; i < dtExpence.Rows.Count; i++)
        {
            dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
        }
        DataRow dr = dtIncome.NewRow();
        dr["SrNo"] = "";
        dr["TotalAmount"] = "Total Fees";
        dr["ReceivedAmount"] = dtIncomevalue;
        dr["Date"] = "";
        dr["ReceiptNo"] = "";
        dr["Type"] = "";
        dr["Month"] = "";
        dr["Balance"] = "";
        dtIncome.Rows.Add(dr);


        DataRow dr1 = dtExpence.NewRow();
        dr1["SrNo"] = "Total Fees";
        dr1["ReceivedAmount"] = dtExpencevalue;
        dr1["Date"] = "";
        dr1["ReceiptNo"] = "";
        dr1["Type"] = "";
        dtExpence.Rows.Add(dr1);
        //HttpContext.Current.Session["dtIncomess"] = dtIncome;
        //HttpContext.Current.Session["dtExpencess"] = dtExpence;
        //double val1 =dtIncomevalue;
        //HttpContext.Current.Session["dtIncomevalue"] = val1;
        //double val11 = dtExpencevalue;
        //HttpContext.Current.Session["dtExpencevalue"] = val11;
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dtIncome;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            GridView GridView2 = new GridView();
            GridView2.AllowPaging = false;
            GridView2.DataSource = dtExpence;
            GridView2.CellPadding = 5;
            GridView2.DataBind();
            Response.ContentType = "application/pdf ";
            Response.AddHeader("content-disposition",
                "attachment;filename=AllFeeDetails.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();

            DataTable dt = operation.GetTable4Command("select upper(OrgName) OrgName,Address,Trust from tblorgmaster");


            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:medium; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td style='text-align:center;'><span style='font-size:14px; font-weight:bold; font-family:algerian;'>" + dt.Rows[0]["Trust"] + "</span><br/><span style='font-size:18px; font-family:arial;'>" + dt.Rows[0]["OrgName"] + "</span></td>");
            sw.WriteLine("<Tr><Td align='center' >" + dt.Rows[0]["Address"] + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table style='font-size:medium; font-weight:500; font-style:times new roman;' ><tr><td colspan='2' style='height:20px;'></td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("NAME : " + HttpContext.Current.Session["StudentName"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("STUDENT CODE : " + HttpContext.Current.Session["StudentCode"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("STD : " + HttpContext.Current.Session["Standard"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("ROLLNO : " + HttpContext.Current.Session["RollNo"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>ACADMIC YEAR : " + HttpContext.Current.Session["Acadmicyear"]);
            sw.WriteLine("</td><td>Date:" + System.DateTime.Today.ToShortDateString());
            sw.WriteLine("</td></tr>");
            sw.WriteLine("</Table>");
            sw.WriteLine("<table border='0'><tr><td colspan='2'><b>FEE DETAILS : </b></td></tr>");

            sw.WriteLine("<tr><td colspan='2'>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td colspan='2'><blockquote>    </blockquote></td></tr>");
            if (dtExpence.Rows.Count < 0)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            else if (dtExpence.Rows.Count > 1)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table ><tr><td><b></b></td><td></td><td><b></b></td><td><b></b></td></tr>");
            sw.WriteLine("<tr><td colspan='4'>");
            sw.WriteLine("* FEE TYPES");
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>AF : Admission Fee </td>");
            sw.WriteLine("<td>ITF : IT Lab Fees </td>");
            sw.WriteLine("<td>TRF : Term Fees </td>");
            sw.WriteLine("<td>OF : Other Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>UF : Uniform Fees </td>");
            sw.WriteLine("<td>BKF : Book Fees </td>");
            sw.WriteLine("<td>ADF : Additional Fees </td>");
            sw.WriteLine("<td>TF : Transfer Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>TUF : Tution Fees </td>");
            sw.WriteLine("<td>DF : Dance Fees </td>");
            sw.WriteLine("<td>BF : Bus Fees </td>");
            sw.WriteLine("<td>IF : Installment Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>Cheque Bounce Fees : 500 </td>");
            sw.WriteLine("<td>EF : Exam Fees</td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<tr>");

            sw.WriteLine("</Table>");
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);

            Response.End();
        }
        catch (Exception ex)
        {

        }

    }

    [WebMethod]
    public static List<BusinessEntities> PersonalDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {

            string select = @"  select distinct applicant_type 'Student Code', isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year=" + AcadmicCode + " and b.Receipt_No=" + Receipt + "";
            DataTable dtpersonal = oc.GetTable4Command(select);
            DataSet ds = new DataSet();
            ds = new PersonalDetails();
            if (dtpersonal.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtpersonal;
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.StudentCode = Convert.ToString(rows["Student Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.FormNumber = Convert.ToString(rows["Form Number"]);
                    business._StuAddress = Convert.ToString(rows["AddressProofPhoto"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AddressProofPhoto"]);
                    business.EmailAddress = Convert.ToString(rows["AadharCardPhoto"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AadharCardPhoto"]);
                    business.ISBN = Convert.ToString(rows["imagepathF"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathF"]);
                    business.institute = Convert.ToString(rows["imagepathM"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepathM"]);
                    business.Imagepath = Convert.ToString(rows["imagepath"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["imagepath"]);
                    business.ATD = Convert.ToString(rows["BirthCertificate"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["BirthCertificate"]);
                    business.Author = Convert.ToString(rows["LeavingCertificate"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["LeavingCertificate"]);
                    business.AC = Convert.ToString(rows["AdmissionForm"]) == "NULL" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]) == "" ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]) == null ? "../Images/Student/NoPhoto.jpg" : Convert.ToString(rows["AdmissionForm"]);
                    business.LocalAddress = Convert.ToString(rows["Res Address"]) == "null" ? "-" : Convert.ToString(rows["Res Address"]) == "NULL" ? "-" : Convert.ToString(rows["Res Address"]) == " " ? "-" : Convert.ToString(rows["Res Address"]);
                    business.Address = Convert.ToString(rows["Per Address"]) == "null" ? "-" : Convert.ToString(rows["Per Address"]) == "NULL" ? "-" : Convert.ToString(rows["Per Address"]) == " " ? "-" : Convert.ToString(rows["Per Address"]);
                    business.Caste = Convert.ToString(rows["Caste"]) == "null" ? "-" : Convert.ToString(rows["Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Caste"]) == " " ? "-" : Convert.ToString(rows["Caste"]).ToUpper();
                    business.SubCaste = Convert.ToString(rows["Sub Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Sub Caste"]) == " " ? "-" : Convert.ToString(rows["Sub Caste"]).ToUpper();
                    business.BirthDate = Convert.ToString(rows["Birth Date"]) == "null" ? "-" : Convert.ToString(rows["Birth Date"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Date"]) == " " ? "-" : Convert.ToString(rows["Birth Date"]);
                    business.BirthPlace = Convert.ToString(rows["Birth Place"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Place"]) == "null" ? "-" : Convert.ToString(rows["Birth Place"]) == "0" ? "-" : Convert.ToString(rows["Birth Place"]) == " " ? "-" : Convert.ToString(rows["Birth Place"]).ToUpper();
                    business.Gender = Convert.ToString(rows["Gender"]);
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Father Name"]).ToUpper();
                    business.MotherName = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    business.MotherTongue = Convert.ToString(rows["Mother Tongue"]) == "null" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "NULL" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "0" ? "-" : Convert.ToString(rows["Mother Tongue"]) == " " ? "-" : Convert.ToString(rows["Mother Tongue"]).ToUpper();
                    business.FatherMobile = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Mobile"]) == "0" ? "-" : Convert.ToString(rows["Father Mobile"]);
                    business.MotherMobile = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Mobile"]) == "0" ? "-" : Convert.ToString(rows["Mother Mobile"]);
                    business.SelfMobile = Convert.ToString(rows["Self Mobile"]) == "NULL" ? "-" : Convert.ToString(rows["Self Mobile"]) == "0" ? "-" : Convert.ToString(rows["Self Mobile"]);
                    business.Height = Convert.ToString(rows["Height"]) == "NULL" ? "-" : Convert.ToString(rows["Height"]) == "null" ? "-" : Convert.ToString(rows["Height"]) == "0" ? "-" : Convert.ToString(rows["Height"]) == " " ? "-" : Convert.ToString(rows["Height"]);
                    business.Weight = Convert.ToString(rows["Weight"]) == "NULL" ? "-" : Convert.ToString(rows["Weight"]) == "null" ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]) == " " ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]);
                    business.Remark1 = Convert.ToString(rows["AadharCard"]) == "NULL" ? "-" : Convert.ToString(rows["AadharCard"]) == "null" ? "-" : Convert.ToString(rows["AadharCard"]) == "0" ? "-" : Convert.ToString(rows["AadharCard"]) == " " ? "-" : Convert.ToString(rows["AadharCard"]); ;
                    business.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                    business.Acadmicyear = Convert.ToString(rows["Acadmic Year"]);
                    business.Email = Convert.ToString(rows["Email_Address"]) == "NULL" ? "-" : Convert.ToString(rows["Email_Address"]) == "null" ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]) == " " ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]);
                    business.BloodGroup = Convert.ToString(rows["Blood_Group"]) == "NULL" ? "-" : Convert.ToString(rows["Blood_Group"]) == "null" ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]) == " " ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]);
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]) == "NULL" ? "-" : Convert.ToString(rows["Applicant_type"]) == "null" ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]) == " " ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]);
                    business.Date = Convert.ToString(rows["Admission_Date"]) == "NULL" ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]) == " " ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]);
                    business.Uid = Convert.ToString(rows["Uid"]) == "NULL" ? "-" : Convert.ToString(rows["Uid"]) == "null" ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]) == " " ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]);
                    DataTable dt1 = oc.GetTable4Command(string.Format(@"select handicaptype from tblhandicap where handicapid={0}", Convert.ToString(rows["handicapid"] == DBNull.Value ? "0" : rows["handicapid"])));
                    if (Convert.ToString(rows["handicapid"]) == "0" || rows["handicapid"] == DBNull.Value)
                    {
                        string handi = "-";
                        business.HandicapId = handi;

                    }
                    else
                    {
                        business.HandicapId = Convert.ToString(dt1.Rows[0]["handicaptype"]) == "NULL" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "null" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == " " ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"] == DBNull.Value ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]));

                    }
                    ilist.Add(business);
                    DataRow dr1 = ds.Tables["PersonalDetails"].NewRow();
                    dr1["Standard"] = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper(); ;
                    dr1["RollNumber"] = Convert.ToInt32(rows["RN"]);
                    dr1["GrNo"] = Convert.ToString(rows["GR"]);
                    dr1["FormNo"] = Convert.ToString(rows["Form Number"]);
                    dr1["StudentName"] = Convert.ToString(rows["Name"]);
                    dr1["SelfMobileNo"] = Convert.ToString(rows["Self Mobile"]) == "NULL" ? " " : Convert.ToString(rows["Self Mobile"]) == "0" ? " " : Convert.ToString(rows["Self Mobile"]);
                    dr1["FatherName"] = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    dr1["FatherMobileNo"] = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Father Mobile"]) == "0" ? " " : Convert.ToString(rows["Father Mobile"]);
                    dr1["MotherName"] = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    dr1["MotherMobileNo"] = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Mother Mobile"]) == "0" ? " " : Convert.ToString(rows["Mother Mobile"]);
                    dr1["ResidentialAddress"] = Convert.ToString(rows["Res Address"]);
                    dr1["PermanantAddress"] = Convert.ToString(rows["Per Address"]);
                    dr1["Gender"] = Convert.ToString(rows["Gender"]);
                    dr1["DateOfBirth"] = Convert.ToString(rows["Birth Date"]);
                    dr1["BirthPlace"] = Convert.ToString(rows["Birth Place"]) == "NULL" ? " " : Convert.ToString(rows["Birth Place"]);
                    dr1["AcadmicYear"] = Convert.ToString(rows["Acadmic Year"]);
                    dr1["Caste"] = Convert.ToString(rows["Caste"]);
                    dr1["Sub-Caste"] = Convert.ToString(rows["Sub Caste"]) == "null" ? " " : Convert.ToString(rows["Sub Caste"]); ;
                    dr1["Height"] = Convert.ToString(rows["Height"]) == "NULL" ? " " : Convert.ToString(rows["Height"]) == "0" ? " " : Convert.ToString(rows["Height"]);
                    dr1["Weight"] = Convert.ToString(rows["Weight"]) == "NULL" ? " " : Convert.ToString(rows["Weight"]) == "0" ? " " : Convert.ToString(rows["Weight"]);
                    dr1["MotherTongue"] = Convert.ToString(rows["Mother Tongue"]);
                    dr1["AadharNo"] = Convert.ToString(rows["AadharCard"]) == "NULL" ? " " : Convert.ToString(rows["AadharCard"]);

                    dr1["EmailID"] = Convert.ToString(rows["Email_Address"]) == "NULL" ? " " : Convert.ToString(rows["Email_Address"]);
                    dr1["Blood"] = Convert.ToString(rows["Blood_Group"]) == "NULL" ? " " : Convert.ToString(rows["Blood_Group"]);

                    dr1["AdmDate"] = Convert.ToString(rows["Admission_Date"]) == "NULL" ? " " : Convert.ToString(rows["Admission_Date"]);
                    dr1["Applicant"] = Convert.ToString(rows["Applicant_type"]) == "NULL" ? " " : Convert.ToString(rows["Applicant_type"]);
                    dr1["Uid"] = Convert.ToString(rows["Uid"]) == "NULL" ? " " : Convert.ToString(rows["Uid"]);
                    dr1["Handicap"] = Convert.ToString(rows["HandicapId"]) == "NULL" ? " " : Convert.ToString(rows["HandicapId"]);
                    ds.Tables["PersonalDetails"].Rows.Add(dr1);

                }
            }
            HttpContext.Current.Session["PersonalDetails1"] = ds;
            DataTable dtrs = ds.Tables[0];
            HttpContext.Current.Session["PersonalStudentDetails"] = dtrs;
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> FamilyDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string select = @"SELECT upper(a.Father_Name) 'Father Name',isnull(Father_Occupation,'') Father_Occupation,
            isnull(Mother_Occupation,'') Mother_Occupation FROM tblstudentmaster a,tbladmissionfeemaster b where  convert(varchar,a.Student_Code)=b.Applicant_type  
            and b.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " and Receipt_No=" + Receipt + "";
            DataTable dtfamily = oc.GetTable4Command(select);
            if (dtfamily.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfamily;
                foreach (DataRow rows in dtfamily.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    business.FatherOccupation = Convert.ToString(rows["Father_Occupation"]);
                    business.MotherOccupation = Convert.ToString(rows["Mother_Occupation"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> PreviousFeeDetails(string studentCode, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (studentCode != "" && studentCode.ToUpper() != "NEW")
            {
                string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',
applicant_type Studentcode,surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_name=d.class_name and a.acadmic_year={0} and applicant_type='{1}'
union all
select receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'CF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'SLB'
     when Fee_Type=8 then 'TRF'
     when Fee_Type=9 then 'CF' 
END	 'Fee Type',b.BatchCode,a.created_on, 0 istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = convert(varchar(10),b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_id and a.acadmic_year={0} and applicant_no='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, studentCode);
                DataTable dtfees = operation.GetTable4Command(selectstatement);

                if (dtfees.Rows.Count > 0)
                {
                    // save datatable for download
                    HttpContext.Current.Session["dt"] = dtfees;
                    // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                    int count = 1;
                    decimal totalAmount = 0;
                    BusinessEntities bussiness = null;
                    foreach (DataRow row in dtfees.Rows)
                    {
                        bussiness = new BusinessEntities();
                        bussiness.SrNo = count;
                        bussiness.Date = Convert.ToString(row["date"]);

                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);

                        bussiness.IsTransfer = Convert.ToBoolean(row["istransfer"]);

                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["studentcode"]).ToUpper();
                        bussiness.Remarks = Convert.ToString(row["fee type"]);
                        bussiness.TotalFee = totalAmount;

                        //get month 
                        string Month = "";
                        if (Convert.ToString(row["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                    if (intMonth < 6)
                                    {
                                        if (i + 6 != 6)
                                        {
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                    }
                                    else
                                        Month = Month + "-" + operation.GetMonth(i - 6);
                            }
                        }
                        else if (Convert.ToString(row["fee_type"]) == "2")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0)
 from tblfeemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.acadmic_year={1} and applicant_no='{0}' and receipt_no!={2} and a.id < {3}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, bussiness.ReceiptNo, Convert.ToInt32(row["Id"])));


                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);

                                // Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "0" ? "0" : Convert.ToString(row["noofmonth"])) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        bussiness.Remark1 = Month.ToUpper();

                        ilist.Add(bussiness);
                        count++;

                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> PendingFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        RecordRetrieval_StudentDetails rrbus = new RecordRetrieval_StudentDetails();
        try
        {

            int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;

            string condition = "", sqlstatement = "";

            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,
--isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,
--isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,
a.Fee_Paid,isbounced,
a.Net_Fee,isnull(a.Term_Fee_I,0)Term_Fee_I,
isnull(a.Term_Fee_II,0)Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where  a.batch_code=b.BatchCode and a.Class_name=b.Batch_for and a.Division=c.division and b.Batch_for=c.Class_Name and b.BatchCode=c.BatchCode and a.acadmic_year=b.acadmic_year and
b.Acadmic_Year=c.Acadmic_year and a.Acadmic_Year={0} and applicant_type='{1}'
order by a.Batch_Code,a.Class_name,a.Roll_Number", AcadmicCode, studentCode);

            dtadmission = operation.GetTable4Command(sqlstatement);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("Code"),         new DataColumn("Name"),
                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
                                new DataColumn("Tuition"),                    
                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
                                new DataColumn("Computer Fee"),          new DataColumn("Term-I"),//9
                                new DataColumn("Term-II"),//10
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//12
                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//14
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//16
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//18
                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//20
                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//22
                                new DataColumn("IsDiscount"),  new DataColumn("balance_Amount"),
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe1 = 0, Termrowfe = 0, Installrowfe = 0,
                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0,balance_Amount= 0, TotalExam = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    int startmonth = 0, endmonth = 0; Int32 paidplusstart = 0;
                    string remainingmonth = "";
                    Int32 monthleft = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


                    decimal TuitionMonth = 0, ComputerMonth = 0, TermI = 0, TermII = 0, Installment = 0, Duration = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    decimal PreviousInstallment = 0;

                    //DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                   
                    

                    DataRow row = dtmain.NewRow();
                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,(select sum(isnull(no_month_fees,0)) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) noofmonth
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         studentCode, AcadmicCode));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.registrationdate) 'date'
,c.startmonth,c.endmonth
from tblbusmaster a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
                                    c.acadmic_year ,c.startmonth,c.endmonth", studentCode, AcadmicCode));

                    if (dtDance.Rows.Count > 0)

                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)    {
                        //---=--- RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["startmonth"]);

                    startmonth = Convert.ToInt32(dtBus.Rows[0]["startmonth"]);
                    endmonth = Convert.ToInt32(dtBus.Rows[0]["endmonth"]);

                }
                    //                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
//(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
//(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
//(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
//(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year=1 and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
//(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
//(select max(ISNULL(balance_Amount,0)) from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} and ISNULL(IsBounced,0)=0) balance_Amount
//from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));



                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year=1 and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
(select top 1  balance_amount from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) balance_amount,
(select top 1  PreviousInstallment from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) PreviousInstallment,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=11  and ISNULL(IsBounced,0)=0) NoofMonthBus
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));


                    #region

                    //if (RegBus == 6 || RegDance == 6)
                    //    zb = 1;
                    //else if (RegBus == 7 || RegDance == 7)
                    //    zb = 2;
                    //else if (RegBus == 8 || RegDance == 8)
                    //    zb = 3;
                    //else if (RegBus == 9 || RegDance == 9)
                    //    zb = 4;
                    //else if (RegBus == 10 || RegDance == 10)
                    //    zb = 5;
                    //else if (RegBus == 11 || RegDance == 11)
                    //    zb = 6;
                    //else if (RegBus == 12 || RegDance == 12)
                    //    zb = 7;
                    //else if (RegBus == 1 || RegDance == 1)
                    //    zb = 8;
                    //else if (RegBus == 2 || RegDance == 2)
                    //    zb = 9;
                    //else if (RegBus == 3 || RegDance == 3)
                    //    zb = 10;
                    //else if (RegBus == 4 || RegDance == 4)
                    //    zb = 11;
                    //else if (RegBus == 5 || RegDance == 5)
                    //    zb = 12;

                    //busm = 12 - (zb - 1);

                    #endregion 
                    //oldwrking

                    #region new

                    if (RegBus == 6 || RegDance == 6)
                        zb = endmonth - startmonth;
                       // zb = 1;
                    else if (RegBus == 7 || RegDance == 7)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 8 || RegDance == 8)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 9 || RegDance == 9)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 10 || RegDance == 10)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 11 || RegDance == 11)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 12 || RegDance == 12)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 1 || RegDance == 1)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 2 || RegDance == 2)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 3 || RegDance == 3)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 4 || RegDance == 4)
                        zb = endmonth - (startmonth + 1);
                    else if (RegBus == 5 || RegDance == 5)
                        zb = endmonth - (startmonth + 1);

                    busm = endmonth - zb + 1;

                    #endregion new

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermI = Convert.ToDecimal(rows1["Termi2"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);
                           // isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                            balance_Amount = Convert.ToDecimal(rows1["balance_Amount"] == DBNull.Value ? 0 :rows1["balance_Amount"]);
                            PreviousInstallment = Convert.ToDecimal(rows1["PreviousInstallment"] == DBNull.Value ? 0 : rows1["PreviousInstallment"]);
                            if (Convert.ToString(dtadmission.Rows[0]["isbounced"]) == "True")
                            {
                                Installment = 0;
                            }
                            else
                                Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"select distinct Exams from tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0}",
                                  AcadmicCode, studentCode));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermI = 0; TermII = 0; Installment = 0; balance_Amount = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[18] = 0; row[21] = 0; row[22] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
                        row[0] = Convert.ToInt32(ii);

                        #region Tuition

                        Int32 strmon21 = 0;
                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"].ToString() == "" ? "1" : rr["No_Month_Fees"]));
                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
                        else
                            counts = 0;

                        if (counts > 0)
                        {
                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

                            strmon21 = 12 - CalMonth + 1;
                            if (strmon21 > 0 && strmon21 < 13)
                            {
                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (b2 == c2)
                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
                                else
                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
                                GrandPending += Tuitionrowfe;
                                Tuitionrowmn = counts;
                            }
                        }
                        #endregion

                        #region Computer

                        Int32 strmon2 = 0, compmonth1 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                            {
                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                            {
                                strmon2 = 4 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 3);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                            {
                                strmon2 = 2 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 6);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                            {
                                strmon2 = 1 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 12);
                            }
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (a11 > 0 && a11 < 13)
                            {
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + strmon2;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }
                        }

                        #endregion


                        #region TermI

                        decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
                        Termrowfe1 = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe1.ToString() == "" ? "0" : Termrowfe1.ToString());

                        #endregion

                        #region TermII

                        decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                        Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        #endregion

                        #region Installment
                        int isbounce = 0;
                        string sql1 = operation.ExecuteScalar4Command(string.Format(@"select top 1(Receipt_Amount) from tblfeemaster where
applicant_no={0} and acadmic_year={1}", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (sql1 == "")
                        {

                            isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                        }
                        int Isbounced = 0;
                        Isbounced = isbounce;
                        decimal discountamt = 0;
                        string sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster where Applicant_No={0}
and acadmic_year={1}
order by Created_On desc", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string str1 = operation.ExecuteScalar4Command(str);

                        //Commented NK
                        //if (Isbounced == 1 && str1 == "")
                        //{
                        //    //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        //    Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                        //}

                        //else if (Isbounced == 1 && str1 != "")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                        //}
                        //else if (sql2.ToUpper() == "TRUE")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                        //}
                        //else
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                       
                       
                        //Code NK
                        if (DtFeemaster.Rows.Count > 0)
                        {
                            Installrowfe = PreviousInstallment;
                        }
                        else
                        {
                            if (Isbounced == 1 && str1 == "")
                            {
                                //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                                Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                            }

                            else if (Isbounced == 1 && str1 != "")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                            }
                            else if (sql2.ToUpper() == "TRUE")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                            }
                            else
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        }
                        
                        
                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());
                        
                        

                        #endregion

                        #region Exam

                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
                        string ExamA = Convert.ToString(rr["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "" || pqr.Trim() == "0")
                                a = 1;
                            else if (pqr.Trim() == "1")
                                b11 = 1;
                            else if (pqr.Trim() == "2")
                                b22 = 2;
                        }
                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
                        GrandPending += Examrowfe;

                        #endregion

                        #region Bus

                        Int32 count = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            //-=-Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                            Int32 danc = Convert.ToInt32(dtBus.Rows[0]["startmonth"]);
                            //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                            //----Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);
                            Busrowmn = ((endmonth - startmonth) + 1) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                            Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                            Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                            if (Convert.ToString(aa1) != "0" && Busrowfe !=0)
                            {
                                for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                                {
                                    if (i > endmonth)
                                        count = i - endmonth;
                                    else
                                        count = i;
                                }
                                //---string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                //---string c = Convert.ToString(operation.GetMonthDan("5"));
                                //=-=-string b = Convert.ToString(rrbus.GetMonthDan(count.ToString()));
                                if (Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) == 0)
                                {
                                    monthleft = (startmonth);
                                     remainingmonth = Convert.ToString(monthleft);
                                }
                                else
                                {
                                    //monthleft = (startmonth + endmonth);
                                    //remainingmonth = Convert.ToString(monthleft);
                                    paidplusstart = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + startmonth;
                                     remainingmonth = Convert.ToString(paidplusstart  );
                                }
                                string b = Convert.ToString(rrbus.GetMonthend(remainingmonth) );

                               string lastmonth = Convert.ToString(endmonth);
                               string c = Convert.ToString(rrbus.GetMonthDan(lastmonth));
                                if (b == c)
                                    Busrowty = Convert.ToString(b) + " | " + Busrowmn;
                                else
                                    Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                            }
                            GrandPending += Busrowfe;
                        }

                        #endregion

                        #region Dance

                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblStudentRegisterforDance
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetDancedetails) == 2)
                        {
                            Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                            string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                            Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                            Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                            Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                            if (Dancerowmn != 0)
                            {
                                if (Convert.ToInt32(danc) > 12)
                                    danc = Convert.ToInt32(danc) - 12;
                                for (Int32 i = danc; i < total; i++)
                                {
                                    if (i > 12)
                                        a = i - 12;
                                    else
                                        a = i;
                                }
                                string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                if (getmonth == getmonth1)
                                    Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                                else
                                    Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                                Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                            }
                            GrandPending += Dancerowfe;
                        }
                        #endregion

                        if (Tuitionrowmn < zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0 || Termrowfe1 != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[22] = rr["Isdiscount"];
                            row[24] = balance_Amount;
                            if (Tuitionrowmn <= zx)
                            {
                                row[5] = Tuitionrowty;
                                row[6] = Tuitionrowfe;
                                row[19] = Tuitionrowmn;
                            }
                            if (Computerrowmn < zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[20] = Computerrowmn;
                            }
                            if (Examrowty != "--")
                            {
                                row[11] = Examrowty;
                                row[12] = Examrowfe;
                            }
                            if (Installrowfe != 0)
                                row[13] = Installrowfe + balance_Amount;
                            if (Termrowfe1 != 0)
                                row[9] = Termrowfe1;
                            if (Termrowfe != 0)
                                row[10] = Termrowfe;
                            //----if (RegBus != 0)
                            if (RegBus == startmonth)
                            {
                                //---if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - endmonth) < zx)
                                {
                                    row[15] = Busrowty;
                                    row[16] = Busrowfe;
                                }
                            }
                            if (RegDance != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"]) - 1) < zx)
                                {
                                    row[17] = Dancerowty;
                                    row[18] = Dancerowfe;
                                }
                            }
                            row[14] = GrandPending;
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total Pending");
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termi2 = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0, balance_Amount1 = 0, totalbusdance = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    TotalPending = 0;

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);

                    //if (Convert.ToBoolean(row["Isdiscount"]) == true)
                    //    business.num = 1;
                    //else
                    //    business.num = 0;
                    if (Convert.ToString(row["Isdiscount"] == DBNull.Value ? "0" : row["Isdiscount"]) == "1")
                        business.num = 1;
                    else
                        business.num = 0;

                    business.uniform = Convert.ToString(row["Tuition"]);
                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                    business.monthfee = Tuition;

                    business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    Termi2 += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    business.GrandTermI = Termi2;

                    business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    business.GrandTermII = Termii;

                    business.Arrears = Convert.ToDecimal(row["balance_Amount"]);
                 
                        //TotalPending += Convert.ToDecimal(row["balance_Amount"]);
           
                    balance_Amount1 += Convert.ToDecimal(row["balance_Amount"]);
                    business.GrandSchoolfund = balance_Amount1;

                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    TotalPending += Convert.ToDecimal(row["Installment"]);
                    Installmnt += Convert.ToDecimal(row["Installment"]);
                    business.GrandSchoolfund = Installmnt;

                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                    Exam += Convert.ToDecimal(row["Exam Fee"]);
                    business.Grandsport = Exam;

                    business.BookName = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                    Computer += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Computer;

                    business.Source = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    totalbusdance += Convert.ToDecimal(row["Dance Fee"]);
                    //TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;

                    business.Destination = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                    totalbusdance += Convert.ToDecimal(row["Bus Fee"]);
                    //TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                    Bus += Convert.ToDecimal(row["Bus Fee"]);
                    business.GrandBus = Bus;



                    business.GrandTotal = TotalPending;
                    business.GrandBalance = totalbusdance;

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    // ----Start MOnth
    public string GetMonthDan(string month)
    {
        string strmonth = "";
        switch (month)
        {
            case "8":
                strmonth = "Jan";
                break;
            case "9":
                strmonth = "Feb";
                break;
            case "10":
                strmonth = "Mar";
                break;
            case "11":
                strmonth = "Apr";
                break;
            case "12":
                strmonth = "May";
                break;
            case "1":
                strmonth = "Jun";
                break;
            case "2":
                strmonth = "Jul";
                break;
            case "3":
                strmonth = "Aug";
                break;
            case "4":
                strmonth = "Sep";
                break;
            case "5":
                strmonth = "Oct";
                break;
            case "6":
                strmonth = "Nov";
                break;
            case "7":
                strmonth = "Dec";
                break;
        }
        return strmonth;
    }

    //---- End Month
    public string GetMonthend(string month)
    {
        string strmonth = "";
        switch (month)
        {
            case "8":
                strmonth = "Jan";
                break;
            case "9":
                strmonth = "Feb";
                break;
            case "10":
                strmonth = "Mar";
                break;
            case "11":
                strmonth = "Apr";
                break;
            case "12":
                strmonth = "May";
                break;
            case "1":
                strmonth = "Jun";
                break;
            case "2":
                strmonth = "Jul";
                break;
            case "3":
                strmonth = "Aug";
                break;
            case "4":
                strmonth = "Sep";
                break;
            case "5":
                strmonth = "Oct";
                break;
            case "6":
                strmonth = "Nov";
                break;
            case "7":
                strmonth = "Dec";
                break;
        }
        return strmonth;
    }

    [WebMethod]
    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtIncome = new DataTable();
            DataTable dtExpence = new DataTable();

            dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
            dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

            Double dtIncomevalue = 0, dtExpencevalue = 0;

            for (int i = 0; i < dtIncome.Rows.Count; i++)
            {
                dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
            }
            for (int i = 0; i < dtExpence.Rows.Count; i++)
            {
                dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
            }
            DataRow dr = dtIncome.NewRow();
            dr["SrNo"] = "";
            dr["TotalAmount"] = "Total Fees";
            dr["ReceivedAmount"] = dtIncomevalue;
            dr["Latefees"] = "";
            dr["Date"] = "";
            dr["ReceiptNo"] = "";
            dr["Type"] = "";
            dr["Month"] = "";
            dr["Balance"] = "";
            dtIncome.Rows.Add(dr);

            DataTable dts = dtIncome.DefaultView.ToTable(true, "SrNo", "Total", "DiscountAmount", "ReceivedAmount", "Latefees", "PaymentMode", "Date", "ReceiptNo", "Type", "Month", "Balance");

            DataRow dr1 = dtExpence.NewRow();
            dr1["SrNo"] = "Total Fees";
            dr1["ReceivedAmount"] = dtExpencevalue;
            dr1["Date"] = "";
            dr1["ReceiptNo"] = "";
            dr1["Type"] = "";
            dtExpence.Rows.Add(dr1);

            operation.CreateHTMLFileStudentDetails(dts, dtExpence, dtIncomevalue, dtExpencevalue, "StudentRecordDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }
    [WebMethod]
    public static string CreateStudentdeatilsinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtdetails = (DataTable)HttpContext.Current.Session["PersonalStudentDetails"];

            operation.CreateHTMLFileRetrievalStudentDetails(dtdetails, "StudentPersonalDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }
}

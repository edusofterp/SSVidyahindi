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
using System.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Windows.Forms;


public partial class Entry_NotesEntry : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static string getstudent1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select * from tblhomeworkentry where acadmic_year={0} order by Created_On desc

", HttpContext.Current.Session["year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string deleteBranch1(string id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tblhomeworkentry where id={0};", id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tblhomeworkentry where id='{0}')
begin delete from tblhomeworkentry where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


    [WebMethod]
    public static string EditBranch112(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select * from tblhomeworkentry where acadmic_year={1} and id={0};", Id, HttpContext.Current.Session["year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> EditBranch2(string Id)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = " ";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (Id != "2")
            {
                insertstatement = string.Format(@"select * from tblhomeworkentry where acadmic_year={1} and id={0};", Id, HttpContext.Current.Session["year"], condition);
            }



            else
            {
                insertstatement = string.Format(@"select id,date,[day] Day,Batch_Code,Class_ID,Division,homeworkdesciption,active
 from tblhomeworkentry where acadmic_year=7 and id=2", HttpContext.Current.Session["year"], condition);
            }



            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {


                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.Year = Convert.ToInt32(dt["id"]);
                    business.Date = Convert.ToString(dt["date"]);
                    business.DayStatus = Convert.ToString(dt["Day"]);
                    business.Status = Convert.ToString(dt["Batch_Code"]);
                    business.Subject = Convert.ToString(dt["subject"]);
                    business.GRNumber = Convert.ToString(dt["Class_ID"]);
                    business.Division = Convert.ToString(dt["Division"] == "NULL" ? "" : dt["Division"]);

                    business.GroupName = Convert.ToString(dt["homeworkdesciption"] == "NULL" ? "" : dt["homeworkdesciption"]);
                    business.RollNumber = Convert.ToInt32(dt["active"]);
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
    public static string InsertupdateMarkDetails(List<string> ilist)
    {

       
        OperationClass Operation1 = new OperationClass();
        string conn = "", result = "";
        try
        {           
            if (ilist[4] == "1")
            {                
                result = string.Format(@"if not exists(select id from notesentry where date='{0}' and notes='{6}' and Batch_Code='{1}' 
and Class_ID='{2}' and Division='{3}' and imagepath='{9}' and pdf='{8}' and video='{7}' and acadmic_year={10}) 
begin insert into notesentry(date , Batch_Code, Class_ID, Division, BookName, topic, notes, Video,  pdf, imagepath,  acadmic_year,Created_On,Created_By) values('{0}', '{1}', '{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',{10},getdate(),'{11}') select @@identity end else select 0", ilist[0], ilist[1], ilist[2], ilist[3], ilist[5], ilist[6]
                                                                                                                                                                                         , ilist[7], ilist[8], ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));




            }
            if (ilist[4] == "2")
            {
                result = string.Format(@"if exists(select id from notesentry where date='{0}'  and Batch_Code='{1}' 
and Class_ID='{2}' and Division='{3}' and acadmic_year={10}) 
begin update notesentry set BookName='{4}', topic='{5}', notes='{6}', Video='{7}',  pdf='{8}', imagepath='{9}',modified_On=getdate(),modified_By={11} where date='{0}'  and Batch_Code='{1}' 
and Class_ID='{2}' and Division='{3}' and acadmic_year={10}  select -100 end else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[5], ilist[6]
                                                                                                                                                                                         , ilist[7], ilist[8], ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));




            } 
            conn = Operation1.ExecuteScalar4Command(result);
        }
        catch (Exception)
        {
        }
        return conn;
    }


    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and acadmic_year={1} ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
                    ilist.Add(business);
                }

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static string GetDayName(string Date)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        if (Date != "")
        {
            DateTime today = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            Date = today.ToString("MM/dd/yyyy");

            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,'{0}')", Date));
        }
        else
        {
            strResult = operation.ExecuteScalar4Command(string.Format(@"select DATENAME(weekday,getDate())"));
        }
        return strResult;
    }


    [WebMethod]
    public static string GetTopicName(string BankId, string BatchCode, string Sub)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}' and Teacher='{2}'", BatchCode, HttpContext.Current.Session["Year"]));

        if (BankId == "" || BankId == "null")
        {
            //  qry = string.Format(@"SELECT textassignment FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);
            qry = string.Format(@"SELECT  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {
            //   qry = string.Format(@"select textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}' and subjectname='{3}'", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);
            qry = string.Format(@"select  a.ModuleName from tblstudentmodulemaster a, tblstudentbookmaster b where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}' 
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static string GetPageNo(string BankId, string BatchCode, string Sub, string Topic)
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        //string checkbatchid = operation.ExecuteScalar4Command(string.Format(@"select batch_id from tblbatchmaster where batchcode='{0}' and acadmic_year='{1}' and Teacher='{2}'", BatchCode, HttpContext.Current.Session["Year"]));

        if (BankId == "" || BankId == "null")
        {
            //  qry = string.Format(@"SELECT textassignment FROM tbl_topic WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);
            qry = string.Format(@"SELECT  c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c  WHERE batchid ={0} and acadmic_year='{1}' and SubjectName='{3}'", HttpContext.Current.Session["Year"], BankId, Sub);

        }

        else
        {
            //   qry = string.Format(@"select textassignment from tbl_topic where acadmic_year={0} and section='{1}' and standard='{2}' and subjectname='{3}'", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);
            qry = string.Format(@"select c.IndexName from tblstudentmodulemaster a, tblstudentbookmaster b, tblStudentIndexmaster c 
where a.acadmic_year={0} and a.Batch_Code='{1}' and a.Class='{2}'  and a.Class=c.Class and a.BookId=c.BookId    
and b.BookName='{3}' and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_Year  and a.Class=b.Class and a.BookId=b.BookId", HttpContext.Current.Session["Year"], BankId, BatchCode, Sub);

        }

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetTeacherList(string batch, string std)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtTeacher = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct a.Teacher_code,a.Teacher_name from tblTeacherMaster a,tblclassmaster b 
where 
acadmic_year={0} and a.Teacher_code=b.teacher_code and b.batchcode='{1}' and class_name='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, std);
        dtTeacher = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtTeacher);

        return strResult;
    }
    [WebMethod]
    public static string GetTeacherList1(string batch, string std)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtTeacher = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct teachar_name from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name is not null", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, std);
        dtTeacher = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtTeacher);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
            selectStatement = string.Format(@"select distinct BookName 'Title' from tblstudentbookmaster where acadmic_year={0}  and class='{2}'",
               HttpContext.Current.Session["Year"], BankId, BatchCode);

        }
        else
        {
            selectStatement = string.Format(@"select distinct BookName 'Title' from tblstudentbookmaster where acadmic_year={0}   and class='{2}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Title"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetTopicName3(string batch, string standard, Int32 id)
    {

        string b = "";

        OperationClass operation = new OperationClass();
        try
        {
            string a = string.Format(@"select ModuleId, ModuleName from tblstudentmodulemaster where acadmic_year='{0}' and batch_code='{1}' and class='{2}' and BookId={3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, standard, id);
            DataTable dt = operation.GetTable4Command(a);
            b = operation.ConvertDataTableTojSonString(dt);

        }
        catch (Exception ex)
        {


        }
        return b;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester1(string BankId, string BatchCode, string semester)
    {
        List<string> ilist = new List<string>();
        string selectStatement = "";
        OperationClass operation = new OperationClass();
        if (BankId == "JR.COLLEGE")
        {
            selectStatement = string.Format(@"select distinct subject from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name='{3}'",
               HttpContext.Current.Session["Year"], BankId, BatchCode, semester);

        }
        else
        {
            selectStatement = string.Format(@"select distinct subject from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and teachar_name='{3}'",
                HttpContext.Current.Session["Year"], BankId, BatchCode, semester);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["subject"].ToString());
            }
        }

        return ilist;
    }




    [WebMethod]
    public static List<BusinessEntities> existholydetail1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";


            sql = string.Format(@"select id,day,batch_code, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry  where  ID='{0}'", ID);

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.BankName = Convert.ToString(row["batch_code"]);
                    bussiness.Datenew = Convert.ToString(row["day"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["teachar_name"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                    bussiness.FatherMail = Convert.ToString(row["subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                    bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                    bussiness.LeaveReason = Convert.ToString(row["Link"]);
                    //  bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                    if (Convert.ToString(row["FileName"]).Contains(".pdf"))
                    {
                        bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                        bussiness.Imagepath = "-";
                    }
                    else
                    {
                        bussiness.First_Sibling_Name = "-";
                        bussiness.Imagepath = Convert.ToString(row["FileName"]);
                    }
                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> updatenotes5(int id2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select * from notesentry where acadmic_year={0} and id={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), id2);
            DataTable dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    /* bus.StuAge = Convert.ToInt32(row["id"]);
                     bus.AadharNo = row["date"].ToString();*/
                    bus.AM = row["date"].ToString();
                    bus.N = row["Batch_Code"].ToString();
                    bus.P = row["Class_ID"].ToString();
                    bus.Q = row["Division"].ToString();
                    bus.R = row["BookName"].ToString();
                    bus.L = row["topic"].ToString();
                    bus.K = row["notes"].ToString();
                    bus.M = row["imagepath"].ToString();
                    bus.ProjectName = row["pdf"].ToString();
                    bus.Sector_Name = row["Video"].ToString();
                    ilist.Add(bus);

                }
            }

        }
        catch (Exception ex)
        {


        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> updatenotes554()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select * from notesentry where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.StuAge = Convert.ToInt32(row["id"]);
                    bus.AadharNo = row["date"].ToString();
                    bus.AC = row["Batch_Code"].ToString();
                    bus.AC1 = row["Class_ID"].ToString();
                    bus.Acadmicyear = row["Division"].ToString();
                    bus.Access = row["BookName"].ToString();
                    bus.Confirm = row["topic"].ToString();
                    bus.EnqDate = row["notes"].ToString();
                    bus.Stdand = row["imagepath"].ToString();
                    bus.ParentName = row["pdf"].ToString();
                    bus.EnyStuName = row["Video"].ToString();
                    ilist.Add(bus);

                }
            }

        }
        catch (Exception ex)
        {


        }
        return ilist;
    }

    [WebMethod]
    public static string deletenotes(int id2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            sql = operation.ExecuteScalar4Command(string.Format(@"delete from notesentry where acadmic_year={0} and id={1} select 100", Convert.ToInt32(HttpContext.Current.Session["Year"]), id2));

        }
        catch (Exception ex)
        {


        }
        return sql;
    }

    [WebMethod]
    public static List<BusinessEntities> getbookname2(string batch, string class2)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select BookId, BookName from tblstudentbookmaster where acadmic_year={0} and batch_code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, class2);
            DataTable dta = new DataTable();
            dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.UID = Convert.ToInt32(row["BookId"]);
                    bus.N = Convert.ToString(row["BookName"].ToString() == "" ? "" : row["BookName"]);
                    ilist.Add(bus);
                }
            }

        }
        catch (Exception e)
        {

        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail(string section, string class1, string div, string teacher, string semestertext, string topic, string sub)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (section == "0")
            {
                sql = string.Format(@"select ID, CONVERT(varchar,Date, 103) Date, SubjectName, Day, batchcode, semestertext, textassignment, topic from tbl_TeacherAssigment where textassignment is not null");

            }
            else if (section != "YYY" && class1 == "YYY" && div == "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section);
            }
            else if (section != "YYY" && class1 != "YYY" && div == "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher == "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic == "YYY" && sub == "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher);
            }
            //else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY"  && topic == "YYY" && sub == "YYY")
            //{
            //    sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}' and semestertext='{5}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher,semestertext);
            //}
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic == "YYY" && sub != "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and subject='{6}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, sub);
            }
            else if (section != "YYY" && class1 != "YYY" && div != "YYY" && teacher != "YYY" && topic != "YYY" && sub != "YYY")
            {
                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0} and batch_code='{1}' and class_id='{2}' and division='{3}' and teachar_name='{4}'  and topic='{6}' and subject='{7}'  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), section, class1, div, teacher, semestertext, topic, sub);
            }
            else
            {

                sql = string.Format(@"select id, CONVERT(varchar,Date, 103) Date,class_id,division,teachar_name,semestertext,subject,topic,chapter_name,homeworkdesciption,link,filepath,filename,imagepath,imagename,CONVERT(varchar,SUBMISSION_DATE, 103) SUBMISSION_DATE from tblhomeworkentry where acadmic_year={0}  order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["ID"]);
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.Access = Convert.ToString(row["class_id"]);
                    bussiness.ClassGroup = Convert.ToString(row["division"]);
                    bussiness.Name = Convert.ToString(row["teachar_name"]);
                    bussiness.MotherMail = Convert.ToString(row["semestertext"]);
                    bussiness.FatherMail = Convert.ToString(row["subject"]);
                    bussiness.SelfMail = Convert.ToString(row["topic"]);
                    bussiness.admissionstd = Convert.ToString(row["Chapter_Name"]);
                    bussiness.FilledDate = Convert.ToString(row["homeworkdesciption"]);
                    bussiness.Subject = Convert.ToString(row["SUBMISSION_DATE"]);
                    bussiness.LeaveReason = Convert.ToString(row["Link"]);
                    if (Convert.ToString(row["FileName"]).Contains(".pdf"))
                    {
                        bussiness.First_Sibling_Name = Convert.ToString(row["FileName"]);
                        bussiness.Imagepath = "-";
                    }
                    else
                    {
                        bussiness.First_Sibling_Name = "-";
                        bussiness.Imagepath = Convert.ToString(row["FileName"]);
                    }
                    bussiness.Imagepath = Convert.ToString(row["imagename"]);
                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select  batchCode from tblbatchcodemaster where acadmic_year={0} ORDER BY  
CASE batchCode
         WHEN 'PRE-PRIMARY' THEN 4
         WHEN 'PRIMARY' THEN 3
         WHEN 'SECONDARY' THEN 2
          WHEN 'JR.COLLEGE' THEN 1
   ELSE 0
END desc
", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse1(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batch_code from tblhomeworkentry where acadmic_year={0}   order by batch_code
", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batch_code"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            /*string sql = string.Format(@"select distinct class_name, case when class_name='PLAY GROUP' then '1' when class_name='NURSERY' then '2'
when class_name='JUNIOR KG' then '3' when class_name='SENIOR KG' then '4' else class_id end class_id from tblclassmaster 
where acadmic_year={1} and batchcode='{0}'  order by class_id", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));*/
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


    [WebMethod]
    public static List<BusinessEntities> GetStandard1(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct class_id from tblhomeworkentry where  acadmic_year={1} and batch_code='{0}'", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["class_id"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static List<BusinessEntities> updatenotes()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"select * from notesentry where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dta = operation.GetTable4Command(sql);
            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities bus = new BusinessEntities();
                    bus.StuAge = Convert.ToInt32(row["id"]);
                    bus.AadharNo = row["date"].ToString();
                    bus.AC = row["Batch_Code"].ToString();
                    bus.AC1 = row["Class_ID"].ToString();
                    bus.Acadmicyear = row["Division"].ToString();
                    bus.Access = row["BookName"].ToString();
                    bus.Confirm = row["topic"].ToString();
                    bus.EnqDate = row["notes"].ToString();
                    bus.Stdand = row["imagepath"].ToString();
                    bus.ParentName = row["pdf"].ToString();
                    bus.EnyStuName = row["Video"].ToString();
                    ilist.Add(bus);

                }
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}
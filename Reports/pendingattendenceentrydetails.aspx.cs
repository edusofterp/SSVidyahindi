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



public partial class Reports_pendingattendenceentrydetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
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
    public static List<BusinessEntities> getpreprimary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = ""; string updatedDate = "";
        DataTable dtadmission2 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "PREPRIMARY";
        try
        {
            if (batchcode == "2")
            {


                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code from dbo.tblclassmaster
where acadmic_year={0} and batchcode like 'pre%' ORDER BY CASE class_name
         WHEN 'NURSERY' THEN 3
         WHEN 'JR KG' THEN 2
         WHEN 'SR KG' THEN 1
    ELSE 0
END DESC, class_id asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pre%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);


                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pre%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));
                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }


                string con = string.Format(@"select mobile_no  from tblteachermaster where teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);

                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }

                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }
                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> getprimary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();
       
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = ""; string updatedDate = "";
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        string condition = "", condition1 = "";
        string BatchCode = "PRIMARY";
        try
        {
            if (batchcode == "2")
            {


                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code from dbo.tblclassmaster
where acadmic_year={0} and batchcode like 'pri%'  ORDER BY CASE class_name
         WHEN 'FIRST' THEN 4
         WHEN 'SECOND' THEN 3
         WHEN 'THIRD' THEN 2
          WHEN 'FOURTH' THEN 1
    ELSE 0
END DESC, class_id asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pri%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'pri%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));

                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                   predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");
                
                  
                }


                string con = string.Format(@"select mobile_no  from tblteachermaster where 
teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);
              


                BusinessEntities bussiness = new BusinessEntities();

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);

                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        //else if (Convert.ToString(dtpredate.Rows[0][0]) == startdate)
                        //{
                        //    bussiness.Datenew = "No Pending";
                        //}
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }




                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }

                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }

            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getsecondary(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string predate = "";
        string updatedDate = "";
        DataTable dtadmission2 = new DataTable();
        DataTable dtpredate1 = new DataTable();
        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "SECONDARY";
        try
        {
            if (batchcode == "3")
            {


                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

            }

            string selectstatement = string.Format(@"select class_id, division ,class_name,AssigneTeacher,teacher_code from dbo.tblclassmaster 
where acadmic_year={0} and batchcode like 'seco%' 
ORDER BY  class_id asc,CASE class_name
         WHEN 'FIFTH' THEN 6
         WHEN 'SIXTH' THEN 5
         WHEN 'SEVENTH' THEN 4
          WHEN 'EIGHT' THEN 3
           WHEN 'NINTH' THEN 2
           WHEN 'TENTH' THEN 1
    ELSE 0
END desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'sec%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                     updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'sec%' and class_name='{1}' and division='{2}'",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                   Convert.ToString(dr["division"]));
                     dtpredate1 = opration.GetTable4Command(updatedDate);
                }


                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }

                string con = string.Format(@"select mobile_no  from tblteachermaster where teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);
                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }
                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }
                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> getjrcollege(string batchcode, string startdate)
    {
        OperationClass opration = new OperationClass();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtpredate1 = new DataTable();
        string predate = "";string updatedDate="";
        DataTable dtadmission2 = new DataTable();

        DataTable data1 = new DataTable();

        string condition = "", condition1 = "";
        string BatchCode = "JR.COLLEGE";
        try
        {
            if (batchcode == "4")
            {


                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr.%' ";

            }

            string selectstatement = string.Format(@"select distinct division ,class_name,AssigneTeacher,teacher_code  from dbo.tblclassmaster
where acadmic_year={0} and batchcode like 'jr.%' order by class_name", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);


            foreach (DataRow dr in dt.Rows)
            {
                 updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'jr%' and class_name='{1}' and division='{2}'",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
 Convert.ToString(dr["division"]));


                DataTable dtpredate = opration.GetTable4Command(updatedDate);

                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {
                    updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code like 'jr%' and class_name='{1}' and division='{2}'",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]),
                  Convert.ToString(dr["division"]));
                    dtpredate1 = opration.GetTable4Command(updatedDate);
                }

                if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                {
                    string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dr["class_name"]), Convert.ToString(dr["division"]));
                    DataTable dtpdate = opration.GetTable4Command(pdate);
                    predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");


                }

                string con = string.Format(@"select mobile_no  from tblteachermaster where Teacher_code='{0}'", Convert.ToString(dr["teacher_code"]));

                DataTable dtcon = opration.GetTable4Command(con);



                BusinessEntities bussiness = new BusinessEntities();
                if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                {

                    if (dtcon.Rows.Count > 0)
                    {
                        bussiness.Board = Convert.ToString(dtcon.Rows[0][0]);
                    }

                    else
                    {

                        bussiness.Board = " ";
                    }


                    bussiness.BookName = BatchCode;
                    bussiness.City = Convert.ToString(dr["class_name"]);
                    bussiness.Division = Convert.ToString(dr["division"]);
                    if (Convert.ToString(dtpredate.Rows[0][0]) != startdate)
                    {
                        if (Convert.ToString(dtpredate1.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate1.Rows[0][0]);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dtpredate.Rows[0][0]) == "")
                        {
                            bussiness.Datenew = predate;
                        }
                        else
                        {
                            bussiness.Datenew = Convert.ToString(dtpredate.Rows[0][0]);
                        }
                    }
                    if (Convert.ToString(dr["AssigneTeacher"]) == "0" || Convert.ToString(dr["AssigneTeacher"]) == "")
                    {
                        bussiness.StuAddress = " ";
                    }
                    else { bussiness.StuAddress = Convert.ToString(dr["AssigneTeacher"] == " " ? " " : dr["AssigneTeacher"]); }


                    bussiness.Date = startdate;


                    ilist.Add(bussiness);
                }


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;
    }








    [WebMethod]
    public static List<BusinessEntities> GetPreviousDate(string batch_id, string Class, string division, string startdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussinesss = new BusinessEntities();
        try
        {
            string condition = "";
            string updatedDate = "";
           
            //            string updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
            //where acadmic_year={0} and batch_code='{1}' and class_name='{3}' and division='{4}' and semester={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, semester, Class.Trim(), division);


             updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{2}' and division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, Class, division);


            DataTable dt = opration.GetTable4Command(updatedDate);

            if (Convert.ToString(dt.Rows[0][0]) != startdate)
            {
                updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)+1),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{2}' and division='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, Class, division);

                DataTable dt1 = opration.GetTable4Command(updatedDate);
                HttpContext.Current.Session["previousDate"] = dt1;
                if (dt1.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt1.Rows)
                        bussinesss.Date = Convert.ToString(rows["AttendenceDate"]);
                    ilist.Add(bussinesss);
                }
                else
                {
                    bussinesss.Date = "0";
                }
            }
            else
            {



                HttpContext.Current.Session["previousDate"] = dt;
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                        bussinesss.Date = Convert.ToString(rows["AttendenceDate"]);
                    ilist.Add(bussinesss);
                }
                else
                {
                    bussinesss.Date = "0";
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> Getteacher(string division, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select AssigneTeacher from tblclassmaster where acadmic_year={0} and
          class_name='{1}' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["AssigneTeacher"]).ToUpper();

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    //[WebMethod]
    //public static List<string> getdata(string startdate, string BatchCode, string ClassID, string Division, string predate, string Teacher)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    DataTable dtadmission = new DataTable();
    //    DataTable dt= new DataTable();

    //    try 
    //    {
    //        string cno = string.Format(@"select mobile_no from tblteachermaster where Teacher_name='{0}'", Teacher, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        DataTable dt1 = opration.GetTable4Command(cno);

    //        dt.Columns.AddRange(new DataColumn[]
    //                        {
    //                        new DataColumn("startdate"),      
    //                        new DataColumn("BatchCode"),
    //                        new DataColumn("ClassID"),                
    //                        new DataColumn("predate"),       
    //                        new DataColumn("Division"),
    //                        new DataColumn("Teacher"),
    //                         new DataColumn("mobile_no")

    //                        }
    //           );

    //        DataRow dr = dt.NewRow();
    //        dr[0] = startdate;
    //        dr[1] = BatchCode;
    //        dr[2] = ClassID;
    //        dr[3] = predate;
    //        dr[4] = Division;
    //        dr[5] = Teacher;
    //        dr[6] = Convert.ToString(dt1.Rows[0][0]);


    //        dt.Rows.Add(dr);//this will add the row at the end of the datatable
    //        if (dtadmission.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dtadmission.Rows)
    //            {
    //                BusinessEntities bussiness = new BusinessEntities();

    //                bussiness.StudentCode = Convert.ToString(row["code"]);
    //                bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
    //                bussiness.RollNumber = Convert.ToInt32(row["RN"]);
    //                bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
    //                bussiness.Gender = Convert.ToString(row["Gender"]).ToUpper();
    //                bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
    //                bussiness.GRNumber = Convert.ToString(row["GR"]);
    //                bussiness.Date = Convert.ToString(row["date"]);
    //                bussiness.strClass = Convert.ToString(row["STD"]).ToUpper();
    //                bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
    //                ilist.Add(bussiness);
    //            }
    //        }
    //    }
    //     catch (Exception ex)
    //    {

    //    }
    //    return ilist;
    //}

    [WebMethod]
    public static List<BusinessEntities> getdata(string startdate, string BatchCode, string ClassID, string Division, string predate, string Teacher)
    {
      //  List<string> ilist = new List<string>();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        int i;
        try
        {

    

            if (predate == "")
            {
                string pdate = string.Format(@"select Start_school from tblclassmaster where acadmic_year={0} and class_name='{1}'  and division='{2}'",Convert.ToInt32(HttpContext.Current.Session["Year"]),ClassID,Division);
                DataTable dtpdate = opration.GetTable4Command(pdate);
           
              predate = Convert.ToDateTime(dtpdate.Rows[0][0]).ToString("dd/MM/yyyy");
             
            }



            if (Teacher == "" || Teacher=="0")
            {
                Teacher = " ";
                string NUMBER = "NA";
               
                dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("startdate"),      
                    new DataColumn("BatchCode"),
                    new DataColumn("ClassID"),                
                    new DataColumn("predate"),       
                    new DataColumn("Division"),
                    new DataColumn("Teacher"),
                    new DataColumn("mobile_no")
                
                    }
                 );

                DataRow dr = dt.NewRow();
                dr[0] = startdate;
                dr[1] = BatchCode;
                dr[2] = ClassID;
                dr[3] = predate;
                dr[4] = Division;
                dr[5] = Teacher;
                dr[6] = NUMBER;
                dt.Rows.Add(dr);//this will add the row at the end of the datatable


                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Board = NUMBER;
                        bussiness.BookName = BatchCode;
                        bussiness.City = ClassID;
                        bussiness.Division = Division;
                        bussiness.Datenew = predate;
                        bussiness.StuAddress = Teacher;
                        bussiness.Date = startdate;


                        ilist.Add(bussiness);
                    }
                }

            }
            else
            {
                string cno = string.Format(@"select mobile_no from tblteachermaster where Teacher_name='{0}'", Teacher, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt1 = opration.GetTable4Command(cno);

                dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("startdate"),      
                    new DataColumn("BatchCode"),
                    new DataColumn("ClassID"),                
                    new DataColumn("predate"),       
                    new DataColumn("Division"),
                    new DataColumn("Teacher"),
                     new DataColumn("mobile_no")
                
                    }
                   );

                DataRow dr = dt.NewRow();
                dr[0] = startdate;
                dr[1] = BatchCode;
                dr[2] = ClassID;
                dr[3] = predate;
                dr[4] = Division;
                dr[5] = Teacher;
                dr[6] = Convert.ToString(dt1.Rows[0][0]);

                dt.Rows.Add(dr);//this will add the row at the end of the datatable


                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Board = Convert.ToString(dt1.Rows[0][0]);
                        bussiness.BookName = BatchCode;
                        bussiness.City = ClassID;
                        bussiness.Division = Division;
                        bussiness.Datenew = predate;
                        bussiness.StuAddress = Teacher;
                        bussiness.Date = startdate;


                        ilist.Add(bussiness);
                    }
                }

            }

            

            

          //  dt.Rows.Add(dr);//this will add the row at the end of the datatable

           

        }
        catch (Exception ex)
        {
            throw;

        }
        return ilist;
    }
  
    

}
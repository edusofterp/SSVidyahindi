using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class Entry_admission_date : System.Web.UI.Page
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
    public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode, string isupdate)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (batch != "Select" && batch != "" && batch != "YYY")
            {
                condition += "and b.batch_Code='" + batch + "'";
            }
            if (standard != "Select" && standard != "")
            {
                condition += "and b.class_name='" + standard + "'";
            }
            if (division != "Select" && division != "")
            {
                condition += "and b.division='" + division + "'";
            }
            if (studentcode != "" && studentcode != "YYY")
            {
                condition += "and a.student_code='" + studentcode + "'";
            }


            if (isupdate == "1")
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name,
(b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,b.admissiondate,103)Birth_date
,AdmissionStd
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 {1}  and convert(varchar,a.Student_Code)=b.Applicant_type order by b.Roll_Number ", HttpContext.Current.Session["year"], condition);
            }
            else
            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name,
(b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,Convert(varchar,b.admissiondate,103)Birth_date
,AdmissionStd
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 {1}  and convert(varchar,a.Student_Code)=b.Applicant_type  order by b.Roll_Number", HttpContext.Current.Session["year"], condition);

            }

            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {
                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Name = Convert.ToString(dt["name"]);
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Status = Convert.ToString(dt["Standard"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.GRNumber = Convert.ToString(dt["Birth_date"]);
                    business.Date = ((Convert.ToString(dt["Birth_date"])) == "1900-01-01" ? "" : (Convert.ToString(dt["Birth_date"])) == "01/01/1900" ? "" : (Convert.ToString(dt["Birth_date"])));
                    business.admissionstd = Convert.ToString(dt["AdmissionStd"]);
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
    public static string InsertupdateMarkDetails(List<AdmissionData> studentList)
    {

        OperationClass operationclass = new OperationClass();
        try
        {
            if (studentList == null || studentList.Count == 0)
            {
                return "No Data Found";
            }
            foreach (var item in studentList)
            {
                string convertdate = "NULL";
                if (!string.IsNullOrWhiteSpace(item.AdmissionDate))
                {
                    DateTime d;
                    if (DateTime.TryParseExact( item.AdmissionDate.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None,out d))
                    {
                        convertdate = "'" + d.ToString("yyyy/MM/dd") + "'";
                    }
                }

                string admissionStd = "";
                if (!string.IsNullOrWhiteSpace(item.AdmissionStd))
                {
                    admissionStd = item.AdmissionStd.Replace("'", "''").Trim();
                }                
                string query1 = string.Format(@" UPDATE tbladmissionfeemaster SET  admissiondate = {0}, AdmissionStd = '{1}' WHERE applicant_type = '{2}' ", convertdate,admissionStd,item.StudentCode);
                string query2 = string.Format(@" UPDATE tblstudentmaster SET  admissiondate = {0} WHERE student_code = '{1}' ", convertdate,item.StudentCode);
                operationclass.ExecuteScalar4Command(query1);
                operationclass.ExecuteScalar4Command(query2);

            }

            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    [WebMethod]
    public static string InsertupdateMarkDetails1(List<string> ilist)
    {

        string strResult = "";

        DateTime datestart = new DateTime();
        IFormatProvider culture = new System.Globalization.CultureInfo("fr-FR", true);
        //string date = Convert.ToString(DateTime.Parse(ilist[3].Trim(), culture, System.Globalization.DateTimeStyles.AssumeLocal));
        //string date = Convert.ToString(DateTime.Parse(ilist[3].Trim(), culture, System.Globalization.DateTimeStyles.AssumeLocal));

        string date = "";

        if (!string.IsNullOrWhiteSpace(ilist[3]))
        {
            DateTime dt;

            if (DateTime.TryParse(ilist[3].Trim(), culture,
                System.Globalization.DateTimeStyles.AssumeLocal,
                out dt))
            {
                date = dt.ToString();
            }
        }
        string convertdate = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (date == " ")
            {
                date = "NULL";
            }
            else
            {
                //DateTime d = DateTime.ParseExact(ilist[3].Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //convertdate = d.ToString("MM/dd/yyyy");               
                if (!string.IsNullOrWhiteSpace(ilist[3]))
                {
                    DateTime d;

                    if (DateTime.TryParseExact(
                            ilist[3].Trim(),
                            "dd/MM/yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out d))
                    {
                        convertdate = d.ToString("MM/dd/yyyy");
                    }
                }
                //date = operationclass.ExecuteScalar4Command(string.Format(@"select CONVERT(datetime,'{0}',111)",convertdate));
                //    datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //    date = datestart.ToString("MM/dd/yyyy");
                //    //dtt = DateTime.ParseExact(ilist[3],"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                //    //date = dtt.ToString("MM/dd/yyyy");
            }

            string updaterecords = string.Format(@" begin update tbladmissionfeemaster set admissiondate=CONVERT(datetime,'{0}',111),AdmissionStd=upper('{3}') where applicant_type='{1}'   select 1 end ", convertdate, ilist[5], HttpContext.Current.Session["Year"],ilist[8].Replace("'","''").Trim());
            string updaterecords1 = string.Format(@" begin update tblstudentmaster set admissiondate=CONVERT(datetime,'{0}',111) where student_code={1}   select 1 end ", convertdate, ilist[5], HttpContext.Current.Session["Year"]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
            string strresult1 = operationclass.ExecuteScalar4Command(updaterecords1);
        }
        catch (Exception)
        {
        }
        return strResult;
    }
    public class AdmissionData
    {
        public string AdmissionDate { get; set; }

        public string AdmissionStd { get; set; }

        public string RollNo { get; set; }

        public string StudentCode { get; set; }
    }
}
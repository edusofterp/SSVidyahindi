using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_OfferLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }


    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMaster ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetCandidateList(string Id)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@" SELECT  Name FROM tbl_HRInterviewMaster ORDER BY Name;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

//    [WebMethod]
//    public static string GenerateOfferLetter(string Candidate_Id)
//    {
//        string strmsg = "";
//        try
//        {

//            DateTime InterviewDate = DateTime.Now;
//            OperationClass operation = new OperationClass();
//            InterviewDate = DateTime.ParseExact(Interview_Date, "dd/mm/yyyy", CultureInfo.InvariantCulture);

//            string generate = string.Format(@"Select b.Candidate_Id,a.Post, a.Name,Convert(varchar, Interview_Date,103) Interview_Date,b.Timing from tbl_HRInterviewMaster a,tbl_HROfferLatter b where a.Id=b.Candidate_Id
//   and b.Candidate_Id = '{0}'", Candidate_Id);

//            DataTable dt = operation.GetTable4Command(generate);
//            GenerateHTML(dt, "Offerletter","Offer letter");
//            if (dt.Rows.Count > 0)
//            {
//                strmsg = "Success";
//            }
//            else
//            {
//                strmsg = "Error";
//            }

//        }
//        catch (Exception)
//        {
//            return null;
//        }
//        return "success";
//    }

    // public static void GenerateHTML(DataTable dt,string FileName,string HeaderName)
    //{
    //    OperationClass operation = new OperationClass();
    //    string collegeName = "";
    //    string Address = "";


    //    try
    //    {
    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/")))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/"));
    //        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Offerletter.html"));
    //        if (ff.Exists)
    //            ff.Delete();

    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<html>");
    //        sb.Append("<head>");
    //        sb.Append("<title>Offer Letter</title>");
    //        sb.Append("</head>");
    //        sb.Append("<body>");
    //        sb.Append("<div style='font-size: 11.0pt;'>");
    //        DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

    //        DataTable qry2 = operation.GetTable4Command(string.Format(@"select a.Post from tbl_HRInterviewMaster a, tbl_HROfferLatter b where a.Id=b.Candidate_Id and b.Candidate_Id={0};",Candidate_Id));
    //        sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:Arial;'><h5>MAITREYA BAHUUDDESHIYA SEVABHAVI SANSTHA'S</h5>");
    //        sb.Append("<div style='font-size: 14.0pt;'>");
    //        sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
    //        sb.Append("</div>");
    //        //var str = Address.Split(','); string a = "", b = "";
    //        //for (int i = 0; i < str.Length; i++)
    //        //{
    //        //    if (i > 2)
    //        //        b = b + " " + str[i];
    //        //    else if (i < 3)
    //        //        a = a + " " + str[i];
    //        //}
    //        //sb.Append("<div align='center' style='font-family:Times New Roman;'>" + a + "</div>");
    //        //sb.Append("<div align='center' style='font-family:Times New Roman;'>" + b + "</div>");
    //        //sb.Append("<br/><br/><br/><br/>");
    //        sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'>OFFER LETTER FOR THE POST OF</div>");
    //        sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h4>" + qry2.Rows[0]["Post"] + "<h4></div>");

    //        sb.Append("</body>");
    //        sb.Append("<p style='page-break-after:always'>  </p>");
    //        sb.Append("</html>");
    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));
    //        FileInfo ff2 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Offerletter.xls"));
    //        if (ff2.Exists)
    //            ff2.Delete();
    //        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Offerletter.xls", false);
    //        sw.WriteLine(sb);
    //        sw.Close();

    //        StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Offerletter.html", false);
    //        sw1.WriteLine(sb);
    //        sw1.Close();
    //        using (StreamWriter sw2 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + "Offerletter.html", false))
    //        {
    //            sw2.WriteLine(sb);
    //            sw2.Close();
    //            sb = null;
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //}




    [WebMethod]
    public static string UpdateOfferLetter(string Name,string Candidate_Id, string OfferLetter_Date, string Package, string Joining_Date, string Timing, string TimeFormat, string val, string Id)
    {
        string strResult = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = "";
        var Watch = Timing + " " + TimeFormat;
        DateTime TodayDate = DateTime.Now;
        DateTime JoinDate = DateTime.Now;
        OperationClass operation = new OperationClass();

        TodayDate = DateTime.ParseExact(OfferLetter_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str = TodayDate.ToString("MM/dd/yyyy");
        JoinDate = DateTime.ParseExact(Joining_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str1 = JoinDate.ToString("MM/dd/yyyy");

        qry = string.Format(@"IF EXISTS(Select a.Name, a.Gender, a.MarritalStatus, Convert(varchar, Interview_Date,103) Interview_Date, b.Id ,Convert(varchar, OfferLetter_Date,103)OfferLetter_Date,b.Package,b.Joining_Date,b.Timing  from tbl_HRInterviewMaster a,tbl_HROfferLatter b
where a.Id=b.Candidate_Id and b.Candidate_Id = '{0}' )
     BEGIN
     UPDATE tbl_HROfferLatter

	SET Candidate_Id = '{0}', OfferLetter_Date = '{1}', Package = '{2}', Joining_Date = '{3}', Timing = '{4}', Modified_On = GETDATE(), Modified_By = '{5}',C_Name='{6}',AcademicYear={8}
	WHERE Id = '{0}';
	SELECT '200';
    END
    ELSE
    BEGIN
           SELECT '-1';
    END",
                  Candidate_Id,
                 str,
                 Package==""?"0":Package,
                 str1,
                  Watch,

     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Name, Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string NewOfferLetterEntry(string Name,string Candidate_Id, string OfferLetter_Date, string Package, string Joining_Date, string Timing, string val, string TimeFormat)
    {
        string strResult = string.Empty;
        string qry = "";
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        var Watch = Timing + " " + TimeFormat;
        DateTime TodayDate = DateTime.Now;
        DateTime JoinDate = DateTime.Now;

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {

            TodayDate = DateTime.ParseExact(OfferLetter_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str = TodayDate.ToString("MM/dd/yyyy");
            JoinDate = DateTime.ParseExact(Joining_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = JoinDate.ToString("MM/dd/yyyy");
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HROfferLatter WHERE Candidate_Id = '{0}')
BEGIN
	INSERT INTO tbl_HROfferLatter 
	(Candidate_Id, OfferLetter_Date, Package, Joining_Date, Timing,Created_On, Created_By,C_Name,AcademicYear)
	  VALUES ({0}, '{1}', '{2}', '{3}','{4}', GETDATE(), '{5}','{6}','{7}')	
       SELECT @@IDENTITY
END
ELSE
BEGIN 
	SELECT '-1'
END",
    Candidate_Id,
     str,
     Package.ToUpper(),
     str1,
     Watch,
     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), Name,Convert.ToInt32(HttpContext.Current.Session["Year"]));
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_HROfferLatter WHERE Candidate_Id = '{0}')
BEGIN
    UPDATE tbl_HROfferLatter SET Candidate_Id = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}',AcademicYear={6} WHERE Id = {2}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END",
    Candidate_Id,
    TodayDate,
     Package.ToUpper(),
     JoinDate,
     Watch,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),Convert.ToInt32(HttpContext.Current.Session["Year"]));

        }
        strResult = operation.ExecuteScalar4Command(qry);
        dt = operation.GetTable4Command(qry);
        return strResult;
    }




    [WebMethod]
    public static List<string> EditHR2(string Name, string Post, string State)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        System.Data.DataTable dt;
        try
        {

            if (State == "1")
            {
                sql = string.Format(@"Select Id, Name, Gender, MarritalStatus, Convert(varchar, Interview_Date,103) Interview_Date, Id from tbl_HRInterviewMaster where name like '%{0}%' and Post='{1}'", Name, Post);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                       // FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Id"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                           // FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Id"].ToString());
                        }
                        else
                        {
                            // Unmarried
                           // FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Id"].ToString());
                        }
                    }

                }
            }

            else
            {
                sql = string.Format(@"select a.Name, a.Gender, a.MarritalStatus,
Convert(varchar, Interview_Date,103) Interview_Date, 
Convert(varchar, b.OfferLetter_Date,103) OfferLetter_Date, b.Package, 
Convert(varchar, b.Joining_Date,103) Joining_Date,
b.Timing,a.Id as 'Candidate_Id', b.Id as 'OfferLetter_ID'
from tbl_HRInterviewMaster a, tbl_HROfferLatter b
where a.Name like '%{0}%' and a.post = '{1}' AND a.Id = b.Candidate_Id  ", Name, Post, State);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                       // FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                       + row["Package"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Timing"].ToString() + " | " + row["OfferLetter_ID"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                           // FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                      + row["Package"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Timing"].ToString() + " | " + row["OfferLetter_ID"].ToString());
                        }
                        else
                        {
                            // Unmarried
                           // FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(row["Name"].ToString().ToUpper() + " | " + row["Interview_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                      + row["Package"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Timing"].ToString() + " | " + row["OfferLetter_ID"].ToString());
                        }
                    }
                }
            }

        }

        catch (Exception ex)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static string DisplayOfferLetterInformation()
    {
        string strResult = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, Candidate_Id,isnull(convert(varchar,OfferLetter_Date,103),'')OfferLetter_Date,Package,isnull(convert(varchar,Joining_Date,103),'')Joining_Date,Timing from tbl_HROfferLatter");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }
}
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
using System.Threading;

public partial class RecordRetrieval_StudentDetails : System.Web.UI.Page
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
            string Ab = myCookie.Values["Access"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["Access"] = Ab;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

        //    if (!IsPostBack)
        //    {
        //        if (Request.QueryString["ReceiptNo"] != null)
        //        {
        //            HttpContext.Current.Session["A_M"] = null;
        //            if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
        //            {
        //                if (Request.QueryString["ReceiptNo"] == "0")
        //                {
        //                    var data = Convert.ToString(Session["StudentCode"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
        //                    hiddenreceipt.Value = Convert.ToString(Session["StudentCode"]);
        //                    hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
        //                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Session["StudentCode"]) + ");", true);                        
        //                    HttpContext.Current.Session["A_M"] = Convert.ToString(Request.QueryString["ReceiptNo"]);
        //                }
        //                else
        //                {
        //                    var data = Convert.ToString(Request.QueryString["ReceiptNo"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
        //                    hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
        //                    hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
        //                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Request.QueryString["ReceiptNo"]) + ");", true);
        //                }
        //            }
        //        }
        //    }
        //    if (!IsPostBack)
        //    {
        //        if (Request.QueryString["StudentCode"] != null)
        //        {
        //            if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
        //            {
        //                ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:ViewAcadmicyeardetails(" + Convert.ToString(Request.QueryString["StudentCode"]) + ");", true);                    
        //                Session["StudentCode"] = Convert.ToString(Request.QueryString["StudentCode"]);
        //            }
        //        }
        //    }
        //}
        if (!IsPostBack)
        {
            if (Request.QueryString["ReceiptNo"] != null)
            {
                HttpContext.Current.Session["A_M"] = null;
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    if (Request.QueryString["ReceiptNo"] == "0")
                    {
                        var data = Convert.ToString(Session["StudentCode"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                        hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
                        hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
                        Session["hiddenScode"] = Convert.ToString(Request.QueryString["SCode"]);
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Session["StudentCode"]) + ");", true);
                        HttpContext.Current.Session["A_M"] = Convert.ToString(Request.QueryString["ReceiptNo"]);
                    }
                    else
                    {
                        var data = Convert.ToString(Request.QueryString["ReceiptNo"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                        hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
                        hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);
                        Session["hiddenScode"] = Convert.ToString(Request.QueryString["SCode"]);
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Request.QueryString["ReceiptNo"]) + ");", true);
                    }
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
                    Session["StudentCode"] = Convert.ToString(Request.QueryString["StudentCode"]);
                }
            }
        }
    }


    //-----------------PrintDocumentsNOC---------------
    [WebMethod]
    public static string getmotiNOC(string student, string Year)
    {
        string moti = "";
        try
        {
            OperationClass moti2 = new OperationClass();
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select distinct c.student_code,Batch_Code from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and a.division=d.division and a.class_name=b.batch_for and isnull(iscancelled,0)=0 
and a.acadmic_year=b.acadmic_year and a.Acadmic_Year={0} and applicant_type='{1}' and applicant_type in(select distinct convert(varchar, Student_Code) from tblnocdetails
where acadmic_year={0} and ISNULL(issued,0)=1))
begin select 'my_moti' end else begin select 'jaishreeram' end", Year, student));
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }

    //-----------------PrintDocumentsBC---------------
    [WebMethod]
    public static string getmotiBC(string student, string Year)
    {
        string moti = "";
        try
        {
            OperationClass moti2 = new OperationClass();
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select distinct Student_Code,b.IsissuedBona 
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type 
and rtrim(ltrim(a.student_code))={1}  and b.acadmic_year={0} and isnull(IsissuedBona,0)=1 and batch_for=class_name )
begin 
select 'my_moti' end else begin select 'jaishreeram' end", Year, student));
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }
    //-----------------PrintDocumentsLC---------------
     [WebMethod]
    public static string getmotiLC(string student, string Year)
    {
        string  moti="";
        try
        {
            OperationClass moti2 = new OperationClass();                    
            moti = moti2.ExecuteScalar4Command(string.Format(@"IF EXISTS(select * from tblleavingcertificatedetails where Acadmic_Year={0} 
and (convert(varchar(50),StudentCode) in (select applicant_type from 
tbladmissionfeemaster where Acadmic_Year={0} and applicant_type ='{1}' and isnull(iscancelled,0)=1 )  ) and Isissued=1)begin 
select 'my_moti' end else begin select 'jaishreeram' end", Year, student)); 
        }

        catch (Exception e)
        {
            moti = "chalnikal";
        }
        return moti;
    }
   

    [WebMethod]
    public static List<BusinessEntities> getprintdocument(string studentCode, string AcadmicCode)
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            details = string.Format(@"    select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name  and applicant_type='{1}' and b.acadmic_year=" + AcadmicCode, HttpContext.Current.Session["Year"], studentCode);
            DataTable dt = operation.GetTable4Command(details);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                   
                        BusinessEntities buss = new BusinessEntities();
                        //buss._Enqid = Convert.ToInt32(rows["Id"]);
                        buss.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                        buss.RollNumber = Convert.ToInt32(rows["RN"]);
                        buss.StudentCode = Convert.ToString(rows["Student Code"]);
                        buss.Name = Convert.ToString(rows["Name"]);

                        buss.Confirm = Convert.ToString(rows["division"]);
                        buss.StuSchool = Convert.ToString(rows["std"]);
                        //buss.ParentName = Convert.ToString(rows["BatchCode"]);


                        ilist.Add(buss);
                    }
                }
            }
        


        catch (Exception ex)
        {
        }
        return ilist;
    }
    //-------------------------------bonafied certificate from-----------------------
    [WebMethod]
    public static string CreateBonafiedCertificateForm(string studentcode)
    {
        string strmsg = "Error", words = "", updt = "", upbona = "";
        try
        {
            RecordRetrieval_StudentDetails bona = new RecordRetrieval_StudentDetails();
            OperationClass operation = new OperationClass();
            string type = "";
            string other = "";
            
           // updt = operation.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set bonafied_type={2} ,IsissuedBona=1 where acadmic_year={0} and applicant_type='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, type));
            type = operation.ExecuteScalar4Command(string.Format(@"select bonafied_type from tbladmissionfeemaster where acadmic_year={0} and applicant_type='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode));
            if (type == "")
            {
                upbona = operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set bonNo=(select max(bonNo)+1 from tblbonafieddetails) where bonNo=(select max(bonNo) from tblbonafieddetails)"));

                DataTable dt = operation.GetTable4Command(string.Format(@"select distinct f.surname+' '+f.name+' '+f.father_name  as'name',f.class_name,upper(f.division) division,
acadmicyear,f.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Res_Address,
f.Gr_Number,f.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',
f.imagepath,
f.Batch_Code,Roman_Keyword 'class',f.bonafied_type,f.IsissuedBona,a.per_Address,convert(varchar,
f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
birth_date,(select max(bonNo)+1 from  tblbonafieddetails) No
from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tbladmissionfeemaster f
where convert(varchar(20),a.student_code)=f.applicant_type 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(f.class_name))
 and f.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year 
and c.CompanyCode=b.Acadmic_Year 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) 
and f.division=d.division and a.student_code='{0}' and f.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));


                string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Mistress";
                string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";
                string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";
                //string romann = Convert.ToString(dt_Rows.Rows[0]["Class_name"]);
                string romann = Convert.ToString(dt.Rows[0]["Class"]);
                HttpContext.Current.Session["romann"] = romann;
                Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                //DateTime dt1 = DateTime.Parse(Convert.ToString(dt.Rows[0]["Birth_date"]));
                string dates = Convert.ToString(dt.Rows[0]["date"]);
                DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                words = DateToText(dt4, true);

                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {
                        DataSet ds = new DataSet();
                        ds = new BonafiedCertificate();
                        DataRow dr1 = ds.Tables["BonafiedCertificate"].NewRow();
                        //dr1["No"] = Convert.ToString(dt.Rows[0]["No"]);
                        dr1["No"] = Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"];
                        dr1["Name"] = MrMrs + ". " + Convert.ToString(dt.Rows[0]["name"]).Trim();
                        dr1["AcadmicYear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim();
                        dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                        dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                        dr1["MsMr"] = MrMrs + ".";
                        dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                        // dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                        dr1["birthdate"] = Convert.ToString(dt.Rows[0]["birth_date"]);
                        dr1["birthplace"] = Convert.ToString(dt.Rows[0]["birth_place"]);
                        dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"] == "" ? "0" : dt.Rows[0]["Gr_Number"] == DBNull.Value ? "0" : dt.Rows[0]["Gr_Number"]);
                        // dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"]);
                        dr1["Religion"] = Convert.ToString(dt.Rows[0]["Religion"]).ToUpper();
                        dr1["Caste"] = Convert.ToString(dt.Rows[0]["Caste"]).ToUpper();
                        dr1["DOB"] = Convert.ToString(dt.Rows[0]["Dob"]);
                        dr1["DOBWord"] = words + " ";
                        dr1["HisHer"] = Convert.ToString(hisher);
                        dr1["HeShe"] = Convert.ToString(heshe);
                        dr1["Admission_Date"] = Convert.ToString(dt.Rows[0]["Admission_Date"]);
                        dr1["per_Address"] = Convert.ToString(dt.Rows[0]["per_Address"]);
                        dr1["Total_fee"] = Convert.ToInt32(dt.Rows[0]["Total_fee"]);
                        dr1["imagepath"] = Convert.ToString(dt.Rows[0]["imagepath"]);
                        dr1["Res_Address"] = Convert.ToString(dt.Rows[0]["Res_Address"]);

                        if (romann == "I")
                        {
                            dr1["Standard"] = "First";
                        }
                        if (romann == "II")
                        {
                            dr1["Standard"] = "Second";
                        }
                        if (romann == "III")
                        {
                            dr1["Standard"] = "Third";
                        }
                        if (romann == "IV")
                        {
                            dr1["Standard"] = "Fourth";
                        }
                        if (romann == "V")
                        {
                            dr1["Standard"] = "Fifth";
                        }
                        if (romann == "VI")
                        {
                            dr1["Standard"] = "Sixth";
                        }
                        if (romann == "VII")
                        {
                            dr1["Standard"] = "Senveth";
                        }
                        if (romann == "VIII")
                        {
                            dr1["Standard"] = "Eight";
                        }
                        if (romann == "IX")
                        {
                            dr1["Standard"] = "Ninth";
                        }
                        if (romann == "X")
                        {
                            dr1["Standard"] = "Tenth";
                        }

                        ds.Tables["BonafiedCertificate"].Rows.Add(dr1);
                        HttpContext.Current.Session["BonafiedCertificates"] = ds;

                        DataTable dta = ds.Tables[0];
                        if (dta.Rows.Count > 0)
                        {
                            if (type == "2" || type == "1")
                            {
                                bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "TO WHOME SO EVER IT MAY CONCERN", other);
                            }
                            if (type == "3")
                            {
                                bona.createBonafiedCertificateinHtmlaadhar(dta, "BonafideCertificate", "TO WHOME SO EVER IT MAY CONCERN");
                            }
                            if (type == "4")
                            {
                                bona.createBonafiedCertificateinHtmlother(dta, "BonafideCertificate", "TO WHOME SO EVER IT MAY CONCERN", other);
                            }
                            //if (type == "4")
                            //{
                            //    operation.createBonafiedCertificateinHtmlAADHAR(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                            //}
                            //if (type == "5")
                            //{
                            //    operation.createBonafiedCertificateinHtmlDomisile(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                            //}

                            operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  no={0}", Convert.ToString(dt.Rows[0]["no"])));
                            //operation.createBonafiedCertificateinHtml(dta, "BonafideCertificate", "Bonafide Certificate");
                        }
                        strmsg = "Success";

                    }
                strmsg = "motierror";
            }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Tenth","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }
    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }
    public void createBonafiedCertificateinHtmlother(DataTable dt, string FileName, string HeaderName, string other)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";


                //      if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                //      {

                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");
                //}
                //      else
                //      {
                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");


                //      }

                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                // sb.Append(" <br/>");
                //   sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                  <font style='font-size:12.0pt;text-align:left; font-family:Book Antiqua; marin:0px;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<Td align='right' rowspan='4' style='margin-right:200px; padding-left:20px'>");
                sb.Append("<img style='    width: 70px;margin-left: 42px;  height: 69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<tr><Td style='color:Black; font-size:11.0pt; font-family:Book Antiqua; text-transform: capitalize;padding-left: 10px;'> " + trust.Rows[0]["trust"].ToString().ToLower() + "</Td><tr/><br/>");
                sb.Append(@"<Td style='text-align:left;margin:0px; font-family:Book Antiqua; '> <font style='font-size:16.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:black;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + "</font></Td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //         sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //           <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //       sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //       <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;SANATAN INTERNATIONAL ACADEMY</font></Td>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'> NEAR KAPODRA PATIYA, SWASTIK PARK, VALIA ROAD,</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>  KOSAMDI, ANKLESHWAR, GUJRAT 393001</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; font-family:Book Antiqua; margin-top:0px; text-align:left;  color:black; font-size:11.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + "</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 34px;'>" + "Tel.:+91-22- 2377 5017" + "</Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; margin-left: 90px;'>");
                //sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'>&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;Date:&nbsp;" + Convert.ToString(date) + " </td></tr>");
                sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;width:100%; text-align:center;font-family:Book Antiqua;    margin-left: -280px;' colspan='4'; ><h3 style='   margin-right: 200px;'> <br/> <br/><u>" + HeaderName + "</u></h></td></tr>");


                //if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
                //{
                //    if (File.Exists(Convert.ToString(dt.Rows[0]["imagepath"])))
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/> </td> </tr>");

                //    }
                //    else
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //    }
                //}
                //else
                //{
                //    sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //}

                sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
              <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region oldimg

                //                sb.Append(@"<tr rowspan='3'><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px;    padding-bottom: 0%; '>
                //&nbsp;&nbsp;This is to certify that &nbsp; <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;is a bonafide student<br/> &nbsp;&nbsp;of our school. <br/> &nbsp;&nbsp;"
                //                                                + Convert.ToString(dt.Rows[0]["heshe"]) + " &nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) +
                //                                                " (" + Convert.ToString(dt.Rows[0]["Standard"]) + ")&nbsp;in the Academic  Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] +
                //                                                ". </td><td colspan='2' style='width:27%;' align='left'><img style=' width:100px; height:100px;margin-left: -94px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");

                //   sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'> &nbsp; As per our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "  in words is <br/>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ".</td></tr>");



                #endregion oldimg









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                //var addressssss12 = Convert.ToString(dt.Rows[0]["per_Address"]);
                //var str1234 = addressssss12.Split(',');

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + Convert.ToString(dt.Rows[0]["GrNo"]) + ". " + Convert.ToString(dt.Rows[0]["hisher"]) + "</br>" + " present address is &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4' rowspan='2'> </td></tr>");
                //sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td>&nbsp;</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span style='text-decoration: underline;'> " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + "  </span> on parents wish. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=GR+Number%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", dt.Rows[0]["grno"]);
                sb.Append("<td style='margin-top: 50px;font-size:15pt;font-family:Arial;line-height: 25px;width:310px;' colspan='0'>__________&emsp;&emsp;&emsp;&emsp;__________ &emsp;&nbsp;<img style='width: 184px;height: 43px;  margin-bottom: -90px; margin-left: -20px; margin-top: -161px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:15pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("</Table>");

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
        }
        catch (Exception d)
        {

        }
    }

    public void createBonafiedCertificateinHtmlLeave(DataTable dt, string FileName, string HeaderName, string other)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";


                //      if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                //      {

                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");
                //}
                //      else
                //      {
                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");


                //      }

                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                // sb.Append(" <br/>");
                //   sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                  <font style='font-size:12.0pt;text-align:left; font-family:Book Antiqua; marin:0px;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<Td align='right' rowspan='4' style='margin-right:200px; padding-left:20px'>");
                sb.Append("<img style='    width: 70px;margin-left: 42px;  height: 69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<tr><Td style='color:Black; font-size:11.0pt; font-family:Book Antiqua; text-transform: capitalize;padding-left: 10px;'> " + trust.Rows[0]["trust"].ToString().ToLower() + "</Td><tr/><br/>");
                sb.Append(@"<Td style='text-align:left;margin:0px; font-family:Book Antiqua; '> <font style='font-size:16.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:black;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + "</font></Td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //         sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //           <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //       sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //       <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;SANATAN INTERNATIONAL ACADEMY</font></Td>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'> NEAR KAPODRA PATIYA, SWASTIK PARK, VALIA ROAD,</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>  KOSAMDI, ANKLESHWAR, GUJRAT 393001</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; font-family:Book Antiqua; margin-top:0px; text-align:left;  color:black; font-size:11.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + "</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 34px;'>" + "Tel.:+91-22- 2377 5017" + "</Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; margin-left: 90px;'>");
                //sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'>&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;Date:&nbsp;" + Convert.ToString(date) + " </td></tr>");
                sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;width:100%; text-align:center;font-family:Book Antiqua;    margin-left: -280px;' colspan='4'; ><h3 style='   margin-right: 200px;'> <br/> <br/><u>" + HeaderName + "</u></h></td></tr>");


                //if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
                //{
                //    if (File.Exists(Convert.ToString(dt.Rows[0]["imagepath"])))
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/> </td> </tr>");

                //    }
                //    else
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //    }
                //}
                //else
                //{
                //    sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //}

                sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
              <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region oldimg

                //                sb.Append(@"<tr rowspan='3'><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px;    padding-bottom: 0%; '>
                //&nbsp;&nbsp;This is to certify that &nbsp; <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;is a bonafide student<br/> &nbsp;&nbsp;of our school. <br/> &nbsp;&nbsp;"
                //                                                + Convert.ToString(dt.Rows[0]["heshe"]) + " &nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) +
                //                                                " (" + Convert.ToString(dt.Rows[0]["Standard"]) + ")&nbsp;in the Academic  Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] +
                //                                                ". </td><td colspan='2' style='width:27%;' align='left'><img style=' width:100px; height:100px;margin-left: -94px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");

                //   sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'> &nbsp; As per our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "  in words is <br/>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ".</td></tr>");



                #endregion oldimg









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                //var addressssss12 = Convert.ToString(dt.Rows[0]["per_Address"]);
                //var str1234 = addressssss12.Split(',');

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + Convert.ToString(dt.Rows[0]["GrNo"]) + ". " + Convert.ToString(dt.Rows[0]["hisher"]) + "</br>" + " present address is &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4' rowspan='2'> </td></tr>");
                //sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td>&nbsp;</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span style='text-decoration: underline;'> " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > LEAVING CERTIFICATE </span> on parents wish. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=GR+Number%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", dt.Rows[0]["grno"]);
                sb.Append("<td style='margin-top: 50px;font-size:15pt;font-family:Arial;line-height: 25px;width:310px;' colspan='0'>__________&emsp;&emsp;&emsp;&emsp;__________ &emsp;&nbsp;<img style='width: 184px;height: 43px;   margin-bottom: -90px;   margin-left: -20px; margin-top: -161px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:15pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("</Table>");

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
        }
        catch (Exception d)
        {

        }
    }
    public void createBonafiedCertificateinHtmlaadhar(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster   where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //               <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:15.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                <font style='font-size:10.5pt; font-family:Book Antiqua; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:14pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:10.5pt; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //sb.Append("<Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:15.5pt; text-align:left;'>&emsp;&emsp;&emsp;&emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td>");
                sb.Append("</td></tr>");
                sb.Append("<td style='height:30px;' colspan='3'></td>");
                sb.Append("<tr><td style='font-size:12pt;font-family:Book Antiqua;font-weight: bold;padding-left:70%; ' colspan='3'>&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + "</td></tr>");

                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h3> <u>" + HeaderName + "</u></h3><br/></td></tr>");
                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This is to certify that&nbsp;<span style='text-decoration: underline;'><b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b></span>&nbsp;is a bonafide student of this School Studying in std&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " &nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</span>&nbsp;and D.O.B is" + Convert.ToString(dt.Rows[0]["DOB"]) + ".</td></tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> " + Convert.ToString(dt.Rows[0]["hisher"]) + "&nbsp;persent address is &nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["per_Address"]) + ".</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");


                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This certificate is being issued for <span style='text-decoration: underline;'> AADHAR CARD </span> as per the wish of  the parents. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
                // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:left;text-decoration:overline;' colspan='1'>Clerk </u></td>");
                sb.Append("<td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline;' colspan='2'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
                sb.Append("</Table>");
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
        }
        catch (Exception d)
        {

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
 select Id,convert(varchar,issuedate,103) as 'Date','0' as Timing,notice, Subject,DATENAME(dw, issuedate) AS [Weekday],isactive Active,
(select username from tblusermaster where userid='1') as 'username'
  from tblstudentnotice where Acadmic_Year={0} order by Id ", HttpContext.Current.Session["Year"], studentCode);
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
                        buss._EnqDate = Convert.ToString(rows["notice"]);
                        buss.Subject = Convert.ToString(rows["Subject"]);
                        buss.School = Convert.ToString(rows["Weekday"]);
                        buss.Name = Convert.ToString(rows["username"]);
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
        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = 1; i <= 12; i++)
        {
            for (i = 1; i <= 12; i++)
            {
                switch (i)
                {
                    case 1:
                        zz = Convert.ToString(January);
                        break;
                    case 2:
                        zz = Convert.ToString(February);
                        break;
                    case 3:
                        zz = Convert.ToString(March);
                        break;
                    case 4:
                        zz = Convert.ToString(April);
                        break;
                    case 5:
                        zz = Convert.ToString(May);
                        break;
                    case 6:
                        zz = Convert.ToString(June);
                        break;
                    case 7:
                        zz = Convert.ToString(July);
                        break;
                    case 8:
                        zz = Convert.ToString(August);
                        break;
                    case 9:
                        zz = Convert.ToString(September);
                        break;
                    case 10:
                        zz = Convert.ToString(October);
                        break;
                    case 11:
                        zz = Convert.ToString(November);
                        break;
                    case 12:
                        zz = Convert.ToString(December);
                        break;
                }


                selectStatement = string.Format(@"
select count(present)Total,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present !='A' and attendencemonth='{2}')Present,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present='A' and   attendencemonth='{2}')Absent
from tblstudentattendencedetails 
where StudentCode={0} and Acadmic_year={1} 
and attendencemonth='{2}' ", studentCode, AcadmicCode, zz);

                DataTable dt = opration.GetTable4Command(selectStatement);
                dtmain.Merge(dt);

            }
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

         string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = id; i <= id; i++)
        {
            switch (i)
            {
                case 1:
                    zz = Convert.ToString(January);
                    break;
                case 2:
                    zz = Convert.ToString(February);
                    break;
                case 3:
                    zz = Convert.ToString(March);
                    break;
                case 4:
                    zz = Convert.ToString(April);
                    break;
                case 5:
                    zz = Convert.ToString(May);
                    break;
                case 6:
                    zz = Convert.ToString(June);
                    break;
                case 7:
                    zz = Convert.ToString(July);
                    break;
                case 8:
                    zz = Convert.ToString(August);
                    break;
                case 9:
                    zz = Convert.ToString(September);
                    break;
                case 10:
                    zz = Convert.ToString(October);
                    break;
                case 11:
                    zz = Convert.ToString(November);
                    break;
                case 12:
                    zz = Convert.ToString(December);
                    break;
            }

            string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present !='A'
and attendencemonth='{0}' order by AttendenceDate", zz, studentcode, year);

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

        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = id; i <= id; i++)
        {
            switch (i)
            {
                case 1:
                    zz = Convert.ToString(January);
                    break;
                case 2:
                    zz = Convert.ToString(February);
                    break;
                case 3:
                    zz = Convert.ToString(March);
                    break;
                case 4:
                    zz = Convert.ToString(April);
                    break;
                case 5:
                    zz = Convert.ToString(May);
                    break;
                case 6:
                    zz = Convert.ToString(June);
                    break;
                case 7:
                    zz = Convert.ToString(July);
                    break;
                case 8:
                    zz = Convert.ToString(August);
                    break;
                case 9:
                    zz = Convert.ToString(September);
                    break;
                case 10:
                    zz = Convert.ToString(October);
                    break;
                case 11:
                    zz = Convert.ToString(November);
                    break;
                case 12:
                    zz = Convert.ToString(December);
                    break;
            }

            string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{1}'
and Acadmic_year={2}
and Present='A'
and attendencemonth='{0}' order by AttendenceDate ", zz, studentcode, year);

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
and datepart(MM,AttendenceDate)='{0}' order by AttendenceDate ", id, studentcode, year);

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
         DataTable dtmain = new DataTable(); string CalculatMarks = "0", TotalMarks = "", asem = "", bsem = "", StudMarks = "0";
         asem = semester == "1" ? "1,3" : semester == "2" ? "2,4" : semester;
         bsem = semester == "1" ? "3" : semester == "2" ? "4" : semester;

       DataTable dtgreensheet = new DataTable();
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         string sql = "", condition = "";
         try
         {
             string standard = opration.ExecuteScalar4Command(string.Format(@"select distinct Class_Id from  tblstudentMarksDetails where StudentCode={0}", studentCode));
             string division = opration.ExecuteScalar4Command(string.Format(@"select distinct Division from  tblstudentMarksDetails where StudentCode={0}", studentCode));
             string batchcode = opration.ExecuteScalar4Command(string.Format(@"select distinct Batch_Code from  tblstudentMarksDetails where StudentCode={0}", studentCode));
             string BatchId = opration.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblbatchmaster where BatchCode='{0}' and Batch_for='{1}' and Acadmic_Year={2}", batchcode, standard, HttpContext.Current.Session["Year"]));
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
     Mother_Occupation,Height,Weight,Email_Address,convert(varchar(12),Birth_date,103) Birth_date,a.roll_number RN  ,isnull(B.Uid,0) Uid,''pending
     FROM tblstudentMarksDetails A, tblstudentmaster B ,tblbatchmaster C,tblcoursemaster D,tblcompanymaster E,tblclassmaster f 
     WHERE a.class_id=f.class_name and a.batch_code=c.batchCode and a.studentcode=b.student_code and a.semester=d.semester and a.subjectcode = d.subjectCode 
     and a.Acadmic_year = CompanyCode and a.batch_code=d.batchCode and ltrim(rtrim(batch_for))=ltrim(rtrim(f.class_name)) and a.roll_number!=0 and  a.acadmic_year={0} {1} and batch_for=a.class_Id and batch_for=d.class_name
     group by Student_Code,c.BatchCode ,Batch_for ,a.subjectcode,Name ,a.Marks,a.exam,d.title,acadmicyear ,e.Address,FATHER_NAME,SURNAME,CompanyName,
     gr_number ,Roman_Keyword,a.division,Res_Address,Self_Moblie_Number,Mother_Name,Mother_Tounge,Father_Occupation,Mother_Occupation,Height,a.subjectcode ,
     d.subjectcode ,Weight,Email_Address,Birth_date,a.roll_number ,B.Uid order by RN ,Student_Code,a.subjectcode,convert(int,a.exam)",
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
                    new DataColumn("DDOMinMarks"),  new DataColumn("DDOMaxMarks"),
                    new DataColumn("OWMinMarks"),   new DataColumn("OWMaxMarks"),
                    new DataColumn("PEMinMarks"),   new DataColumn("PEMaxMarks"),
                    new DataColumn("ACMinMarks"),   new DataColumn("ACMaxMarks"),
                    new DataColumn("PROMinMarks"),  new DataColumn("PROMaxMarks"),//30
                    new DataColumn("TOBMinMarks"),  new DataColumn("TOBMaxMarks"),
                    new DataColumn("HCWMinMarks"),  new DataColumn("HCWMaxMarks"),
                    new DataColumn("OTHMinMarks"),  new DataColumn("OTHMaxMarks"),
                    new DataColumn("THEMinMarks"),  new DataColumn("THEMaxMarks"),
                    new DataColumn("OPMinMarks"),   new DataColumn("OPMaxMarks"),    //40               
                    new DataColumn("DDO"),          new DataColumn("OW"),
                    new DataColumn("PE"),           new DataColumn("AC"),
                    new DataColumn("PRO"),          new DataColumn("TOB"),
                    new DataColumn("HCW"),          new DataColumn("OTH"),
                    new DataColumn("THE"),          new DataColumn("OP"),   //50
                 new DataColumn("RN"), new DataColumn("oralMinmarks"),
                 new DataColumn("oralMaxmarks"), new DataColumn("oral") , new DataColumn("Uid")  
                });
                 DataView dvfilter = new DataView(dtgreensheet);
                 Int32 sem = 0;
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
                         row[31] = 0; row[32] = 0; row[33] = 0; row[34] = 0; row[35] = 0; row[36] = 0; row[37] = 0; row[38] = 0; row[39] = 0; row[40] = 0;
                         row[21] = 0; row[22] = 0; row[23] = 0; row[24] = 0; row[25] = 0; row[26] = 0; row[27] = 0; row[28] = 0; row[29] = 0; row[30] = 0; row[52] = 0; row[53] = 0;
                         row[51] = rr["RN"];
                         row[55] = rr["Uid"];

                         if (dtMinMax != null && dtMinMax.Rows.Count > 0)
                         {
                             foreach (DataRow rowsa in dtMinMax.Rows)
                             {
                                 string sqlminmax1 = opration.ExecuteScalar4Command(string.Format(@"select distinct maxmarks from tblcoursemaster where semester in ({0}) and batchCode='{1}'  and 
                                        subjectCode='{2}' and exam={4} and class_name=ltrim(rtrim('{3}'))   and acadmic_year={5}", bsem, BatchId, Convert.ToString(rows["subjectcode"]), standard, rowsa["Exam"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                 if (Convert.ToString(rowsa["MaxMarks"]) == "NA" && sqlminmax1 == "NA" || Convert.ToString(rowsa["MaxMarks"]) == "NAA" && sqlminmax1 == "NAA")
                                     CalculatMarks = "NA";
                                 else if (Convert.ToString(rowsa["MaxMarks"]) == "NA" && sqlminmax1 != "NA" || Convert.ToString(rowsa["MaxMarks"]) == "NAA" && sqlminmax1 != "NAA")
                                     CalculatMarks = Convert.ToString(sqlminmax1);
                                 else if (Convert.ToString(rowsa["MaxMarks"]) != "NA" && sqlminmax1 == "NA" || Convert.ToString(rowsa["MaxMarks"]) != "NAA" && sqlminmax1 == "NAA")
                                     CalculatMarks = Convert.ToString(rowsa["MaxMarks"]);
                                 else if (Convert.ToString(rowsa["MaxMarks"]) != "NA" && sqlminmax1 != "NA" || Convert.ToString(rowsa["MaxMarks"]) != "NAA" && sqlminmax1 != "NAA")
                                     CalculatMarks = Convert.ToInt32(Convert.ToInt32(rowsa["MaxMarks"]) + Convert.ToInt32(sqlminmax1)).ToString();


                                 switch (Convert.ToString(rowsa["Exam"]))
                                {
                                    case "8":
                                        row[21] = rowsa["MinMarks"]; row[22] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "9":
                                        row[23] = rowsa["MinMarks"];
                                        row[24] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "10":
                                        row[25] = rowsa["MinMarks"]; row[26] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "11":
                                        row[27] = rowsa["MinMarks"]; row[28] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "12":
                                        row[29] = rowsa["MinMarks"]; row[30] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "13":
                                        row[31] = rowsa["MinMarks"]; row[32] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "14":
                                        row[33] = rowsa["MinMarks"]; row[34] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "15":
                                        row[35] = rowsa["MinMarks"]; row[36] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "16":
                                        row[37] = rowsa["MinMarks"]; row[38] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "17":
                                        row[39] = rowsa["MinMarks"]; row[40] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                    case "18":
                                        row[52] = rowsa["MinMarks"]; row[53] = CalculatMarks == "" ? "0" : CalculatMarks;
                                        break;
                                }
                                 
                             }
                         }
                         row[51] = rr["RN"];
                             for (int i = 8; i < 19; i++)
                            {                             
                                if (semester == "2")
                                {
                                    if (i == 18 || i == 16 || i == 17)
                                    {
                                        sem = 2;
                                    }
                                    else { sem = 4; }
                                }
                                else
                                {
                                    if (i == 18 || i == 16 || i == 17)
                                    {
                                         sem = 1;   
                                       // sem = 2;
                                    }
                                    else { sem = 3; }
                                }

                                StudMarks = opration.ExecuteScalar4Command(string.Format(@" select sum( convert(int,replace(Marks ,'NAA',' '))) from tblstudentMarksDetails 
 where class_id=ltrim(rtrim('{0}')) and division='{1}' and semester in({6}) 
 and StudentCode={2} and subjectcode={3}  and Acadmic_year={4} and Exam={7}",
                                standard, division, Convert.ToString(rr["Student_Code"]), Convert.ToInt32(rr["subjectcode"]),
                                Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["Exam"]), sem, i));

                         //switch (Convert.ToString(rr["Exam"]))
                            switch (i)
                         {
                             case 8:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[41] = StudMarks;
                                        else
                                            row[41] = "0";

                                        break;
                                    case 9:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[42] = StudMarks;
                                        else
                                            row[42] = "0";

                                        break;
                                    case 10:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[43] = StudMarks;
                                        else
                                            row[43] = "0";
                                        break;
                                    case 11:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[44] = StudMarks;
                                        else
                                            row[44] = "0";

                                        break;
                                    case 12:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[45] = StudMarks;
                                        else
                                            row[45] = "0";

                                        break;
                                    case 13:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[46] = StudMarks;
                                        else
                                            row[46] = "0";

                                        break;
                                    case 14:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[47] = StudMarks;
                                        else
                                            row[47] = "0";

                                        break;
                                    case 15:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[48] = StudMarks;
                                        else
                                            row[48] = "0";

                                        break;
                                    case 16:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[49] = StudMarks;
                                        else
                                            row[49] = "0";

                                        break;
                                    case 17:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[50] = StudMarks;
                                        else
                                            row[50] = "0";

                                        break;
                                    case 18:
                                        if (Convert.ToString(StudMarks) != "" && Convert.ToString(StudMarks) != "null" && Convert.ToString(StudMarks).ToUpper() != "A" && Convert.ToString(StudMarks).ToLower() != "na" && Convert.ToString(StudMarks).ToLower() != "naa")
                                            row[54] = StudMarks;
                                        else
                                            row[54] = "0";

                                        break;
                                }
                            }
                        }
                    
                     if (Convert.ToString(row[41]) == "")
                        row[41] = "0";
                    if (Convert.ToString(row[42]) == "")
                        row[42] = "0";
                    if (Convert.ToString(row[43]) == "")
                        row[43] = "0";
                    if (Convert.ToString(row[44]) == "")
                        row[44] = "0";
                    if (Convert.ToString(row[45]) == "")
                        row[45] = "0";
                    if (Convert.ToString(row[46]) == "")
                        row[46] = "0";
                    if (Convert.ToString(row[47]) == "")
                        row[47] = "0";
                    if (Convert.ToString(row[48]) == "")
                        row[48] = "0";
                    if (Convert.ToString(row[49]) == "")
                        row[49] = "0";
                    if (Convert.ToString(row[50]) == "")
                        row[50] = "0";
                    if (Convert.ToString(row[54]) == "")
                        row[54] = "0";

                     dtmain.Rows.Add(row);
                 }
                 foreach (DataRow row in dtmain.Rows)
                 {
                     BusinessEntities bussiness = new BusinessEntities();
                     bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                     bussiness.Name = Convert.ToString(row["Name"]);
                     bussiness.FatherName = Convert.ToString(row["FatherName"]);
                     bussiness.RollNumber = Convert.ToInt32(row["RN"] == DBNull.Value ? "0" : row["RN"]);
                     bussiness.SubjectCode = Convert.ToString(row["subjectcode"]);
                     bussiness.Title = Convert.ToString(row["subjecttitle"]);
                     bussiness.GRNumber = Convert.ToString(row["GRNumber"] == DBNull.Value ? "0" : row["GRNumber"]);
                     bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);
                     bussiness.DDO = Convert.ToString(row["DDO"]);
                     bussiness.OW = Convert.ToString(row["OW"]);
                     bussiness.PE = Convert.ToString(row["PE"]);
                     bussiness.AC = Convert.ToString(row["AC"]);
                     bussiness.PRO = Convert.ToString(row["PRO"]);
                     bussiness.TOB = Convert.ToString(row["TOB"]);
                     bussiness.HCW = Convert.ToString(row["HCW"]);
                     bussiness.OTH = Convert.ToString(row["OTH"]);
                     bussiness.THE = Convert.ToString(row["THE"]);
                     bussiness.ORAL = Convert.ToString(row["OP"]);
                     bussiness.ORAL = Convert.ToString(row["oral"]);
                     Decimal Marks = 0, MaxMarks = 0;
                     Marks = Convert.ToDecimal(
                         Convert.ToDecimal(row["DDO"].ToString() == "-" ? "0" : row["DDO"].ToString() == "" ? "0" : row["DDO"].ToString() == "null" ? "0" : row["DDO"].ToString().ToUpper() == "NA" ? "0" : row["DDO"].ToString().ToUpper() == "NAA" ? "0" : row["DDO"]) +
 Convert.ToDecimal(row["OW"].ToString() == "-" ? "0" : row["OW"].ToString() == "" ? "0" : row["OW"].ToString() == "null" ? "0" : row["OW"].ToString().ToUpper() == "NA" ? "0" : row["OW"].ToString().ToUpper() == "NAA" ? "0" : row["OW"]) +
 Convert.ToDecimal(row["PE"].ToString() == "-" ? "0" : row["PE"].ToString() == "" ? "0" : row["PE"].ToString() == "null" ? "0" : row["PE"].ToString().ToUpper() == "NA" ? "0" : row["PE"].ToString().ToUpper() == "NAA" ? "0" : row["PE"]) +
 Convert.ToDecimal(row["AC"].ToString() == "-" ? "0" : row["AC"].ToString() == "" ? "0" : row["AC"].ToString() == "null" ? "0" : row["AC"].ToString().ToUpper() == "NA" ? "0" : row["AC"].ToString().ToUpper() == "NAA" ? "0" : row["AC"]) +
 Convert.ToDecimal(row["PRO"].ToString() == "-" ? "0" : row["PRO"].ToString() == "" ? "0" : row["PRO"].ToString() == "null" ? "0" : row["PRO"].ToString().ToUpper() == "NA" ? "0" : row["PRO"].ToString().ToUpper() == "NAA" ? "0" : row["PRO"]) +
 Convert.ToDecimal(row["TOB"].ToString() == "-" ? "0" : row["TOB"].ToString() == "" ? "0" : row["TOB"].ToString() == "null" ? "0" : row["TOB"].ToString().ToUpper() == "NA" ? "0" : row["TOB"].ToString().ToUpper() == "NAA" ? "0" : row["TOB"]) +
 Convert.ToDecimal(row["HCW"].ToString() == "-" ? "0" : row["HCW"].ToString() == "" ? "0" : row["HCW"].ToString() == "null" ? "0" : row["HCW"].ToString().ToUpper() == "NA" ? "0" : row["HCW"].ToString().ToUpper() == "NAA" ? "0" : row["HCW"]) +
 Convert.ToDecimal(row["OTH"].ToString() == "-" ? "0" : row["OTH"].ToString() == "" ? "0" : row["OTH"].ToString() == "null" ? "0" : row["OTH"].ToString().ToUpper() == "NA" ? "0" : row["OTH"].ToString().ToUpper() == "NAA" ? "0" : row["OTH"]) +
 Convert.ToDecimal(row["THE"].ToString() == "-" ? "0" : row["THE"].ToString() == "" ? "0" : row["THE"].ToString() == "null" ? "0" : row["THE"].ToString().ToUpper() == "NA" ? "0" : row["THE"].ToString().ToUpper() == "NAA" ? "0" : row["THE"]) +
 Convert.ToDecimal(row["oral"].ToString() == "-" ? "0" : row["oral"].ToString() == "" ? "0" : row["oral"].ToString() == "null" ? "0" : row["oral"].ToString().ToUpper() == "NA" ? "0" : row["oral"].ToString().ToUpper() == "NAA" ? "0" : row["oral"]) +
 Convert.ToDecimal(row["OP"].ToString() == "-" ? "0" : row["OP"].ToString() == "" ? "0" : row["OP"].ToString() == "null" ? "0" : row["OP"].ToString().ToUpper() == "NA" ? "0" : row["OP"].ToString().ToUpper() == "NAA" ? "0" : row["OP"])
 );
                     MaxMarks = Convert.ToDecimal(
    Convert.ToDecimal(row["DDOMaxMarks"].ToString() == "" ? "0" : row["DDOMaxMarks"].ToString() == "null" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["DDOMaxMarks"]) +
    Convert.ToDecimal(row["OWMaxMarks"].ToString() == "" ? "0" : row["OWMaxMarks"].ToString() == "null" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OWMaxMarks"]) +
    Convert.ToDecimal(row["PEMaxMarks"].ToString() == "" ? "0" : row["PEMaxMarks"].ToString() == "null" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PEMaxMarks"]) +
    Convert.ToDecimal(row["ACMaxMarks"].ToString() == "" ? "0" : row["ACMaxMarks"].ToString() == "null" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["ACMaxMarks"]) +
    Convert.ToDecimal(row["PROMaxMarks"].ToString() == "" ? "0" : row["PROMaxMarks"].ToString() == "null" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["PROMaxMarks"]) +
    Convert.ToDecimal(row["TOBMaxMarks"].ToString() == "" ? "0" : row["TOBMaxMarks"].ToString() == "null" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["TOBMaxMarks"]) +
    Convert.ToDecimal(row["HCWMaxMarks"].ToString() == "" ? "0" : row["HCWMaxMarks"].ToString() == "null" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["HCWMaxMarks"]) +
    Convert.ToDecimal(row["OTHMaxMarks"].ToString() == "" ? "0" : row["OTHMaxMarks"].ToString() == "null" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OTHMaxMarks"]) +
    Convert.ToDecimal(row["THEMaxMarks"].ToString() == "" ? "0" : row["THEMaxMarks"].ToString() == "null" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["THEMaxMarks"]) +
      Convert.ToDecimal(row["oralMaxmarks"].ToString() == "" ? "0" : row["oralMaxmarks"].ToString() == "null" ? "0" : row["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : row["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : row["oralMaxmarks"]) +
    Convert.ToDecimal(row["OPMaxMarks"].ToString() == "" ? "0" : row["OPMaxMarks"].ToString() == "null" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : row["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : row["OPMaxMarks"])
    );
                     bussiness.Marks = Marks.ToString();
                     bussiness.grades = Getgradeandpoints(Marks, MaxMarks, 0); ;
                     ilist.Add(bussiness);
                 }
                 CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrimaryResult", batchcode);
                //CreateHTMLFile(dtmain, semester, BatchId, Convert.ToString(dtgreensheet.Rows[0]["Address"]), Convert.ToString(dtgreensheet.Rows[0]["CompanyName"]), standard, division, "PrimaryResult", batchcode, date, stand, Convert.ToString(dtgreensheet.Rows[0]["Uid"]));
             }
         }
         catch (Exception m)
         {
             return null;
         }
         return ilist;
     }

   public static string CreateHTMLFile(DataTable dt, string semester, string batchid, string Address, string SchoolName, string standard, string division, string FileName, string batchcode)
   {
       Int32 i = 0;
       OperationClass operation = new OperationClass();
       string datep = "";
       try
       {

           string dataLogo = "";
           string GetRemarks = "";

           DataTable DTRemakrs = new DataTable();
           string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
           //using (FileStream fs = new FileStream(path, FileMode.Open))
           //{
           //    byte[] byt = new byte[fs.Length];
           //    fs.Read(byt, 0, (int)fs.Length);
           //    dataLogo = HexEncoding.ToString(byt);

           //}

           datep = System.DateTime.Today.ToString("dd-MM-yyyy");

           if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
               Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
           FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + datep + ".html"));
           if (ff.Exists)
               ff.Delete();
           string nextstd = string.Format(@"select distinct roman_keyword from  tblclassmaster
            where acadmic_year={0} and batchCode='{1}' and class_name=ltrim(rtrim('{2}'))",
           Convert.ToInt32(HttpContext.Current.Session["Year"]), batchid, standard);
           string clas_roman = operation.ExecuteScalar4Command(nextstd);
           string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
           string name = operation.ExecuteScalar4Command(schoolName);
           string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
           string address = operation.ExecuteScalar4Command(schoolAddress);
           StringBuilder sb = new StringBuilder();
           DataTable dtGetWorkingDay = new DataTable();

           DataView dvV = new DataView(dt);
           DataTable dtfiler = dvV.ToTable(true, "student_code", "name", "GRNumber");




           for (int y = 0; y < dtfiler.Rows.Count; y++)
           {
               DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
               DataTable dtnew = dvdetails.ToTable();
               sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
               sb.Append("<head>");
               sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
               sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
               sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
               sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
               sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
               sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
               sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
               sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
               sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
               sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
               sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
               sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
               sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
               sb.Append(" .zerorightborder  { border:solid 1px; }");
               sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
               sb.Append("</style>");
               sb.Append("</head>");
               sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
               sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;' class='righttopborder leftborder'>");
               //sb.Append("<tr>");
               //sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
               //sb.Append("<img style='width:155px;height:93px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Tulip.png")) + "\"/></td>");
               //sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;color:#17365D'><b>Smt.Shyampatidevi Mishra Educational Trust's&nbsp;&nbsp;&nbsp;</b></td>");
               //sb.Append("</tr>");

               sb.Append("<tr>");
               sb.Append("<td rowspan='5' style='text-align:left; width:18%;' >");
               sb.Append("<img style='width:78px;height:80px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
               sb.Append("<td style='font-family:Times New Roman; font-size:14pt; text-align:center;  padding-right: 53px;color:#17365D'><b>&nbsp;&nbsp;&nbsp;</b></td>");
               sb.Append("</tr>");

               sb.Append("<tr><td style='font-family:Cooper Black; font-size:25pt; text-align:left;   padding-left: 120px;'><b>" + name + "</b></td></tr>");
               sb.Append("<tr><td style='font-family:Times New Roman;font-size:13pt; padding-left: 110px;text-align:left; color:#17365D;'><b>" + address + "</b> </td></tr>");
               string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["student_code"], dt.Rows[0]["Name"], dt.Rows[0]["GRNumber"]);
               sb.Append("<td align='left'><img style='width:85px;height:78px;margin-left: 746px;margin-top: -86px;' src=\"" + moti + "\"/></td></tr></div>");
               //sb.Append("<tr><td style='font-family:Times New Roman; font-size:11pt; text-align:left;color:#17365D'><b>Email:-irisinternationalschool2014@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.: "+ "शिउसं/माध्य-४/स्वयंअशाळा/१४-१५/८४६६-९०२९. दि.२७/०३/२०१४ " +"</b></td></tr>");
               sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'><b></b></td></tr>");
               sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''><b></td></tr>");


               #region remarks

               GetRemarks = string.Format(@"select specialprogress,interesthobbies,improvement from tblStudentsRemarksDetailsForResult where acadmic_year={0} and
studentcode='{1}'  and semester='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtnew.Rows[0]["Student_code"]), semester);
               DTRemakrs = operation.GetTable4Command(GetRemarks);

               #endregion remarks


               sb.Append("</table>");

               sb.Append("<table style='width:100%;border: 1px solid;'>");
               sb.Append("<tr>");

               string nameeee = "";
               if (semester == "1")
               {
                   //sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   //=-=nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION</b>";
                   sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST TERM EXAMINATION</b>)");
                   sb.Append("</td>");
                   //sb.Append("PROGRESS REPORT FOR THE FIRST SEMESTER EXAMINATION");
                   //-==  sb.Append("</td>");
               }
               else if (semester == "3")
               {
                   //-==-  sb.Append("<center><font size='4 px'; family='calibri'>");
                   sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   //-=-nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION</b>";
                   sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE FIRST UNIT EXAMINATION</b>");
                   sb.Append("</td>");
                   //sb.Append("PROGRESS REPORT FOR THE FIRST UNIT TEST EXAMINATION");
                   //-==-=  sb.Append("</font></center>");
               }
               else if (semester == "4")
               {
                   //-=-=-  sb.Append("<center><font size='4 px'; family='calibri'>");
                   sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   //-=-= nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION</b>";
                   sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND UNIT  EXAMINATION</b>");
                   sb.Append("</td>");
                   //sb.Append("PROGRESS REPORT FOR THE SECOND UNIT TEST EXAMINATION");
                   //=--=  sb.Append("</font></center>");
               }

               else if (semester == "2")
               {
                   //-=--sb.Append("<center><font size='4 px'; family='calibri'>");
                   sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   //-== nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                   sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND TERM EXAMINATION</b>");
                   sb.Append("</td>");
                   // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                   //=-=-  sb.Append("</font></center>");
               }
               else
               {
                   //-== sb.Append("<center><font size='4 px'; family='calibri'>");
                   sb.Append(" <td style='margin-top:-1px;text-align:center;font-size:4px;' colspan='3'>");
                   //-=-=-nameeee = "<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION</b>";
                   sb.Append("<b style='font-size: 17px;font-family: initial;'>PROGRESS REPORT FOR THE SECOND TERM EXAMINATION</b>");
                   sb.Append("</td>");
                   // sb.Append("PROGRESS REPORT FOR THE SECOND SEMESTER EXAMINATION");
                   //-=-= sb.Append("</font></center>");
               }

               sb.Append("</tr>");
               sb.Append("</table>");
               //=--=- sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "<br /><b>" + nameeee + "</b></td></tr>");
               //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
               // sb.Append("<br/>");
               //-=-sb.Append("</table>");

               sb.Append("<div>");
               sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='rightborder leftborder'>");
               sb.Append("<tr>");
               sb.Append("<td style=' width:5%' class='rightborder leftborder'><b>STD.</b></td>");
               sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
               sb.Append("<td style=' width:7%' class='rightborder'><b>ROLL NO.</b></td>");
               sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
               //sb.Append("<td style=' width:7%' class='rightborder' ><b>STUDENT CODE</b></td>");
               sb.Append("<td style=' width:7%' class='rightborder' ><b>UID</b></td>");

               sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
               sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
               sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
               sb.Append("<td style=' width:12%' class='rightborder'><b>DATE OF BIRTH</b></td>");
               sb.Append("</tr>");
               sb.Append("<tr>");
               sb.Append("<td style=' width:5%' class='righttopborder leftborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"] == DBNull.Value ? "" : dtnew.Rows[0]["GRNumber"] == "" ? "0" : dtnew.Rows[0]["GRnumber"]).ToUpper() + "</td>");
               // sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["UID"] == DBNull.Value ? "" : dtnew.Rows[0]["UID"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
               sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
               sb.Append("<td style=' width:12%' class='topborder rightborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
               sb.Append("</tr>");
               sb.Append("</table>");
               sb.Append("</div>");
               //sb.Append("<br/>");
               //sb.Append("<div style='margin-top:3px;' >");

               sb.Append("<div>");
               sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
               sb.Append("<tr style='background-color: #D3D3D3;'>");

               //======= 1st Unit Test -==========
               if (semester == "3" || semester == "4")
               {
                   sb.Append("</tr>");
                   sb.Append("</table>");
                   sb.Append("</div>");
                   // sb.Append("<br/>");
                   //----sb.Append("<div style='margin-top:10px;' >");
                   sb.Append("<div>");
                   sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='leftborder rightborder'>");
                   sb.Append("  <tr  style='background-color: #D3D3D3;'>");
                   sb.Append("  <td rowspan='2' style='width:20%;padding-bottom: 38px;'>   <b>       SUBJECT</b>       </td>");
                   sb.Append("  <td colspan='6' style='width:10%' class='leftborder'>  <b>      FORMATIVE <br/>EVALUATION</b></td>");
                   //sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         SUMMATIVE<br/> EVALUATION </b>       </td>");
                   //sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         TOTAL               </b>       </td>");
                   sb.Append("<td colspan='1' rowspan='2'  style='width:40%;padding-bottom: 0px; font-size: 16px;' class='leftborder' > <b>  DESCRIPTIVE REMARKS  </b>      </td>");
                   sb.Append("<td colspan='3' style='width:29%' class='leftborder'>    <b>         ATTENDANCE     </b>   </td>");
                   sb.Append("</tr>");
                   sb.Append("<tr  style='background-color: #D3D3D3;'>");
                   sb.Append("<td colspan='3' class='signborder' style='font-size:10.0pt'>     <b>     OUT OF   </b>    </td>");
                   sb.Append("<td colspan='3' class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                   //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       OUT OF  </b>     </td>");
                   //sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       GRADE  </b>      </td>");
                   //sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF  </b>     </td>");
                   //sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                   sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt'>   <b>       MONTH    </b>    </td>");
                   sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt'>   <b>       WORKING DAYS   </b>    </td>");
                   sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt'>  <b>        PRESENT DAYS   </b>   </td>");
               }
               //========= 1st Unit Test End ===============

               //===== 1st Semester -==========
               else
               {
                   //sb.Append("<td style=' width:5%' class='rightborder'><b>STD.</b></td>");
                   //sb.Append("<td style=' width:5%' class='rightborder'><b>DIV.</b></td>");
                   //sb.Append("<td style=' width:7%'  class='rightborder'><b>ROLL NO.</b></td>");
                   //sb.Append("<td style=' width:8%' class='rightborder' ><b>G.R. NO.</b></td>");
                   //sb.Append("<td style=' width:7%' class='rightborder' ><b>UID NO.</b></td>");
                   //// sb.Append("<td style=' width:7%' class='rightborder' ><b>CODE</b></td>");

                   //sb.Append("<td style=' width:25%' class='rightborder'><b>STUDENT'S NAME</b></td>");
                   //sb.Append("<td style=' width:13%' class='rightborder'><b>ACADEMIC YEAR</b></td>");
                   //sb.Append("<td style=' width:13%' class='rightborder'><b>SECTION</b></td>");
                   //sb.Append("<td style=' width:12%;text-align: center;'><b>BIRTH DATE</b></td>");
                   ////sb.Append("<td style=' width:12%'><b>D.O.B</b></td>");
                   //sb.Append("</tr>");
                   //sb.Append("<tr>");
                   //sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:5%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["RN"]).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:8%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GRNumber"]).ToUpper() + "</td>");
                   //// sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");

                   //sb.Append("<td style=' width:7%' class='righttopborder'>" + Convert.ToString(Uid) + "</td>");
                   //sb.Append("<td style=' width:25%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["acadmicyear"]).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:13%' class='righttopborder'>" + Convert.ToString(batchcode).ToUpper() + "</td>");
                   //sb.Append("<td style=' width:12%' class='topborder'>" + Convert.ToString(dtnew.Rows[0]["BirthDate"]) + "</td>");
                   sb.Append("</tr>");
                   sb.Append("</table>");
                   // sb.Append("</div>");
                   // sb.Append("<br/>");
                   //----sb.Append("<div style='margin-top:10px;' >");
                   //  sb.Append("<div>");
                   sb.Append("<table cellSpacing='0'cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' class='rightborder leftborder'>");
                   sb.Append("  <tr  style='background-color: #D3D3D3;'>");
                   sb.Append("  <td rowspan='2' style='width:20%;padding-bottom: 38px;       text-align: center;   padding-bottom: 1px;'>   <b>       SUBJECT</b>       </td>");
                   sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>      FORMATIVE <br/>EVALUATION</b></td>");
                   sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         SUMMATIVE<br/> EVALUATION </b>       </td>");
                   sb.Append("  <td colspan='2' style='width:10%' class='leftborder'>  <b>         TOTAL               </b>       </td>");
                   sb.Append("<td colspan='1' rowspan='2'  style='width:40%;padding-bottom: 0px; font-size: 16px;' class='leftborder' > <b>  DESCRIPTIVE REMARKS  </b>      </td>");
                   sb.Append("<td colspan='3' style='width:29%' class='leftborder'>    <b>         ATTENDANCE     </b>   </td>");
                   sb.Append("</tr>");
                   sb.Append("<tr  style='background-color: #D3D3D3;'>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF   </b>    </td>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       OUT OF  </b>     </td>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>   <b>       GRADE  </b>      </td>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>     <b>     OUT OF  </b>     </td>");
                   sb.Append("<td class='signborder' style='font-size:10.0pt'>    <b>      GRADE   </b>     </td>");
                   sb.Append("<td class='signborder' style='width:6%;font-size:10.0pt'>   <b>       MONTH    </b>    </td>");
                   sb.Append("<td class='signborder' style='width:10%;font-size:10.0pt'>   <b>       WORKING DAYS   </b>    </td>");
                   sb.Append("<td class='signborder' style='width:8%;font-size:10.0pt'>  <b>        PRESENT DAYS   </b>   </td>");
               }
               sb.Append("</tr>");
               string sql = string.Format(@"select distinct CAST (subjectcode AS varchar) subjectcode,title from tblcoursemaster where 
semester={0} and batchCode='{1}' and class_Name='{2}' and acadmic_year={3} order by CAST (subjectcode AS varchar) ", semester, batchid, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
               DataTable dtsubject = operation.GetTable4Command(sql);
               Int32 count = Convert.ToInt32(dtsubject.Rows.Count);
               DataView dvsubject = new DataView(dtsubject);
               Int32 totaldays = 0; Int32 TotalAttendence = 0;
               decimal totalsub = 0, totalstudentmarks = 0, totalgrandstudentmarks = 0, totalsummative = 0, totalstudentmarkssummative = 0, totalgrandsubmarks = 0, totalstudentoutof = 0, totalstudentobt = 0;
               string days = "";
               dtsubject = dvsubject.ToTable(true, "subjectcode", "title");

               //======= 1st & 2nd Unit Test -==========
               if (semester == "3" || semester == "4")
               {
                   DataTable dtsubwisemew = new DataTable();
                   DataView dvsubjectwise = new DataView();
                   for (var w = 0; w < 13; w++)
                   {
                       if (dtsubject.Rows.Count > w)
                       {
                           dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                           dtsubwisemew = dvsubjectwise.ToTable();
                       }


                       if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                       {
                           for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                           {
                               sb.Append("<tr>");
                               decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

                               femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDO"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OW"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PE"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["AC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["AC"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PRO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRO"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["TOB"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOB"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["HCW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCW"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OTH"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTH"])
                               ));
                               //semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THE"]) +
                               //Convert.ToDecimal(dtsubwisemew.Rows[z]["OP"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OP"]) +
                               // Convert.ToDecimal(dtsubwisemew.Rows[z]["oral"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oral"])
                               //));
                               femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"])
                               ));
                               //semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"]) +
                               //Convert.ToDecimal(dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"]) +
                               // Convert.ToDecimal(dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"])
                               //));
                               //-==- fesetotalmarks = femarks + semarks;
                               //-=- fesetotalmaxmarks = femaxmarks + semaxmarks;
                               fesetotalmarks = femarks;
                               fesetotalmaxmarks = femaxmarks;

                               if (count > w)
                               {
                                   totalstudentoutof += femaxmarks;
                                   totalstudentobt += femarks;
                               }



                               for (i = 1; i < 10; i++)
                               {
                                   switch (i)
                                   {
                                       case 1:
                                           if (dtsubject.Rows.Count > w)
                                           {
                                               sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                           }
                                           else if (w == 12)
                                           {
                                               sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp; <b>GRAND TOTAL<b/> </td>");

                                           }
                                           else
                                               sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;</td>");
                                           break;
                                       case 2:
                                           if (dtsubject.Rows.Count > w)
                                           {
                                               if (femaxmarks == 0)
                                                   sb.Append("<td colspan='3' class='signborder'>-</td>");
                                               else
                                                   sb.Append("<td colspan='3' class='signborder'>" + Convert.ToString(femaxmarks / 2) + "</td>");
                                           }
                                           else if (w == 12)
                                           {
                                               sb.Append("<td colspan='3' class='signborder'><b>" + Convert.ToString(totalstudentoutof / 2) + "</b></td>");
                                           }
                                           else
                                               sb.Append("<td colspan='3' class='signborder'></td>");
                                           break;
                                       case 3:
                                           string moti1 = Getgradeandpoints(totalstudentobt, totalstudentoutof / 2, 0);
                                           if (dtsubject.Rows.Count > w)
                                           {
                                               if (femaxmarks == 0)
                                                   sb.Append("<td colspan='3' class='signborder'>-</td>");
                                               else
                                               {
                                                   string fegrade = Getgradeandpoints(femarks, femaxmarks / 2, 0);
                                                   sb.Append("<td colspan='3' class='signborder'>" + Convert.ToString(fegrade) + "</td>");
                                               }
                                           }
                                           else if (w == 12)
                                           {
                                               sb.Append("<td  colspan='3' class='signborder'><b>" + Convert.ToString(moti1) + "</b></td>");
                                           }
                                           else
                                               sb.Append("<td colspan='3' class='signborder'></td>");
                                           break;
                                       //case 4:
                                       //    if (semaxmarks == 0)
                                       //        sb.Append("<td class='signborder'>-</td>");
                                       //    else
                                       //        sb.Append("<td class='signborder'>" + Convert.ToString(semaxmarks) + "</td>");
                                       //    break;
                                       //case 5:
                                       //    if (semaxmarks == 0)
                                       //        sb.Append("<td class='signborder'>-</td>");
                                       //    else
                                       //    {
                                       //        string segrade = Getgradeandpoints(semarks, semaxmarks, 0);
                                       //        sb.Append("<td class='signborder'>" + Convert.ToString(segrade) + "</td>");

                                       //    }
                                       //    break;
                                       //case 6:
                                       //    sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
                                       //    break;
                                       //case 7:
                                       //    string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                       //    sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                       //    break;



                                       case 4:
                                           if (w == 0)
                                           {
                                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                                           }
                                           else if (w == 4)
                                           {
                                               sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                                           }
                                           else if (w == 8)
                                           {
                                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                                           }
                                           else if (w == 1)
                                           {
                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else if (w == 9)
                                           {


                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else if (w == 5)
                                           {


                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else
                                               sb.Append("<td class='leftborder'>&nbsp;</td>");
                                           break;
                                       case 5:
                                           string totalpresent = "";
                                           string attendance = "";
                                           #region
                                           if (semester == "4" || semester == "3")
                                           {
                                               if (semester == "3")
                                               {
                                                   if (w == 0)
                                                   {
                                                       sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }


                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {
                                                           // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                           //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                           sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 1)
                                                   {
                                                       sb.Append("<td class='signborder'>JUL</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {

                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 2)
                                                   {
                                                       sb.Append("<td class='signborder'>AUG</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 3 || w == 4 || w == 8)
                                                   {
                                                       sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                       sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                       sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                   }
                                                   else if (w == 12)
                                                   {
                                                       totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                       sb.Append("<td class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                       sb.Append("<td  style='width:5%;' class='signborder'>" + Convert.ToString(attendance) + "</td>");

                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                       sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                       sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                                   }

                                               }
                                               else if (semester == "4")
                                               {
                                                   if (w == 0)
                                                   {
                                                       sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }


                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {
                                                           // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                           //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                           sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 1)
                                                   {
                                                       sb.Append("<td class='signborder'>JUL</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {

                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 2)
                                                   {
                                                       sb.Append("<td class='signborder'>AUG</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 3)
                                                   {
                                                       sb.Append("<td class='signborder'>SEP</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                           //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {
                                                           //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
                                                           //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                           sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 4)
                                                   {
                                                       sb.Append("<td class='signborder'>OCT</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 5)
                                                   {
                                                       sb.Append("<td class='signborder'>NOV</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='11' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 6)
                                                   {
                                                       sb.Append("<td class='signborder'>DEC</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='12' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 7)
                                                   {
                                                       sb.Append("<td class='signborder'>JAN</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='1' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 8)
                                                   {
                                                       sb.Append("<td class='signborder'>FEB</td>");
                                                       string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                       if (attendance_type != "10")
                                                       {
                                                           //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                           totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='2' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       }
                                                       else
                                                       {
                                                           totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                       }

                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       if (attendance == "" || attendance == null)
                                                       {
                                                           attendance = "0";
                                                       }

                                                       string sql1 = "";
                                                       if (attendance_type != "10")
                                                       {

                                                           sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       else
                                                       {
                                                           sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                       }
                                                       days = operation.ExecuteScalar4Command(sql1);
                                                       if (days == "" || days == null)
                                                       {
                                                           days = "0";
                                                       }
                                                       totaldays = totaldays + (Convert.ToInt32(days));
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                       if (attendance.ToString().Length == 1)
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                       else
                                                       {
                                                           sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                       }
                                                   }
                                                   else if (w == 12)
                                                   {
                                                       totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                                       sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                                       sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td class='signborder'></td>");
                                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                                   }
                                               }
                                               //-=- else if (w == 6)
                                               else if (w == 9)
                                               {
                                                   totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                                   sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                               }
                                               else if (w == 7)
                                               {
                                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                   sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                               }
                                               else if (w == 8)
                                               {
                                                   // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                   sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                               }
                                               //=-=else if (w == 9)
                                               //=-=-{
                                               //   -=- sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                               //=-=-}
                                               else
                                               {
                                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                               }
                                           }
                                           #endregion
                                           #region
                                           else if (semester == "2" || semester == "4")
                                           {
                                               if (w == 0)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               else if (w == 1)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               else if (w == 2)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               else if (w == 3)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               else if (w == 4)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               else if (w == 5)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               }
                                               //else if (w == 6)
                                               else if (w == 9)
                                               {
                                                   totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where dracadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   sb.Append("<td style='width:5%;' class='signborder'>TOTAL</td>");
                                                   sb.Append("<td class='lefttopborder'>" + Convert.ToString(attendance) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='lefttopborder'>" + Convert.ToString(totaldays) + "</td>");
                                               }
                                               else if (w == 7)
                                               {
                                                   // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                   //=-= sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                                   sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                               }
                                               else if (w == 8)
                                               {
                                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                   //=-=- sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                                   sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                                               }
                                               else if (w == 9)
                                               {
                                                   sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>-</td>");
                                               }
                                           }
                                           #endregion
                                           break;
                                   }//switch
                               }//for i
                               sb.Append("</tr>");
                           }//for z
                       }//dvsubjecf
                       else
                       {
                           sb.Append("<tr>");
                           if (w < dtsubject.Rows.Count)
                           {
                               sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
                           }
                           else
                           {
                               sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;</td>");
                           }


                           sb.Append("<td colspan='3' class='signborder'></td>");
                           sb.Append("<td colspan='3' class='signborder'></td>");
                           //sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                           //sb.Append("<td class='signborder'>-</td>"); sb.Append("<td class='signborder'>-</td>");
                           if (w == 0)
                           {
                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");

                           }
                           else if (w == 4)
                           {
                               sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                           }
                           else if (w == 5)
                           {

                               if (DTRemakrs.Rows.Count > 0)
                               {
                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                               }
                               else
                               {
                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                               }
                           }
                           else if (w == 8)
                           {
                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                           }
                           else if (w == 9)
                           {

                               if (DTRemakrs.Rows.Count > 0)
                               {
                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
                               }
                               else
                               {
                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                               }
                           }
                           else
                               sb.Append("<td class='signborder'>&nbsp;</td>");
                           string totalpresent = "";
                           string attendance = "";
                           if (semester == "4" || semester == "3")
                           {
                               if (w == 0)
                               {
                                   sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='June' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 1)
                               {
                                   sb.Append("<td class='signborder'>JUL</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='July' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 2)
                               {
                                   sb.Append("<td class='signborder'>AUG</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='August' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 3)
                               {
                                   sb.Append("<td class='signborder'>SEP</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='September' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 4)
                               {
                                   sb.Append("<td class='signborder'>OCT</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='October' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 5)
                               {
                                   if (semester == "4")
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                       totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                       string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       days = operation.ExecuteScalar4Command(sql1);
                                       totaldays = totaldays + (Convert.ToInt32(days));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                   }
                               }
                               else if (w == 6)
                               {
                                   if (semester == "4")
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'>DEC</td>");
                                       totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                       string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       days = operation.ExecuteScalar4Command(sql1);
                                       totaldays = totaldays + (Convert.ToInt32(days));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                   }
                               }
                               else if (w == 7)
                               {
                                   if (semester == "4")
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'>JAN</td>");
                                       totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                       string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       days = operation.ExecuteScalar4Command(sql1);
                                       totaldays = totaldays + (Convert.ToInt32(days));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                   }
                               }
                               else if (w == 8)
                               {
                                   if (semester == "4")
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'>FEB</td>");
                                       totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       TotalAttendence = TotalAttendence + (Convert.ToInt32(attendance));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                       string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and  attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present !='A' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       days = operation.ExecuteScalar4Command(sql1);
                                       totaldays = totaldays + (Convert.ToInt32(days));
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%; ' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                       sb.Append("<td style='width:5%;' class='signborder'></td>");
                                   }
                               }

                           //else if (w == 6)

                               else if (w == 12)
                               {
                                   if (semester == "3")
                                   {
                                       totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}
and attendencemonth in ('June', 'July','August') and day_status=1 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                       sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                   }
                                   if (semester == "4")
                                   {
                                       totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}
and attendencemonth in ('June', 'July','August','September', 'October','November','December', 'January','February') and day_status=1 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       attendance = operation.ExecuteScalar4Command(totalpresent);
                                       sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                       sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                   }
                               }
                               //else if (w == 7)
                               //{
                               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                               //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                               //}
                               //else if (w == 8)
                               //{
                               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                               //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                               //}
                               //else if (w == 9)
                               //{
                               //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                               //}
                               else
                               {
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                               }
                           }
                           else if (semester == "3" || semester == "4")
                           {

                               if (w == 0)
                               {
                                   sb.Append("<td style='width:5%;' class='signborder'>NOV</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='November' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 1)
                               {
                                   sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='December' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 2)
                               {
                                   sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='January' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 3)
                               {
                                   sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='February' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 4)
                               {
                                   sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='March' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               else if (w == 5)
                               {
                                   sb.Append("<td style='width:5%;' class='signborder'>APR</td>");
                                   totalpresent = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April'  and day_status=1 -- and present in ('p','u','a')
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   string sql1 = string.Format(@"select count(present) from tblstudentattendencedetails where attendencemonth='April' and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                               }
                               // else if (w == 6)
                               else if (w == 9)
                               {
                                   totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                   sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                               }
                               else if (w == 7)
                               {
                                   // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                   sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                   sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                               }
                               else if (w == 8)
                               {
                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                   sb.Append("<td style='width:6%;' class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:10%;' class='signborder'>&nbsp;</td>");
                                   sb.Append("<td  style='width:8%;'class='signborder'>&nbsp;</td>");
                               }
                               else if (w == 9)
                               {
                                   sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                               }
                               else
                               {
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                               }
                           }
                           sb.Append("</tr>");
                       }
                   }
               }
               else
               {

                   //for (var w = 0; w < dtsubject.Rows.Count; w++)
                   for (var w = 0; w < 13; w++)
                   {
                       DataTable dtsubwisemew = new DataTable();
                       if (dtsubject.Rows.Count > w)
                       {
                           DataView dvsubjectwise = new DataView(dtnew, "subjectcode='" + Convert.ToString(dtsubject.Rows[w][0]) + "'", "", DataViewRowState.CurrentRows);

                           dtsubwisemew = dvsubjectwise.ToTable();
                       }
                       if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                       {
                           for (var z = 0; z < dtsubwisemew.Rows.Count; z++)
                           {
                               sb.Append("<tr>");

                               decimal femarks = 0, semarks = 0, femaxmarks = 0, semaxmarks = 0, fesetotalmarks = 0, fesetotalmaxmarks = 0;

                               femarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDO"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OW"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PE"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["AC"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["AC"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["AC"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PRO"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PRO"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PRO"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["TOB"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOB"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOB"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["HCW"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCW"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCW"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OTH"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTH"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTH"])
                               ));
                               semarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THE"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THE"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THE"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OP"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OP"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OP"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["oral"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oral"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oral"])
                               ));
                               femaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["DDOMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OWMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PEMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["ACMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["PROMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["TOBMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["HCWMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OTHMaxMarks"])
                               ));
                               semaxmarks = (Convert.ToDecimal(Convert.ToDecimal(dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["THEMaxMarks"]) +
                               Convert.ToDecimal(dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["OPMaxMarks"]) +
                                Convert.ToDecimal(dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "-" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString() == "null" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"].ToString().ToUpper() == "NAA" ? "0" : dtsubwisemew.Rows[z]["oralMaxmarks"])
                               ));
                               fesetotalmarks = femarks + semarks;
                               fesetotalmaxmarks = femaxmarks + semaxmarks;

                               for (i = 1; i < 11; i++)
                               {
                                   switch (i)
                                   {
                                       case 1:
                                           sb.Append("<td style='text-align:left; ' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubwisemew.Rows[z]["subjecttitle"]) + "</td>");
                                           break;
                                       case 2:
                                           if (femaxmarks == 0)
                                               sb.Append("<td class='signborder'></td>");
                                           else
                                           {
                                               sb.Append("<td class='signborder'>" + Convert.ToString(femaxmarks) + "</td>");
                                               totalsub += femaxmarks;
                                           }
                                           break;
                                       case 3:
                                           if (femaxmarks == 0)
                                               sb.Append("<td class='signborder'></td>");
                                           else
                                           {
                                               string fegrade = Getgradeandpoints(femarks, femaxmarks, 0);
                                               sb.Append("<td class='signborder'>" + Convert.ToString(fegrade) + "</td>");
                                               totalstudentmarks += femarks;
                                           }
                                           break;
                                       case 4:
                                           if (semaxmarks == 0)
                                               sb.Append("<td class='signborder'></td>");
                                           else
                                           {
                                               sb.Append("<td class='signborder'>" + Convert.ToString(semaxmarks) + "</td>");
                                               totalsummative += semaxmarks;
                                           }
                                           break;
                                       case 5:
                                           if (semaxmarks == 0)
                                               sb.Append("<td class='signborder'></td>");
                                           else
                                           {
                                               string segrade = Getgradeandpoints(semarks, semaxmarks, 0);
                                               sb.Append("<td class='signborder'>" + Convert.ToString(segrade) + "</td>");
                                               totalstudentmarkssummative += semarks;

                                           }
                                           break;
                                       case 6:
                                           {
                                               sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalmaxmarks) + "</td>");
                                               totalgrandsubmarks += fesetotalmaxmarks;
                                           }
                                           break;
                                       case 7:
                                           {
                                               string fesetotalgrade = Getgradeandpoints(fesetotalmarks, fesetotalmaxmarks, 0);
                                               sb.Append("<td class='signborder'>" + Convert.ToString(fesetotalgrade) + "</td>");
                                               totalgrandstudentmarks += fesetotalmarks;
                                           }
                                           break;
                                       case 8:
                                           if (w == 0)
                                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                                           else if (w == 4)
                                               sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                                           else if (w == 8)
                                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                                           else if (w == 1)
                                           {
                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder' >" + Convert.ToString(DTRemakrs.Rows[0]["specialprogress"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else if (w == 5)
                                           {
                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else if (w == 9)
                                           {
                                               if (DTRemakrs.Rows.Count > 0)
                                               {
                                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"]) + "</td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                                               }
                                           }
                                           else
                                           {
                                               sb.Append("<td class='leftborder'>&nbsp;</td>");
                                           }
                                           break;
                                       case 9:
                                           string totalpresent = "";
                                           string attendance = "";
                                           #region
                                           if (semester == "1" || semester == "3")
                                           {
                                               if (w == 0)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               else if (w == 1)
                                               {
                                                   sb.Append("<td class='signborder'>JUL</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       //totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               else if (w == 2)
                                               {
                                                   sb.Append("<td class='signborder'>AUG</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       // totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }

                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }

                                                   if (attendance_type != "10")
                                                   {
                                                       //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               else if (w == 3)
                                               {
                                                   sb.Append("<td class='signborder'>SEP</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               else if (w == 4)
                                               {
                                                   sb.Append("<td class='signborder'>OCT</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       // totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }

                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               //                                                else if (w == 5)
                                               //                                                {
                                               //                                                    sb.Append("<td class='signborder'>NOV</td>");
                                               //                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                               //                                                    if (attendance_type != "10")
                                               //                                                    {
                                               //                                                        totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

//                                                    }
                                               //                                                    else
                                               //                                                    {
                                               //                                                        totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                               //                                                    }

//                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                               //                                                    if (attendance == "")
                                               //                                                    {
                                               //                                                        attendance = "0";
                                               //                                                    }

//                                                    string sql1 = "";
                                               //                                                    if (attendance_type != "10")
                                               //                                                    {
                                               //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' -- and present in ('p','u','a')  
                                               //and day_status=1 and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//                                                    }
                                               //                                                    else
                                               //                                                    {
                                               //                                                        sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                               //                                                    }
                                               //                                                    days = operation.ExecuteScalar4Command(sql1);
                                               //                                                    totaldays = totaldays + (Convert.ToInt32(days));
                                               //                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                               //                                                    if (attendance.ToString().Length == 1)
                                               //                                                    {
                                               //                                                        sb.Append("<td style='width:5%;' class='signborder'>0" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               //                                                    }
                                               //                                                    else
                                               //                                                    {
                                               //                                                        sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               //                                                    }
                                               //                                                }
                                               //else if (w == 6)
                                               //else if (w == 11)
                                               //{
                                               //                                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                               //                                                    if (attendance_type != "10")
                                               //                                                    {
                                               //                                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                               //                                                    }
                                               //                                                    else
                                               //                                                    {
                                               //                                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
                                               //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

//                                                    }
                                               //                                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                                               //                                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

//                                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                               //                                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

                                               //}
                                               else if (w == 7)
                                               {
                                                   //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                                   //=-= sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                                                   sb.Append("<td style='width:6%;' class='signborder'></td>");
                                                   sb.Append("<td style='width:10%;' class='signborder'></td>");
                                                   sb.Append("<td  style='width:8%;'class='signborder'></td>");
                                               }
                                               else if (w == 8)
                                               {
                                                   // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                                   //=-=-sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
                                                   sb.Append("<td style='width:6%;' class='signborder'></td>");
                                                   sb.Append("<td style='width:10%;' class='signborder'></td>");
                                                   sb.Append("<td  style='width:8%;'class='signborder'></td>");
                                               }
                                               else if (w == 9)
                                               {
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                               }
                                               else if (w == 10)
                                               {
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                                   sb.Append("<td class='signborder' colspan='1'></td>");
                                               }
                                               else
                                               {
                                                   sb.Append("<td class='signborder'></td>");
                                                   sb.Append("<td class='signborder'></td>");
                                                   sb.Append("<td  class='signborder'></td>");
                                               }
                                           }
                                           #endregion
                                           #region
                                           else if (semester == "2" || semester == "4")
                                           {
                                               if (w == 0)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "" || attendance == null)
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   {
                                                       days = "0";
                                                   }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   if (attendance.ToString().Length == 1)
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                                   else
                                                   {
                                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                                   }
                                               }
                                               else if (w == 1)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>JUL</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='July' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='July' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select JUL from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 2)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>AUG</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='August' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='August' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select AUG from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 3)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>SEP</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select SEP from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 4)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>OCT</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='October' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select OCT from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 5)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 6)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>DEC</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='December' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='December' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 7)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>JAN</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='January' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='January' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 8)
                                               {
                                                   sb.Append("<td style='width:5%;' class='signborder'>FEB</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='February' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));


                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='February' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 9)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='March' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }


                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {
                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='March' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 10)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='April' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {

                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='April' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               //else if (w == 6)
                                               else if (w == 11)
                                               {
                                                   sb.Append("<td style='width:5%; ' class='signborder'>MAY</td>");
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='May' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }

                                                   string sql1 = "";
                                                   if (attendance_type != "10")
                                                   {

                                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='May' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                                   }
                                                   else
                                                   {
                                                       sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                                   }
                                                   days = operation.ExecuteScalar4Command(sql1);
                                                   if (days == "" || days == null)
                                                   { days = "0"; }
                                                   totaldays = totaldays + (Convert.ToInt32(days));
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                               }
                                               else if (w == 12)
                                               {
                                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                                   if (attendance_type != "10")
                                                   {
                                                       totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails where day_status=1 and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                                   }
                                                   else
                                                   {
                                                       totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth in(11,12,1,2,3,4) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                                   }
                                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                                   if (attendance == "")
                                                   {
                                                       attendance = "0";
                                                   }
                                                   sb.Append("<td style='width:5%;' class='signborder'>TOTAL</td>");

                                                   sb.Append("<td style='width:5%;' class='lefttopborder'>" + Convert.ToString(totaldays) + "</td>");
                                                   sb.Append("<td class='lefttopborder'>" + Convert.ToString(attendance) + "</td>");

                                               }
                                               //else if (w == 7)
                                               //{
                                               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //}
                                               //else if (w == 8)
                                               //{
                                               //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //    sb.Append("<td colspan='1' class='signborder' >-</td>");
                                               //}
                                               //else if (w == 9)
                                               //{
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //}
                                               //else if (w == 10)
                                               //{
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //    sb.Append("<td class='signborder' colspan='1'>-</td>");
                                               //}

                                               else
                                               {
                                                   sb.Append("<td class='signborder'></td>");
                                                   sb.Append("<td class='signborder'></td>");
                                                   sb.Append("<td style='width:5%;' class='signborder'></td>");
                                               }
                                           }
                                           #endregion
                                           break;
                                   }//switch
                               }//for i
                               sb.Append("</tr>");
                           }//for z
                       }//dvsubjecf
                       else
                       {
                           sb.Append("<tr>");
                           if (dtsubject.Rows.Count > w)
                           {
                               sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;" + Convert.ToString(dtsubject.Rows[w][1]) + "</td>");
                           }
                           else
                           {
                               if (w == 12)
                               {
                                   sb.Append("<td style='text-align:left' class='startborder'>&nbsp;&nbsp;<b>GRAND TOTAL</b></td>");
                               }
                               else
                               {
                                   sb.Append("<td class='startborder'></td>");
                               }

                           }
                           //else {
                           //    sb.Append("<td class='startboder'>-</td>");
                           //}
                           if (w == 12)
                           {
                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalsub) + "</b></td>");
                               //  sb.Append("<td class='signborder'>" + Convert.ToString(totalstudentmarks) + "</td>");
                               string totalfegrade = Getgradeandpoints(totalstudentmarks, totalsub, 0);
                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade) + "</b></td>");

                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalsummative) + "</b></td>");
                               //  sb.Append("<td class='signborder'>" + Convert.ToString(totalstudentmarkssummative) + "</td>");
                               string totalfegrade1 = Getgradeandpoints(totalstudentmarkssummative, totalsummative, 0);

                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade1) + "</b></td>");

                               string totalfegrade2 = Getgradeandpoints(totalgrandstudentmarks, totalgrandsubmarks, 0);
                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalgrandsubmarks) + "</b></td>");
                               // sb.Append("<td class='signborder'>" + Convert.ToString(totalgrandstudentmarks) + "</td>");

                               sb.Append("<td class='signborder'><b>" + Convert.ToString(totalfegrade2) + "</b></td>");
                           }
                           else
                           {
                               sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                               sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                               sb.Append("<td class='signborder'></td>"); sb.Append("<td class='signborder'></td>");
                           }

                           //   if (w == 10 || w == 11 || w == 12)
                           //if (dtsubject.Rows.Count <= 10)
                           //{
                           //    if (w == 10 || w == 11 || w == 12||w == 8||w==9)
                           //        sb.Append("<td class='signborder'>-</td>");
                           //}
                           if (dtsubject.Rows.Count == 11)
                           {
                               if (w == 11 || w == 12)
                                   sb.Append("<td class='signborder'></td>");
                           }
                           if (dtsubject.Rows.Count == 12)
                           {
                               if (w == 12)
                                   sb.Append("<td class='signborder'></td>");
                           }
                           if (w == 0)
                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>SPECIAL PROGRESS</b></td>");
                           else if (w == 4)
                               sb.Append("<td class='signborder'> <b style='    text-decoration: underline;'>INTEREST/HOBBIES </b></td>");
                           else if (w == 5)
                           {
                               if (DTRemakrs.Rows.Count > 0)
                               {
                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["interesthobbies"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["interesthobbies"]) + "</td>");
                               }
                               else
                               {
                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                               }
                           }
                           else if (w == 8)
                               sb.Append("<td class='signborder'><b style='    text-decoration: underline;'>IMPROVEMENT NEEDED</b></td>");
                           else if (w == 9)
                           {
                               if (DTRemakrs.Rows.Count > 0)
                               {
                                   sb.Append("<td class='leftborder'>" + Convert.ToString(DTRemakrs.Rows[0]["improvement"].ToString().ToUpper() == "SELECT" ? "" : DTRemakrs.Rows[0]["improvement"]) + "</td>");
                               }
                               else
                               {
                                   sb.Append("<td class='leftborder' >&emsp;</td>");
                               }
                           }
                           else
                               sb.Append("<td class='leftborder'>&nbsp;</td>");

                           string totalpresent = "";
                           string attendance = "";
                           if (semester == "1" || semester == "3")
                           {
                               if (w == 0)
                               {
                                   sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                   totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='6' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);

                                   string sql1 = string.Format(@"select Jun from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   { days = "0"; }
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }
                               else if (w == 1)
                               {
                                   sb.Append("<td class='signborder'>JUL</td>");
                                   totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='7'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);

                                   string sql1 = string.Format(@"select July from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   { days = "0"; }
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }
                               else if (w == 2)
                               {
                                   sb.Append("<td class='signborder'>AUG</td>");
                                   totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='8'
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   { attendance = "0"; }

                                   string sql1 = string.Format(@"select Aug from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   { days = "0"; }
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }
                               else if (w == 3)
                               {
                                   sb.Append("<td class='signborder'>SEP</td>");
                                   totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='9' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   { attendance = "0"; }

                                   string sql1 = string.Format(@"select Sep from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   { days = "0"; }
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }
                               else if (w == 4)
                               {
                                   sb.Append("<td class='signborder'>OCT</td>");
                                   totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where attendencemonth='10' 
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}' and studentcode={4}", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_Code"]);
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   { attendance = "0"; }

                                   string sql1 = string.Format(@"select Oct from tblWorkingDayMaster where  acadmic_year={0} and Class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   { days = "0"; }
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }
                               if (w == 5)
                               {
                                   sb.Append("<td style='width:5%; ' class='signborder'>NOV</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type == "9")
                                   {
                                       totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='November' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetailsMonthly where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type == "9")
                                   {
                                       sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='November' and day_status=1
and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   totaldays = totaldays + (Convert.ToInt32(days == "" ? "0" : days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                               }


                               // else if (w == 6)
                               else if (w == 11)
                               {
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails 
where  acadmic_year={0} and studentcode={1} and Present='P' and day_status=1  
and   AttendenceMonth in ('September','June','August','October','July')",
Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");

                                   //sb.Append("<td class='signborder'><b>TOTAL</b></td>");
                                   //sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                                   //sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

                                   /*sb.Append("<td class='signborder'></td>");
                                   sb.Append("<td style='width:5%;' class='signborder'></td>");
                                   sb.Append("<td class='signborder'></td>");*/

                               }


//                                else if (w == 12)
                               //                                {
                               //                                    string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                               //                                    if (attendance_type != "10")
                               //                                    {
                               //                                        totalpresent = string.Format(@"select count(present) Attendance from tblstudentattendencedetails 
                               //where  acadmic_year={0} and studentcode={1} and Present='P' and day_status=1  
                               //and   AttendenceMonth in ('June','July','August','September','October','November')",
                               // Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                               //                                    }
                               //                                    else
                               //                                    {
                               //                                        totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
                               //studentcode={1} and attendencemonth between 6 and 10 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

//                                    }
                               //                                    attendance = operation.ExecuteScalar4Command(totalpresent);
                               //                                    sb.Append("<td class='signborder'><b>TOTAL</b></td>");

//                                    sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(totaldays) + "</td>");
                               //                                    sb.Append("<td class='signborder'>" + Convert.ToString(attendance) + "</td>");

//                                }
                               else if (w == 12)
                               {
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1}  and AttendenceMonth in(6,7,8,9,10,11)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetailsMonthly where acadmic_year={0} and 
studentcode={1} and attendencemonth between 6 and 11 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   { attendance = "0"; }
                                   sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                   sb.Append("<td style='width:5%;' class='signborder'><b>" + Convert.ToString(totaldays) + "</b></td>");
                                   sb.Append("<td class='signborder'><b>" + Convert.ToString(attendance) + "</b></td>");
                               }




                             //else if (w == 7)
                               //{
                               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
                               //    sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
                               //}
                               //else if (w == 8)
                               //{
                               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
                               //    sb.Append("<td colspan='1' class='lefttopborder' style='text-align:right;'></td>");
                               //    sb.Append("<td colspan='1' class='lefttopborder' style='text-align:right;'></td>");
                               //    sb.Append("<td colspan='1' class='lefttopbottomborder' style='text-align:right;'></td>");
                               //}
                               //else if (w == 9)
                               //{
                               //    sb.Append("<td class='signborder' colspan='3'>&nbsp;</td>");
                               //}
                               //else if (w == 10 || w == 8 || w == 9 || w == 5 || w == 6 || w == 7||w == 11)
                               //{
                               //    sb.Append("<td class='signborder' colspan='1'></td>");
                               //    sb.Append("<td class='signborder' colspan='1'></td>");
                               //    sb.Append("<td class='signborder' colspan='1'></td>");
                               //}
                               else if (w != 2 && w != 3 && w != 4)
                               {
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td class='signborder'>&nbsp;</td>");
                                   sb.Append("<td style='width:5%;' class='signborder'>&nbsp;</td>");
                               }
                           }
                           else if (semester == "2" || semester == "4")
                           {

                               if (w == 0)
                               {
                                   sb.Append("<td style='width:5%; ' class='signborder'>JUN</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=6 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }


                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {
                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select jun from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>0" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 1)
                               {
                                   sb.Append("<td class='signborder'>JUL</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {

                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='7' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=7 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select july from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select July from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 2)
                               {
                                   sb.Append("<td class='signborder'>AUG</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='8' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=8 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select aug from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 3)
                               {
                                   sb.Append("<td class='signborder'>SEP</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='September' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=9 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       //  totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='9' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {
                                       //                                                        sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='September' and day_status=1
                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select sep from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 4)
                               {
                                   sb.Append("<td class='signborder'>OCT</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='10' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=10 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select oct from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 5)
                               {
                                   sb.Append("<td class='signborder'>NOV</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='11' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=11 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select nov from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 6)
                               {
                                   sb.Append("<td class='signborder'>DEC</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='12' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=12 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select dec from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 7)
                               {
                                   sb.Append("<td class='signborder'>JAN</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='1' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=1 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select jan from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }
                               else if (w == 8)
                               {
                                   sb.Append("<td class='signborder'>FEB</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       //  totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='October' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='2' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=2 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }

                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }

                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {

                                       sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select feb from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                               }


                               else if (w == 9)
                               {

                                   sb.Append("<td style='width:5%; ' class='signborder'>MAR</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='3' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=3 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }


                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {
                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select march from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }

                               }
                               else if (w == 10)
                               {

                                   sb.Append("<td style='width:5%; ' class='signborder'>APR</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='4' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=4 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }


                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {
                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select april from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }

                               }

                               else if (w == 11)
                               {

                                   sb.Append("<td style='width:5%; ' class='signborder'>MAY</td>");
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       // totalpresent = string.Format(@"select count(present) from tblstudentattendencedetails where day_status=1 and attendencemonth='June' and acadmic_year={0} and studentcode={1} and Present='P'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]));
                                       totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='5' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);

                                   }
                                   else
                                   {
                                       totalpresent = string.Format(@"select present from tblstudentattendencedetails where  attendencemonth=5 and acadmic_year={0} and studentcode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                       //totalpresent = string.Format(@"select Present from tblstudentattendencedetailsMonthly where acadmic_year={0}  and AttendenceMonth='6' and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"]);
                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "" || attendance == null)
                                   {
                                       attendance = "0";
                                   }


                                   string sql1 = "";
                                   if (attendance_type != "10")
                                   {
                                       // sql1 = string.Format(@"select count(distinct attendencedate) from tblstudentattendencedetails where attendencemonth='June' and day_status=1
                                       //and batch_code='{0}' and class_name='{1}' and division='{2}' and acadmic_year='{3}'", batchid, standard, division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                       sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   else
                                   {
                                       sql1 = string.Format(@"select may from tblWorkingDayMaster where batch_code='{0}' and acadmic_year={1} and class='{2}'", batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);
                                   }
                                   days = operation.ExecuteScalar4Command(sql1);
                                   if (days == "" || days == null)
                                   {
                                       days = "0";
                                   }
                                   totaldays = totaldays + (Convert.ToInt32(days));
                                   sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(days) + "</td>");
                                   if (attendance.ToString().Length == 1)
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }
                                   else
                                   {
                                       sb.Append("<td style='width:5%;' class='signborder'>" + Convert.ToString(attendance.ToUpper()) + "</td>");
                                   }

                               }
                               else if (w == 12)
                               {
                                   string attendance_type = operation.ExecuteScalar4Command(string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                                   if (attendance_type != "10")
                                   {
                                       if (semester == "2")
                                       {
                                           totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2,3,4,5)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);

                                       }
                                       else if (semester == "4")
                                       {
                                           totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);
                                       }

                                   }
                                   else
                                   {
                                       if (semester == "2")
                                       {
                                           totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2,3,4,5)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);

                                       }
                                       else if (semester == "4")
                                       {
                                           totalpresent = string.Format(@"select SUM(convert(int,Present)) from tblstudentattendencedetailsMonthly where   acadmic_year={0} and studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}' and AttendenceMonth in(6,7,8,9,10,11,12,1,2)", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtnew.Rows[0]["Student_Code"]), standard, division, batchid);
                                       }
                                       /* totalpresent = string.Format(@"select sum(convert(int,present))present from tblstudentattendencedetails where acadmic_year={0} and 
studentcode={1} and Class_name='{2}' and Division='{3}' and batch_code='{4}'  and attendencemonth between 6 and 11 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), dtnew.Rows[0]["Student_Code"], standard, division, batchid);*/

                                   }
                                   attendance = operation.ExecuteScalar4Command(totalpresent);
                                   if (attendance == "")
                                   { attendance = "0"; }
                                   sb.Append("<td class='signborder'><b>TOTAL</b></td>");

                                   sb.Append("<td style='width:5%;' class='signborder'><b>" + Convert.ToString(totaldays) + "</b></td>");
                                   sb.Append("<td class='signborder'><b>" + Convert.ToString(attendance) + "</b></td>");
                               }



                               else
                               {
                                   sb.Append("<td class='signborder'></td>");
                                   sb.Append("<td class='signborder'></td>");
                                   sb.Append("<td class='signborder'></td>");
                               }
                           }
                           sb.Append("</tr>");
                       }
                   }

               }
               //if (stand == 1)
               //{
               //    //sb.Append("<tr>");
               //    //sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
               //    //sb.Append("<td class='lefttopborder'>&nbsp;</td>");
               //    ////  sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'>Height in feet and inches:  " + Convert.ToString(dtnew.Rows[0]["height"]).ToUpper() + "</td>");
               //    //sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right; width:20%'></td>");
               //    //sb.Append("</tr>");

               //    // sb.Append("<tr>");
               //    // sb.Append("<td colspan='7' class='topborder'>&nbsp;</td>");
               //    // sb.Append("<td class='lefttopborder'>&nbsp;</td>");
               //    //// sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'>Weight in kg : " + Convert.ToString(dtnew.Rows[0]["weight"]).ToUpper() + "</td>");
               //    // sb.Append("<td colspan='3' class='lefttopborder' style='text-align:right;'></td>");
               //    // sb.Append("</tr>");
               //}




               sb.Append("</table>");
               sb.Append("</div>");
               sb.Append("<div style=' ' class='leftbottomrightborder'>");//margin-top:25px;
               sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%; background:white;'>");
               #region grades
               string std = "";
               if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "NR")
               {
                   std = "JR";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "JR")
               {
                   std = "SR";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "SR")
               {
                   std = "I";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "I")
               {
                   std = "II";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "II")
               {
                   std = "III";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "III")
               {
                   std = "IV";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "IV")
               {
                   std = "V";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "V")
               {
                   std = "VI";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VI")
               {
                   std = "VII";
               }
               else if (Convert.ToString(dtnew.Rows[0]["std"]).ToUpper() == "VII")
               {
                   std = "VIII";
               }



               //if (semester == "1" || semester == "2" || semester == "3" || semester == "4")
               //{
               //    sb.Append("<td colspan='6' style='width: 13%;text-align: center; height: 22px;' class='leftborder'></td>");
               //    sb.Append("<td colspan='2' style='width:18%;text-align: center; height: 22px;' class='leftborder'></td>");
               //    sb.Append("<td style='width:18%;text-align: center; height: 22px;' class='leftborder'></td>");
               //}
               if (semester == "6" || semester == "2")
               {
                   sb.Append("<tr style='font-weight: bold;'>");
                   sb.Append("<td colspan='6' style='width: 13%;text-align: center;' class='leftborder'>PASSED &amp; PROMOTED TO STANDARD:" + std + "</td>");
                   //sb.Append("<td colspan='2' style='width:18%;text-align: center;' class='leftborder'>SCHOOL REOPENS ON: " + open + "</td>");
                   //sb.Append("<td style='width:18%;text-align: center;' class='leftborder'>RESULT DECLARED ON: " + declearon + "</td>");
                   sb.Append("</tr>");
               }

               if (semester == "1" || semester == "3" || semester == "4")
               //{
               //    if (declearon != "")
               //    {
               //        sb.Append("<tr><td colspan='10' style='width:100%;' align='left' ><b>RESULT DECLARED ON:-&nbsp;&nbsp;" + declearon + "</b></td></td>");
               //    }
               //    else
               //    {
               //        sb.Append("<tr><td colspan='10' style='width:100%;' align='left' ><b>RESULT DECLARED ON:-&nbsp;&nbsp;" + declearon + "</b></td></td>");
               //    }
               //}

               //  sb.Append("<tr>");
               sb.Append("<tr><td colspan='6' style='width:25%;' align='center' class='bottomtopborder topborder'><b>INTERPRETATION OF GRADES</b></td>");

               sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Class Teacher's Signature</b></td>");
               sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Headmistress's Sign</b></td>");

               //sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>H.M.Signature </b></td>");
               sb.Append("<td rowspan='4' style='vertical-align:bottom; width:15%;' align='center' class='lefttopborder'><b>Parent's Signature</b></td>");
               sb.Append("</tr>");
               sb.Append("<tr>");
               sb.Append("<td style='width:2%;' align='center' >A1</td>");
               sb.Append("<td style='width:8%;' class='leftborder'>91% - 100%</td>");
               sb.Append("<td style='width:2%;' class='leftborder'>B2</td>");
               sb.Append("<td style='width:8%;' class='leftborder'>61% - 70%</td>");
               sb.Append("<td style='width:2%;' class='leftborder'>D</td>");
               sb.Append("<td style='width:8%;' class='leftborder'>33% - 40%</td>");
               // sb.Append("<td style='width:18%; text-align:left;'  class='leftborder'>PASSED & PROMOTED TO STANDARD/DIVISION: " + std + "&nbsp;" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
               sb.Append("</tr>");
               sb.Append("<tr>");
               sb.Append("<td style='width:2%;' class='topborder'>A2</td>");
               sb.Append("<td style='width:8%;' class='signborder'>81% - 90%</td>");
               sb.Append("<td style='width:2%;' class='signborder'>C1</td>");
               sb.Append("<td style='width:8%;' class='signborder'>51% - 60%</td>");
               sb.Append("<td style='width:2%;' class='signborder'>E1</td>");
               sb.Append("<td style='width:8%;' class='signborder'>21% - 32%</td>");
               //  sb.Append("<td style='width:18%; text-align:left;' class='signborder'>School Reopen On: 16th June 2014</td>");
               sb.Append("</tr>");
               sb.Append("<tr>");
               sb.Append("<td style='width:2%;' class='topborder'>B1</td>");
               sb.Append("<td style='width:8%;' class='signborder'>71% - 80%</td>");
               sb.Append("<td style='width:2%;' class='signborder'>C2</td>");
               sb.Append("<td style='width:8%;' class='signborder'>41% - 50%</td>");
               sb.Append("<td style='width:2%;' class='signborder'>E2</td>");
               sb.Append("<td style='width:8%;' class='signborder'>0% - 20%</td>");
               //  sb.Append("<td style='width:18%; text-align:left' class='signborder'>Date: 21st April 2014</td>");
               sb.Append("</tr>");
               #endregion
               sb.Append("</table>");
               sb.Append("</div>");
               sb.Append("</div>");
               // sb.Append("<p>Result Printing Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</p>");
               if (dtfiler.Rows.Count - 1 > y)
                   sb.Append("<p style='page-break-after:always'></p>");



           }
           // using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + datep + ".html", false))
           using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
           {
               sw.WriteLine(sb);
               sw.Close();
               sb = null;
           }
       }
       catch (Exception m)
       {

       }
       return FileName + ".html";
   }

   public static string MakeImageSrcData(string filename)
   {
       FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
       byte[] filebytes = new byte[fs.Length];
       fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
       return "data:image/png;base64," +
         Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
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

         [WebMethod]
         public static List<BusinessEntities> getAttendence(string id)
         {
             string strResult = "";

             List<BusinessEntities> ilist = new List<BusinessEntities>();
             OperationClass opration = new OperationClass();

             string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
             string[] year = acadmicyear.Split('-');
             acadmicyear = year[0];

             string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
     as Date ,present from tblstudentattendencedetails where StudentCode='{0}'
     and datepart(MM,AttendenceDate)='{1}' and datepart(yyyy,AttendenceDate)='{2}'", HttpContext.Current.Session["StudentCode"], id, acadmicyear);


             DataTable dt = opration.GetTable4Command(selectStatement);

             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow row in dt.Rows)
                 {
                     BusinessEntities business = new BusinessEntities();
                     business.Date = Convert.ToString(row["Date"]);
                     business.Name = Convert.ToString(row["present"]);
                     ilist.Add(business);
                 }

             }

             return ilist;
         }

    //---------------- Attendence ------------------
    [WebMethod]
    public static void ViewFile1(string ReceiptNo, string moti, string Year)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            if (moti == "MISF")
            {
                string applicantno = string.Format(@" select Applicant_No from tbladditionfee where Acadmic_Year={0} and  Receipt_No={1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
                DataTable dt1 = operationclass.GetTable4Command(applicantno);
                if (Convert.ToInt32(dt1.Rows[0]["Applicant_No"]) != 0)
                {
                    string sqll = string.Format(@"select distinct penalty_amount, upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(e.SurName+' '+e.Name+' '+e.Father_Name+' ') as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,e.Created_On,103) date,c.Class_Name 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.additional_fee_type,b.batchcode,c.Class_name,ltrim(rtrim(g.address)),
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode, f.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbladditionfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code) =convert(varchar,b.batchcode)  and 
ltrim(rtrim(e.Class_Name))=ltrim(rtrim(c.Class_Name)) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and ltrim(rtrim(e.Class_Name))=ltrim(rtrim(f.Class_id)) and f.fee_type=7 and e.receipt_no={0} and 
e.acadmic_year={1} ", ReceiptNo, System.Convert.ToInt32(Year));
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    RecordRetrieval_StudentDetails esadasd = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
                else
                {
                    string sqll = string.Format(@"select convert(varchar,Created_on,103) date,*,Surname+Name+Father_Name 'Name' from tbladditionfee where receipt_no={0}  and acadmic_year={1} ", ReceiptNo, System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    RecordRetrieval_StudentDetails esadasd = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
            }
            else if (moti.ToUpper() == "OF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.other_fee_type,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch, e.paymentmode , e.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tblotherfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=14  and e.receipt_no={0} and e.acadmic_year={1} ",
ReceiptNo, Convert.ToInt32(Year));
                DataTable dt = operationclass.GetTable4Command(sqll);
                RecordRetrieval_StudentDetails other = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = other.createotherTextFile_other(dt, "otherfeereceipt.txt", "Other Fee Receipt");
            }
            else if (moti.ToUpper() == "UF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,f.uniform_type,e.No_Of_set,e.Uniform_size,f.Uniform_fee,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch,  e.paymentmode , e.currency   
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbluniformfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and f.Fee_type=5 and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=5 and e.receipt_no={0} and e.acadmic_year={1}", ReceiptNo, Convert.ToInt32(Year));
                DataTable dt = operationclass.GetTable4Command(sqll);
                RecordRetrieval_StudentDetails motiUniform = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = motiUniform.createuniformTextFileextra_UniforminHtml(dt, "Uniformfeereceipt", "UNIFORM FEE RECEIPT", 1);
            }
            else if (moti.ToUpper() == "BOF")
            {
                string moti123 = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(isnull(g.address,''))) address,e.Receipt_no Receiptno,
e.Roll_Number RollNumber,e.currency,
upper(isnull(SurName,'')+' '+isnull(Name,'')+' '+isnull(Father_Name,'')) as 'Name',case when 
isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',e.Receipt_Amount 'PaidFee',e.Batch_Code,0 'Balance',0 Panalty_amount,
convert(varchar,a.Created_On,103) date,
a.Class_ID 'Class',0 Addmission_Fee ,0 Tuition_Fees,0 Term_Fee_I,a.term_fee_II,0 Computer_Fee,0 Other_Fee,
e.balance_amount,e.Cansessionamount,e.Consessiondescription,
isnull(upper(c.Division),'') division,No_Month_Fees,a.uniform_type,a.uniform_size,a.no_of_set,e.Book_type 
as 'booktype',case when 
ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103)
 cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode , e.currency  
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblstudentmaster d,tblcompanymaster g,tblbookfee e
where e.applicant_no=d.student_code and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and a.acadmic_year=g.companycode and b.acadmic_year=a.acadmic_year and c.division=a.division and 
a.Applicant_no=e.applicant_no and a.acadmic_Year=e.Acadmic_Year and a.Roll_number=e.Roll_number and 
b.BatchCode=c.BatchCode and a.Batch_code=e.Batch_code and b.Acadmic_year=e.Acadmic_year and a.Receipt_No=e.Receipt_No and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and e.receipt_no={0} and fee_type=6 and 
a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(Year));
                DataTable book_fee = operationclass.GetTable4Command(moti123);
                RecordRetrieval_StudentDetails MC_BK = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = MC_BK.createbookTextFile_book_fee(book_fee, "bookfeereceipt", "BOOK FEE RECEIPT", 0);
            }
        }
        catch (Exception)
        {

            throw;
        }

    }
    public object createbookTextFile_book_fee(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                //                sb.Append("</td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;color:red;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                Int32 i = 1;
                decimal totaluniformbook = 0;
                sb.Append("<Table style='width:576px;'>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:189px; font-size:11pt; '>Date &emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='3'>&nbsp;Student Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                ////sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Student Code &nbsp;&nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Class &emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td></tr>");

                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:14.0pt; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='3'>&nbsp;Student's Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                //for specific subjects
                Int32 j = 0;
                decimal Totalamount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["booktype"])).Split(',');
                foreach (string word in words)
                {
                    j++;
                    string getbookfeetype = string.Format(@"select distinct b.category_id,booktype,a.NewAmount from tblbooktypefeeMaster a, tblBookTypeMaster b 
where a.BookTypeID=b.category_id and a.acadmic_year={0} and b.category_id={1} and 
BatchCode='{2}' and Class_Name=ltrim(rtrim('{3}'))",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["Batch_Code"]), Convert.ToString(dt.Rows[0]["Class"]));

                    DataTable dtbookType = operation.GetTable4Command(getbookfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + j + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtbookType.Rows[0]["booktype"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtbookType.Rows[0]["NewAmount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtbookType.Rows[0]["NewAmount"]);
                }

                //for all subjects
                //if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;Book Type</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["booktype"]).ToUpper() + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;No of Set</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["No_Of_set"]) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                //    i++;
                //}


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Paid Fee<td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }
    public object createuniformTextFileextra_UniforminHtml(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                //sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");              
                //sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + Convert.ToString(dt.Rows[0]["address"]) + "</Td></Tr>");               
                //sb.Append("</td></tr></Table>");
                //sb.Append("</header>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                Int32 i = 1, set1 = 0, set2 = 0;

                string type = "", size = "", set = "0", unifee1 = "0", unifee2 = "0";
                type = Convert.ToString(dt.Rows[0]["uniform_type"]);
                set = Convert.ToString(dt.Rows[0]["no_of_set"]);
                size = Convert.ToString(dt.Rows[0]["Uniform_size"]);

                string[] sts = set.Split(',');
                string[] tpes = type.Split(',');
                string[] szes = size.Split(',');

                string uni1 = "", uni2 = "";
                for (int p = 0; p < tpes.Length; p++)
                {
                    if (p == 0)
                    {
                        uni1 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[0])));
                        unifee1 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));
                        set1 = Convert.ToInt32(sts[0]);
                    }
                    else if (p == 1)
                    {
                        uni2 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[1])));
                        unifee2 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));

                        set2 = Convert.ToInt32(sts[1]);
                    }
                }
                // sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center; color:RED;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }
                decimal Totalamount = 0;
                decimal totaluniformbook = 0;
                //sb.Append("<Table style='width:576px;'>");
                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");               
                //sb.Append("<tr><td style='font-size:14.0pt;' colspan='1'>&nbsp;Academic Year </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " </td><td style='font-size:14.0pt;' colspan='1'>Date </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");              
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='1'>Student Code </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //sb.Append("<tr><td style='font-size:13.0pt; ' colspan='1'>&nbsp;Student's Name </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:12.0pt;'colspan='1' >&nbsp;Class </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td><td style='font-size:14.0pt;' colspan='1'>Division</td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                //sb.Append("</Table>");
                //sb.Append("<Table style='width:576px;'>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp; &emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Uniform Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                    if (uni1 != "" && uni2 != "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + " ,<br>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(uni2) + "</br></td></tr>");
                    else if (uni1 != "" && uni2 == "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + "</td></tr>");
                    //if (uni1 != "" && uni2 != "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + " , " + Convert.ToString(uni2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (uni1 != "" && uni2 == "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    if (set1 != 0 && set2 != 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td></tr>");
                    else if (set1 != 0 && set2 == 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + "</td></tr>");
                    //if (set1 != 0 && set2 != 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (set1 != 0 && set2 == 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");

                    totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["uniform_fee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }

                sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    public object createadditionalTextFile_inHtml(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {             
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                // decimal totalAmount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["additional_fee_type"])).Split(',');
                //   old             foreach (string word in words)
                //                {
                //                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
                //        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
                //            Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));
                //                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                //                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + Convert.ToString(dtAddiotionalType.Rows[0]["additional_type"]) + "</td><td style=' width:170px;font-size:11pt; '></td>");
                //                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                //                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                //                    i++;
                //                }
                //---new
                foreach (string word in words)
                {
                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + words[0] + "</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                //if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["book_fee"]) * Convert.ToInt32(dt.Rows[0]["noofbookset"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                //    i++;
                //}
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:11pt;'>Currency: </td>
		  <td style='font-size:11pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");                   
                }               
                sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }
    public object createotherTextFile_other(DataTable dt, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"])))) ;
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }

                #region
                //                sb.Append("<header valign='top'>");
                //                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; margin:0px; color:blue;'><center>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</center></font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr></Table>");
                //                sb.Append("</header>");
                //                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                //                }
                //                else
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                //                }

                //                sb.Append("<Table style='width:576px;'>");
                //                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");

                //                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //                sb.Append("</tr>");               
                //                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Enrollment no&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Standard &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                #endregion
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No.&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                decimal Totalamount = 0;
                Int32 i = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["other_fee_type"])).Split(',');
                foreach (string word in words)
                {
                    i++;
                    string getotherfeetype = string.Format(@"select other_type,Convert(numeric(18,2),fee_amount) fee_amount
                    from tblothertypemaster a,tblotherfeemaster b where a.id={1} and a.id=b.other_type_id and b.acadmic_year={0} and 
                    batchcode='{2}' and class_name=ltrim(rtrim('{3}'))",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));

                    DataTable dtOtherType = operation.GetTable4Command(getotherfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtOtherType.Rows[0]["other_type"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtOtherType.Rows[0]["fee_amount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtOtherType.Rows[0]["fee_amount"]);
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                // decimal amiunt = gettotalamoutn(dt);
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:35%;font-size:11pt;'>Currency: </td>
                    //		  <td style='font-size:11pt;' colspan='3'> {0}</td>
                    //		
                    //	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Currency : &nbsp;&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' ') + "</td></tr>");
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }
        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }   
    [WebMethod]
    public static void ViewFile(string ReceiptNo, string moti, string Year)

    {
        try
        {
          
            OperationClass operationclass = new OperationClass();
            if (moti == "FEE")
            {
                DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,'0') end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9  and a.paymentmode=3  and receipt_no={0} and a.acadmic_year={1}",
                                                                         ReceiptNo, Convert.ToInt32(Year)));

                if (dtPaymentmode.Rows.Count > 0)
                {
                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name+' '+d.Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode,  isnull(a.discount_note,'') discount_note, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                                         ReceiptNo, Convert.ToInt32(Year)));


                    RecordRetrieval_StudentDetails allse = new RecordRetrieval_StudentDetails();

                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }

                else
                {

                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.Name+' '+d.SurName+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note,
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type,a.NoOfInstallment,a.Receipt_Amount
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                         ReceiptNo, Convert.ToInt32(Year)));


                    RecordRetrieval_StudentDetails allse = new RecordRetrieval_StudentDetails();
                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }
            }
            if (moti == "AF")
            {                
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,card,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',SecurityDeposite,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',a.uniform_type,
convert(varchar,a.Admission_Date,103) date,a.class_name  'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),a.Currency,a.latefees,
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,isnull(b.noofcomputermonth,0) computerduration,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(a.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,a.Discount_note,isnull(concession_reason,'') concession_reason,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year={1} and f.Category_ID=a.Book_type) Book ,phonenumber,paymentmode,card
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(Year)));
               
                    RecordRetrieval_StudentDetails rsdsds = new RecordRetrieval_StudentDetails();
                    HttpContext.Current.Session["FileName"] = rsdsds.createTextFileNewRenew_Admissionfee(dt, "admissionreceipt", "Student Admission");              
            }

            else if (moti == "COMPUTER")
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name+' '+Father_Name+' ') as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,a.month_fee,
isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth ,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
0 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.fee_type, a.ID,b.noofcomputermonth comp,paymentmode
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=3 and receipt_no={0} and a.acadmic_year={1}",
                                                 ReceiptNo, Convert.ToInt32(Year)));

                RecordRetrieval_StudentDetails rsdsds = new RecordRetrieval_StudentDetails();
                HttpContext.Current.Session["FileName"] = rsdsds.createTextFileComputerFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
            }


        }

        catch (Exception)
        {

            throw;
        }
    }

    public object createTextFileNewRenew_Admissionfee(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            decimal discount = 0; string sem = "", strResult = "";
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";

                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>FEE-RECEIPT</b></font></td></tr><tr><td>&emsp;<b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + " ENGLISH MEDIUM</b></td></tr></Table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>ADMISSION-RECEIPT</b></font></td></tr><tr><td>&emsp;" + Convert.ToString(dt.Rows[0]["batch_code"]) + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Form No </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Form No </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");

                //sb.Append("<td width='30%'><font style='font-size:11.0pt; font-family:Times New Roman';>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font></td><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman' align='left'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt' font-family:Times New Roman' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division &nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");



                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<td colspan='4' style='border-top:solid 1px black; border-bottom:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody><tr>
      <td style='width:10%;'>Sr No.</td>
      <td style='width:40%;'>Description's</td>
      <td style='width:35%; padding-right:27px;' align='right'>Amount(Rs.)</td>
    </tr>
    </tbody></table>
  </td>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&nbsp;</font>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                //sb.Append("</td><td style='width:30%'>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount(Rs.)</font></td></tr>");

                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.Append(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0' border='0'>");
                Int32 i = 1, Computerdur = 0;
                if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 1)
                    Computerdur = 1;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 2)
                    Computerdur = 3;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 3)
                    Computerdur = 6;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 4)
                    Computerdur = 12;

                Int32 intCMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["noofcomputermonth"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["noofcomputermonth"])) * Convert.ToInt32(Computerdur);
                string MonthCst = operation.GetMonth(6);
                for (int ipr = 0; ipr < intCMonth; ipr++)
                {
                    if (ipr == intCMonth - 1)
                        if (intCMonth < 6)
                        {
                            if ((ipr + 6) != 6)
                                MonthCst = MonthCst + "-" + operation.GetMonth(ipr + 6);
                        }
                        else
                            MonthCst = MonthCst + "-" + operation.GetMonth(ipr - 6);
                }

                Int32 intMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["No_Month_Fees"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["No_Month_Fees"]));
                string Monthst = operation.GetMonth(6);
                for (int ip = 0; ip < intMonth; ip++)
                {
                    if (ip == intMonth - 1)
                    {
                        if (intMonth <= 6)
                        {
                            if ((ip + 6) != 6)
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                        }
                        else
                        {
                            if (intMonth > 6 && intMonth < 8)
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                            }
                            else
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip - 6);
                            }
                        }

                    }
                }
                string acti = Convert.ToString(Convert.ToString(dt.Rows[0]["Exam"]));
                string[] id = acti.Split(',');
                string amount = "0"; decimal amt = 0;
                for (int j = 0; j < id.Length; j++)
                {
                    if (id[j] == "1")
                        strResult = "Sem-I";
                    else if (id[j] == "2")
                        strResult = "Sem-II";
                    if (sem != "")
                        sem = sem + "&" + strResult;
                    else
                        sem = strResult;
                }
                string charity = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Total,0) from tblCharitableEntry where form_no='{1}' and Receiptno={2} and acadmicyear={0}",
                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["FormNumber"]), Convert.ToInt32(dt.Rows[0]["Receiptno"])));

                amount = operation.ExecuteScalar4Command(string.Format(@"select isnull(fee_paid,0) - ((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster a where Receipt_No={0} and roll_number= {1} and a.acadmic_year={2} ",
                  Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(dt.Rows[0]["Rollnumber"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                if (Convert.ToDecimal(amount) > 0)
                    amt = Convert.ToDecimal(amount);
                //- Convert.ToDecimal(charity == "" ? "0" : charity == null ? "0" : charity);
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Installment1</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:27px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Addmission_Fee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Addmission_Fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "0" && Convert.ToString(dt.Rows[0]["formfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Registration Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["formfee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["formfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:27%;'>Tuition Fee</td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term I Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_I"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term II Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_II"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Monthly Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Tuition_Fees"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Tuition_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T </td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"])), MonthCst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"]) * Convert.ToInt32(dt.Rows[0]["noofcomputermonth"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["other_fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["other_fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Lab Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["MaterialCharge"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["MaterialCharge"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I-Card & Class Photo </td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["IDCard"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["IDCard"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Activity Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["SchoolActivities"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["SchoolActivities"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Smart Class Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Sportsfee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Sportsfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Exam Fee</td>
	                                      <td style='width:32%;'>[ {2} ]</td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Bookfee"])), sem);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Bookfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Student Welfare Fund</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Schoolfund"])));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Schoolfund"]);
                    i++;
                }
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "" && Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 0 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "null")
                {
                    sb.AppendFormat(@"<tr><td colspan='4'>RTE STUDENT</td></tr>");
                }
                sb.Append("</table></td></tr>");

                string netfee = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Net_Fee,0)-((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster where Receipt_No='{0}' and Acadmic_Year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                //sb.Append("<tr><td colspan='2'>_________________________________________________________________</td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>TOTAL FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</font></td></tr>");
                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>NET FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(netfee) + "</font></td></tr>");
                sb.AppendFormat(@"<tr>
                                  <td colspan='4' style='border-top:solid 1px black'>
                                  <table border='0' style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
                                    <tr>
                                          <td style='width:35%;font-size:14.0pt;'><b>Total Amount</b></td>
                                          <td style='width:20%;font-size:14.0pt;padding-right:27px;'align='right'> {0}</td>
 </tr> <tr>
                                          <td style='width:35%;font-size:14.0pt;'><b>Net Amount</b></td>
                                          <td style='width:15%;font-size:14.0pt; padding-right:27px;' align='right'> {1}</td>
                                            
                                    </tr>
                                ", Convert.ToDecimal(dt.Rows[0]["batchtotal"]), Convert.ToDecimal(netfee));

                //if (radio == "1")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                        sb.AppendFormat(@"<tr>
                                              <td style='width:25%;font-size:14.0pt;'><b>Concession</b></td>
                                               <td style='width:25%;font-size:14.0pt;'><b>{0}</b></td>
                                                <td style='width:15%;font-size:14.0pt;'><b>Received Amount</b></td>
                                              <td style='width:31%;font-size:14.0pt; padding-right:27px;' align='right'><b>{1}</b></td>
                                                                  </tr>", decimal.Round(Convert.ToDecimal(dt.Rows[0]["Discount_fee"]), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }

                    else
                    {
                        sb.AppendFormat(@"<tr>
                   
                      <td style='width:30%;font-size:14.0pt;'><b>Received Amount</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:27px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = Convert.ToDecimal(dt.Rows[0]["Discount_fee"]);
                }
                //else if (radio == "2")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
     
<td style='width:30%;font-size:14.0pt;'><b>Received Amount</b></td>
      <td style='width:25%;font-size:14.0pt; padding-right:27px;' align='right'>{1}</td>
    </tr>", Convert.ToInt32(dt.Rows[0]["Discount_fee"]), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    else
                    {
//                        sb.AppendFormat(@"<tr>
//                      <td style='width:25%;'></td>
//                      <td style='width:20%;'></td>
//                      <td style='width:30%;font-size:14.0pt;'><b>Received Amount</b></td>
//                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
//                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                }
//                    discount = ((Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) / 100) * Convert.ToDecimal(dt.Rows[0]["batchtotal"]));

                }



                sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //sb.Append("<tr><td colspan='4' style='border-top:solid 1px black'></td></tr>");
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> {0}</td>
                    //          <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //      </tr>
                    //      </tr>",
                    //          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
                    //           decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		
 <td style='width:20%;font-size:14.0pt;'>Balance:</td>
		  <td style='width:15%;font-size:14.0pt;padding-right:27px;' align='right'> <b>{0}</b></td>
      </tr>
      </tr>",
          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
           decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'><b>Currency</b></td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }


//                if (Convert.ToString(dt.Rows[0]["Latefees"]).Length > 0)
                //                                {
                //                                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                                    sb.AppendFormat(@"<tr>
                //                		  <td style='width:35%;font-size:14.0pt;'>LateFee: </td>
                //                		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
                //                		
                //                	</tr>", Convert.ToString(dt.Rows[0]["latefees"]).ToUpper().PadLeft(10, ' '));
                //                }
                //                }
                else if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> 0.00</td>
                    //		 <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //	</tr>", decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
	
<td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
		  <td style='width:15%;font-size:14.0pt;'padding-right:27px;' align='right'> 0.00</td>
	</tr>", decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                //                if (Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]) != 0)
                //                {
                //                    sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>Security Deposit</td>
                //		  <td style='font-size:14.0pt;'> {0}.00</td>
                //		
                //	</tr>", Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]));
                //                }


                sb.Append(@"</table></td></tr>");

                //  sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                    {
                        sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                    }
                    else
                        sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp; CASH</font></td></tr>");

                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                    // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                    //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                    //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                    // card
                    sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                }

                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("</table></td></tr>");
                }
                if (Convert.ToString(discount) != "" && Convert.ToString(dt.Rows[0]["concession_reason"]) != "")
                {
                    sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason : &nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]) + "</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #d20de8e8;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
                }


                sb.Append("<tr><td style='width:30%; height:90px;'></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style=' font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");

                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }
    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }


                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["Receipt_Amount"]) != "" && Convert.ToString(dt.Rows[0]["Receipt_Amount"]) != "" && Convert.ToString(dt.Rows[0]["Receipt_Amount"]) != "0" && Convert.ToString(dt.Rows[0]["Receipt_Amount"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;installmentfee</td><td style=' width:150px;font-size:14.0pt; ' >" + Convert.ToString(dt.Rows[0]["Receipt_Amount"]) + "</td>");
                    //sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    //totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Fee &emsp;&emsp;&emsp; &emsp; </b>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected Amount</b> </td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;<b>" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                else
                {
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;<b>" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
                sb.Append("<td style='width:31%; font-size:14pt; ' align='left'><b>Received Amount</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;<b>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</b></td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");


                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    else
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    //sb.Append("<td> &emsp;"  "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }





                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            ////sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            sb.Append("<tr><td style='width:30%; height:70px;'></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
  
    public object createTextFileComputerFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
               
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                sb.Append("</td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;color:red;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("<br/>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:21px; marin:0px; color:blue; font-family:Book Antiqua'>&emsp;&emsp;&emsp;&emsp;RAJ COMPUTER STATIONERIES & ACCESSORIES</font></Td></tr>");
                //sb.Append(@"<tr><Td style='text-align:left;margin:0px; '><font style='font-size:20px;    padding-left: 80px; marin:0px; color:blue; font-family:Book Antiqua'>&emsp;&emsp;&emsp;&emsp;Gandhiwadi, Umergaon,Gujarat</font></Td>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                //sb.Append("<Table align='center' border='0'><tr><td align='center'><font style='font-size:23px; color:blue; font-family:book antiqua;color:red;'> &emsp;<b>SACRED HEART ENGLISH HIGH SCHOOLT</b></font></td></tr></Table>");
                //sb.Append(@"<Table align='center' border='0'><tr><Td style='text-align:left;margin:0px; '><font style='font-size:21px; marin:0px; color:blue; font-family:Book Antiqua'>&emsp;&emsp;&emsp;&emsp;RAJ COMPUTER STATIONERIES & ACCESSORIES</font></Td></tr>");
                //sb.Append(@"<tr><Td style='text-align:left;margin:0px; '><font style='font-size:20px;    padding-left: 80px; marin:0px; color:blue; font-family:Book Antiqua'>&emsp;&emsp;&emsp;&emsp;Gandhiwadi, Umergaon,Gujarat</font></Td></tr></table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0' style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'> &emsp;<b>COMPUTER-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;JUNIOR COLLEGE</td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' border='0' cellspacing='0' cellpadding='0'  style='margin-top:20px;'><tr><td align='center'><font style='font-size:23px; color:red; font-family:Book Antiqua;color:red;'>  &emsp;COMPUTER-RECEIPT</font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "(SECTION)</td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size: 13pt;font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:22%;'>Academic Year </td>
      <td style='width:20%;'>:&nbsp;{0} </td>
      <td style='width:22%;'>Date</td>
      <td style='width:20%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Class </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:22%;'>Academic Year </td>
      <td style='width:20%;'>:&nbsp;{0} </td>
      <td style='width:22%;'>Date</td>
      <td style='width:20%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Class </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='1' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='width: 60px;font-size:14.0pt;'></td><td style='font-size:14.0pt;width:200px;text-align: left;padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:170px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:189px; font-size:14.0pt;  text-align:left; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:left; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;    text-align:left; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:left; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;   text-align:left; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                //if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                //{
                //    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:170px;font-size:14.0pt; '>" + Cmonth + "</td>");
                //    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'><font style='padding-right:120px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                //    i++;
                //}

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I.T/Computer Fee</td><td style=' width:60px;font-size:14.0pt;'>" + Months + "</td>");
                        sb.Append("<td style=' width:90px; font-size:14.0pt;  text-align:left;'><font style='padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer / IT Fee</td><td style=' width:170px;font-size:14.0pt;'>" + Months + "</td>");
                        sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'><font style='padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:325px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left; padding-right:20px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:300px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:right; padding-right:20px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }

                if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '>Total Fees</td><td style='width:170px '></td>");
                    //if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                    //{

                    //    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    //    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                    //}
                }
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '>Paid Fees</td><td style='width:170px '></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:left; padding-right:20px;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:left; padding-right:20px;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Discount</td><td style='width:170px '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:left; padding-right:20px;'> &emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                {
                    //if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    //{
                    //    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                    //    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td></tr>");

                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //    sb.Append("<tr><td style='width:189px; font-size:14pt; '>Balance</td><td style='width:170px '></td>");
                    //    sb.Append("<td style=' width:189px; font-size:14.0pt; text-align:right; padding-right:20px;'> &emsp;" + Convert.ToString(dt.Rows[0]["Balance"] == "" ? "0.00" : dt.Rows[0]["Balance"]) + "</td></tr>");
                    //}
                }
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '>Discount</td><td style='width:170px '></td>");
                //sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");
                sb.Append("<tr><td   colspan='3' style='font-size:14.0pt; text-align:left; padding-right:20px;'>Concession Reason : &emsp;</td></tr>");

                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            //sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");
            //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");

            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                //sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;PAYORDER</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Refrence No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name :" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name :" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}

            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : CARD</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Refrence No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                }
                else
                {
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Note:Cheque  Bounce is liable to Penalty</td></tr>");
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua;'>Note:Cheque  Bounce is liable to Penalty</font></td></tr>");
            }
            sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Received By  &nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
            sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");


            sb.Append("</td><td colspan='3'>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='display:none; font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }


    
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
Fee_Type,a.id,f.total_fee 'Total Fee',Discount as 'Discount Amount',a.Cheque_DD_No  'Cheque No',isnull(a.IsBounced,0) 'Cheque Bounced',0 'Isdiscount',0 'discnt' 
,a.paymentmode
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e,tbladmissionfeemaster f
where Fee_Type!=2 and Fee_Type!=10 and Fee_Type!=7 and Fee_Type!=11 and Fee_Type!=14 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode
and a.Acadmic_Year=d.CompanyCode   and a.Acadmic_Year=c.Acadmic_Year and a.acadmic_year=e.acadmic_year and a.class_id=e.class_name and a.uniform_fee is null 
and a.book_fee is null and dance_fee is null and bus_fee is null and a.other_fee is null and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name 
and a.acadmic_year=f.acadmic_year and convert(varchar,a.applicant_no)=f.Applicant_type   order by Fee_Type,a.created_on", AcadmicCode, studentCode);
      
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




                        //else if (ChequeNumber == "0")
                        //    bussiness.Category = "CASH";
                        //else
                        //    bussiness.Category = "CHEQUE" + "-" + ChequeNumber;


                        //---- Paymentmode ----

                        //int paymentmode = 0;
                        paymentmode = Convert.ToInt32(dtfees.Rows[j]["paymentmode"] == DBNull.Value ? "1" : dtfees.Rows[j]["paymentmode"] == "0" ? "1" : dtfees.Rows[j]["paymentmode"]);
                        if (Bounced == 1)
                        {
                            bussiness.City = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                            bussiness.BalanceFee = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500 + discount;
                            balanceamount1 = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + discount;

                        }
                        else
                        {
                            bussiness.City = "-";
                        }
                        if (paymentmode == 1)
                        {
                            bussiness.Category = "CASH";
                        }
                        else if (paymentmode == 2)
                        {
                            bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 3)
                        {
                            bussiness.Category = "Online" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 4)
                        {
                            bussiness.Category = "DD" + "-" + ChequeNumber;
                        }
                        else if (paymentmode == 5)
                        {
                            bussiness.Category = "UPI" + "-" + ChequeNumber;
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
                        #region //5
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

                            if (intMonth <= 6 && intMonth != 0)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else if (intMonth > 6 && intMonth != 0)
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
                        bussiness.TotalFee = totalAmount;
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


                            //else if (ChequeNumber == "0")
                            //    dr1["PaymentMode"] = "CASH";
                            //else
                            //    dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            //---- mode----
                            if (Bounced == 1)
                            {
                                dr1["PaymentMode"] = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                                dr1["Balance"] = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]) + 500;
                                balanceamount3 = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Latefee"]) == "" ? "0.00" : dtfees.Rows[j]["Latefee"]);

                            }
                            else if (paymentmode == 1)
                            {
                                dr1["PaymentMode"] = "CASH";
                            }
                            else if (paymentmode == 2)
                            {
                                dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 3)
                            {
                                dr1["PaymentMode"] = "ONLINE" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 4)
                            {
                                dr1["PaymentMode"] = "DD" + "-" + ChequeNumber;
                            }
                            else if (paymentmode == 5)
                            {
                                dr1["PaymentMode"] = "UPI" + "-" + ChequeNumber;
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

//                    selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
//case when Fee_Type=2 then 'TF' 
//	 when Fee_Type=3 then 'ITF' 
//	 when Fee_Type=4 then 'TRF' 
//	 when Fee_Type=5 then 'UF' 
//	 when Fee_Type=6 then 'BKF' 
//	 when Fee_Type=7 then 'ADF'
//     when Fee_Type=8 then 'TF'
//     when Fee_Type=9 then 'TUF' 
//     when Fee_Type=10 then 'DF' 
//     when Fee_Type=11 then 'BF' 
//     when Fee_Type=12 then 'IF' 
//     when Fee_Type=14 then 'OF' 
//END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
//from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
//where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4  and Fee_Type!=6 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and
//a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and 
//c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.acadmic_year=c.acadmic_year and a.Acadmic_Year=e.Acadmic_Year 
//  order by receipt_no", AcadmicCode, studentCode);
                    selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BOF' 
	 when Fee_Type=7 then 'MISF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BUF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4  and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and
a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and 
c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  and a.acadmic_year=c.acadmic_year and a.Acadmic_Year=e.Acadmic_Year 
  order by receipt_no", AcadmicCode, studentCode);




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

    [WebMethod]
    public static List<BusinessEntities> ViewStudentAcadmicyeardetails(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            #region old 
            //            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
//Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            //            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'", StudentCode);
            #endregion old
            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'   order by acadmicYear desc", StudentCode);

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


            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:medium; font-family:Book Antiqua; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td style='text-align:center;'><span style='font-size:14px; font-weight:bold; font-family:Book Antiqua;'>" + dt.Rows[0]["Trust"] + "</span><br/><span style='font-size:18px; font-family:Book Antiqua;'>" + dt.Rows[0]["OrgName"] + "</span></td>");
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
    public static List<BusinessEntities> PersonalDetails(string Receipt, string AcadmicCode, string Scode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        string cond = "";        
        try
        {
            #region
            string select = @"select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.Religion --a.HandicapId
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type 
  and b.acadmic_year=c.companyCode 
              and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year=" + AcadmicCode + " and b.Receipt_No=" + Receipt + " and b.Applicant_type = " + Scode + "";
            #endregion
            //            string select = string.Format(@"select distinct applicant_type 'Student Code',a.logincode, isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
            //b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
            //upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,b.AdmissionForm,b.LeavingCertificate,b.BirthCertificate,b.imagepath,a.imagepathF,a.imagepathM,b.AddressProofPhoto,b.AadharCardPhoto,
            //upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
            // convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,b.Admission_Date,106) Admission_Date,Applicant_type,
            // b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
            //  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
            //  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
            //  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
            //  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
            //  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,b.class_name 'Std',a.Uid,a.Religion --a.HandicapId
            //  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
            //  where Convert(varchar,student_code)=applicant_type 
            //  and b.acadmic_year=c.companyCode 
            //  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year={0}{1}", AcadmicCode, cond);
            DataTable dtpersonal = oc.GetTable4Command(select);
            DataSet ds = new DataSet();
            ds = new PersonalDetails();
            if (dtpersonal.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtpersonal;
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.LeaveReason = Convert.ToString(rows["logincode"]);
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
                    business.BloodGroup = Convert.ToString(rows["Blood_Group"]) == "NULL" ? "-" : Convert.ToString(rows["Blood_Group"]) == "null" ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]) == " " ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"].ToString().ToUpper() == "SELECT" ? "-" : Convert.ToString(rows["Blood_Group"]));
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]) == "NULL" ? "-" : Convert.ToString(rows["Applicant_type"]) == "null" ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]) == " " ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]);
                    business.Date = Convert.ToString(rows["Admission_Date"]) == "NULL" ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]) == " " ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]);
                    business.Uid = Convert.ToString(rows["Uid"]) == "NULL" ? "-" : Convert.ToString(rows["Uid"]) == "null" ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]) == " " ? "-" : Convert.ToString(rows["Uid"]) == "0" ? "-" : Convert.ToString(rows["Uid"]);
                    business.HandicapId = Convert.ToString(rows["Religion"]) == "NULL" ? "-" : Convert.ToString(rows["Religion"]) == "null" ? "-" : Convert.ToString(rows["Religion"]) == " " ? "-" : Convert.ToString(rows["Religion"]);
                    //DataTable dt1 = oc.GetTable4Command(string.Format(@"select handicaptype from tblhandicap where handicapid={0}", Convert.ToString(rows["handicapid"] == DBNull.Value ? "0" : rows["handicapid"])));
                    //if (Convert.ToString(rows["handicapid"]) == "0" || rows["handicapid"] == DBNull.Value)
                    //{
                    //    string handi = "-";
                    //    business.HandicapId = handi;

                    //}
                    //else
                    //{
                    //    business.HandicapId = Convert.ToString(dt1.Rows[0]["handicaptype"]) == "NULL" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "null" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == " " ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]) == "0" ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"] == DBNull.Value ? "-" : Convert.ToString(dt1.Rows[0]["handicaptype"]));

                    //}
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
                   // dr1["Handicap"] = Convert.ToString(rows["HandicapId"]) == "NULL" ? " " : Convert.ToString(rows["HandicapId"]);
                    dr1["Handicap"] = Convert.ToString(rows["Religion"]) == "NULL" ? " " : Convert.ToString(rows["Religion"]);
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
        try
        {
            
                int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;

                string condition = "", sqlstatement = "";

            //                sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
            //Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,
            //--isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,
            //--isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,
            //a.Fee_Paid,isbounced,
            //a.Net_Fee,isnull(a.Term_Fee_I,0)Term_Fee_I,
            //isnull(a.Term_Fee_II,0)Term_Fee_II,a.Exam,a.noofcomputerm onth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
            //TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
            //ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
            //from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
            //where  a.batch_code=b.BatchCode and a.Class_name=b.Batch_for and a.Division=c.division and b.Batch_for=c.Class_Name and b.BatchCode=c.BatchCode and a.acadmic_year=b.acadmic_year and
            //b.Acadmic_Year=c.Acadmic_year and a.Acadmic_Year={0} and applicant_type='{1}'
            //order by a.Batch_Code,a.Class_name,a.Roll_Number", AcadmicCode, studentCode);

            sqlstatement = string.Format(@"select distinct a.Applicant_type,a.Surname+ ' '+a.Name+ ' ' +a.Father_Name as fullName,a.Roll_Number,a.Class_Name+'-'+a.Division as std,      
a.Batch_Code,convert(varchar(10),(isnull(a.NoOfInstallment,0)+isnull(b.NoOfInstallment,0)))+'-'+
(convert(varchar(11),isnull(c.NoOfInstallment,0)))+'='+convert(varchar(10),(isnull(c.NoOfInstallment,0)-(isnull(a.NoOfInstallment,0)+  
isnull(b.NoOfInstallment,0)))) as TotalInstallment,          
(isnull(a.Fee_Paid,0)+isnull(b.Receipt_Amount,0))paid_Amount,a.Total_Fee,
(isnull(a.Total_Fee,0)-(isnull(a.Fee_Paid,0)+isnull(b.Receipt_Amount,0)))Balance_amount,
(d.TotalBusfee-d.PaidBusfee) as BalanceBusfee,d.PaidBusfee,d.TotalBusfee,
a.Contact_no, isnull( a.Email_id,'-')Email_id, 
a.Acadmic_Year,'0.00' as Dance       
from      
(      
select distinct Applicant_type,Surname,Name,Father_Name,Roll_Number,Division,Batch_Code,Class_Name,sum(isnull(NoOfInstallment,0)) as NoOfInstallment,isnull(Total_Fee,0)Total_Fee,      
(isnull(Discount_Fee,0) +isnull(Fee_Paid,0))Fee_Paid,Contact_no, Email_id,      
Acadmic_Year from tbladmissionfeemaster       
 group by Applicant_type,Batch_Code,Class_Name,NoOfInstallment,Total_Fee, Discount_Fee      
 ,Fee_Paid,Acadmic_Year,Surname,Name,Father_Name,Roll_Number,Class_Name,Division,Contact_no, Email_id       
      
      
) a      
 left join      
(      
select distinct Applicant_No,Batch_Code,Class_ID,sum(convert(int,isnull(NoOfInstallment,0)))NoOfInstallment,sum(convert(int,ISNULL(Receipt_Amount,0))+(convert(int,ISNULL(Discount,0))))Receipt_Amount,Acadmic_Year         
from tblfeemaster  where ISNULL(IsBounced,0)=0  and Fee_Type=9   
 group by Applicant_No,Batch_Code,Class_ID,Acadmic_Year,Discount ,Fee_Type         
 ) b      
 on a.Applicant_type=b.Applicant_No and a.Acadmic_Year=b.Acadmic_Year      
 join      
 (      
select distinct isnull(NoOfInstallment,0)NoOfInstallment,BatchCode,Batch_for,Acadmic_Year from tblbatchmaster       
)  c      
on a.Batch_Code=c.BatchCode and a.Class_Name=c.Batch_for and a.Acadmic_Year=c.Acadmic_Year      
left join       
(      
select  a.Applicant_No,(b.busfee*12)TotalBusfee,(b.busfee*sum(isnull(a.no_month_fees,0)))PaidBusfee,b.busfee,sum(isnull(a.no_month_fees,0))Dmonth,a.Acadmic_year from tblfeemaster a      
left join      
tblStudentRegisterforbus b on a.Applicant_No = b.applicant_type and a.Acadmic_Year=b.Acadmic_year      
left join       
tblbusmaster c on b.Id=c.Id and b.Acadmic_year=c.acadmic_year      
 where a.fee_type=11  and isnull(a.isbounced,0)!=1      
 group by a.Applicant_No,b.busfee,a.Acadmic_year      
)d  on a.Applicant_type=d.Applicant_No and a.Acadmic_year=d.Acadmic_year      
 where  a.Acadmic_Year={0} 
 and a.Batch_Code=(select Batch_Code from tbladmissionfeemaster where applicant_type='{1}' and Acadmic_Year ={0} )
 and a.Class_Name=(select Class_Name from tbladmissionfeemaster where applicant_type='{1}' and Acadmic_Year ={0} )
  and a.Division=(select Division from tbladmissionfeemaster where applicant_type='{1}' and Acadmic_Year ={0} )
  and a.Applicant_type='{1}'", AcadmicCode, studentCode);

            dtadmission = operation.GetTable4Command(sqlstatement);

            foreach (DataRow dr in dtadmission.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.SelfMobile = Convert.ToString(dr["Contact_no"]);
                bs.SelfMail = Convert.ToString(dr["Email_id"]);
                bs.Name = Convert.ToString(dr["fullName"]);
                bs.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                bs.strClass = Convert.ToString(dr["std"]);
                bs.uniform = Convert.ToString(dr["TotalInstallment"]);
                bs.BookName = Convert.ToString(dr["paid_Amount"]);
                bs.Destination = Convert.ToString(dr["BalanceBusfee"]== "NULL" ? " " : Convert.ToString(dr["BalanceBusfee"]) == "0" ? " " : Convert.ToString(dr["BalanceBusfee"]));
                bs.Source = Convert.ToString(dr["Dance"] == "NULL" ? " " : Convert.ToString(dr["Dance"]) == "0" ? " " : Convert.ToString(dr["Dance"])); ;
                bs._StuSchool = Convert.ToString(dr["Dance"] == "NULL" ? " " : Convert.ToString(dr["Dance"]) == "0" ? " " : Convert.ToString(dr["Dance"])); ;
                bs.GrandTotal = Convert.ToDecimal(dr["Balance_amount"]);
                bs.Amount = Convert.ToDecimal(dr["Total_Fee"]);
                ilist.Add(bs);
            }


        }
        catch (Exception es)
        {

        }
        return ilist;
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

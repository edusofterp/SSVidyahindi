using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Enquiry_EnquiryReport : System.Web.UI.Page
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

    }
    [WebMethod]
    public static string Getstatndards()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select  std_code ,standard_name from tblstandardmaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string GetCours()
    {

        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select  ID ,Course_name from tblcoursemasters");

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string GetEnquiry(string type)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();


        if (type.ToString().ToUpper() == "YYY")
        {
              qry = string.Format(@"select  self from tblenquirymaster where self!='0'union all
                        select  Reference from tblenquirymaster where Reference!='0'");
        }
        else if (type.ToString().ToUpper() == "BY REFERENCE")
        {
            qry = string.Format(@"select  Reference as 'self' from tblenquirymaster where Reference!='0'  ");
        }
        else
        {
            qry = string.Format(@"select  self from tblenquirymaster where self!='0'");
        }
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> InsertUpdate(string startdate, string enddate, string Standard, string Course, string year)
    {
        string condition = "";
        string insert = "";
        string order = "";
        string std = "";
        string cor = "";
        string checkbox="";
 

        OperationClass operation = new OperationClass();
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dtadmission = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,a.Date,101),'" + startdate + "')=0";
                order = "order by a convert(varchar,a.Date,103)asc ";
            }
            if (startdate != "" && enddate != "")
            {

                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateto.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,a.Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Date,101),'" + enddate + "')>=0";
                order = "order by a convert (varchar, a.Date,103) asc";
            }
            if (Standard != "")
            {
                if (Standard.ToString().ToLower() != "0")
                {
                    std = std + " and  rtrim(ltrim(lower(b.std_code))) ='" + Standard.ToLower().Trim() + "'";

                }
             }

            if (year == "5")
            {
                if (year.ToString().ToLower() != "0")
                {
                    checkbox = checkbox + " and  rtrim(ltrim(lower(a.Checkbox))) ='" + year.ToLower().Trim() + "'";

                }
            }
            if (Course != "")
            {
                if (Course.ToString().ToLower() != "0")
                {
                    cor = cor + " and  rtrim(ltrim(lower(c.ID))) ='" + Course.ToLower().Trim() + "'";

                }
            }

            if (year == "5")
            {
                dtadmission = operation.GetTable4Command(
                    insert = string.Format(@"select a.Enquiry,convert(varchar,a.Date,103)Date,a.Student_Mobile,a.Father_Mobile,
(a.Name+' '+a.Surname) as Name,
a.Acadmic_YearStd,b.standard_name,c.Course_name,fathermobileno1
,case when a.Self !='--SELECT--' then Self else Reference end 'TypesOfEnquiry',case when a.Checkbox=5 then 'ALL'   end 'Reports',isnull(CONVERT(varchar,d.Date,103),'--') RemarkDate from tblStandardmaster b,tblcoursemasters c, tblenquirymaster a left join tblEnqiryRemark d on a.Enquiry=d.EnqiryID
where a.Standard=b.standard_name and a.Course=c.Course_name {0} {1} and {2} order by a.Enquiry ", std, cor,  condition));
            }


            if (Standard.ToString().ToLower() != "0")
            {
                if (Course.ToString().ToLower() != "0")
                {
                   
                    dtadmission = operation.GetTable4Command(
                     insert = string.Format(@"select a.Enquiry,convert(varchar,a.Date,103)Date,a.Student_Mobile,a.Father_Mobile,( a.Name+' '+a.Surname) as Name,a.Acadmic_YearStd,b.standard_name,c.Course_name,fathermobileno1
,case when a.Self !='--SELECT--' then Self else Reference end 'TypesOfEnquiry',case when a.Checkbox=1 then 'Interest' when a.Checkbox=2 then 'NotInterest' when a.Checkbox=3 then 'WrongData' when a.Checkbox=4 then 'Admitted' end 'Reports',isnull(CONVERT(varchar,d.Date,103),'--') RemarkDate from tblStandardmaster b,tblcoursemasters c ,tblenquirymaster a left join tblEnqiryRemark d on a.Enquiry=d.EnqiryID
where a.Standard=b.standard_name and a.Course=c.Course_name {0} {1} and a.Checkbox='{2}' and {3} order by a.Enquiry ", std, cor, year, condition));
                        }
                   
            }
            else if (year == "5")
            {
                dtadmission = operation.GetTable4Command(
                    insert = string.Format(@"select a.Enquiry,convert(varchar,a.Date,103)Date,a.Student_Mobile,a.Father_Mobile,(a.Name+' '+a.Surname) as Name,a.Acadmic_YearStd,b.standard_name,c.Course_name,fathermobileno1
,case when a.Self !='--SELECT--' then Self else Reference end 'TypesOfEnquiry',case when a.Checkbox=1 then 'Interest' when a.Checkbox=2 then 'NotInterest' when a.Checkbox=3 then 'WrongData' when a.Checkbox=4 then 'Admitted' when a.Checkbox=5 then 'ALL'  end 'Reports',isnull(CONVERT(varchar,d.Date,103),'--') RemarkDate from tblStandardmaster b,tblcoursemasters c ,tblenquirymaster a left join tblEnqiryRemark d on a.Enquiry=d.EnqiryID
where a.Standard=b.standard_name and a.Course=c.Course_name {0} {1} and {2} order by a.Enquiry ", std, cor, condition));
            }

            else
            {
                dtadmission = operation.GetTable4Command(
            insert = string.Format(@"select a.Enquiry,convert(varchar,a.Date,103)Date,a.Student_Mobile,a.Father_Mobile,(a.Name+' '+a.Surname) as Name,a.Acadmic_YearStd,b.standard_name,c.Course_name,fathermobileno1
,case when a.Self !='--SELECT--' then Self else Reference end 'TypesOfEnquiry',case when a.Checkbox=1 then 'Interest' when a.Checkbox=2 then 'NotInterest' when a.Checkbox=3 then 'WrongData' when a.Checkbox=4 then 'Admitted' end 'Reports',isnull(CONVERT(varchar,d.Date,103),'--') RemarkDate from tblStandardmaster b,tblcoursemasters c ,tblenquirymaster a left join tblEnqiryRemark d on a.Enquiry=d.EnqiryID
where a.Standard=b.standard_name and a.Course=c.Course_name {0} {1} and a.Checkbox='{2}' and {3} order by a.Enquiry", std, cor, year, condition));
            }
       

          if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Enquiry"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.SelfMobile = Convert.ToString(row["Student_Mobile"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToString().ToUpper();
                    bussiness.Acadmicyear = Convert.ToString(row["Acadmic_YearStd"]).ToString().ToUpper();
                    bussiness.Classname = Convert.ToString(row["standard_name"]).ToString().ToUpper();
                    bussiness.Subject = Convert.ToString(row["Course_name"]).ToString().ToUpper();
                    bussiness.Reference = Convert.ToString(row["TypesOfEnquiry"]).ToString().ToUpper();
                    bussiness.MotherMobile = Convert.ToString(row["fathermobileno1"]);
                    bussiness.Remark2 = Convert.ToString(row["Reports"]).ToString().ToUpper();
                    bussiness.Datenew = Convert.ToString(row["RemarkDate"]);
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
    public static string viewfile()
    {
        try
        {
            OperationClass op = new OperationClass();
            DataTable dtr = new DataTable();
            dtr = (DataTable)HttpContext.Current.Session["dt"];
            createTDSRegister(dtr, "EnquiryReport", "Enquiry_REGISTER", 0);
        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }
    public static void createTDSRegister(System.Data.DataTable dtadmission, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dtadmission.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dtadmission.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dtadmission.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px' color='red'><b>" + SchoolName + "</b></font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");
                sb.Append("</td></TR><TR>");
                sb.Append("<Td style='border:1px solid black;text-align:center; '><b>SR_No</b></td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 5 || z == 6 || z == 7 ||  z == 9 ||  z == 10 || z == 11)
                        {
                            sb.Append("<Td style='border:1px solid black;'>");
                            sb.Append("<B>");
                            sb.Append(dtadmission.Columns[z].ColumnName.ToString().ToUpper());
                            sb.Append("</B>");
                            sb.Append("</Td>");
                        }
                    }
                    sb.Append("</TR>");
                    int sr = 1;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        sb.Append("<TR style='border:1px solid black;'>");
                        sb.Append("<td>"+sr+"</td>");
                        sr++;
                        for (int i = 0; i <= columncount - 1; i++)
                        {
                            if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 6 || i == 7 || i == 9|| i == 10 || i == 11)
                            {
                                sb.Append("<Td style='border:1px solid black;'>");
                                if (i == 3)
                                {
                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString().ToUpper());
                                    sb.Append(",");
                                    sb.Append(row[8].ToString() == "" ? "-" : row[8].ToString().ToUpper());
                                     }
                                else
                                {
                                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString().ToUpper());
                                }
                                sb.Append("</Td>");
                            }
                        }
                        sb.Append("</TR>");
                    }
                }
      
                sb.Append("</Table>");
                sb.Append("</font>");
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
        catch (Exception ex)
        {

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Button1.Enabled = false;
        ExportToWord(sender, e);
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        if (dt.Rows.Count > 0)
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");

            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            
                context.Response.Write("<Td align='center'  >");
                //context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'><b>SMT SHYAMPATIDEVI MISHRA EDUCATIONAL TRUST</b></span><br/>");
                context.Response.Write("<span style='font-size:13.0pt; font-family:Times New Roman;'red' align='center'><b>SHREE SANATAN DHARAM VIDYALAYA & JR. COLLEGE</b></span>");
                context.Response.Write("<Td align='center'><br/>");
                //context.Response .Write("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;RAJARSHI SHAHU MAHARAJ ROAD,BMC SCHOOL BLDG.,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;TELLI GALLI,ANDHERI(E),MUMBAI- 400069.");
                //context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 02226833455/02226840822</span></Td></Tr>");
                context.Response.Write("</Td></Tr></TABLE>");
                context.Response.Write("</header>");
            
            Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["standard_name"];
            if (HttpContext.Current.Session["BatchFor"] != null)
            {
              //  context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["standard_name"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["standard_name"].ToString() + "</b></font></div>");
            }
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
           // context.Response.Write("<Td style='border:1px solid black;text-align:center; '><b>SR_No</b></td>");
            int coulumncount = 0;
            if (dt.Rows.Count <= 65536)
            {
                DataTable dtmain = new DataTable();
                dtmain.Columns.Add("ID", typeof(string));
                dtmain.Columns.Add("DATE", typeof(string));
                dtmain.Columns.Add("NAME", typeof(string));
                //dtmain.Columns.Add("FatherName", typeof(string));
                dtmain.Columns.Add("FATHERMOBILENO", typeof(string));
                dtmain.Columns.Add("SELFMOBILENO", typeof(string));
                dtmain.Columns.Add("CLASS", typeof(string));
                dtmain.Columns.Add("SUBJECT", typeof(string));
                dtmain.Columns.Add("ACADMICYEAR", typeof(string));
                dtmain.Columns.Add("TYPEOFENQUIRY", typeof(string));
               // dtmain.Columns.Add("FatherMobile1", typeof(string));
                dtmain.Columns.Add("REPORTSOF", typeof(string));
                dtmain.Columns.Add("LASTCALLING", typeof(string));

              //  int sr =1;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //context.Response.Write("<td>" + sr + "</td>");
                    //sr++;
                    dtmain.Rows.Add(Convert.ToString(dt.Rows[i]["Enquiry"]),
                    Convert.ToString(dt.Rows[i]["Date"]),
                    Convert.ToString(dt.Rows[i]["Name"]).ToString().ToUpper(),
                    //Convert.ToString(dt.Rows[i]["Fathername"]),
                    Convert.ToString(dt.Rows[i]["Father_Mobile"]) +" -/- "+ Convert.ToString(dt.Rows[i]["fathermobileno1"]),
                    Convert.ToString(dt.Rows[i]["Student_Mobile"]),
                    Convert.ToString(dt.Rows[i]["standard_name"]),
                    Convert.ToString(dt.Rows[i]["Course_name"]),
                    Convert.ToString(dt.Rows[i]["Acadmic_YearStd"]),
                    Convert.ToString(dt.Rows[i]["TypesOfEnquiry"]),
                   // Convert.ToString(dt.Rows[i]["fathermobileno1"]),
                    Convert.ToString(dt.Rows[i]["Reports"]),
                    Convert.ToString(dt.Rows[i]["RemarkDate"]));
                }
                if (Convert.ToString(Request.QueryString["column"]) != "")
                    coulumncount = dtmain.Columns.Count - Convert.ToInt32(Request.QueryString["column"]);
                else
                    coulumncount = dtmain.Columns.Count;
                for (int z = 0; z < coulumncount; z++)
                {
                    context.Response.Write("<Td>");
                    context.Response.Write("<B>");
                    context.Response.Write(dtmain.Columns[z].ColumnName);
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
                context.Response.Write("</TR>");
                foreach (DataRow row in dtmain.Rows)
                {
                    context.Response.Write("<TR>");
                    for (int i = 0; i <= coulumncount - 1; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write(row[i].ToString().ToUpper());
                        context.Response.Write("</Td>");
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
  }

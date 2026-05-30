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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System;
public partial class ENQUIRY_EnquiryStudentList : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingDetails(string startdate, string enddate)
    {
        string condition = "";
        string insert = "";
        string order = "";
        //string stdate = startdate;
        //string endate = enddate;
        HttpContext.Current.Session["stdate"] = startdate;
        HttpContext.Current.Session["endate"] = enddate;
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,Date,101),'" + startdate + "')=0";
                order = " order by aconvert(varchar,Date,103) asc";
            }

           if (startdate != "" && enddate != "")
           {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateto.ToString("MM/dd/yyyy"); 
                condition = condition + "DATEDIFF(d,convert(varchar,Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,Date,101),'" + enddate + "')>=0";
                order = " order by a convert(varchar,Date,103) asc";
           }
           insert = string.Format(@"select Enq_Id, isnull(CONVERT(varchar,Date,103),'')Date,Stu_Name,
case 
when gender= '1' THEN 'BOY' 
WHEN gender= '2' THEN 'GIRL'    else gender end as gender,upper(Stu_Standard)Stu_Standard, Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,Parent_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm,reference from EnquiryRegistration where acadmic_year={0} and {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
           
           dt = op.GetTable4Command(insert);         
           if (dt.Rows.Count > 0)
           {              

               foreach (DataRow dr in dt.Rows)
               {
                   BusinessEntities bs = new BusinessEntities();

                // bs.Enqid = Convert.ToInt32(dr["Enq_Id"]);
                   bs.EnqDate = Convert.ToString(dr["Date"]);
                   bs.EnyStuName = Convert.ToString(dr["Stu_Name"]).ToUpper();
                   bs.Stdand = Convert.ToString(dr["Stu_Standard"]).ToUpper();
                   bs.Gender = Convert.ToString(dr["gender"]).ToUpper();
                   bs.StuDob = Convert.ToString(dr["Stu_DOB"]);
                  bs.StuSchool = Convert.ToString(dr["Stu_School"]).ToUpper();
                  bs.StuAge = Convert.ToInt32(dr["Stu_Age"]);
                   bs.ParentName = Convert.ToString(dr["Parent_Name"]).ToUpper();
                   bs.ContactNo = Convert.ToString(dr["Stu_ContactNo"]);
                  bs.StuAddress = Convert.ToString(dr["Stu_Address"]).ToUpper();
                   bs.StuComment = Convert.ToString(dr["Stu_Comment"]).ToUpper();
                   bs.Reference = Convert.ToString(dr["reference"]).ToUpper();
                   if (Convert.ToString(dr["AdmissionConfirm"]) == "1")
                   {
                       bs.Confirm = "Yes";

                   }
                   else
                   {
                       bs.Confirm = "No";
                   }

                
                   ilist.Add(bs);
                   HttpContext.Current.Session["EnquiryStudentlist"] = dt;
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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            ENQUIRY_EnquiryStudentList pr = new ENQUIRY_EnquiryStudentList();                    
            DataTable dtenquiry = (DataTable)HttpContext.Current.Session["EnquiryStudentlist"];
            pr.createhtml(dtenquiry, "EnquiryStudentList", "Enquiry Student List Report", 0);

        }
        catch (Exception m)
        {
            throw;
        }
    }
    public void createhtml(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();                     
            StringBuilder sb = new StringBuilder();
            string startdate = (string)HttpContext.Current.Session["stdate"];
            string enddate = (string)HttpContext.Current.Session["endate"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + startdate + " -" + enddate + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    sb.Append("<B>");

                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td align='left'>");
                        sb.Append(row[i].ToString() == "" ? " " : row[i].ToString());
                        sb.Append("</Td>");

                    }
                    count++;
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

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }

}
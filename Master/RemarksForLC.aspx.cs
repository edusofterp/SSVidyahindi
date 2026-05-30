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
public partial class Master_RemarksForLC : System.Web.UI.Page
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
    public static string InsertupdateOtherFeeDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[1] == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from tblLCRemarks where Lc_Remark='{0}') begin 
                insert into tblLCRemarks(Lc_Remark, Created_On,Created_By) 
                values('{0}', GETDATE(),{1}) select 100 end else begin select 333 end",
                ilist[0],  HttpContext.Current.Session["UserID"]);


            }
            else
            {

                insertstatement = string.Format(@"if  exists(select * from tblLCRemarks where ID={2})
                begin update tblLCRemarks set  Lc_Remark='{0}' ,Modified_on=GETDATE(), Modified_By={3}  where ID='{2}' 
                select 50 end else begin select 333 end",
                ilist[0], ilist[1], ilist[2], HttpContext.Current.Session["UserID"]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

   //start a-r
    [WebMethod]
    public static void Print()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Master_RemarksForLC pr = new Master_RemarksForLC();
            DataTable Details = (DataTable)HttpContext.Current.Session["Lc_Remark"];
            pr.getprint(Details, "RemarksForLC", "Remarks For LC", 0);

        }
        catch (Exception m)
        {
            throw;
        }
    }
    public void getprint(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass soni = new OperationClass();
            StringBuilder sb = new StringBuilder();
            DataView dvfilter = new DataView(dt);
            DataTable rahul = dvfilter.ToTable(true, "Lc_Remark");
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                soni.AcadmicYear();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");

            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = rahul.Columns.Count - MinusColumn;
            string Address = soni.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

            if (rahul.Rows.Count <= 65536)
            {
                string address = soni.ExecuteScalar4Command(@"select Address from tblcompanymaster");
                string school = soni.ExecuteScalar4Command(@"select CompanyName from tblcompanymaster");
                sb.Append("<table><tr> <td style='font-family:Book Antiqua;'>  Printed By : " + Convert.ToString(HttpContext.Current.Session["Name"]) + "&nbsp; Printed On : " + DateTime.Today.ToString("dd-MM-yyyy") + "</td> <td style='width:50%;'> </td></tr> </table>");
                sb.Append("<table><tr> </td> <td rowspan=1> <img style='width:85px; margin:0px; height:80px;' src=\"" + soni.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td> <td rowspan=1 style='width:10%'>  </td>  <td style='font-weight:bold; font-family:Book Antiqua;' align='center'><span style='font-size:150%;'>" + school + "</span><br>" + address + "</td>  </tr> </table>");
                sb.Append("<table border='0px;'><tr> <td style='width:59.99%'> </td> <td style='font-weight:bold; font-family:Book Antiqua;' align='center'>Remark For LC<br> Academic Year : " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td>   </tr> </table> ");
                sb.Append("<table align='center' border='1px;'  class='data-table' style='width:100%;border-collapse: collapse;border-color: black;'>");
                sb.Append(" <tr>");

                //sb.Append(" <td colspan=3 style='font-weight:bold; font-family:Book Antiqua;'  align='center'> Acadmic Year : " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td>");               
                sb.Append("</td></TR><TR>");
                sb.Append("<Td style=width:2%; 'font-weight:bold; font-family:Book Antiqua;'  align='center'><B>Sr. No.</B></Td>");
                sb.Append("<Td align='center' style='width:15%;font-weight:bold;font-weight:bold; font-family:Book Antiqua;'><B>Remarks</B></Td>");
                //sb.Append("<Td align='center' style='width:15%;font-weight:bold;font-weight:bold; font-family:Book Antiqua;'><B>GovIndexNo</B></Td>");
                //sb.Append("<Td align='center' style='width:15%;font-weight:bold;font-weight:bold; font-family:Book Antiqua;'><B>Address</B></Td>");

                //sb.Append("<Td align='center' style='width:15%;font-weight:bold;font-weight:bold; font-family:Book Antiqua;'><B>Contact_No</B></Td>");



                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in rahul.Rows)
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



    //end 




    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "0")
            {
                sql = string.Format(@"select ID,lc_Remark as Remarks from tblLCRemarks order by Remarks");
            }
            else
            {
                sql = string.Format(@"select ID,lc_Remark as Remarks from tblLCRemarks where ID={0}", ID);
            }
            DataTable dt = opration.GetTable4Command(sql);
            HttpContext.Current.Session["Remarks"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.UniformType = Convert.ToString(row["Remarks"]);
                    //bussiness.AadharNo = Convert.ToString(row["EndNo"]);
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.monthfee = Convert.ToDecimal(row["ProspectusFee"]);
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
            throw;
        }
        return ilist;
    }
}
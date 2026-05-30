using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class HR_detailforstaffidcard : System.Web.UI.Page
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


         if (Request.QueryString["Name"] == "DETAIL FOR STAFF ID CARD PRINT")
            normalexcelfilestudentlist("0");
        else if (Request.QueryString["Name"] == "Student List")
            normalexcelfilestudentlist("0");
    }

    [WebMethod]
    public static List<BusinessEntities> fngetgropdetails(string group)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable data = new DataTable();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = "", StrResult = "";
            if (group == "YYY")
            {
                selectstatment = string.Format(@"select distinct department 'group' ,name 'Name' , designation,convert(varchar(50),dob,103)DOB,BLoodGroup ,ContactNo ,Address,Email,imagepath from tbl_HRstaffnew where  isnull(iscancelled,0)!=1 ");
            }
            else
            {

                selectstatment = string.Format(@"select distinct department 'group',name 'Name' , designation,convert(varchar(50),dob,103)DOB,BLoodGroup ,ContactNo ,Address,Email,imagepath from tbl_HRstaffnew  where department='{0}' and  isnull(iscancelled,0)!=1", group);
            }
            
          

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            data = dtdetails.DefaultView.ToTable(true, "Name", "designation", "BLoodGroup", "DOB", "ContactNo", "Address", "Email");


            HttpContext.Current.Session["dtstaffidcard"] = data;

            if (dtdetails.Rows.Count > 0)
            {
                foreach (DataRow row in dtdetails.Rows)
                {

                    BusinessEntities business = new BusinessEntities();

                    business.Name = Convert.ToString(row["Name"]);
                    business.Destination = Convert.ToString(row["designation"]);
                    business.BirthDate = Convert.ToString(row["DOB"]);
                    business.ContactNo = Convert.ToString(row["ContactNo"]);
                    business.Address = Convert.ToString(row["Address"]);
                    business.Email = Convert.ToString(row["Email"]);
                    business.BankName = Convert.ToString(row["BLoodGroup"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["BLoodGroup"]).ToUpper();
                    business.Imagepath = Convert.ToString(row["imagepath"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string fngetgrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strre = "";
        try
        {
            string selectstatment = string.Format(@"select distinct  Department,Departmentcode from tbl_departmentmaster");

            DataTable dt = opration.GetTable4Command(selectstatment);
            strre = opration.ConvertDataTableTojSonString(dt);

        }
        catch (Exception)
        {
        }
        return strre;
    }


    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dtstaffidcard"];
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
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Name"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                   
                   context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Name </b></td>");
                    context.Response.Write("<td><b>Designation</b></td>");
                    context.Response.Write("<td><b>Blood Group</b></td>");
                    context.Response.Write("<td><b>Date of Birth</b></td>");
                    context.Response.Write("<td><b>Contact No</b></td>");
                    context.Response.Write("<td><b>Address</b></td>");
                    context.Response.Write("<td><b>E-mail id</b></td>");
                  
                    context.Response.Write("</TR>");

                    int countp = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td>" + countp + "</Td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        countp++;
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
}
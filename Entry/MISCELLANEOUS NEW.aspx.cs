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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Windows.Forms;

public partial class Entry_MISCELLANEOUS_NEW : System.Web.UI.Page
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
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            if (student.Trim() != "")
            {
                string idcard = operation.ExecuteScalar4Command(string.Format(@"select Other_Fee from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", student, HttpContext.Current.Session["Year"]));

                if (idcard == "0.00")
                {

                    string sqlgetstudent = string.Format(@"select distinct b.Other_Fee,applicant_type, surname,name,father_name,
batch_code,class_name,isnull(gr_number,0)gr_number,roll_number,division from tbladmissionfeemaster a,tblbatchmaster b  where lower(applicant_type)!='new' and 
applicant_type='{0}' and a.acadmic_year={1} and isnull(iscancelled,0)=0 and a.Acadmic_Year=b.Acadmic_Year",
                           student, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                    if (dtadmission.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtadmission.Rows)
                        {
                            BusinessEntities bussiness = new BusinessEntities();
                            bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.FatherName = Convert.ToString(row["Father_name"]);
                            bussiness.SurName = Convert.ToString(row["surname"]);
                            bussiness.GRNumber = Convert.ToString(row["Other_Fee"]);
                            bussiness.strClass = Convert.ToString(row["class_name"]);
                            bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                            bussiness.Division = Convert.ToString(row["division"]);
                            bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                            ilist.Add(bussiness);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Already Paid");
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
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {

        string strResult = "Error";
        OperationClass operationclass = new OperationClass();


        try
        {
            
            string insertstatement = "";
            if (ilist[12] == "1")
            {
                insertstatement = string.Format(@"if exists (Select * from tbladmissionfeemaster where applicant_type='{1}')
begin update tbladmissionfeemaster set 
Other_Fee='{2}' where applicant_type='{1}' select 1 end else begin select 2 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
         ilist[0], ilist[1]);
       

                strResult = operationclass.ExecuteScalar4Command(insertstatement);


            }
            else { }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
  
    }
    [WebMethod]
    public static string GetAuthorList()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"select id,upper(SurName+' '+Name+' '+Father_Name) as 'Name',class_name,Division,Roll_Number,IDCard,Applicant_type from tbladmissionfeemaster 
where Acadmic_Year={0} and IDCard!='0.00'",HttpContext.Current.Session["year"]);
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}
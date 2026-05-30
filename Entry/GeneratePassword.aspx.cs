using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class Home_GeneratePassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static string UpdatePassword(string BatchID, string Standard, string Divison, string Student)
    {
        string strResult = "";
        string condition = "";
        OperationClass operationclass = new OperationClass();
        if (BatchID != "Select" && BatchID != "0" && BatchID.ToLower() != "yyy")
        {
            if (BatchID.ToLower() != "yyy")
            {
                condition = " and a.batch_code = '" + BatchID + "'";
            }
        }
        if (Standard != "" && Standard != "0" && Standard.ToLower() != "yyy" && Standard != "Select")
        {
            condition += " and a.class_name=ltrim(rtrim('" + Standard + "'))";
        }
        if (Divison != "" && Divison != "0" && Divison != "null" && Divison.ToLower() != "yyy" && Divison != "Select")
        {
            condition += " and lower(a.division)='" + Divison + "'";
        }
        if (Student.ToLower() != "yyy" && Student != "0" && Student != "null")
        {

            condition += " and student_code='" + Student + "'";

        }
        string selectQuery = string.Format(@"Select distinct applicant_type,a.Form_Number,logincode from tbladmissionfeemaster a,tblstudentmaster b
where --PasswordRaw is null and ParentsUserName is null 
--and 

logincode=''
and a.applicant_type=b.student_code and a.applicant_type!='new' {0} ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = operationclass.GetTable4Command(selectQuery);

        if (dt.Rows.Count > 0)
        {
            strResult = "100";
            foreach (DataRow row in dt.Rows)
            {
                string studentlogin = operationclass.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(rtrim(ltrim(Name)),1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(rtrim(ltrim(SurName)),1,2)) 
AS 'PASSWORD' from tbladmissionfeemaster where form_number='{0}' and applicant_type='{1}' and acadmic_year='{2}' ", row["Form_Number"], row["applicant_type"],Convert.ToInt32(HttpContext.Current.Session["year"])));


                string updateStatemet = operationclass.ExecuteScalar4Command(string.Format(@"Update tblstudentmaster set logincode='{2}' where  Student_Code='{1}'", row["Form_Number"], row["applicant_type"], studentlogin));
            }
        }
        else {
            strResult = "-100";
        }
        return strResult;

    }





}
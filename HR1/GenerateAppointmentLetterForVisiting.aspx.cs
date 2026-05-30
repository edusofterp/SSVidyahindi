using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_GenerateAppointmentLetterForVisiting : System.Web.UI.Page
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
    public static string GetCandidate(string CandidateId, int Status)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        if (Status == 1) 
        {
            // Update in database
            qry = string.Format(@"UPDATE tbl_HROfferLatter 
SET AppointmentLetter_Issued = {0}, AppointmentCreated_On = GETDATE(), AppointmentCreated_By = {1}, AcademicYear = {2}
WHERE Candidate_Id = {3}; SELECT '1';", 1,
              Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()),
              Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()),
              CandidateId);
            strResult = operation.ExecuteScalar4Command(qry);
        }
        else
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            // fetch records
            qry = string.Format(@"SELECT distinct a.Id, b.Post, b.Name, b.Gender, b.MarritalStatus,e.batchcode,e.class,isnull(f.subject_title,'')as subject,f.day,
convert(char(5),startTime,108)startTime,convert(char(5),EndTime,108)EndTime,
CONVERT(varchar, a.Joining_Date, 103) as 'Joining_Date', a.Package,c.acadmicyear, c.CompanyName, c.Address
FROM tbl_HROfferLatter a,
 tbl_HRInterviewMaster b,
  tblcompanymaster c,tblProfessorSubjectDetails d,tblbatchmaster_new e,tbltimetabledetails f
where a.Candidate_Id = b.Id and d.acadamic_year=e.acadmic_year and d.batch_Id=e.batch_ID AND a.Candidate_Id = {0} 
and a.AcademicYear= c.CompanyCode and a.Candidate_Id=d.Professor_Id and d.Professor_Id=f.Professor_Id", CandidateId);
            dt = operation.GetTable4Command(qry);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        return strResult;
    }
}
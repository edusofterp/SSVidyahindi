using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Entry_Newgracemarkentry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<BusinessEntities> fngetsem_(string BatchCode, string strclass, string Div)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select A.EXAM_ID,A.EXAM_NAME,A.ID from TBL_EXAM_MASTER A
JOIN
(select Semester from tblstudentmarksdetails where Acadmic_year={0} and Batch_Code='{1}' and Class_Id='{2}' and Division='{3}') B
on A.EXAM_ID=B.Semester GROUP BY A.EXAM_ID,A.EXAM_NAME,A.ID ORDER BY A.ID", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass, Div);
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["EXAM_ID"]);

                bussiness.Exam = Convert.ToString(row["EXAM_NAME"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
 
        try
        {
        
                sql = string.Format(@"select A.BatchCode, A.batchId from tblbatchcodemaster A
JOIN
tblstudentmarksdetails B
on A.BatchCode=B.Batch_Code AND A.acadmic_year=B.Acadmic_year
WHERE A.acadmic_year={0}  GROUP BY A.BatchCode, A.batchId,A.seqence_no ORDER BY A.seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
 

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string GetMaxMarksone(string SubjectCode, Int32 Exam, Int32 Semester, string BatchCode, string strclass)

    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string MaxMarks = "0";
        try
        {

            MaxMarks = opration.ExecuteScalar4Command(string.Format(@"select MaxMarks from tblCourseMaster where title='{0}' and exam={1} and semester={2} and BatchCode='{3}' and class_name='{4}' and acadmic_year={5}", SubjectCode, Exam, Semester, BatchCode, strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (MaxMarks == "")
                MaxMarks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return MaxMarks;
    }

    [WebMethod]
    public static List<BusinessEntities> getdata(string ClassID, Int32 Semester, string SubjectCode, string Division, string studentcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            DataTable dt = operation.GetTable4Command(string.Format(@"EXEC sp_GetFailStudentReport @AcadmicYear={0}, @ClassName='{1}', @Division='{2}'", year, ClassID, Division));

            if (dt.Rows.Count > 0)
            {
                DataView dv = dt.DefaultView;
                // Only show FAIL status
                string filter = "Status = 'FAIL'";

                // SubjectCode filter removed as per user request
                if (studentcode.ToUpper() != "YYY") filter += " AND StudentCode = '" + studentcode + "'";

                dv.RowFilter = filter;
                DataTable filteredDt = dv.ToTable();

                if (filteredDt.Rows.Count > 0)
                {
                    System.Text.StringBuilder strResult = new System.Text.StringBuilder();

                    // Updated Header Layout with SR NO
                    strResult.Append("<TR style='background-color: #00868a; color: white; font-weight: bold;'>");
                    strResult.Append("<th style='width: 5%; text-align:center;'>SR NO</th>");
                    strResult.Append("<th style='width: 8%; text-align:center;'>ROLL NO</th>");
                    strResult.Append("<th style='width: 10%; text-align:center;'>CODE</th>");
                    strResult.Append("<th style='width: 25%; text-align:center;'>NAME</th>");
                    strResult.Append("<th style='width: 12%; text-align:left;'>SUBJECT</th>");
                    strResult.Append("<th style='width: 15%; text-align:center;'>AVG MARKS</th>");
                    strResult.Append("<th style='width: 10%; text-align:center;'>GRACE</th>");
                    strResult.Append("<th style='width: 15%; text-align:center;'>TOTAL / MIN</th>");
                    strResult.Append("</TR>");

                    int idtxt = 0;
                    int srNo = 0;
                    
                    // Grouping data by StudentCode to calculate rowspans
                    var studentGroups = filteredDt.AsEnumerable()
                                        .GroupBy(r => r["StudentCode"].ToString())
                                        .ToList();

                    foreach (var group in studentGroups)
                    {
                        srNo++;
                        int rowCount = group.Count();
                        bool isFirstRow = true;
                        string bgColor = (srNo % 2 == 0) ? "#f9f9f9" : "#ffffff";

                        foreach (DataRow row in group)
                        {
                            idtxt++;
                            string name = row["NAME"].ToString();
                            string roll = row["Roll_Number"].ToString();
                            string stuCode = row["StudentCode"].ToString();
                            string subCode = row["subjectCode"].ToString();
                            string avgMarks = row["HalfMarks"].ToString();
                            string grace = row["gra_marks"].ToString();
                            string halfMax = row["HalfMax"].ToString();
                            string halfMin = row["HalfMin"].ToString();
                            
                            int total = Convert.ToInt32(avgMarks == "" || avgMarks == "A" ? "0" : avgMarks) + Convert.ToInt32(grace == "" ? "0" : grace);

                            strResult.Append("<TR style='background-color:" + bgColor + ";'>");
                            
                            if (isFirstRow)
                            {
                                strResult.Append("<td rowspan='" + rowCount + "' align='center' style='border: 1px solid #ddd; vertical-align: middle;'>" + srNo + "</td>");
                                strResult.Append("<td rowspan='" + rowCount + "' align='center' style='border: 1px solid #ddd; vertical-align: middle;'>" + roll + "</td>");
                                strResult.Append("<td rowspan='" + rowCount + "' align='center' style='border: 1px solid #ddd; vertical-align: middle;'>" + stuCode + "</td>");
                                strResult.Append("<td rowspan='" + rowCount + "' align='left' style='border: 1px solid #ddd; vertical-align: middle;'>" + name + "</td>");
                                isFirstRow = false;
                            }

                            strResult.Append("<td align='left' style='border: 1px solid #ddd;'>" + row["Title"].ToString() + "</td>");
                            strResult.Append("<td align='center' style='border: 1px solid #ddd;'><input readonly value='" + avgMarks + "' class='standard_seq' style='width: 35px; background-color: #abffd0; text-align:center;'> / " + halfMax + "</td>");
                            strResult.Append("<td align='center' style='border: 1px solid #ddd;'><input id='textgrace_" + stuCode + "_" + subCode + "_" + idtxt + "' value='" + grace + "' class='standard_seq' style='width: 40px; text-align:center;' onkeydown=\"fn_insertmarks(event,this.id,this.value," + halfMax + "," + subCode + ",'" + stuCode + "','" + roll + "'," + year + "," + subCode + ")\" oninput=\"CalculateTotalNew(this, '" + avgMarks + "')\"></td>");
                            strResult.Append("<td align='center' style='border: 1px solid #ddd;'><input readonly id='txttotal_" + idtxt + "' value='" + total + "' class='standard_seq1' style='width: 40px; text-align:center;'> / " + halfMin + "</td>");
                            strResult.Append("</TR>");
                        }
                    }

                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.Name = strResult.ToString();
                    ilist.Add(bussinesss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> insertmarks(string BatchCode, string SubjectCode, Int32 Semester, string ExamID, string studentCode, string ClassID, string Division, string marks, string roll, string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        ExamID = "0";
        string insertstatement = "";
        insertstatement = string.Format(@"if exists (select * from tblstudentGrace_Details  where  Acadmic_year={9} and StudentCode={3} and subjectcode={7} and Semester={6} and Exam={5})
begin 
update tblstudentGrace_Details set Marks='{8}',Modified_on=getdate(),Modified_by={10} where  Acadmic_year={9} and StudentCode={3} and subjectcode={7} and Semester={6} and Exam={5}
end
else
begin
insert into tblstudentGrace_Details (Batch_Code,Class_Id,Division,StudentCode,Roll_Number,Exam,Semester,subjectcode,Marks,Acadmic_year,Created_by,Created_on)
values ('{0}','{1}','{2}',{3},{4},'{5}',{6},
'{7}','{8}',{9},{10},getdate())
end", BatchCode,
    ClassID,
    Division,
    studentCode,
    roll,
    ExamID,
    Semester,
    SubjectCode,
    marks,
    year,
    Convert.ToInt32(HttpContext.Current.Session["UserID"]));

        string strResult = opration.ExecuteScalar4Command(insertstatement);

        return ilist;
    }
    [WebMethod]
    public static List<FailStudentReportDTO> GetFailStudentData(int AcadmicYear, string ClassName, string Division)
    {
        List<FailStudentReportDTO> ilist = new List<FailStudentReportDTO>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"EXEC sp_GetFailStudentReport @AcadmicYear={0}, @ClassName='{1}', @Division='{2}'", AcadmicYear, ClassName, Division));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    FailStudentReportDTO dto = new FailStudentReportDTO();
                    dto.Name = Convert.ToString(row["NAME"]);
                    dto.RollNumber = Convert.ToString(row["Roll_Number"]);
                    dto.StudentCode = Convert.ToString(row["StudentCode"]);
                    dto.SubjectCode = Convert.ToString(row["subjectCode"]);
                    dto.MaxMarks = Convert.ToString(row["MaxMarks"]);
                    dto.MinMarks = Convert.ToString(row["MinMarks"]);
                    dto.Marks = Convert.ToString(row["Marks"]);
                    dto.GraceMarks = Convert.ToString(row["gra_marks"]);
                    dto.HalfMax = Convert.ToString(row["HalfMax"]);
                    dto.HalfMin = Convert.ToString(row["HalfMin"]);
                    dto.HalfMarks = Convert.ToString(row["HalfMarks"]);
                    dto.Status = Convert.ToString(row["Status"]);
                    ilist.Add(dto);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string SaveGraceMarks(string StudentCode, string SubjectCode, string Marks, string ClassName, int AcadmicYear, string RollNumber, string Division, int Semester, string ExamID)
    {
        OperationClass opration = new OperationClass();
        try
        {
            int UserID = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
            string query = string.Format(@"
                IF EXISTS (SELECT 1 FROM tblstudentGrace_Details WHERE StudentCode='{0}' AND subjectcode='{1}' AND Class_Id='{3}' AND Acadmic_year={4} AND Semester={7} AND Exam='{8}')
                BEGIN
                    UPDATE tblstudentGrace_Details SET Marks='{2}', Modified_on=getdate(), Modified_by={9} WHERE StudentCode='{0}' AND subjectcode='{1}' AND Class_Id='{3}' AND Acadmic_year={4} AND Semester={7} AND Exam='{8}'
                END
                ELSE
                BEGIN
                    INSERT INTO tblstudentGrace_Details (Batch_Code, Class_Id, Division, StudentCode, Roll_Number, Exam, Semester, subjectcode, Marks, Acadmic_year, Created_by, Created_on)
                    VALUES ('', '{3}', '{6}', '{0}', '{5}', '{8}', {7}, '{1}', '{2}', {4}, {9}, getdate())
                END", StudentCode, SubjectCode, Marks, ClassName, AcadmicYear, RollNumber, Division, Semester, ExamID, UserID);

            opration.ExecuteScalar4Command(query);
            return "Success";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}

public class FailStudentReportDTO
{
    public string Name { get; set; }
    public string RollNumber { get; set; }
    public string StudentCode { get; set; }
    public string SubjectCode { get; set; }
    public string MaxMarks { get; set; }
    public string MinMarks { get; set; }
    public string Marks { get; set; }
    public string GraceMarks { get; set; }
    public string HalfMax { get; set; }
    public string HalfMin { get; set; }
    public string HalfMarks { get; set; }
    public string Status { get; set; }
}

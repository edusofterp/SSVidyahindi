using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public class studentdata
{
    public studentdata()
    {
        _sem = new List<semesters>();
    }
    public string Roll_Number { get; set; }
    public string Applicant_type { get; set; }
    public string NAME { get; set; }
    public List<semesters> _sem { get; set; }
}

public class semesters
{
    public semesters()
    {
        _marks = new List<studentMarks>();
    }
    public string Semester { get; set; }
    public string newsqsem { get; set; }
    public string ExamName { get; set; }
    public string atendence { get; set; }
    
    public List<studentMarks> _marks { get; set; }
}

public class studentMarks
{
    public string subjectCode { get; set; }
    public string Title { get; set; }
    public string MinMarks { get; set; }
    public string MaxMarks { get; set; }
    public string group_id { get; set; }
    public string only_For_grade { get; set; }
    public string for_only_display { get; set; }
    public string group_Name { get; set; }
    public string Marks { get; set; }
    public string gm_marks { get; set; }
    public string newsqsem { get; set; }
}
public partial class Examination_ConsolidatedSheets : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static object getdata(string ClassID, Int32 Semester, string Division, string studentcode, bool type)
    {
        OperationClass operation = new OperationClass();
        try
        {

            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            DataTable dt = operation.GetTable4Command(string.Format(@"EXEC Sp_ConsolidatedData @Acadmic_Year={0}, @Class_Name='{1}', @Division='{2}',@Studentcode='{3}'", year, ClassID, Division, studentcode));

            if (dt.Rows.Count > 0)
            {
                List<studentdata> studentdatas = dt.AsEnumerable().GroupBy(r => new
                {
                    Roll = r["Roll_Number"] != DBNull.Value ? r["Roll_Number"].ToString() : null,
                    Name = r["NAME"] != DBNull.Value ? r["NAME"].ToString() : null,
                    Applicant = r["Applicant_type"] != DBNull.Value ? r["Applicant_type"].ToString() : null
                }).Select(studentGroup =>
                {
                    return new studentdata
                    {
                        Roll_Number = studentGroup.Key.Roll,
                        NAME = studentGroup.Key.Name,
                        Applicant_type = studentGroup.Key.Applicant,

                        _sem = studentGroup
                        .GroupBy(x => x["newsqsem"] != DBNull.Value ? x["newsqsem"].ToString() : null)
                        .Select(semGroup =>
                        {
                            return new semesters
                            {
                                newsqsem = semGroup.Key,
                                Semester = semGroup.First()["Semester"] != DBNull.Value
                                    ? semGroup.First()["Semester"].ToString()
                                    : null,
                                ExamName = semGroup.First()["ExamName"] != DBNull.Value
                                    ? semGroup.First()["ExamName"].ToString()
                                    : null,
                                atendence = semGroup.First()["atendence"] != DBNull.Value
                                    ? semGroup.First()["atendence"].ToString()
                                    : null,

                                _marks = semGroup
                                .GroupBy(x => x["subjectCode"] != DBNull.Value ? x["subjectCode"].ToString() : null)
                                .Select(subGroup =>
                                {
                                    return new studentMarks
                                    {
                                        subjectCode = subGroup.Key,

                                        Title = subGroup.First()["Title"] != DBNull.Value
                                            ? subGroup.First()["Title"].ToString()
                                            : null,

                                        MinMarks = subGroup.First()["MinMarks"] != DBNull.Value
                                            ? subGroup.First()["MinMarks"].ToString()
                                            : null,

                                        group_id = subGroup.First()["group_id"] != DBNull.Value
                                            ? subGroup.First()["group_id"].ToString()
                                            : null,

                                        only_For_grade = subGroup.First()["only_For_grade"] != DBNull.Value
                                            ? subGroup.First()["only_For_grade"].ToString()
                                            : null,

                                        for_only_display = subGroup.First()["for_only_display"] != DBNull.Value
                                            ? subGroup.First()["for_only_display"].ToString()
                                            : null,

                                        group_Name = subGroup.First()["group_Name"] != DBNull.Value
                                            ? subGroup.First()["group_Name"].ToString()
                                            : null,

                                        gm_marks = subGroup.First()["gm_marks"] != DBNull.Value
                                            ? subGroup.First()["gm_marks"].ToString()
                                            : null,

                                        newsqsem = subGroup.First()["newsqsem"] != DBNull.Value
                                            ? subGroup.First()["newsqsem"].ToString()
                                            : null,

                                        MaxMarks = subGroup.Sum(x =>
                                        {
                                            int v;
                                            return int.TryParse(
                                                x["MaxMarks"] != DBNull.Value ? x["MaxMarks"].ToString() : "0",
                                                out v) ? v : 0;
                                        }).ToString(),

                                        Marks = subGroup.Sum(x =>
                                        {
                                            int v;
                                            return int.TryParse(
                                                x["Marks"] != DBNull.Value ? x["Marks"].ToString() : "0",
                                                out v) ? v : 0;
                                        }).ToString()
                                    };
                                }).ToList()
                            };
                        }).ToList()
                    };
                }).ToList();

                string html = getHtml(studentdatas, type, ClassID);
                return new { status = true, studentdatas = studentdatas, html = html,Excel= GetExcelData( html,  ClassID,  Semester,  Division) };
            }
            return new { status = false, Message = "Record Not Found!!!" };
        }
        catch (Exception ex)
        {
            return new { status = false, Message = ex.Message };
        }
    }

    public static string getHtml(List<studentdata> studentdata, bool type, string std)
    {
        OperationClass operation = new OperationClass();
        DataTable dtgrade = operation.GetTable4Command(
              "select * from tblGrade_range where std='" + std +
              "' and acadmic_year='" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "'"
          );
        StringBuilder sb = new StringBuilder();
        StringBuilder gpsubjectsb = new StringBuilder();
        StringBuilder maxmarkssb = new StringBuilder();
        StringBuilder avrage = new StringBuilder();


        bool checkGroupSubject = false;
        foreach (var student in studentdata[0]._sem)
        {
            foreach (var mark in student._marks)
            {
                if (mark.group_id != "0")
                {
                    if (student._marks.Where(m => m.group_id == mark.group_id).Count(m => Convert.ToInt32(m.group_id) > 0) > 1)
                    {
                        checkGroupSubject = true; break;
                    }
                }
            }
            if (checkGroupSubject)
                break;
        }

        ///--------------------------Heads-------------------------------------
        sb.AppendLine("<THEAD>");
        int rowspan = checkGroupSubject ? 3 : 2;
        sb.AppendLine("<TR style='background: #20b2aa;font-weight: bold;white-space: nowrap;text-align: center;'><TD rowspan='" + rowspan + "'>SR No</TD><TD  rowspan='" + rowspan + "'>STUDENT NAME</TD><TD  rowspan='" + rowspan + "'>ROLL NO</TD><TD  rowspan='" + rowspan + "'>CODE</TD><TD  rowspan='" + rowspan + "'>EXAM NAME</TD>");

        int priGroupid = 0, grandMaxmarks = 0, BRcolumnCount = 9;
        foreach (var student in studentdata[0]._sem)
        {
            foreach (var mark in student._marks)
            {
                int groupcounttemp = student._marks.Where(m => m.group_id == mark.group_id).Count(m => Convert.ToInt32(m.group_id) > 0);
                if (mark.group_id != "0" && groupcounttemp > 1 && priGroupid != Convert.ToInt32(mark.group_id))
                {

                    var groupdetailsmarks = student._marks.Where(x => x.group_id == mark.group_id).ToList();
                    sb.AppendLine("<TD colspan='" + (groupdetailsmarks.Count + 1) + "'>" + mark.group_Name + "</TD>");
                    BRcolumnCount += groupdetailsmarks.Count + 1;
                    int totalmaxMarks = 0;
                    foreach (var m in groupdetailsmarks)
                    {

                        if (m.only_For_grade == "0")
                        {
                            gpsubjectsb.AppendLine("<TD>" + m.Title + "</TD>");
                            var MaxMarks = getmaxmarks(studentdata[0], m.subjectCode);
                            MaxMarks = RoundDiv2(MaxMarks);
                            totalmaxMarks += MaxMarks;
                            grandMaxmarks += MaxMarks;
                            maxmarkssb.AppendLine("<TD>" + MaxMarks.ToString("D2") + "</TD>");
                        }
                        else
                            maxmarkssb.AppendLine("<TD>Grade</TD>");
                    }


                    if (mark.only_For_grade == "0")
                    {
                        gpsubjectsb.AppendLine("<TD>Total</TD>");
                        maxmarkssb.AppendLine("<TD>" + totalmaxMarks.ToString("D2") + "</TD>");
                    }
                    else
                    {
                        gpsubjectsb.AppendLine("<TD>Total Grade</TD>");
                        maxmarkssb.AppendLine("<TD>-</TD>");
                    }

                    priGroupid = Convert.ToInt32(mark.group_id);
                }
                else if (mark.group_id == "0")
                {
                    BRcolumnCount++;
                    sb.AppendLine("<TD rowspan='" + (checkGroupSubject ? 2 : 1) + "'>" + mark.Title + "</TD>");
                    if (mark.only_For_grade == "0")
                    {
                        var MaxMarks = getmaxmarks(studentdata[0], mark.subjectCode);
                        MaxMarks = RoundDiv2(MaxMarks);
                        grandMaxmarks += MaxMarks;
                        maxmarkssb.AppendLine("<TD>" + MaxMarks.ToString("D2") + "</TD>");
                    }
                    else
                    {
                        maxmarkssb.AppendLine("<TD>Grade</TD>");
                    }
                }
            }
            break;
        }
        sb.AppendLine("<TD rowspan='" + (checkGroupSubject ? 2 : 1) + "'>Total</TD><TD rowspan='" + (checkGroupSubject ? 3 : 2) + "'>Percentage</TD><TD rowspan='" + (checkGroupSubject ? 3 : 2) + "'>Attendance</TD><TD rowspan='" + (checkGroupSubject ? 3 : 2) + "'>Remarks</TD>");
        sb.AppendLine("</TR>");
        if (checkGroupSubject)
            sb.AppendLine("<TR  style='background: #609bcf;font-weight: bold;white-space: nowrap;text-align: center;'>" + gpsubjectsb + "</TR>");

        sb.AppendLine("<TR  style='background: #557cbd;font-weight: bold;white-space: nowrap;text-align: center;'>" + maxmarkssb + "<TD>" + grandMaxmarks.ToString("D2") + "</TD></TR>");

        sb.AppendLine("</THEAD>");
        sb.AppendLine("<TBODY>");
        ///--------------------------Marks Data-------------------------------------
        bool chack = false; priGroupid = 0; bool ChekPass = true;
        for (int i = 0; i < studentdata.Count; i++)
        {
            if (i != 0)
                sb.AppendLine("<TR><TD colspan=" + BRcolumnCount + " style='background: #36b1aa66;'>&nbsp;&nbsp;</TD></TR>");

            var totalmarks = 0; var totalmax = 0; var percentage = 0.0; var marks = 0; var maxmarks = 0; var grade = ""; decimal percent = 0;
            string colorStyle = ""; string title = ""; string titleAvg = "";
            int totalPresent = 0; int totalDays = 0;

            var data = studentdata[i];
            sb.AppendLine("<TR style='white-space: nowrap;text-align: center;vertical-align: top;'><TD rowspan='" + (data._sem.Count + 3) + "'>" + (i + 1) + "</TD><TD rowspan='" + (data._sem.Count + 3) + "' style='text-align: left;'>" + data.NAME + "</TD><TD rowspan='" + (data._sem.Count + 3) + "'>" + data.Roll_Number + "</TD><TD rowspan='" + (data._sem.Count + 3) + "'> " + data.Applicant_type + "</TD>");
            chack = false;
            foreach (var s in data._sem)
            {
                ChekPass = true;
                //------------------marks Appemd--------------------------
                if (chack)
                    sb.AppendLine("<TR style='white-space: nowrap;text-align: center;'>");
                sb.AppendLine("<TD style='text-align: left;'>" + s.ExamName + "</TD>");

                foreach (var m in s._marks)
                {

                    int groupcounttemp = s._marks.Where(mm => mm.group_id == m.group_id).Count(mm => Convert.ToInt32(mm.group_id) > 0);
                    if (m.group_id != "0" && groupcounttemp > 1 && priGroupid != Convert.ToInt32(m.group_id))
                    {
                        var groupdetailsmarks = s._marks.Where(x => x.group_id == m.group_id).ToList();

                        foreach (var mm in groupdetailsmarks)
                        {

                            decimal ind_percent = Percentage(Convert.ToDouble(mm.Marks), Convert.ToDouble(mm.MaxMarks));
                            colorStyle = (ind_percent < 35 && mm.MaxMarks != "0") ? "color:red; font-weight:bold;" : "";
                            title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", mm.Title, Convert.ToInt32(mm.Marks), Convert.ToInt32(mm.MaxMarks), ind_percent);
                            if (mm.only_For_grade == "0" && type)
                            {
                                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (mm.MaxMarks == "0" ? "N/A" : mm.Marks.PadLeft(2, '0')) + "</TD>");
                            }
                            else
                            {
                                grade = Getgrade(std, ind_percent, dtgrade);
                                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + grade + "</TD>");
                            }

                        }

                        var totalgroupmarks = s._marks.Where(mm => mm.group_id == m.group_id).Sum(mm => Convert.ToInt32(mm.Marks));
                        var totalgroupmax = s._marks.Where(mm => mm.group_id == m.group_id).Sum(mm => Convert.ToInt32(mm.MaxMarks));
                        percent = Percentage(Convert.ToDouble(totalgroupmarks), Convert.ToDouble(totalgroupmax));
                        if (percent < 35 && totalgroupmax != 0) ChekPass = false;
                        colorStyle = (percent < 35 && totalgroupmax != 0) ? "color:red; font-weight:bold;" : "";
                        string groupTitle = string.Join(" + ", s._marks.Where(mm => mm.group_id == m.group_id).Select(mm => mm.Title));
                        title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", groupTitle, totalgroupmarks, totalgroupmax, percent);
                        if (m.only_For_grade == "0" && type)
                        {

                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalgroupmax == 0 ? "-" : totalgroupmarks.ToString("D2")) + "</TD>");
                        }
                        else
                        {
                            grade = Getgrade(std, percent, dtgrade);
                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalgroupmax == 0 ? "-" : grade) + "</TD>");
                        }

                        priGroupid = Convert.ToInt32(m.group_id);
                    }
                    else if (m.group_id == "0")
                    {
                        percent = Percentage(Convert.ToDouble(m.Marks), Convert.ToDouble(m.MaxMarks));
                        if (percent < 35 && m.MaxMarks != "0") ChekPass = false;
                        colorStyle = (percent < 35 && m.MaxMarks != "0") ? "color:red; font-weight:bold;" : "";
                        title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", m.Title, Convert.ToInt32(m.Marks), Convert.ToInt32(m.MaxMarks), percent);
                        if (m.only_For_grade == "0" && type)
                        {
                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (m.MaxMarks == "0" ? "-" : m.Marks.PadLeft(2, '0')) + "</TD>");
                        }
                        else
                        {
                            grade = Getgrade(std, percent, dtgrade);
                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (m.MaxMarks == "0" ? "-" : grade) + "</TD>");
                        }
                    }


                }
                totalmarks = s._marks.Where(m => m.only_For_grade == "0" && m.for_only_display == "0").Sum(m => Convert.ToInt32(m.Marks));
                totalmax = s._marks.Where(m => m.only_For_grade == "0" && m.for_only_display == "0").Sum(m => Convert.ToInt32(m.MaxMarks));
                percent = Percentage(Convert.ToDouble(totalmarks), Convert.ToDouble(totalmax));
                if (percent < 35 && totalmax != 0) ChekPass = false;
                colorStyle = (percent < 35 && totalmax != 0) ? "color:red; font-weight:bold;" : "";
                title = string.Format("Semester Total | Marks: {0:D2}, Max: {1:D2}, Pct: {2:F2}%", totalmarks, totalmax, percent);
                if (type)
                {
                  sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmax == 0 ? "-" : totalmarks.ToString("D2")) + "</TD>");
                }
                else
                {
                    grade = Getgrade(std, percent, dtgrade);
                    sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmax == 0 ? "-" : grade) + "</TD>");
                }
                percent = Percentage(Convert.ToDouble(totalmarks), Convert.ToDouble(totalmax));
                if (percent < 35 && totalmax != 0) ChekPass = false;
                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmax == 0 ? "-" : percent.ToString("F2")) + "</TD>");

                if (!string.IsNullOrEmpty(s.atendence) && s.atendence.Contains("/"))
                {
                    var parts = s.atendence.Split('/');
                    int p, d;
                    if (int.TryParse(parts[0], out p) && int.TryParse(parts[1], out d))
                    {
                        totalPresent += p;
                        totalDays += d;
                    }
                }
                sb.AppendLine("<TD class='tooltip-cell' data-title='Attendance: " + (string.IsNullOrEmpty(s.atendence) ? "N/A" : s.atendence) + "'>" + (string.IsNullOrEmpty(s.atendence) ? "-" : s.atendence) + "</TD>");

                sb.AppendLine("<TD>" + (ChekPass ? "<b style='color:green;'>Pass</b>" : "<b style='color:red;'>Fail</b>") + "</TD>");

                sb.AppendLine("</TR>");
                chack = true;
            }


            //------------------------Total (A+B)------------------------------
            ChekPass = true;
            avrage.Clear(); 
            sb.AppendLine("<TR style='white-space: nowrap;text-align: center;'>");
            sb.AppendLine("<TD  style='text-align: left;'>Total(A+B)</TD>");

            avrage.AppendLine("<TR style='white-space: nowrap;text-align: center;'>");
            avrage.AppendLine("<TD style='text-align: left;'>AVG(A+B)</TD>");
            int totalaverag = 0;
            foreach (var m in data._sem[0]._marks)
            {

                int groupcounttemp = data._sem[0]._marks.Where(mm => mm.group_id == m.group_id).Count(mm => Convert.ToInt32(mm.group_id) > 0);
                if (m.group_id != "0" && groupcounttemp > 1 && priGroupid != Convert.ToInt32(m.group_id))
                {
                    var groupdetailsmarks = data._sem[0]._marks.Where(x => x.group_id == m.group_id).ToList();

                    foreach (var mm in groupdetailsmarks)
                    {
                        marks = data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == mm.subjectCode).Sum(k => Convert.ToInt32(k.Marks));
                        maxmarks = data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == mm.subjectCode).Sum(k => Convert.ToInt32(k.MaxMarks));
                        percent = Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks));
                        if (percent < 35 && maxmarks != 0) ChekPass = false;
                        colorStyle = (percent < 35 && maxmarks != 0) ? "color:red; font-weight:bold;" : "";
                        title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", mm.Title, marks, maxmarks, percent);
                        titleAvg=string.Format("{0} | Marks: {1}, Max: {2:D2}, Pct: {3:F2}%",mm.Title, (Round1(marks) % 1 == 0 ? Round1(marks).ToString("0") : Round1(marks).ToString("0.00")), RoundDiv2(maxmarks),percent);
                        if (mm.only_For_grade == "0" && type)
                        {
                          
                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (maxmarks == 0 ? "-" : marks.ToString("D2")) + "</TD>");

                            avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (maxmarks == 0 ? "-" : (Round1(marks) % 1 == 0 ? Round1(marks).ToString("0") : Round1(marks).ToString("0.00"))) + "</TD>");
                        }
                        else
                        {
                            grade = Getgrade(std, percent, dtgrade);
                            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>"+ (maxmarks == 0 ? "-" : grade) + "</TD>");
                            avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>"+ (maxmarks == 0 ? "-" : grade) + "</TD>");
                        }

                    }
                    totalaverag += RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id && k.only_For_grade=="0" && k.for_only_display=="0").Sum(k => Convert.ToInt32(k.Marks)));
                    marks = data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.Marks));
                    maxmarks = data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.MaxMarks));
                    percent = Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks));
                    if (percent < 35 && maxmarks != 0) ChekPass = false;
                    colorStyle = (percent < 35 && maxmarks != 0) ? "color:red; font-weight:bold;" : "";
                    string groupTitle = string.Join(" + ", data._sem[0]._marks.Where(mm => mm.group_id == m.group_id).Select(mm => mm.Title));
                    title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", groupTitle, marks, maxmarks, percent);
                    titleAvg = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", groupTitle, RoundDiv2(marks), RoundDiv2(maxmarks), percent);
                    if (m.only_For_grade == "0" && type)
                    {
                        sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (maxmarks == 0 ? "-" : marks.ToString("D2")) + "</TD>");
                        avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (maxmarks == 0 ? "-" : RoundDiv2(marks).ToString("D2")) + "</TD>");
                    }
                    else
                    {
                        grade = Getgrade(std, Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks)), dtgrade);
                        sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (maxmarks == 0 ? "-" : grade) + "</TD>");
                        avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (maxmarks == 0 ? "-" : grade) + "</TD>");
                    }

                    priGroupid = Convert.ToInt32(m.group_id);
                }
                else if (m.group_id == "0")
                {
                    marks = data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.Marks));
                    maxmarks = data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.MaxMarks));
                    percent = Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks));
                    if (percent < 35 && maxmarks != 0) ChekPass = false;
                    colorStyle = (percent < 35 && maxmarks != 0) ? "color:red; font-weight:bold;" : "";
                    title = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", m.Title, marks, maxmarks, percent);
                    titleAvg = string.Format("{0} | Marks: {1:D2}, Max: {2:D2}, Pct: {3:F2}%", m.Title, RoundDiv2(marks), RoundDiv2(maxmarks), percent);
                    if (m.only_For_grade == "0" && type)
                    {
                       
                        sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (maxmarks == 0 ? "-" : marks.ToString("D2")) + "</TD>");
                        avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (maxmarks == 0 ? "-" : RoundDiv2(marks).ToString("D2")) + "</TD>");
                    }
                    else
                    {
                        grade = Getgrade(std, percent, dtgrade);
                        sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (maxmarks == 0 ? "-" : grade) + "</TD>");
                        avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (maxmarks == 0 ? "-" : grade) + "</TD>");
                    }
                    totalaverag += RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode==m.subjectCode && k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.Marks)));
                }


            }
            totalmarks = data._sem.SelectMany(sem => sem._marks).Where(k => k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.Marks));
            totalmax = data._sem.SelectMany(sem => sem._marks).Where(k => k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.MaxMarks));
            percent = Percentage(Convert.ToDouble(totalmarks), Convert.ToDouble(totalmax));
            if (percent < 35 && totalmax != 0) ChekPass = false;
            colorStyle = (percent < 35 && totalmax != 0) ? "color:red; font-weight:bold;" : "";
            title = string.Format("Final Total | Marks: {0:D2}, Max: {1:D2}, Pct: {2:F2}%", totalmarks, totalmax, percent);
            titleAvg = string.Format("Final Average | Marks: {0:D2}, Max: {1:D2}, Pct: {2:F2}%", totalaverag, RoundDiv2(totalmax), percent);
            if (type)
            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + totalmarks.ToString("D2") + "</TD>");
            else
            {
                grade = Getgrade(std, percent, dtgrade);
                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmax == 0 ? "-" : grade) + "</TD>");
            }

            percentage = totalmax == 0 ? 0 : Math.Round((totalmarks * 100.0) / totalmax, 2);

            sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + percentage.ToString("F2") + "</TD>");

            string finalAttendance = totalDays > 0 ? totalPresent + "/" + totalDays : "-";
            sb.AppendLine("<TD class='tooltip-cell' data-title='Total Attendance: " + finalAttendance + "'>" + finalAttendance + "</TD>");

            sb.AppendLine("<TD>"+(ChekPass? "<b style='color:green;'>Pass</b>": "<b style='color:red;'>Fail</b>") + "</TD>");

            sb.AppendLine("</TR>");

            if (type)
                avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + totalaverag.ToString("D2") + "</TD>");
            else
                avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + (totalmax == 0 ? "-" : grade) + "</TD>");

            avrage.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + titleAvg + "'>" + percentage.ToString("F2") + "</TD>");

            avrage.AppendLine("<TD class='tooltip-cell' data-title='Average Attendance: " + finalAttendance + "'>" + finalAttendance + "</TD>");

            avrage.AppendLine("<TD>" + (ChekPass ? "<b style='color:green;'>Pass</b>" : "<b style='color:red;'>Fail</b>") + "</TD>");

            avrage.AppendLine("</TR>");
            sb.Append(avrage.ToString());



            //------------------------grace marks ------------------------------
            ChekPass = true;
            chack = true;
            sb.AppendLine("<TR style='white-space: nowrap;text-align: center;'>");
            sb.AppendLine("<TD style='text-align: left;'>Condone Marks</TD>");

            foreach (var m in data._sem[0]._marks)
            {

                int groupcounttemp = data._sem[0]._marks.Where(mm => mm.group_id == m.group_id).Count(mm => Convert.ToInt32(mm.group_id) > 0);
                if (m.group_id != "0" && groupcounttemp > 1 && priGroupid != Convert.ToInt32(m.group_id))
                {
                    var groupdetailsmarks = data._sem[0]._marks.Where(x => x.group_id == m.group_id).ToList();

                    foreach (var mm in groupdetailsmarks)
                    {
                        if (mm.only_For_grade == "0")
                        {
                            if (mm.gm_marks != "0")
                            {
                                int avgMarks = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == mm.subjectCode).Sum(k => Convert.ToInt32(k.Marks)));
                                title = string.Format("{0} | Avg Marks: {1:D2} + Grace: {2:D2}", mm.Title, avgMarks, Convert.ToInt32(mm.gm_marks));
                                sb.AppendLine("<TD class='tooltip-cell' data-title='" + title + "'>" + mm.gm_marks.PadLeft(2, '0') + "</TD>");
                            }
                            else
                            {
                                sb.AppendLine("<TD>-</TD>");
                            }
                        }
                        else
                            sb.AppendLine("<TD>-</TD>"); //grace marks
                    }


                    if (m.only_For_grade == "0")
                    {
                        marks = data._sem[0]._marks.Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.gm_marks));
                        if (marks != 0)
                        {
                            string groupTitle = string.Join(" + ", data._sem[0]._marks.Where(mm => mm.group_id == m.group_id).Select(mm => mm.Title));
                            int groupAvg = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.Marks)));
                            title = string.Format("{0} | Avg Marks: {1:D2} + Grace: {2:D2}", groupTitle, groupAvg, marks);
                            sb.AppendLine("<TD class='tooltip-cell' data-title='" + title + "'>" + marks.ToString("D2") + "</TD>");
                        }
                        else
                        {
                            sb.AppendLine("<TD>-</TD>");
                        }

                        marks += RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.Marks)));
                        maxmarks = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.group_id == m.group_id).Sum(k => Convert.ToInt32(k.MaxMarks)));
                        percent = Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks));
                        if (percent < 35 && maxmarks != 0) ChekPass = false; 
                    }
                    else
                    {
                        sb.AppendLine("<TD>-</TD>");
                    }

                    priGroupid = Convert.ToInt32(m.group_id);
                }
                else if (m.group_id == "0")
                {
                    if (m.only_For_grade == "0")
                    {
                        marks = data._sem[0]._marks.Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.gm_marks));
                        if (marks != 0)
                        {
                            int subAvg = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.Marks)));
                            title = string.Format("{0} | Avg Marks: {1:D2} + Grace: {2:D2}", m.Title, subAvg, marks);
                            sb.AppendLine("<TD class='tooltip-cell' data-title='" + title + "'>" + marks.ToString("D2") + "</TD>");
                        }
                        else
                        {
                            sb.AppendLine("<TD>-</TD>");
                        }
                        marks += RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.Marks)));
                        maxmarks = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.subjectCode == m.subjectCode).Sum(k => Convert.ToInt32(k.MaxMarks)));
                        percent = Percentage(Convert.ToDouble(marks), Convert.ToDouble(maxmarks));
                        if (percent < 35 && maxmarks != 0) ChekPass = false;
                    }
                    else
                    {
                        sb.AppendLine("<TD>-</TD>");
                    }
                }


            }

            totalmarks = data._sem[0]._marks.Where(k => k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.gm_marks));
            totalmax = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.MaxMarks)));
            if (totalmarks != 0)
            {
                marks = RoundDiv2(data._sem.SelectMany(sem => sem._marks).Where(k => k.only_For_grade == "0" && k.for_only_display == "0").Sum(k => Convert.ToInt32(k.Marks)));
                percent = Percentage(Convert.ToDouble(totalmarks+ marks), Convert.ToDouble(totalmax));
                if (percent < 35 && totalmax != 0) ChekPass = false;
                colorStyle = (percent < 35 && totalmax != 0) ? "color:red; font-weight:bold;" : "";
                title = string.Format("Condone Total | Avg Marks: {0:D2} + Total Grace: {1:D2}", marks, totalmarks);
                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmarks == 0 ? "-" : marks.ToString("D2")+"+"+ totalmarks.ToString("D2")) + "</TD>");


                sb.AppendLine("<TD style='" + colorStyle + "' class='tooltip-cell' data-title='" + title + "'>" + (totalmarks == 0 ? "-" : percent.ToString("F2")) + "</TD>");

                sb.AppendLine("<TD>-</TD>");

                sb.AppendLine("<TD>" + (ChekPass ? "<b style='color:green;'>Pass</b>" : "<b style='color:red;'>Fail</b>") + "</TD>");
            }
            else
            {
                sb.AppendLine("<TD>-</TD><TD>-</TD><TD>-</TD><TD>-</TD>");
            }
           
          
           

            sb.AppendLine("</TR>");
        }
        sb.AppendLine("</TBODY>");

        return sb.ToString();


    }

        public static string GetExcelData(string html, string ClassID, Int32 Semester, string Division)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            string batchcode = string.Format(@"select distinct BatchCode from tblclassmaster  where Acadmic_year={0} and Class_Name='{1}'",HttpContext.Current.Session["Year"], ClassID);
            batchcode = operation.ExecuteScalar4Command(batchcode);

            DataTable dt = operation.GetTable4Command("select * from tblcompanymaster where Isselected=1");
            string UID_no = string.Format(@"IF EXISTS (SELECT 1 FROM tblUidNumber WHERE batch = '{0}')
BEGIN SELECT UID_no FROM tblUidNumber WHERE batch = '{0}' END ELSE BEGIN  SELECT 'Update UID NO' END", batchcode);
            UID_no = operation.ExecuteScalar4Command(UID_no);
            DataTable dt1 = operation.GetTable4Command("select * from tblorgmaster");
          
            string teachername = string.Format(@"select AssigneTeacher from tblclassmaster where Acadmic_year={0} and Class_Name='{1}' and division='{2}'",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, Division);

            teachername = operation.ExecuteScalar4Command(teachername);

            sb.AppendLine("<div style='text-align:center; width:100%; line-height:1.4;'>");

            sb.AppendLine("<div style='font-family:Georgia,serif; font-size:18px; font-weight:bold; color:#444;'>"
                + dt1.Rows[0]["trust"].ToString().ToUpper() + "</div>");

            sb.AppendLine("<div style='font-family:Verdana; font-size:30px; font-weight:bold; color:#0B3D91; letter-spacing:1px;'>"
                + dt.Rows[0]["CompanyName"].ToString().ToUpper() + "</div>");

            sb.AppendLine("<div style='font-family:Calibri; font-size:18px; color:#333;'>"
                + dt.Rows[0]["Address"].ToString() + "</div>");

            sb.AppendLine("<div style='margin-top:8px; font-family:Arial; font-size:14px; font-weight:bold; color:#000;'>"
                + "<span style='color:#555;'>UDISE No:</span> " + UID_no +
                " &nbsp;&nbsp;&nbsp;&nbsp; " +
                "<span style='color:#555;'>Index No:</span> " + dt1.Rows[0]["IndexNumber"] +
                "</div>");

            sb.AppendLine("<div style='margin-top:5px; font-family:Calibri; font-size:16px; font-weight:bold; color:#222;'>"
                + "Consolidated Sheets - A.Y. " + dt.Rows[0]["acadmicyear"].ToString() +
                "</div>");

            sb.AppendLine("<div style='margin-top:8px; font-family:Arial; font-size:14px; font-weight:bold;'>"
                + "<span style='color:#0B3D91;'>Class Teacher:</span> " + teachername +
                " &nbsp;&nbsp;&nbsp;&nbsp; " +
                "<span style='color:#0B3D91;'>Standard:</span> " + ClassID +
                " &nbsp;&nbsp;&nbsp;&nbsp; " +
                "<span style='color:#0B3D91;'>Division:</span> " + Division +
                "</div>");

            sb.AppendLine("</div>");


            //sb.AppendLine("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Name"]) + " :- " + DateTime.Today.ToString() + "</div>");
            sb.AppendLine("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>");
            sb.AppendLine("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;' id='txtTable'> ");
            sb.AppendLine(html);
            sb.AppendLine("</Table>");
            sb.AppendLine("</div>");
            return sb.ToString();
        }
        catch
        {
            return "";
        }
    }


    public static int getmaxmarks(studentdata studentdata, string subjectcode)
    {
        return studentdata._sem.SelectMany(sem => sem._marks).Where(mm => mm.subjectCode == subjectcode).Sum(mm => Convert.ToInt32(mm.MaxMarks));
    }
    public static string Getgrade(string std, decimal percent_sub, DataTable dtgrade)
    {
        string Grade = "";

        try
        {
            if (dtgrade == null || dtgrade.Rows.Count == 0)
                return "F";

            percent_sub = decimal.Round(percent_sub, 0, MidpointRounding.AwayFromZero);

            var match = dtgrade.AsEnumerable()
                .Select(r =>
                {
                    string marks = Convert.ToString(r["marks"]);
                    decimal min, max;

                    if (marks.Contains("-"))
                    {
                        var sp = marks.Split('-');
                        min = Convert.ToDecimal(sp[0]);
                        max = Convert.ToDecimal(sp[1]);
                    }
                    else
                    {
                        min = max = Convert.ToDecimal(marks);
                    }
                    return new
                    {
                        Grade = Convert.ToString(r["Grades"]),
                        Min = min,
                        Max = max
                    };
                })
                .FirstOrDefault(x => percent_sub >= x.Min && percent_sub <= x.Max);

            Grade = match != null ? match.Grade : "F";
        }
        catch
        {
            Grade = "F";
        }

        return Grade;
    }

    public static decimal Percentage(double marks, double maxmarks)
    {
        if (maxmarks == 0)
            return 0;

        return Convert.ToDecimal((marks / maxmarks) * 100);
    }

    public static int RoundDiv2(int val)
    {
        return (int)Math.Round(val / 2.0, MidpointRounding.AwayFromZero);
    }
    public static double Round1(int val)
    {
        return Math.Round(val / 2.0, 2, MidpointRounding.AwayFromZero);
    }
}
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

public partial class HR_StaffLeaveBalanceReport : System.Web.UI.Page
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
    public static IList<BusinessEntities> GetBalanceLeave(string post,string Eid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string condition = "";
        string selectstatement = "";
        string condition1 = "";

        DataTable dtmain = new DataTable();
        DataTable dt = new DataTable(); 

        if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
        {
            condition += "and b.Post='" + post + "'";
        }
        if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
        {
            condition += "and a.StaffID='" + Eid + "'";
        }

        selectstatement = string.Format(@"SELECT distinct StaffID from tbl_HRLeave a,tbl_HRInterviewMaster b,tbl_HRStaff c 
where a.StaffID=b.id and c.Staff_ID=b.id and c.IsActive='1'    {0}", condition);
        DataTable dt1 = operation.GetTable4Command(selectstatement);

        if (dt1.Rows.Count > 0)
        {
            for (int z = 0; z < dt1.Rows.Count; z++)
            {
                condition1 = "and StaffID=" + dt1.Rows[z][0] + "";
                selectstatement = string.Format(@"SELECT StaffID,balELPL,balCL,balMLSL,balSL,balDL,balOL,BalTotalLeave,
Name,Post FROM tbl_HRLeave a,tbl_HRInterviewMaster b where a.StaffID=b.id {0} {1} ", condition, condition1);

                dtmain = operation.GetTable4Command(selectstatement);
                dt.Merge(dtmain);
            }
        }

        foreach (DataRow row in dt.Rows)
        {
            BusinessEntities business = new BusinessEntities();
            business.Name = Convert.ToString(row["Name"]);
            business.FatherName = Convert.ToString(row["Post"]);
            business.subject1 = Convert.ToString(row["balELPL"]);
            business.subject2 = Convert.ToString(row["balCL"]);
            business.subject3 = Convert.ToString(row["balMLSL"]);
            business.subject4 = Convert.ToString(row["balSL"]);
            business.subject5 = Convert.ToString(row["balDL"]);
            business.subject6 = Convert.ToString(row["balOL"]);
            business.subject7 = Convert.ToString(row["BalTotalLeave"]);
            ilist.Add(business);
        }
        HttpContext.Current.Session["dt"] = dt;
        CreateHTML_StaffLeaveBalance(dt);
        return ilist;
    }


    public static void CreateHTML_StaffLeaveBalance(DataTable dt)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<span style='Aligin:center;text-align:center;'><h3>Orissa College Of Enginnering</h3></span>");
            sb.Append("<span style='Aligin:center;text-align:center;'><h3>Staff Leave Balance Report</h3></span>");
    
                
                sb.Append("<table style='width:100%;border-collapse:collapse;' border='1px'>");
                sb.Append("<tr>");
                sb.Append("<td align='center'><b>Sr No</b></td>");
                sb.Append("<td align='center'><b>Name</b></td>");
                sb.Append("<td align='center'><b>Post</b></td>");
                sb.Append("<td align='center'><b>EL/PL</b></td>");
                sb.Append("<td align='center'><b>CL</b></td>");
                sb.Append("<td align='center'><b>ML/SL</b></td>");
                sb.Append("<td align='center'><b>SL</b></td>");
                sb.Append("<td align='center'><b>DL</b></td>");
                sb.Append("<td align='center'><b>OL</b></td>");
                sb.Append("<td align='center'><b>Total Blance Leave</b></td>");
                sb.Append("</tr>");

                if (dt.Rows.Count > 0)
                {
                    for (int z = 0; z < dt.Rows.Count; z++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>"+(z+1)+"</td>");
                        sb.Append("<td>" + dt.Rows[z]["Name"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Post"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balELPL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balCL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balMLSL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balSL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balDL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["balOL"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["BalTotalLeave"] + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
            
          
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/StaffLeaveBalanceReport.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/StaffLeaveBalanceReport.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        {
        }
    }


}
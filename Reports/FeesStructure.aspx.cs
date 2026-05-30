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
using System.Globalization;
using System.Text;
using System.IO;
public partial class Reports_FeesStructure : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<BusinessEntities> GetFees(string batch, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        decimal Total = 0;
        decimal Totalfee = 0;
        try
        {
            string sql = "";
            string condition = "";
            if (standard != "" && standard != "0" && standard.ToLower() != "select")
            {
                condition += " and batch_for='" + standard + "'";

            }
            if (batch != "" && batch.ToLower() != "yyy" && batch.ToLower() != "select")
            {
                condition += " and batchcode='" + batch + "'";
            }

            sql = string.Format(@"select * from tblbatchmaster where acadmic_year={0} {1} order by batchcode", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                condition);
            dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["Feestructure"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Total = 0;
                    BusinessEntities bs = new BusinessEntities();
                    bs.ClassFor = Convert.ToString(dr["Batch_for"]);
                    bs.AdmissionFee = Convert.ToDecimal(dr["Admission_Fee"]);
                    Total += Convert.ToDecimal(dr["Admission_Fee"]);

                    bs.TutionFee = Convert.ToDecimal(dr["month_fee"])*12;
                    Total += bs.TutionFee;

                    bs.GrandPaid = Convert.ToDecimal(dr["FormFee"]);
                    Total += Convert.ToDecimal(dr["FormFee"]);

                    bs.TermFee1 = Convert.ToDecimal(dr["Term_FeeI"]);
                    Total += Convert.ToDecimal(dr["Term_FeeI"]);

                    bs.TermFee2 = Convert.ToDecimal(dr["Term_FeeII"]);
                    Total += Convert.ToDecimal(dr["Term_FeeII"]);

                    if (Convert.ToInt32(dr["Noofcomputermonth"]) == 1)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 12;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 2)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 3;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 3)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 6;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 4)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 1;
                        Total += bs.ComputerFee;
                    }
                    bs.GrandMaterialCharge = Convert.ToDecimal(dr["MaterialCharge"] == DBNull.Value ? 0 : dr["MaterialCharge"]);
                    Total += bs.GrandMaterialCharge;

                    bs.IDCardFee = Convert.ToDecimal(dr["IDCard"] == DBNull.Value ? 0.00 : dr["IDCard"]) + Convert.ToDecimal(dr["CalenderFee"] == DBNull.Value ? 0.00 : dr["CalenderFee"]);
                    Total += bs.IDCardFee;

                    bs.schoolactivity = Convert.ToDecimal(dr["SchoolActivities"] == DBNull.Value ? 0 : dr["SchoolActivities"]);
                    Total += bs.schoolactivity;

                    bs.sports = Convert.ToDecimal(dr["Sportsfee"] == DBNull.Value ? 0 : dr["Sportsfee"]);
                    Total += bs.sports;

                    bs.OtherFee = Convert.ToDecimal(dr["other_fee"] == DBNull.Value ? 0 : dr["other_fee"]);
                    Total += bs.OtherFee;

                    bs.ExamFee = Convert.ToDecimal(dr["Bookfee"] == DBNull.Value ? 0 : dr["Bookfee"]) * 2;

                    Total += bs.ExamFee;

                    bs.Schoolfund = Convert.ToDecimal(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]);
                    Total += bs.Schoolfund;

                    bs.UniformFee = Convert.ToDecimal(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]);
                    Total += bs.UniformFee;

                    bs.TotalCheque += Total;


                    //if (Convert.ToString(bs.ClassFor).ToUpper() != "NURSERY" && Convert.ToString(bs.ClassFor).ToUpper() != "NR" && Convert.ToString(bs.ClassFor).ToUpper() != "PG")
                    //{
                    //    Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                    //        bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee;
                    //    bs.Total_Month_Fee = Totalfee;
                    //}

                    if (Convert.ToString(bs.ClassFor).ToUpper() == "FIRST" || Convert.ToString(bs.ClassFor).ToUpper() == "FIFTH" || batch.ToUpper() == "JR.COLLEGE")
                    {
                        Totalfee = Total;
                        bs.Total_Month_Fee = Totalfee;

                    }
                    else if (Convert.ToString(bs.ClassFor).ToUpper() != "FIRST" || Convert.ToString(bs.ClassFor).ToUpper() != "FIFTH" || batch.ToUpper() != "JR.COLLEGE")
                    {
                            Totalfee = Total - bs.AdmissionFee - bs.Schoolfund;
                            bs.Total_Month_Fee = Totalfee;
                        }
                    
                    ilist.Add(bs);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string view()
    {
        try
        {
            Reports_FeesStructure fs = new Reports_FeesStructure();
            DataTable dt = (DataTable)HttpContext.Current.Session["Feestructure"];
            createfeestructure(dt, "feestructre", " Yearly Fees Structure", 0);
        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public static string  createfeestructure(DataTable dt, string Filename, string HeaderName, Int32 MinusColumn)
    {
        try
        {
              StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;

            int str = 0;
            string totalold = "";
            
            if (dt.Rows.Count <= 65536)
            {
               // sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = string.Format("select * from tblcompanymaster where Isselected=1");
                DataTable dt1 = new DataTable();
                int count = 1;
                dt1 = operation.GetTable4Command(CollegeName);
                sb.Append("<Table border='1'  cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%;'>");
                sb.Append("<tr><td style='font:bold ;color:blue;font-size:14.0pt' colspan='17'><center>" + dt1.Rows[0]["CompanyName"] + "</center></td></tr>");
                sb.Append("<tr><td  style='color:red' colspan='17'><center>Yearly Fees Structure</center></td></tr>");
                sb.Append("<tr><td colspan='17'><center>Acadmic Year:" + dt1.Rows[0]["acadmicyear"] + "</center></td></tr>");
                sb.Append("<tr><td rowspan='2' class='leftborder' align='center'>SR.NO.</td>");
                sb.Append("<td rowspan='2' class='leftborder' align='center'>Standard</td>");
                sb.Append("<td colspan='14' class='leftborder'><center><b>New Admission</b></center></td>");
                sb.Append("<td colspan='1' class='leftborder' align='center'><b>Old Admission</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Admission</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Tution</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Term I</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Term II</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Computer</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Material</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>ID</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Activity</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>A.V</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Misslenious</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Exam</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>SD Fund</td>");
                //sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>SD</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Total</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>Total</td>");
                sb.Append("</tr>");
                foreach (DataRow dr in dt.Rows)
                {
                   
                    sb.Append("<tr><td class='signborder' style='font-size:10.0pt' align='center'>" +count+ "</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + dr["Batch_For"] + "</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Tution_Fee"] == DBNull.Value ? 0 : dr["month_fee"]))*12 + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeI"] == DBNull.Value ? 0 : dr["Term_FeeI"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeII"] == DBNull.Value ? 0 : dr["Term_FeeII"]) + ".00</td>");
                    if (Convert.ToInt32(dr["Noofcomputermonth"]) == 1)
                    {
                     
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 12 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 2)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 6 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 3)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 4 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 4)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 3 + ".00</td>");
                    }
                    else {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) + ".00</td>");
                    }

                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["MaterialCharge"] == DBNull.Value ? 0 : dr["MaterialCharge"]) + ".00</td>");
                    string id = Convert.ToString(Convert.ToInt32(dr["IDCard"] == DBNull.Value ? 0 : dr["IDCard"]) + Convert.ToInt32(dr["CalenderFee"] == DBNull.Value ? 0 : dr["CalenderFee"]));
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" +id +".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SchoolActivities"] == DBNull.Value ? 0 : dr["SchoolActivities"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Sportsfee"] == DBNull.Value ? 0 : dr["Sportsfee"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["other_fee"] == DBNull.Value ? 0 : dr["other_fee"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Bookfee"] == DBNull.Value ? 0 : dr["Bookfee"])) * 2+ ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) + ".00</td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + ".00</td>");
                    str = Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]);
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + str+ ".00</td>");
                    if (Convert.ToString(dr["Batch_for"]).ToUpper() != "NURSERY" && Convert.ToString(dr["Batch_for"]).ToUpper() != "NR" && Convert.ToString(dr["Batch_for"]).ToUpper() != "PG")
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) - Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");
                    }
                    if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NURSERY")
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    }
                    else  if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NR")
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    }
                    else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "PG")
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    }
                    else
                    {

                    }
                    count++;
                }
             
               // sb.Append("</tr>");
                sb.Append("</table>");

            
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + Filename + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch(Exception ex) 
        {
            throw ex;
        }
        return Filename + ".html";
    }
}
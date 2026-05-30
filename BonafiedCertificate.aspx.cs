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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;

public partial class Document_BonafiedCertificate : System.Web.UI.Page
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
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string Isupdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                condition += " and c.student_code='" + student + "'";
            }
            //string sql = string.Format("select c.student_code,a.batch_id,BatchCode,upper(a.name) +' '+upper(a.father_name)+' '+upper(a.surname) as'name',a.gr_number,a.roll_number,class,Divison,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c where applicant_type = convert(varchar,c.student_code) and a.batch_id=b.batch_id and a.batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}) and c.student_code not in (select StudentCode from tblstudentMarksDetails where Acadmic_Year={1} and batch_id in(select distinct Batch_ID from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))))) order by c.student_code", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string sql = string.Format(@"select distinct c.student_code,a.batch_code,upper(a.surname) +' '+upper(a.name)+' '+
            upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,a.Division Division,c.per_Address,convert(varchar,a.Admission_Date,103)Admission_Date,a.Total_fee,case when
isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+
','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact',c.Birth_Place,convert(varchar,c.Birth_date,103)Birth_date
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d where a.class_name=d.class_name and 
applicant_type = convert(varchar,c.student_code) and a.division=d.division and a.batch_code=b.batchcode and a.batch_code = '{0}'and isnull(iscancelled,0)=0 {2} and 
c.student_code in (select distinct StudentCode from tblbonafieddetails where acadmic_year={1} and Isissued={3})order by
a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Isupdate == "1" ? 0 : 1);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    //bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.Address = Convert.ToString(row["per_Address"]);
                    bussiness.CreatedDate = Convert.ToString(row["Admission_Date"]) == "" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]) == "01/01/1900" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]);
                    bussiness.Total1 = Convert.ToInt32(row["Total_fee"]);
                    //bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception g)
        {
        }
        return ilist;
    }


    public static string CreateWordFile(DataTable dt, string strNo)
    {
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder strmomreport = new StringBuilder();
            string type = Convert.ToString(dt.Rows[0]["bonafied_type"]);
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            strmomreport.Append(@"\par\fs24\cf0\ql");
            if (Convert.ToBoolean(dt.Rows[0]["Isissued"]) == true)
                strmomreport.Append(@"\par\fs22 \b Duplicate \b0\cf0\qr ");
            strmomreport.Append(@"\par");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            var strs = Address.Split(','); string a = "", b = "", cc = "";
            for (int i = 0; i < strs.Length; i++)
            {
                if (i > 2)
                    b = b + " " + strs[i];
                else if (i < 3)
                    a = a + " " + strs[i] + ",";
            }
            strmomreport.Append(@"\par \fs20 \b " + a + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b " + b + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            if (type == "2")
                strmomreport.Append(@"\par \fs20 \b Recog. No: Letter No. DDE/Sec/72/37-38 dt. 04.01.1982 Index No.:S32.02.073 \b0\cf0\ql");


            strmomreport.Append(@"\par");

            if (type == "1")
            {
                strmomreport.Append(@"\par\fs22\ul \b BONAFIED CERTIFICATE \b0 \ul0\cf0\qc");
                strmomreport.Append(@"\par");
            }
            strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            strmomreport.Append(@"\par \fs22 No: " + strNo + @"\tab\tab\tab\tab\tab\tab\tab\tab Date: " + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par");

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "his" : "her";
            string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";
            if (type == "2")
                strmomreport.Append(@"\par\fs32\ul \b TO WHOMSOEVER IT MAY CONCERN \b0 \ul0\cf0\qc");

            string Tense = "is";
            string[] arr = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim().Split('-');
            if (arr.Length > 0)
                if (arr[0] != Convert.ToString(DateTime.Now.Year))
                    Tense = "was";

            string strClass = Convert.ToString(dt.Rows[0]["division"]) == "" ? Convert.ToString(dt.Rows[0]["class"]) : Convert.ToString(dt.Rows[0]["class"]) + "/" + Convert.ToString(dt.Rows[0]["division"]);
            strmomreport.Append(@"\par");
            if (type == "1")
            {
                strmomreport.Append(@"\par \fs22 This is to certify that " + MrMrs + " " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + " " + Tense + @"\cf0\ql");
                strmomreport.Append(@"\par \fs22 a bonafied student of standard " + strClass + " for the academic year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim() + @",\cf0\ql");
                //strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 " + hisher + " date of birth as recorded in the General Register No " + Convert.ToString(dt.Rows[0]["gr_number"]).Trim() + " of the school is " + Convert.ToString(dt.Rows[0]["date"]) + @"\cf0\ql");
                strmomreport.Append(@"\par \fs22 " + heshe + " is studying in Standard " + Convert.ToString(dt.Rows[0]["Std"]) + "(" + Convert.ToString(dt.Rows[0]["Standard"]) + @"\cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 The following fee rates are applicable. \cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                //table start

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sr \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b Description \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Amount (Per Month)  \b0\cell\qc");
                strmomreport.Append(@"}");

                for (int z = 1; z < 5; z++)
                {
                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\row }");

                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                    strmomreport.Append(@"{");
                    for (int i = 0; i < 3; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                strmomreport.Append(@"\fs22  " + z + @" \cell\qc");
                                break;
                            case 1:
                                switch (z)
                                {
                                    case 1:
                                        strmomreport.Append(@"\pard\fs22  Tuition Fee \cell\ql");
                                        break;
                                    case 2:
                                        strmomreport.Append(@"\pard\fs22  Term Fee \cell\ql");
                                        break;
                                    case 3:
                                        strmomreport.Append(@"\pard\fs22  Computer Fee \cell\ql");
                                        break;
                                    case 4:
                                        strmomreport.Append(@"\pard\fs22  Exam Fee \cell\ql");
                                        break;

                                    //case 5:
                                    //    strmomreport.Append(@"\pard\fs22  Month Fee \cell\ql");
                                    //    break;
                                }
                                break;
                            case 2:
                                switch (z)
                                {
                                    case 1:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 2:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["Term_FeeI"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 3:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["ITLabfee"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 4:
                                        strmomreport.Append(@"\fs22  " + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Examfee"]) * 2).ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    //case 5:
                                    //    strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                                    //    break;
                                }

                                break;
                        }
                    }
                    strmomreport.Append(@"}");
                    strmomreport.Append(@"}");
                }
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                //table end
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 I wish him / here all the best and success. \cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 Head Master / Head Mistress\cf0\qr");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 ___________________ \cf0\qr");

                strmomreport.Append(@"\par");
            }
            else
            {
                strmomreport.Append(@"\par \fs22 Certified that " + MrMrs + " " + Convert.ToString(dt.Rows[0]["Name"]).Trim());
                strmomreport.Append(@"\par Is studying in std /division " + Convert.ToString(dt.Rows[0]["class"]).Trim() + "/" + Convert.ToString(dt.Rows[0]["division"]).Trim() + @" is a bonafied student of this during \cf0\ql");
                strmomreport.Append(@"\par \fs22 the year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim());
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 The fee for the year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim() + @" is as followed. \cf0\ql");
                strmomreport.Append(@"\par");
                //table start
                strmomreport.Append(@"\par");
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Admission \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b Term \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Tuition \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Other \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Computer \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Total \b0\cell\qc");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                strmomreport.Append(@"{");
                for (int i = 0; i < 6; i++)
                {
                    switch (i)
                    {
                        case 0:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["admission_Fee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 1:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["Term_FeeI"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["ITLabfee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs22  " + Convert.ToInt32(Convert.ToDecimal(dt.Rows[0]["Examfee"].ToString()) * 2) + @" (Rs.)\cell\qc");
                            break;
                        case 5:
                            decimal total = Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["admission_Fee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["Term_FeeI"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["month_fee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["ITLabfee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : Convert.ToInt32(Convert.ToDecimal(dt.Rows[0]["Examfee"]) * 2).ToString());
                            strmomreport.Append(@"\fs22  " + total.ToString() + @" (Rs.)\cell\qc");

                            break;
                    }
                }
                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                //table end
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 Hence recommended help. \cf0\ql");

            }
            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/BonafiedCertificate.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception n)
        {
            return "Error";
        }
        return "Success";
    }

    [WebMethod]
    public static string CreateBonafiedRequestForm(string studentcode)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct e.name as'name',e.class_name,upper(e.division) division,
acadmicyear,e.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,e.Gr_Number,e.roll_number,
e.Batch_Code,Roman_Keyword 'class',bonafied_type,e.No,b.Admission_Fee,b.Tution_Fee,b.Term_FeeI ,month_fee,
b.ITLabfee,b.other_fee,b.SchoolActivities,b.Sportsfee,isnull(b.Bookfee,0) Examfee,
Isissued 
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tblbonafieddetails e 
where a.student_code=e.studentcode and ltrim(rtrim(d.class_name))=ltrim(rtrim(e.class_name)) and e.acadmic_year = c.CompanyCode 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) and e.division=d.division and a.student_code={0} and e.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt != null)
                if (dt.Rows.Count > 0)
                {

                    if (strmsg == "Success")
                        operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  no={0}", Convert.ToString(dt.Rows[0]["no"])));
                }
        }
        catch (Exception m)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    [WebMethod]
    public static string CreateBonafiedCertificateForm(string studentcode, string type)
    {
        string strmsg = "Error", words = "";
        try
        {
            Document_BonafiedCertificate bona = new Document_BonafiedCertificate();
            OperationClass operation = new OperationClass();
            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct e.name as'name',e.class_name,upper(e.division) division,
acadmicyear,e.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,e.No,a.Res_Address,
f.Gr_Number,e.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',f.imagepath,
e.Batch_Code,Roman_Keyword 'class',bonafied_type,e.No,Isissued,a.per_Address,convert(varchar,f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,a.BirthDistrict,a.BirthState,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,birth_date
from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tblbonafieddetails e,tbladmissionfeemaster f
where a.student_code=e.studentcode and ltrim(rtrim(d.class_name))=ltrim(rtrim(e.class_name)) and 
e.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year and c.CompanyCode=b.Acadmic_Year and convert(varchar,e.studentCode)=f.applicant_type and e.Acadmic_Year=f.Acadmic_year
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) and e.division=d.division and a.student_code='{0}' and e.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";
            string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";
            //string romann = Convert.ToString(dt_Rows.Rows[0]["Class_name"]);
            string romann = Convert.ToString(dt.Rows[0]["Class"]);
            HttpContext.Current.Session["romann"] = romann;
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            //DateTime dt1 = DateTime.Parse(Convert.ToString(dt.Rows[0]["Birth_date"]));
            string dates = Convert.ToString(dt.Rows[0]["date"]);
            DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            words = DateToText(dt4, true);

            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    DataSet ds = new DataSet();
                    ds = new BonafiedCertificate();
                    DataRow dr1 = ds.Tables["BonafiedCertificate"].NewRow();
                    dr1["No"] = Convert.ToString(dt.Rows[0]["No"]);
                    dr1["Name"] = MrMrs + ". " + Convert.ToString(dt.Rows[0]["name"]).Trim();
                    dr1["AcadmicYear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim();
                    dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                    dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                    dr1["MsMr"] = MrMrs + ".";
                    dr1["RefNo"] = Convert.ToInt32(dt.Rows[0]["No"]);
                    dr1["birthdate"] = Convert.ToString(dt.Rows[0]["birth_date"]);
                    dr1["birthplace"] = Convert.ToString(dt.Rows[0]["birth_place"]);

                    dr1["Birthdistrict"] = Convert.ToString(dt.Rows[0]["BirthDistrict"]);
                    dr1["Birthstate"] = Convert.ToString(dt.Rows[0]["BirthState"]);

                    dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"]);
                    dr1["Religion"] = Convert.ToString(dt.Rows[0]["Religion"]).ToUpper();
                    dr1["Caste"] = Convert.ToString(dt.Rows[0]["Caste"]).ToUpper();
                    dr1["DOB"] = "(" + Convert.ToString(dt.Rows[0]["Dob"]) + ")";
                    dr1["DOBWord"] = words + " ";
                    dr1["HisHer"] = Convert.ToString(hisher);
                    dr1["HeShe"] = Convert.ToString(heshe);
                    dr1["Admission_Date"] = Convert.ToString(dt.Rows[0]["Admission_Date"]);
                    dr1["per_Address"] = Convert.ToString(dt.Rows[0]["per_Address"]);
                    dr1["Total_fee"] = Convert.ToInt32(dt.Rows[0]["Total_fee"]);
                    dr1["imagepath"] = Convert.ToString(dt.Rows[0]["imagepath"]);
                    dr1["Res_Address"] = Convert.ToString(dt.Rows[0]["Res_Address"]);
                    
                    if (romann == "I")
                    {
                        dr1["Standard"] = "First";
                    }
                    if (romann == "II")
                    {
                        dr1["Standard"] = "Second";
                    }
                    if (romann == "III")
                    {
                        dr1["Standard"] = "Third";
                    }
                    if (romann == "IV")
                    {
                        dr1["Standard"] = "Fourth";
                    }
                    if (romann == "V")
                    {
                        dr1["Standard"] = "Fifth";
                    }
                    if (romann == "VI")
                    {
                        dr1["Standard"] = "Sixth";
                    }
                    if (romann == "VII")
                    {
                        dr1["Standard"] = "Senveth";
                    }
                    if (romann == "VIII")
                    {
                        dr1["Standard"] = "Eight";
                    }
                    if (romann == "IX")
                    {
                        dr1["Standard"] = "Ninth";
                    }
                    if (romann == "X")
                    {
                        dr1["Standard"] = "Tenth";
                    }

                    ds.Tables["BonafiedCertificate"].Rows.Add(dr1);
                    HttpContext.Current.Session["BonafiedCertificates"] = ds;

                    DataTable dta = ds.Tables[0];
                    if (dta.Rows.Count > 0)
                    {
                        if (type == "2" || type == "1")
                        {
                            bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "BONAFIDE CERTIFICATE");
                        }
                        if (type == "3")
                        {
                            bona.createBonafiedCertificateinHtmlaadhar(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        }
                        //if (type == "4")
                        //{
                        //    operation.createBonafiedCertificateinHtmlAADHAR(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        //}
                        //if (type == "5")
                        //{
                        //    operation.createBonafiedCertificateinHtmlDomisile(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        //}
                     
                        operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  no={0}", Convert.ToString(dt.Rows[0]["no"])));
                        //operation.createBonafiedCertificateinHtml(dta, "BonafideCertificate", "Bonafide Certificate");
                    }
                    strmsg = "Success";

                }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
    public void createBonafiedCertificateinHtmlLeave(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
           //     string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
              //  sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
              //  sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
              //  //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp;&emsp;&emsp;</font><br/><font style='font-size:15.5pt; font-family:Book Antiqua; marin:0px;'>&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:17pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
                if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                {
                    namess = "SACRED HEART ENGLISH HIGH SCHOOL";
                   // sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 10px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS INTERNATIONAL SCHOOL</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                }
                else
                {
                    namess = "SACRED HEART ENGLISH HIGH SCHOOL";
                    //sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 66px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                }
                
              //  //                 sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
              //  //                       <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
              //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
              //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
              //  sb.Append("<tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center'colspan='3'>Tel:" + Convert.ToString(dtmain.Rows[0]["phonenumber"]).ToUpper() + "</td></tr>");
              //sb.Append("</td></tr>");

                if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                {
                    sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b style='padding-left: 110px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 25pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center>");
                    sb.Append("</td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON,DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");
                }
                else
                {
                    sb.Append("<tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size: 13pt;font-family:Cambria[Headings];marin:0px;text-align: right;color:  green;'><b style='padding-left: 522px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;width: 913px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;padding-left: 164px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON, DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr>");
                    //  sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certi No:344&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  30/06/2018<br> <br></td></tr><tr>");

                  //  sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b>Smt.Shyampatidevi Mishra Educational Trust’s</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style=''>" + namess + "</b></font><center></center></center>");
                   // sb.Append("<b style='padding-left: 9px;font-size: 18px;'>COMMITTED TO EXCELLENCE IN EDUCATION</b></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  red;width: 1274px;'>DhanivbaugNalasopara,(E) Palghar-401209.TEL : 8087015008/8087006551</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");


                }
              
//                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                  <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
        if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
          {
              sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
          }
             else
           {
           
           }
                
                sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  " + Convert.ToString(date) + "<br /> <br /></td></tr>");
                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='font-size:15pt;width:100%; text-align:center;color:red;font-family:Book Antiqua;' colspan='3'; ><h3> <u>" + HeaderName + "</u></h></td></tr>");
                if (Convert.ToString(dt.Rows[0]["imagepath"])!="")
                {
                    sb.Append("<tr><td colspan='3' style='width:85%;' align='center'><img style=' width:100px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/><br /></td></tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td>&nbsp;</td>");
                    sb.Append("</tr>");
                    sb.Append("<td align='center' colspan='4' style='width:10%;'><img style='width:80px;height:80px;/* padding-left: 234px; */'></td>");
                }
                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This is to certify that&nbsp;" + Convert.ToString(dt.Rows[0]["name"]) + "&nbsp;is a bonafide student of this School Studying in class&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic Session&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " .&nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;" + Convert.ToString(dt.Rows[0]["GrNo"]) + "&nbsp;and date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp; in words " + Convert.ToString(dt.Rows[0]["DOBWord"]) + "&nbsp;. Birth place is " + Convert.ToString(dt.Rows[0]["Birthplace"]) + " village  " + Convert.ToString(dt.Rows[0]["Birthdistrict"]).ToUpper() + " district " + Convert.ToString(dt.Rows[0]["Birthstate"]).ToUpper() + " state.&nbsp;" + "</p></td></tr>");
                sb.Append("<br/>");
                //sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> "+ Convert.ToString(dt.Rows[0]["hisher"])+"</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");


                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This certificate is being issued by school for  ________________________ ____________________________ reason as per the wish of  the parents. </u></p></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
                // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;' colspan='1'>School Seal </u></td>");
                sb.Append("<td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline; padding-right: 25%;' colspan='3'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
                sb.Append("</Table>");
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
        }
        catch (Exception d)
        {

        }
    }


    //public void createBonafiedCertificateinHtmlLeave(DataTable dt, string FileName, string HeaderName)
    //{
    //    try
    //    {
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        //sb.Append("<BR>");
    //        if (dt.Rows.Count < 65536)
    //        {
    //            OperationClass operation = new OperationClass();

    //            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
    //            string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
    //            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
    //            string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
    //            string strp = Convert.ToString(dt.Rows[0]["Name"]);
    //            var str1 = strp.Split(' ');
    //            //     string str2 = str1[3];


    //            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
    //            var str = address.Split(','); string a = "", b = "";
    //            for (int ie = 0; ie < str.Length; ie++)
    //            {
    //                if (ie > 2)
    //                    b = b + " " + str[ie];
    //                else if (ie < 3)
    //                    a = a + " " + str[ie];
    //            }
    //            string namess = "";
    //            sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
    //            //  sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
    //            //  sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
    //            //  //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp;&emsp;&emsp;</font><br/><font style='font-size:15.5pt; font-family:Book Antiqua; marin:0px;'>&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:17pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
    //            if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
    //            {
    //                namess = "SACRED HEART ENGLISH HIGH SCHOOL";
    //                // sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 10px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS INTERNATIONAL SCHOOL</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
    //            }
    //            else
    //            {
    //                namess = "SACRED HEART ENGLISH HIGH SCHOOL";
    //                //sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 66px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
    //            }

    //            //  //                 sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
    //            //  //                       <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
    //            //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
    //            //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
    //            //  sb.Append("<tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center'colspan='3'>Tel:" + Convert.ToString(dtmain.Rows[0]["phonenumber"]).ToUpper() + "</td></tr>");
    //            //sb.Append("</td></tr>");

    //            if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
    //            {
    //                sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b style='padding-left: 110px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 25pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center>");
    //                sb.Append("</td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON,DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");
    //            }
    //            else
    //            {
    //                sb.Append("<tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size: 13pt;font-family:Cambria[Headings];marin:0px;text-align: right;color:  green;'><b style='padding-left: 522px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;width: 913px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;padding-left: 164px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON, DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr>");
    //                //  sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certi No:344&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  30/06/2018<br> <br></td></tr><tr>");

    //                //  sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b>Smt.Shyampatidevi Mishra Educational Trust’s</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style=''>" + namess + "</b></font><center></center></center>");
    //                // sb.Append("<b style='padding-left: 9px;font-size: 18px;'>COMMITTED TO EXCELLENCE IN EDUCATION</b></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  red;width: 1274px;'>DhanivbaugNalasopara,(E) Palghar-401209.TEL : 8087015008/8087006551</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");


    //            }

    //            //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
    //            //                  <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
    //            //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
    //            //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
    //            if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
    //            {
    //                sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
    //            }
    //            else
    //            {

    //            }

    //            sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  " + Convert.ToString(date) + "<br /> <br /></td></tr>");
    //            //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
    //            sb.Append("<tr><td  style='font-size:15pt;width:100%; text-align:center;color:red;font-family:Book Antiqua;' colspan='3'; ><h3> <u>" + HeaderName + "</u></h></td></tr>");
    //            if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
    //            {
    //                sb.Append("<tr><td colspan='3' style='width:85%;' align='center'><img style=' width:100px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/><br /></td></tr>");
    //            }
    //            else
    //            {
    //                sb.Append("<tr>");
    //                sb.Append("<td>&nbsp;</td>");
    //                sb.Append("</tr>");
    //                sb.Append("<td align='center' colspan='4' style='width:10%;'><img style='width:80px;height:80px;/* padding-left: 234px; */'></td>");
    //            }
    //            //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");

    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This is to certify that&nbsp;" + Convert.ToString(dt.Rows[0]["name"]) + "&nbsp;is a bonafide student of this School Studying in class&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic Session&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " .&nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;" + Convert.ToString(dt.Rows[0]["GrNo"]) + "&nbsp;and date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp; in words " + Convert.ToString(dt.Rows[0]["DOBWord"]) + "&nbsp;. Birth place is " + Convert.ToString(dt.Rows[0]["Birthplace"]) + " village  " + Convert.ToString(dt.Rows[0]["Birthdistrict"]).ToUpper() + " district " + Convert.ToString(dt.Rows[0]["Birthstate"]).ToUpper() + " state.&nbsp;" + "</p></td></tr>");
    //            sb.Append("<br/>");
    //            //sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> "+ Convert.ToString(dt.Rows[0]["hisher"])+"</td></tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");


    //            sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This certificate is being issued by school for  ________________________ ____________________________ reason as per the wish of  the parents. </u></p></td></tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");
    //            sb.Append("<tr>");
    //            sb.Append("<td>&nbsp;</td>");
    //            sb.Append("</tr>");

    //            // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
    //            // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

    //            sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;' colspan='1'>School Seal </u></td>");
    //            sb.Append("<td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline; padding-right: 25%;' colspan='3'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
    //            sb.Append("</Table>");
    //            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
    //                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

    //            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
    //            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
    //            if (ff.Exists)
    //                ff.Delete();
    //            if (ff1.Exists)
    //                ff1.Delete();

    //            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
    //            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
    //            sw.WriteLine(sb);
    //            sw.Close();

    //            sw1.WriteLine(sb);
    //            sw1.Close();
    //            sb = null;
    //        }
    //    }
    //    catch (Exception d)
    //    {

    //    }
    //}

    public void createBonafiedCertificateinHtmlaadhar(DataTable dt, string FileName, string HeaderName)
    {
        

        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                //     string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //  sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
                //  sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //  //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp;&emsp;&emsp;</font><br/><font style='font-size:15.5pt; font-family:Book Antiqua; marin:0px;'>&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:17pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
                if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                {
                    namess = "SACRED HEART ENGLISH HIGH SCHOOL";
                    // sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 10px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS INTERNATIONAL SCHOOL</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                }
                else
                {
                    namess = "SACRED HEART ENGLISH HIGH SCHOOL";
                    //sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 66px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 252px;'><font style='font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;padding-right: 75px;'>IRIS JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                }

                //  //                 sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //  //                       <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&nbsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //  sb.Append("<tr><Td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //  sb.Append("<tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center'colspan='3'>Tel:" + Convert.ToString(dtmain.Rows[0]["phonenumber"]).ToUpper() + "</td></tr>");
                //sb.Append("</td></tr>");

                if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                {
                    sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b style='padding-left: 110px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 25pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center>");
                    sb.Append("</td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON,DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");
                }
                else
                {
                    sb.Append("<tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size: 13pt;font-family:Cambria[Headings];marin:0px;text-align: right;color:  green;'><b style='padding-left: 522px;'>SACRED HEART EDUCATIONAL AND WELFARE TRUST</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;width: 913px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style='    color: blue;'>" + namess + "</b></font><center></center></center></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  black;width: 1274px;padding-left: 164px;'>SAKETNAGAR, GANDHIWADI, UMBERGAON, DIST. VALSAD-396170, GUJARAT.</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr>");
                    //  sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certi No:344&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  30/06/2018<br> <br></td></tr><tr>");

                    //  sb.Append("<font style='font-size:11.5pt; marin:0px;'></font><tr><td align='left' rowspan='3' style='width: 105px;margin:0px;height: 100px;padding-left: -3px;'><img style='width:120px; margin:0px; height:100px;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td><td style='text-align:left;margin:0px;'><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:11pt;font-family:Cambria[Headings];marin:0px;text-align:  left;color:  green;'><b>Smt.Shyampatidevi Mishra Educational Trust’s</b></font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 0px;'><font style='font-size: 34pt;font-family:Cambria[Headingd];font-weight:bolder;marin:0px;'><b style=''>" + namess + "</b></font><center></center></center>");
                    // sb.Append("<b style='padding-left: 9px;font-size: 18px;'>COMMITTED TO EXCELLENCE IN EDUCATION</b></td></tr><tr><td style='font-size: 18pt;/* word-wrap: break-word; */font-family:Agency FB;margin-top:0px;text-align: left;color:  red;width: 1274px;'>DhanivbaugNalasopara,(E) Palghar-401209.TEL : 8087015008/8087006551</td></tr><tr><td style='font-size:13pt; word-wrap: break-word;font-family:Book Antiqua; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr><tr><td style='font-size:13pt;font-family:Book Antiqua;text-align:center' colspan='3'></td></tr><tr><td style='height:30px;' colspan='3'></td></tr>");


                }

                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                  <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                {
                    sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                }
                else
                {

                }

                sb.Append("<tr><td style='font-size:15pt;font-weight: bold;font-family:Book Antiqua; ' colspan='3'>&emsp;&nbsp;&nbsp;&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;  " + Convert.ToString(date) + "<br /> <br /></td></tr>");
                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='font-size:15pt;width:100%; text-align:center;color:red;font-family:Book Antiqua;' colspan='3'; ><h3> <u>" + HeaderName + "</u></h></td></tr>");
                if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
                {
                    sb.Append("<tr><td colspan='3' style='width:85%;' align='center'><img style=' width:100px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/><br /></td></tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td>&nbsp;</td>");
                    sb.Append("</tr>");
                    sb.Append("<td align='center' colspan='4' style='width:10%;'><img style='width:80px;height:80px;/* padding-left: 234px; */'></td>");
                }
                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This is to certify that&nbsp;" + Convert.ToString(dt.Rows[0]["name"]) + "&nbsp;is a bonafide student of this School Studying in class&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic Session&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " .&nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;" + Convert.ToString(dt.Rows[0]["GrNo"]) + "&nbsp;and date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp; in words " + Convert.ToString(dt.Rows[0]["DOBWord"]) + "&nbsp;. Birth place is " + Convert.ToString(dt.Rows[0]["Birthplace"]) + " village  " + Convert.ToString(dt.Rows[0]["Birthdistrict"]).ToUpper() + " district " + Convert.ToString(dt.Rows[0]["Birthstate"]).ToUpper() + " state.&nbsp;" + "</p></td></tr>");
                sb.Append("<br/>");
                //sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> "+ Convert.ToString(dt.Rows[0]["hisher"])+"</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");


                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'><p>&emsp;&emsp;This certificate is being issued by school for AADHAR CARD as per the wish of  the parents. </u></p></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
                // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

                sb.Append("<tr><td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;' colspan='1'>School Seal </u></td>");
                sb.Append("<td style='font-size:15pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline; padding-right: 25%;' colspan='3'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
                sb.Append("</Table>");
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
        }
        catch (Exception d)
        {

        } 
    }
//    public void createBonafiedCertificateinHtmlavail(DataTable dt, string FileName, string HeaderName)
//    {
//        try
//        {
//            StringBuilder sb = new StringBuilder();
//            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//            sb.Append("<BR>");
//            if (dt.Rows.Count < 65536)
//            {
//                OperationClass operation = new OperationClass();

//                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
//	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
//                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
//                string strp = Convert.ToString(dt.Rows[0]["Name"]);
//                var str1 = strp.Split(' ');
//                string str2 = str1[3];


//                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
//                var str = address.Split(','); string a = "", b = "";
//                for (int ie = 0; ie < str.Length; ie++)
//                {
//                    if (ie > 2)
//                        b = b + " " + str[ie];
//                    else if (ie < 3)
//                        a = a + " " + str[ie];
//                }
//                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
//                sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
//                sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" +operation. MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
//                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
//<font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp;  " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                sb.Append("</td></tr>");
//                sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
//                sb.Append("<tr><td style='font-size:18pt;font-weight: bold; ' colspan='3'>&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + " <br /> <br /></td></tr>");

//                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
//                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h1> <u>" + HeaderName + "</u></h1><br/><br/></td></tr>");
//                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");
//                sb.Append("<tr><td style='font-size:19pt;line-height: 30px; ' colspan='3'>This is to certify that&nbsp;" + Convert.ToString(dt.Rows[0]["name"]) + "&nbsp;" + "D/O&nbsp;" + str2.ToUpper() + "&nbsp;is a bonafide student of this Schhool Studying in class&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic Session&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ".Her G.R. No is&nbsp;" + Convert.ToString(dt.Rows[0]["GrNo"]) + "&nbsp;and date of birth is&nbsp;" + Convert.ToString(dt.Rows[0]["DOB"]) + "</td></tr>");
//                sb.Append("<\br>");

//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr><td style='font-size:19pt;line-height: 30px; ' colspan='3'>His total Tuition fees for academic session.&nbsp; " + Convert.ToString(dt.Rows[0]["Admission_Date"]) + "&nbsp;is Rs:&nbsp;" + Convert.ToString(dt.Rows[0]["Total_fee"]) + " &nbsp;</ br>" + "His All Fees Are Paid" + "</td></tr>");
//                //sb.Append("<tr><td style='font-size:19pt;line-height: 30px; ' colspan='3'>His total Tuition fees for academic session.&nbsp; " + Convert.ToString(dt.Rows[0]["Admission_Date"] + "&nbsp;is Rs:&nbsp;" + Convert.ToString(dt.Rows[0]["Total_fee"]) + " &nbsp;</ br>" + "His All Fees Are Paid" + "</td></tr>");
//                //sb.Append("<tr><td style='font-size:19pt;line-height: 30px; ' colspan='3'>His total Tuition fees for academic session.&nbsp; " + HttpContext.Current.Session["AcadmicYear"] + "&nbsp;is Rs.30,000/-&nbsp;</ br>"+ "His All Fees Are Paid"+"</td></tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr><td style='font-size:19pt;line-height: 30px; ' colspan='3'>This certificate is being   issued for Avail Tax benefit as per the wish of the parents. </u></td></tr>");

//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");
//                sb.Append("<tr>");
//                sb.Append("<td>&nbsp;</td>");
//                sb.Append("</tr>");


//                sb.Append("<tr><td style='font-size:19pt;line-height: 30px;text-align:right;' colspan='3'>(Mr. Sanjay Kumar Choudhary) </u></td></tr>");
//                sb.Append("<tr><td style='font-size:19pt;line-height: 30px;text-align:right;' colspan='3'>&nbsp;PRINCIPAL&nbsp;&nbsp; </u></td></tr>");
//                sb.Append("</Table>");
//                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
//                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

//                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
//                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
//                if (ff.Exists)
//                    ff.Delete();
//                if (ff1.Exists)
//                    ff1.Delete();

//                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
//                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
//                sw.WriteLine(sb);
//                sw.Close();

//                sw1.WriteLine(sb);
//                sw1.Close();
//                sb = null;
//            }
//        }
//        catch (Exception d)
//        {

//        }
//    }

    [WebMethod]
    public static string GetDateinWords(string Dates)
    {

        OperationClass opration = new OperationClass();
        string words = "";
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Dates);
            words = DateToText(dt4, true);
        }
        catch (Exception ex)
        {
        }
        return words;
    }

    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Tenth","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }

    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System.IO;
using System.Text;

public partial class HR_RelievingLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<string> GenerateLetter(string ProfessorName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            //and ISNULL(iscancel,0)=0
            string selectstatment = string.Format(@"select teacher_code,teacher_name,post from tblteachermaster where teacher_name like '{0}%'  order by Teacher_Name", ProfessorName, HttpContext.Current.Session["year"]);

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["teacher_name"]).ToUpper() + "|" +
                        Convert.ToInt32(rows["teacher_code"]) + "|" +
                        Convert.ToString(rows["post"])
                        );
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]

    public static string insertrecords(List<string> ilist)
    {
        string insertstring = "", strresult = "";
        OperationClass operation = new OperationClass();
        try
        {

            if (ilist[0] != "null" && ilist[0] != "" && ilist[1] != "DD/MM/YYYY")
            {
                DateTime date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[0] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[0] = null;
            }

            if (ilist[4] == "1")
            {
                insertstring = string.Format(@"if not exists(select * from tblRelievingLetter where name='{1}'and emp_id='{2}') 
begin                   
insert into tblRelievingLetter(date,name,emp_id,post,created_On,created_By)
values('{0}','{1}',{2},'{3}',GETDATE(),{4}) select 100
end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]);
            }
            else
            {
                insertstring = string.Format(@"if exists(select * from tblRelievingLetter where InterviewID={2})
begin update tblRelievingLetter set date='{0}',Name='{1}',emp_id={2} where InterviewID={2} 
select 50 end else begin select 10 end",
                                     ilist[0],

                       ilist[1], ilist[2], ilist[3]);
                                    

            }
            strresult = operation.ExecuteScalar4Command(insertstring);

           // string finaldatabase = string.Format(@"select relievingid,Convert(varchar(11),date,103)reg ,name,emp_id,post,acadmicyear from tblRelievingLetter where  name='{0}'", ilist[1], HttpContext.Current.Session["Year"]);

            string finaldatabase = string.Format(@"select relievingid,Convert(varchar(11),date,103)reg ,name,emp_id,post from tblRelievingLetter where  name='{0}'", ilist[1], HttpContext.Current.Session["Year"]);
            DataTable dt = operation.GetTable4Command(finaldatabase);
            HttpContext.Current.Session["Relieving"] = dt;
        }




        catch (Exception e)
        {
            insertstring = "error";
        }

        return strresult;

    }



    public void ExportToWord(object sender, EventArgs e)
    {
        OperationClass operation = new OperationClass();
        try
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            DataTable dt = (DataTable)HttpContext.Current.Session["Relieving"];
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ReleivingLetter_" + System.DateTime.Now.ToString("ddMMyyyyHHmmss") + ".html");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();


            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            //string prefix = Convert.ToString(dt.Rows[0]["name_prefix"].ToString() == "0" ? "Mr." : dt.Rows[0]["name_prefix"].ToString() == "1" ? "Ms." : dt.Rows[0]["name_prefix"].ToString() == "2" ? "Mrs." : dt.Rows[0]["name_prefix"].ToString());
            sw.WriteLine("<!DOCTYPE html>");
            sw.WriteLine("<html>");
            sw.WriteLine("<head>");
            sw.WriteLine("<style type='text/style'>");
            sw.WriteLine(@"	.abc	{	 font-size:18px;	 font-weight:bold;	 	}");
            sw.WriteLine("</style>");
            sw.WriteLine("</head>");
            sw.WriteLine("<body>");
            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td align='center'><font style='font-size:11.0pt; font-family:Times New Roman;font-weight:bold;'>&nbsp;&nbsp;&nbsp;Bharatmata Education Society</font><br/><font style='font-size:14.0pt; font-family:Times New Roman;font-weight:bold;'>" + CollegeName + "</font></td>");
            var str = address.Split(','); string a = "", b = "";
            for (int i = 0; i < str.Length; i++)
            {
                if (i > 2)
                    b = b + " " + str[i];
                else if (i < 3)
                    a = a + " " + str[i];
            }
            sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + a + "</Td></Tr>");
            sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + b + "</Td></Tr>");
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/><br/><br/>");
            sw.WriteLine(@"<div style='width:700px; border:0px solid black;  font-family:arial; padding:10'>
<div style='text-align:right;'>
	Date: <span id='dateid class='abc'>{1}</span>
	</br>
	</br>
	</br>
	<div style='text-align:left;' colspan='2px'>
	To,</br>
	<span id='toid'>{0}</span>
	</div>
	</br>
	
	
	<div style='text-align:left;'>
	Dear  <span id='dearid' class='abc'>{0}</span>
	
</div>
</br>

<div style='text-align:left;'>
Subject: Relieving Letter
</div>
</br>
</br>
<div style='text-align:left;'>
This is to acknowledge the receipt of your resignation letter dated
{1}
</div>
</br>
<div style='text-align:left;'>
While accepting the same,We thank you very much for the close association you
 had with us during the tenure from June-2010 to {1}
 </div>
 </br>
 <div style='text-align:left'>
 you have been Relieved from your service with effect from the closing working 
 hours of {1}
 <div>
 </br>
 <div style='text-align:left'> 
 We wish you all the best in your future career
 <div>
 <br>
 <br>
 <div style='text-align:left'>
 yours Sincerely,
</div>

</div>
	</body>
	</html>
", Convert.ToString(dt.Rows[0]["name"]), Convert.ToString(dt.Rows[0]["reg"]));
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ew)
        {

        }
    }






    protected void btndownload_Click(object sender, EventArgs e)
    {
        ExportToWord(sender, e);
    }


    //update
    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (code == "0")
//               sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter where acadmicyear={0}
//", Convert.ToInt32(HttpContext.Current.Session["year"]));

                sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter
", Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter where 
 relievingid={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["relievingid"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Applicant = Convert.ToString(row["post"]);

                    bussiness.Alternateno = Convert.ToInt32(row["emp_id"]);

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception ex)
        {
            return ilist;
        }
        return ilist;
    }


}
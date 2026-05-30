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

public partial class Entry_ChequeBounce : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetChequeDetails(string ChequeNo, Int32 IsUpdate, string studentcode, string receipt)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", sql = "";

            if (ChequeNo != "")
            {
                if (IsUpdate == 1)
                    condition = condition + " and cheque_dd_no=" + ChequeNo.Trim() + " and cheque_dd_no not in(select distinct cheque_dd_no from tblchequebouncedetails where cheque_dd_no='" + ChequeNo.Trim() + "' and Student_Code="+studentcode+")";
                else
                    condition = condition + " and cheque_dd_no in(select distinct cheque_dd_no from tblchequebouncedetails where cheque_dd_no='" + ChequeNo.Trim() + "' and Student_Code="+studentcode+")";
            }
//            string receiptno = operation.ExecuteScalar4Command(
//                        string.Format(@"(select  receipt_no from tblfeemaster a where a.acadmic_year={0} and bank_name='{2}' {1} )
//union all
//(select  receipt_no from tbladmissionfeemaster a where a.acadmic_year={0} and  bank_name='{2}' {1} )",
//                                        Convert.ToInt32(HttpContext.Current.Session["Year"]),condition));

            //if (Convert.ToString(receiptno) == "")
            //{
            //    receiptno = "0";
            //}
            //string Adreceiptno = operation.ExecuteScalar4Command(
            //            string.Format(@"select  receipt_no from tbladditionfee a where a.acadmic_year={0} {1}",
            //                            Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
          
            if (IsUpdate == 1 ) 
            {
                //if (receiptno != "0")
                //{
                    sql = string.Format(@"select distinct c.student_code,b.BatchCode,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.class_Name,a.Division,case when isnull(Father_Mobile_number,0) != 0  
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number)
end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,'AF' as 'Fee Type',a.GR_Number,a.Roll_Number
            from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
            where applicant_type = convert(varchar,c.student_code)   and ltrim(rtrim(a.class_name)) = ltrim(rtrim(d.class_name)) and isnull(IsBounced,0)!=1
            and convert(varchar,a.batch_code)=convert(varchar,b.batchcode)   and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} 
            and ltrim(rtrim(b.batch_for))=ltrim(rtrim(d.Class_name)) and ltrim(rtrim(a.Class_name))=ltrim(rtrim(b.batch_for)) {1} and receipt_no={2} 
            union all
            select distinct c.student_code,b.BatchCode,upper(c.surname) +' '+upper(c.name)+' '+upper(c.father_name) as'name',
Roman_Keyword class,a.class_Id,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) 
else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,
case when Fee_Type=2 then 'IF' 
                 when Fee_Type=3 then 'EF' 
                 when Fee_Type=4 then 'MF' 
                 when Fee_Type=5 then 'CBF' 
                 when Fee_Type=6 then 'ITF' 
                 when Fee_Type=7 then 'SLB'
                 when Fee_Type=8 then 'TF'
                 when Fee_Type=9 then 'CF' 
            END	 'Fee Type',a.GR_Number,a.Roll_Number
            from tblfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
            where Applicant_No = student_code   and ltrim(rtrim(a.class_id)) = ltrim(rtrim(d.class_Name))
            and convert(varchar,a.batch_code)=convert(varchar,b.batchcode)   and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} 
            and ltrim(rtrim(b.batch_for))=ltrim(rtrim(d.Class_name)) and ltrim(rtrim(a.Class_Id))=ltrim(rtrim(b.batch_for)) {1} and receipt_no={2} ",
                     Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, receipt);
//                }
//                else
//                {
//                    sql = string.Format(@"select distinct c.student_code,b.BatchCode,upper(c.surname) +' '+upper(c.name)+' '+upper(c.father_name) as'name',
//Roman_Keyword class,a.class_Name,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
//when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) 
//else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,
//a.GR_Number,a.Roll_Number
//            from tbladditionfee a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
//            where Applicant_No = student_code   and a.class_Name = d.class_Name
//            and convert(varchar,a.batch_code)=convert(varchar,b.batchcode)   and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} 
//            and b.batch_for=d.Class_name and a.class_Name=b.batch_for  {1}  and   receipt_no={2} ",Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,Adreceiptno);
//                }
            }
            else
            {
                sql = string.Format(@"select distinct c.student_code,b.BatchCode,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.class_Name,a.Division,case when isnull(Father_Mobile_number,0) != 0  
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number)
end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,'AF' as 'Fee Type',a.GR_Number,a.Roll_Number
            from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
            where applicant_type = convert(varchar,c.student_code)   and ltrim(rtrim(a.class_name)) = ltrim(rtrim(d.class_name))
            and convert(varchar,a.batch_code)=convert(varchar,b.batchcode)   and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} 
            and ltrim(rtrim(batch_for))=ltrim(rtrim(d.Class_Name)) and ltrim(rtrim(a.Class_name))=ltrim(rtrim(b.batch_for)) {1} and receipt_no={2} 

            union all
            select distinct c.student_code,b.BatchCode,upper(c.surname) +' '+upper(c.name)+' '+upper(c.father_name) as'name',
Roman_Keyword class,a.class_Id,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) 
else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,
case when Fee_Type=2 then 'IF' 
                 when Fee_Type=3 then 'EF' 
                 when Fee_Type=4 then 'MF' 
                 when Fee_Type=5 then 'CBF' 
                 when Fee_Type=6 then 'ITF' 
                 when Fee_Type=7 then 'SLB'
                 when Fee_Type=8 then 'TF'
                 when Fee_Type=9 then 'CF' 
            END	 'Fee Type',a.GR_Number,a.Roll_Number
            from tblfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
            where Applicant_No = student_code   and ltrim(rtrim(a.class_id)) = ltrim(rtrim(d.class_Name))
            and convert(varchar,a.batch_code)=convert(varchar,b.batchcode)   and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} 
            and ltrim(rtrim(b.batch_for))=ltrim(rtrim(d.Class_name)) and ltrim(rtrim(a.Class_Id))=ltrim(rtrim(b.batch_for)) {1} and receipt_no={2} ",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,receipt);
            }

            DataTable dtadmission = operation.GetTable4Command(sql);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                //HttpContext.Current.Session["dt"] = dtadmission;

                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    //bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();
                    bussiness.ClassFor = Convert.ToString(row["class_Name"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    //bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_paid"]);
                    bussiness.ChequeNo = Convert.ToInt32(row["cheque_dd_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["branch"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["cheque_date"]) == "01/01/1900" ? "" : Convert.ToString(row["cheque_date"]);
                    string Remarks = operation.ExecuteScalar4Command(string.Format(@"select isnull(Remarks,'') from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", ChequeNo, Convert.ToString(row["student_code"])));

                    bussiness.Remarks =Convert.ToString(Remarks);

                    string feetype = operation.ExecuteScalar4Command(string.Format
                        (@"select fee_type from tblfeemaster where acadmic_year={0} {1} and receipt_no={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,receipt));
                    if (feetype != "" || feetype == "0")
                    {
                        bussiness.num = Convert.ToInt32(feetype);
                    }
                    if (feetype == "5")
                    {
                        string uniformtype = operation.ExecuteScalar4Command(string.Format(@"select uniform_type from tblfeemaster where applicant_no={0} and fee_type=5 and cheque_dd_no={1} and acadmic_year={2}", bussiness.StudentCode, ChequeNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string uniformsize = operation.ExecuteScalar4Command(string.Format(@"select uniform_size from tblfeemaster where applicant_no={0} and fee_type=5 and cheque_dd_no={1} and acadmic_year={2}", bussiness.StudentCode, ChequeNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string uniformset = operation.ExecuteScalar4Command(string.Format(@"select isnull(no_of_set,0) from tblfeemaster where applicant_no={0} and fee_type=5 and cheque_dd_no={1} and acadmic_year={2}", bussiness.StudentCode, ChequeNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        bussiness.ID = Convert.ToInt32(uniformtype == "" || uniformtype == null ? "0" : uniformtype);
                        bussiness.Source = Convert.ToString(uniformsize == "" || uniformsize == null ? "0" : uniformsize);
                        bussiness.Year = Convert.ToInt32(uniformset == "" || uniformset == null ? "0" : uniformset);
                    }
                   
                    string bounce = operation.ExecuteScalar4Command(string.Format(@"select Convert(int,isnull(Isbounce,0)) from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", ChequeNo, Convert.ToString(row["student_code"])));
                    bussiness.Isselected = Convert.ToBoolean(bounce == "" ? 0 : Convert.ToInt32(bounce));

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetChequeDetailswithstudentcode(string ChequeNo, Int32 IsUpdate, string studentcode, Int32 standard)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", sql = "";

            if (ChequeNo != "")
            {
                if (IsUpdate == 1)
                    condition = condition + " and cheque_dd_no=" + ChequeNo.Trim() + " and cheque_dd_no not in(select distinct cheque_dd_no from tblchequebouncedetails where cheque_dd_no=" + ChequeNo.Trim() + ") and c.student_code=" + studentcode;
                else
                    condition = condition + " and cheque_dd_no in(select distinct cheque_dd_no from tblchequebouncedetails where cheque_dd_no=" + ChequeNo.Trim() + " and student_code=" + studentcode + ")";
            }


            sql = string.Format(@"select distinct c.student_code,a.batch_id,BatchCode,upper(batch_for) batch_for,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,'AF' as 'Fee Type',a.GR_Number,a.Roll_Number
                                    from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
                                    where applicant_type = convert(varchar,c.student_code)   and a.class_id = d.class_id
                                    and a.batch_id=b.batch_id  and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and  a.acadmic_year={0} {1} 

                                    union all
                                    select distinct c.student_code,a.batch_id,BatchCode,upper(batch_for) batch_for, upper(c.surname) +' '+upper(c.name)+' '+upper(c.father_name) as'name', Roman_Keyword class,Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,case when Fee_Type=2 then 'IF' 
	                                     when Fee_Type=3 then 'EF' 
	                                     when Fee_Type=4 then 'MF' 
	                                     when Fee_Type=5 then 'CBF' 
	                                     when Fee_Type=6 then 'ITF' 
	                                     when Fee_Type=7 then 'SLB'
                                         when Fee_Type=8 then 'TF'
                                         when Fee_Type=9 then 'CF' 
                                    END	 'Fee Type',a.GR_Number,a.Roll_Number
                                    from tblfeemaster a,tblbatchmaster b,tblstudentmaster c  ,tblclassmaster d
                                    where Applicant_No = student_code   and a.class_id = d.class_id
                                    and a.batch_id=b.batch_id  and isnull(cheque_dd_no,0)!=0  and a.acadmic_year={0} {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dtadmission = operation.GetTable4Command(sql);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                //HttpContext.Current.Session["dt"] = dtadmission;

                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["batch_for"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_paid"]);
                    bussiness.ChequeNo = Convert.ToInt32(row["cheque_dd_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["branch"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["cheque_date"]) == "01/01/1900" ? "" : Convert.ToString(row["cheque_date"]);
                    string Remarks = operation.ExecuteScalar4Command(string.Format(@"select isnull(Remarks,'') from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", ChequeNo, Convert.ToString(row["student_code"])));

                    bussiness.Remarks = Remarks; string bounce = operation.ExecuteScalar4Command(string.Format(@"select Convert(int,isnull(Isbounce,0)) from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", ChequeNo, studentcode));
                    bussiness.Isselected = Convert.ToBoolean(bounce == "" ? 0 : Convert.ToInt32(bounce));
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertUpdateChequeDetails(Int32 StudentCode, string ChequeNo, string Remarks, Int32 IsBounce, string standard, Int32 feetype, Int32 uniform, string size, Int32 noofset, decimal paid, string bank, string branch, string date)
    {
        string strResult = ""; 
        string insertstatement = "";
        OperationClass operation = new OperationClass();



        try
        {
            DateTime date1 = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            date = date1.ToString("MM/dd/yyyy");
            
            insertstatement = string.Format(@"if not exists(select * from tblchequebouncedetails where student_code={0} and 
acadmic_year={2} and cheque_dd_no={1} and isbounce!=0)
begin
	insert into tblchequebouncedetails
	select distinct Class_Name,division,BatchCode,Student_Code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as 'name',
	a.Gr_Number,a.Roll_Number,{1},'{9}',{6},'{7}','{8}','{3}',{4},a.acadmic_year,getdate(),{5},null,null
	from tbladmissionfeemaster  a,tblstudentmaster b,tblbatchmaster c
	where a.Applicant_type=convert(varchar,b.student_code) and a.batch_code =c.batchcode  
and a.applicant_type='{0}' and a.acadmic_year={2} and isnull(iscancelled,0)=0
select 100
end
else
begin	update tblchequebouncedetails set IsBounce={4},Remarks='{3}',modified_on=getdate(),modified_by={5} 
where student_code={0}  and  cheque_dd_no={1} and acadmic_year={2} select 50
end", StudentCode,ChequeNo,Convert.ToInt32(HttpContext.Current.Session["Year"]),Remarks.ToUpper(),IsBounce,Convert.ToInt32(HttpContext.Current.Session["UserID"]),paid,bank,branch,date);

            strResult = operation.ExecuteScalar4Command(insertstatement);

            if ( strResult == "100")
            {
                if (feetype == 5)
                {
                    insertstatement = string.Format(@"update tblUniformstock set stock=isnull(stock,0)+{1},
                    borrowed=isnull(borrowed,0)-{1},remaining=isnull(stock,0)+{1} 
                    where uniform_type={0} and size='{2}' and acadmic_year={3} select 100", uniform, noofset, size, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                    strResult = operation.ExecuteScalar4Command(insertstatement);
                }
            }
            if (strResult == "50" )
            {
                if (feetype == 5)
                {
                    insertstatement = string.Format(@"update tblUniformstock set stock=isnull(stock,0)-{1},
                    borrowed=isnull(borrowed,0)+{1},remaining=isnull(stock,0)-{1} 
                    where uniform_type={0} and size='{2}' and acadmic_year={3} select 100", uniform, noofset, size, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                    strResult = operation.ExecuteScalar4Command(insertstatement);
                }
            }


              string sqlTution = string.Format(@"select cheque_dd_no,(a.Name+' '+a.father_name+' '+a.surname)as 'Name',receipt_no,a.applicant_type studentcode
from tbladmissionfeemaster a,tblstudentmaster b where Applicant_type=CONVERT(varchar,student_code) and Cheque_DD_No !='0' and Cheque_DD_No='{0}'
and a.Acadmic_Year={1}",ChequeNo,Convert.ToInt32(HttpContext.Current.Session["Year"]),ChequeNo );       
         
                string result = operation.ExecuteScalar4Command(sqlTution);

                string sqlTution1 = string.Format(@"select cheque_dd_no,(b.Name+' '+b.father_name+' '+b.surname)as 'Name',receipt_no,a.Applicant_No studentcode
from tblfeemaster a,tblstudentmaster b where Applicant_No=CONVERT(varchar,student_code) and Cheque_DD_No !='0' and Cheque_DD_No= '{0}' and a.Acadmic_Year={1}", ChequeNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), ChequeNo);       
         
                string result1 = operation.ExecuteScalar4Command(sqlTution1);



            if (strResult == "50" || strResult == "100")
            {
                    if (IsBounce == 1)
                    {
                        if (result != "")
                        {

                            insertstatement = string.Format(@"insert into tbladmissioncancellationdetails (
Applicant_type,Fee_Paid,Fee_Deduct,Fee_Refund,IsCashCheque,Cheque_DD_No,Reason_Cancellation,Bank_Name,Branch,Cheque_date,Acadmic_Year,canceldate,Created_On,Created_By)
values({0},{1},{2},{3},{4},{5},'{6}','{7}','{8}','{9}',{10},'{11}',getdate(),{12})", StudentCode, paid, 0, Convert.ToInt32(Convert.ToInt32(paid) - Convert.ToInt32(0)), 1,
         ChequeNo, Remarks.ToUpper(),
        bank, branch, date, Convert.ToInt32(HttpContext.Current.Session["Year"]), date, Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                            //                        insertstatement = string.Format(@"update tbladmissionfeemaster set 
                            //balance_fee=balance_fee + {3} + 500
                            //where Acadmic_Year={0} and ltrim(rtrim(class_name))=ltrim(rtrim('{1}' )) and applicant_type='{2}' and isnull(iscancelled,0)=0 and cheque_dd_no!='{4}'
                            //select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, paid, ChequeNo);

                            strResult = operation.ExecuteScalar4Command(insertstatement);

                            insertstatement = string.Format(@"update tbladmissionfeemaster set IsCancelled=1,
isbounced={3},balance_fee=balance_fee +500,penalty_amount=500
where Acadmic_Year={0}  
and ltrim(rtrim(class_name))=ltrim(rtrim('{1}' )) and applicant_type='{2}' and isnull(iscancelled,0)=0 and cheque_dd_no='{4}' select 100 ",
                  Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo);

                            strResult = operation.ExecuteScalar4Command(insertstatement);
                        }

                        if (result1 != "")
                        {


                            //                        insertstatement = string.Format(@"update tbladmissionfeemaster set 
                            //balance_fee=balance_fee + {3} + 500
                            //where Acadmic_Year={0} and ltrim(rtrim(class_name))=ltrim(rtrim('{1}' )) and applicant_type='{2}' and isnull(iscancelled,0)=0 and cheque_dd_no!='{4}'
                            //select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, paid, ChequeNo);

                            strResult = operation.ExecuteScalar4Command(insertstatement);

                            insertstatement = string.Format(@"update tbladmissionfeemaster set
isbounced={3},balance_fee=balance_fee +500,penalty_amount=500
where Acadmic_Year={0}  
and ltrim(rtrim(class_name))=ltrim(rtrim('{1}' )) and applicant_type='{2}' and isnull(iscancelled,0)=0 and cheque_dd_no='{4}' select 100 ",
                  Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo);

                            strResult = operation.ExecuteScalar4Command(insertstatement);
                        }
                    }

                
                    else if (IsBounce == 0)
                    {
                        insertstatement = string.Format(@"update tbladmissionfeemaster set 
isbounced={3},balance_fee=isnull(balance_fee,0) - 500
where Acadmic_Year={0}  
and ltrim(rtrim(class_name))=ltrim(rtrim('{1}' )) and applicant_type='{2}' and isnull(iscancelled,0)=0 and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo);
                        strResult = operation.ExecuteScalar4Command(insertstatement);
                    }

               
            }

            string receiptamount = operation.ExecuteScalar4Command(string.Format(@"select receipt_amount from tblfeemaster where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{3}'",
            Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, ChequeNo));

            if (strResult == "50" || strResult == "100")
            {
                if (IsBounce == 1 && feetype == 2)
                {
                    insertstatement = string.Format(@"update tblfeemaster set isbounced={3},balance_amount=500,receipt_amount=0 where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }
                
                else if (IsBounce == 1 && feetype == 9)
                {
                    insertstatement = string.Format(@"update tblfeemaster set isbounced={3},balance_amount=500 where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }
                else if (IsBounce == 1 && feetype == 10)
                {
                    insertstatement = string.Format(@"update tblfeemaster set isbounced={3},balance_amount=500 where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }
                else if (IsBounce == 1 && feetype == 11)
                {
                    insertstatement = string.Format(@"update tblfeemaster set isbounced={3},balance_amount=500 where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }
                else if (IsBounce == 1 )
                {
                    insertstatement = string.Format(@"update tblfeemaster set isbounced={3},balance_amount=500 where Acadmic_Year={0}  and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }
                //else if (IsBounce == 1)
                //{
                //    insertstatement = string.Format(@"update tbladditionfee set isbounced={3},balance_amount=500 where Acadmic_Year={0}  and class_name={1} and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                //}    
                else if (IsBounce == 0)
                {
                    insertstatement = string.Format(@"update tblfeemaster set 
isbounced={3},balance_amount=0
where Acadmic_Year={0}  
and ltrim(rtrim(class_id))=ltrim(rtrim('{1}' )) and applicant_no='{2}' and cheque_dd_no='{4}' select 100 ", 
                        Convert.ToInt32(HttpContext.Current.Session["year"]), standard, StudentCode, IsBounce, ChequeNo, receiptamount);
                }

                strResult = operation.ExecuteScalar4Command(insertstatement);
            }

            //strResult = operation.ExecuteScalar4Command(insertstatement);
            }
        catch (Exception ex)
        {
          return ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetCheque(string cheque)
    {
        OperationClass op = new OperationClass();
        List<string> ilist = new List<string>();
        DataTable dt = new DataTable();
        string str = "";
        try
        {
            str = string.Format(@"select cheque_dd_no,(a.Name+' '+a.father_name+' '+a.surname)as 'Name',receipt_no,a.applicant_type studentcode
from tbladmissionfeemaster a,tblstudentmaster b
where Applicant_type=CONVERT(varchar,student_code) and Cheque_DD_No !='0' and Cheque_DD_No like '%{0}%' and a.Acadmic_Year={1}

union all
select cheque_dd_no,(b.Name+' '+b.father_name+' '+b.surname)as 'Name',receipt_no,a.Applicant_No studentcode
from tblfeemaster a,tblstudentmaster b
where a.Applicant_No=Student_Code and Cheque_DD_No !='0' and Cheque_DD_No like '%{0}%'  and a.Acadmic_Year={1}", cheque, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(str);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(Convert.ToString(dr["cheque_dd_no"]).ToUpper() + "|" + Convert.ToString(dr["Name"]).ToUpper() + "|" + Convert.ToString(dr["receipt_no"]).ToUpper() + "|" + Convert.ToString(dr["studentcode"]));
                }
            }
        }
        catch (Exception ex)
        {
        }

        return ilist;
    }

}


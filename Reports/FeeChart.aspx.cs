using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_FeeChart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
         if (Request.QueryString["Name"] == "Fee Chart Register")
            NormalExcelFileFeeChart("0");
         if (Request.QueryString["Name"] == "Fee Chart Register For ALL Batches")
             NormalExcelFileFeeChart1("0");
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        decimal  discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();


        try
        {
            decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
            string condition = "", condition1 = "";//student_fee = "";

          //  DateTime datestart = new DateTime();
           // DateTime dateend = new DateTime();
           
            if (student != "" && student.ToLower() != "yyy")
           {
                  condition1 += " and applicant_no=" + student.Trim();
                   condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and CAST(a.Batch_Code as varchar(50))  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and CAST(a.Batch_Code as varchar(50))   in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
//            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
//upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
//isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
//isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1'
//from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d, tblfeemaster e
//where  a.applicant_type=e.applicant_no and a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
//isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
//d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
//and applicant_type!='NEW' and a.acadmic_year={0} {1}   
//order by a.Batch_Code,d.Created_on,Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1'
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d--, tblfeemaster e
where  a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={0} {1}   
order by a.Batch_Code,d.Created_on,Roll_Number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

            DataTable dtadmission = operation.GetTable4Command(sqladmission);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    //{
                    //new DataColumn("SR NO"),         new DataColumn("Name"),
                    //new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    //new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    //new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    //new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    // new DataColumn("CODE") //9
                    //});
                    {
                    new DataColumn("SR NO"),         new DataColumn("STUDENT NAME"),
                    new DataColumn("STANDARDD"),       new DataColumn("ROLL NO"),    //3    
                    new DataColumn("TOTAL AMOUNT"),      new DataColumn("PAID FEE"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATE FEES"), //9
                     new DataColumn("STUDENT CODE") //9
                    });
                DataView dvfilter = new DataView(dtadmission);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;
                    row[10] = "0";

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[10] = rr["code"];
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
//                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(latefee),0) latefee from tblfeemaster   
//where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3)",
//                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));

                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;
                       

     
                            string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                             Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                  

                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;
                        


                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            { row[6] = discountamount; }
                            else
                            {
                             
                                    row[6] = discountpercent;
                                
                            }
                                 if (discountamount == 0)
                                {
                                    row[6] =Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                                }
                                else
                                {
                                    row[6] =Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                                }
                            string sql2="";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                             if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }

                          
                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                data = dtadmission.Clone();

                for (int i = 0; i < dtadmission.Rows.Count; i++)
                {
                    DataRow row = dtadmission.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                   
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"]==DBNull.Value?0:row["latefees"]);
                    //--bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATE FEES"].ToString());
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]),bussiness.StudentCode));
                  

                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));

                

                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {
                       
                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                           
                            bussiness.GrandTotal += total;
                        }
                    }
                    else 
                    {
                        if ((paid) != 0)
                        {
                            
                            bussiness.GrandTotal += total;
                        }
                    
                    }

                    if (pament == 1)
                    {
                        
                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                         
                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {
                          
                            bussiness.GrandPaid += paid;
                        }
                    }
                   
                   

                    bussiness.num = Convert.ToInt32(row["isdiscount"]);
                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
                Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //{
                    //    discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    //}
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //{
                    //    discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    //}

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }


                 

                   // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                  //--  bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                  //---  decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATE FEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATE FEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATE FEES"].ToString());
                    grandlatefee += latefee;
                    
                        
                        
                         
                        
                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {
                      
                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                           
                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {
                            
                            bussiness.GrandDiscount += discount;
                        }
                    }
             


                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                           // bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                     if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            //bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                     if (pament == 1)
                     {

                         grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                         }

                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                         }
                     }
                   
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance = Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        //balance = Convert.ToDecimal(bussiness.balanceamount);
                        balance = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountconseccion) + Convert.ToDecimal(bussiness.PaidFee));

                    if (pament == 1)
                    {
                       
                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                           
                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {
                          
                            bussiness.GrandBalance += balance;
                        }
                    }
                  
                    bussiness.dancefee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }
                       
                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                   

                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            //---==-DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "TOTAL", "PAID", "DISCOUNT", "BALANCE", "DISCOUNTAMT", "LATEFEES");
            //-=---=- WRKING            //DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "CODE", "TOTAL", "PAID", "LATEFEES", "DISCOUNT", "BALANCE");
            //DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "STUDENT CODE", "STANDARDD", "ROLL NO", "STUDENT NAME", "TOTAL AMOUNT", "LATE FEES", "DISCOUNT", "PAID FEE", "BALANCE");
            DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "STUDENT CODE", "STANDARDD", "ROLL NO", "STUDENT NAME", "TOTAL AMOUNT", "LATE FEES", "PAID FEE", "BALANCE");
            HttpContext.Current.Session["dtfeechart"] = null;
            HttpContext.Current.Session["dtfeechart"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }



    [WebMethod]
    public static void ViewFile(Int32 pament)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dtfeechart"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["cancel"];
            Reports_FeeChart dfsd=new Reports_FeeChart();
            dfsd.createhtmlFeechartReg(dtadmission, "FeechartRegister", "Fee Chart Register", 0, pament);
        }
        catch (Exception ex)
        {
            throw;
        }
    }



    [WebMethod]
    public static void ViewFile1(string student, string batchcode, string ClassID, string Division, Int32 pament)
       // public static void ViewFile1( string student, string batchcode)
    {
        //  DateTime datestart = new DateTime();
        // DateTime dateend = new DateTime();
        Reports_FeeChart dr = new Reports_FeeChart();
        try
        {

            OperationClass operation = new OperationClass();
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dtfeechart1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dtfeechart2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dtfeechart3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dtfeechart4"];


            dr.createhtmlFeechartReg1(dtadmission1, dtadmission2, dtadmission3, dtadmission4, "FeechartRegister", "Fee Chart Register", 0,pament);
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    [WebMethod]
   public void createhtmlFeechartReg1(DataTable dt1,DataTable dt2, DataTable dt3, DataTable dt4,string FileName,string HearderName,Int32 MinusColumn,Int32 pament)
    {
        try
        {
            StringBuilder sb =new StringBuilder();
            OperationClass operation = new OperationClass();
            decimal Total = 0, Total2 = 0, Total3 = 0, Total4 = 0;
            decimal Paid = 0, Paid2 = 0, Paid3 = 0, Paid4 = 0;
            decimal Discount = 0, Discount2 = 0, Discount3 = 0, Discount4 = 0;
            decimal Balance = 0, Balance2 = 0, Balance3 = 0, Balance4 = 0;
            decimal latefees = 0, latefees2 = 0, latefees3 = 0, latefees4 = 0;

           sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
           sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
           sb.Append("<BR><BR><BR>");

           // Int32 columncount=dt.Columns.Count -MinusColumn;
        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");

            //if(dt.Rows.Count <=65536)
            //{
                sb.Append("<TD>");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; COLOR:BLUE; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                 sb.Append("<div align='center' style='width:900px;font-weight:bold; color:red; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");


                 
                 if (dt1 != null)
                 {
                     Int32 columncount = dt1.Columns.Count - MinusColumn;
                     sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                     if (dt1.Rows.Count <= 65536)
                     {
                         int count = 1;


                         sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt1.Rows[0]["Batch_Code"] + "</td></tr><TR>");
                        // sb.Append("<td>Sr.No.</td>");

                         sb.Append("<td align='center' ><b>Sr No</b></td>");
                         sb.Append("<td align='center' ><b>Student Code</b></td>");
                         sb.Append("<td align='center' ><b>Standard/Div</b></td>");
                         sb.Append("<td align='center' ><b>Roll No</b></td>");
                         sb.Append("<td align='center' ><b>Student Name</b></td>");
                         sb.Append("<td align='center' ><b>Total Fees</b></td>");
                         sb.Append("<td align='center' ><b>Late Fee</b></td>");
                         //sb.Append("<td align='center' ><b>Concession</b></td>");
                         sb.Append("<td align='center' ><b>Paid Fee</b></td>");
                         sb.Append("<td align='center' ><b>Balance</b></td>");
                 

                         //for (Int32 z = 0; z < columncount; z++)
                         //{
                         //    if (z != 8)
                         //    {
                         //        sb.Append("<Td align='center'>");
                         //        sb.Append("<B>");
                         //        sb.Append(dt.Columns[z].ColumnName);
                         //        sb.Append("</B>");
                         //        sb.Append("</Td>");
                         //    }
                         //}
                         sb.Append("</TR>");
                         foreach (DataRow row in dt1.Rows)
                         {
                             sb.Append("<TR>");
                             for (int i = 0; i <= columncount - 3; i++)
                             {
                                 //if (i != 8)
                                 //{
                                 //    if (i == 1 || i == 2)
                                 //        sb.Append("<Td align='left'>");
                                 //    else if (i == 0 || i == 3)
                                 //        sb.Append("<Td align='center'>");
                                 //    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                 //        sb.Append("<Td align='right'>");

                                 //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 //    sb.Append("</Td>");
                                 //}

                                 if (i == 4 || i == 1 || i == 2)
                                     sb.Append("<Td align='left'>");
                                 else if (i == 4 || i == 0 || i == 3)
                                     sb.Append("<Td align='center'>");
                                 else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                     sb.Append("<Td align='right'>");

                                 sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 sb.Append("</Td>");

                                 if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                     Total += Convert.ToDecimal(row[5]);
                                 else if (i == 8)
                                     Paid += Convert.ToDecimal(row[8]);
                                 else if (i == 7)
                                     Discount += Convert.ToDecimal(row[7]);
                                 else if (i == 9)
                                     Balance += Convert.ToDecimal(row[9]);
                                 else if (i == 6)
                                     latefees += Convert.ToDecimal(row[6]);



                             }
                             sb.Append("</TR>");
                         }
                     }
                     sb.Append("<TR>");
                     sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                     sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + latefees + "</b></td>");
                     //sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
                     
                     sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
                     sb.Append("</TR>");

                     sb.Append("</Table>");
                     sb.Append("</font>");
                 }
                 sb.Append("<br/><br/>");



                 if (dt2 != null)
                 {
                     Int32 columncount = dt2.Columns.Count - MinusColumn;
                     sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                     if (dt2.Rows.Count <= 65536)
                     {
                         int count = 1;


                         sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt2.Rows[0]["Batch_Code"] + "</td></tr><TR>");
                        // sb.Append("<td>Sr.No.</td>");

                         //for (Int32 z = 0; z < columncount; z++)
                         //{
                         //    if (z != 8)
                         //    {
                         //        sb.Append("<Td align='center'>");
                         //        sb.Append("<B>");
                         //        sb.Append(dt2.Columns[z].ColumnName);
                         //        sb.Append("</B>");
                         //        sb.Append("</Td>");
                         //    }
                         //}

                         sb.Append("<td align='center' ><b>Sr No</b></td>");
                         sb.Append("<td align='center' ><b>Student Code</b></td>");
                         sb.Append("<td align='center' ><b>Standard/Div</b></td>");
                         sb.Append("<td align='center' ><b>Roll No</b></td>");
                         sb.Append("<td align='center' ><b>Student Name</b></td>");
                         sb.Append("<td align='center' ><b>Total Fees</b></td>");
                         sb.Append("<td align='center' ><b>Late Fee</b></td>");
                         //sb.Append("<td align='center' ><b>Concession</b></td>");
                         sb.Append("<td align='center' ><b>Paid Fee</b></td>");
                         sb.Append("<td align='center' ><b>Balance</b></td>");
                 
                         sb.Append("</TR>");
                         foreach (DataRow row in dt2.Rows)
                         {
                             sb.Append("<TR>");
                             for (int i = 0; i <= columncount - 3; i++)
                             {
                                 //if (i != 8)
                                 //{
                                 //    if (i == 1 || i == 2)
                                 //        sb.Append("<Td align='left'>");
                                 //    else if (i == 0 || i == 3)
                                 //        sb.Append("<Td align='center'>");
                                 //    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                 //        sb.Append("<Td align='right'>");

                                 //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 //    sb.Append("</Td>");
                                 //}

                                 if (i == 4 || i == 1 || i == 2)
                                     sb.Append("<Td align='left'>");
                                 else if (i == 4 || i == 0 || i == 3)
                                     sb.Append("<Td align='center'>");
                                 else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                     sb.Append("<Td align='right'>");

                                 sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 sb.Append("</Td>");

                                 if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                     Total2 += Convert.ToDecimal(row[5]);
                                 else if (i == 8)
                                     Paid2 += Convert.ToDecimal(row[8]);
                                 else if (i == 7)
                                     Discount2 += Convert.ToDecimal(row[7]);
                                 else if (i == 9)
                                     Balance2 += Convert.ToDecimal(row[9]);
                                 else if (i == 6)
                                     latefees2 += Convert.ToDecimal(row[6]);

                             }
                             sb.Append("</TR>");
                         }
                     }
                     sb.Append("<TR>");
                     sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                     sb.Append("<Td align='right'><b>" + Total2 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + latefees2 + "</b></td>");
                     //sb.Append("<Td align='right'><b>" + Discount2 + "</b></Td>");
                     
                     sb.Append("<Td align='right'><b>" + Paid2 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + Balance2 + "</b></Td>");
            
                     sb.Append("</TR>");

                     sb.Append("</Table>");
                     sb.Append("</font>");
                 }
                 sb.Append("<br/><br/>");
                 if (dt3 != null)
                 {
                     Int32 columncount = dt3.Columns.Count - MinusColumn;
                     sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                     if (dt3.Rows.Count <= 65536)
                     {
                         int count = 1;


                         sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt3.Rows[0]["Batch_Code"] + "</td></tr><TR>");
                       //  sb.Append("<td>Sr.No.</td>");

                         //for (Int32 z = 0; z < columncount; z++)
                         //{
                         //    if (z != 8)
                         //    {
                         //        sb.Append("<Td align='center'>");
                         //        sb.Append("<B>");
                         //        sb.Append(dt3.Columns[z].ColumnName);
                         //        sb.Append("</B>");
                         //        sb.Append("</Td>");
                         //    }
                         //}

                         sb.Append("<td align='center' ><b>Sr No</b></td>");
                         sb.Append("<td align='center' ><b>Student Code</b></td>");
                         sb.Append("<td align='center' ><b>Standard/Div</b></td>");
                         sb.Append("<td align='center' ><b>Roll No</b></td>");
                         sb.Append("<td align='center' ><b>Student Name</b></td>");
                         sb.Append("<td align='center' ><b>Total Fees</b></td>");
                         sb.Append("<td align='center' ><b>Late Fee</b></td>");
                         //sb.Append("<td align='center' ><b>Concession</b></td>");
                         sb.Append("<td align='center' ><b>Paid Fee</b></td>");
                         sb.Append("<td align='center' ><b>Balance</b></td>");
                 
                         sb.Append("</TR>");
                         foreach (DataRow row in dt3.Rows)
                         {
                             sb.Append("<TR>");
                             for (int i = 0; i <= columncount - 3; i++)
                             {
                                 //if (i != 8)
                                 //{
                                 //    if (i == 1 || i == 2)
                                 //        sb.Append("<Td align='left'>");
                                 //    else if (i == 0 || i == 3)
                                 //        sb.Append("<Td align='center'>");
                                 //    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                 //        sb.Append("<Td align='right'>");

                                 //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 //    sb.Append("</Td>");
                                 //}

                                 if (i == 4 || i == 1 || i == 2)
                                     sb.Append("<Td align='left'>");
                                 else if (i == 4 || i == 0 || i == 3)
                                     sb.Append("<Td align='center'>");
                                 else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                     sb.Append("<Td align='right'>");

                                 sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 sb.Append("</Td>");

                                 if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                     Total3 += Convert.ToDecimal(row[5]);
                                 else if (i == 8)
                                     Paid3 += Convert.ToDecimal(row[8]);
                                 else if (i == 7)
                                     Discount3 += Convert.ToDecimal(row[7]);
                                 else if (i == 9)
                                     Balance3 += Convert.ToDecimal(row[9]);
                                 else if (i == 6)
                                     latefees3 += Convert.ToDecimal(row[6]);



                             }
                             sb.Append("</TR>");
                         }
                     }
                     sb.Append("<TR>");
                     sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                     sb.Append("<Td align='right'><b>" + Total3 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + latefees3 + "</b></td>");
                     //sb.Append("<Td align='right'><b>" + Discount3 + "</b></Td>");
                     
                     sb.Append("<Td align='right'><b>" + Paid3 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + Balance3 + "</b></Td>");
                     sb.Append("</TR>");

                     sb.Append("</Table>");
                     sb.Append("</font>");
                 }
                 sb.Append("<br/><br/>");

                 if (dt4 != null)
                 {
                     Int32 columncount = dt4.Columns.Count - MinusColumn;
                     sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                     if (dt4.Rows.Count <= 65536)
                     {
                         int count = 1;


                         sb.Append("</td></TR><tr><td colspan='10' align='center'>" + dt4.Rows[0]["Batch_Code"] + "</td></tr><TR>");
                         // sb.Append("<td>Sr.No.</td>");
                         sb.Append("<td align='center' ><b>Sr No</b></td>");
                         sb.Append("<td align='center' ><b>Student Code</b></td>");
                         sb.Append("<td align='center' ><b>Standard/Div</b></td>");
                         sb.Append("<td align='center' ><b>Roll No</b></td>");
                         sb.Append("<td align='center' ><b>Student Name</b></td>");
                         sb.Append("<td align='center' ><b>Total Fees</b></td>");
                         sb.Append("<td align='center' ><b>Late Fee</b></td>");
                         //sb.Append("<td align='center' ><b>Concession</b></td>");
                         sb.Append("<td align='center' ><b>Paid Fee</b></td>");
                         sb.Append("<td align='center' ><b>Balance</b></td>");

                         //for (Int32 z = 0; z < columncount; z++)
                         //{
                         //    if (z != 8)
                         //    {
                         //        sb.Append("<Td align='center'>");
                         //        sb.Append("<B>");
                         //        sb.Append(dt4.Columns[z].ColumnName);
                         //        sb.Append("</B>");
                         //        sb.Append("</Td>");
                         //    }
                         //}

                         sb.Append("</TR>");
                         foreach (DataRow row in dt4.Rows)
                         {
                             sb.Append("<TR>");
                             for (int i = 0; i <= columncount - 3; i++)
                             {
                                 //if (i != 8)
                                 //{
                                 //    if (i == 1 || i == 2)
                                 //        sb.Append("<Td align='left'>");
                                 //    else if (i == 0 || i == 3)
                                 //        sb.Append("<Td align='center'>");
                                 //    else if (i == 4 || i == 5 || i == 6 || i == 7 || i == 9)
                                 //        sb.Append("<Td align='right'>");

                                 if (i == 4 || i == 1 || i == 2)
                                     sb.Append("<Td align='left'>");
                                 else if (i == 4 || i == 0 || i == 3)
                                     sb.Append("<Td align='center'>");
                                 else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                     sb.Append("<Td align='right'>");

                                 sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 sb.Append("</Td>");
                                 //  }

                                 if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                     Total4 += Convert.ToDecimal(row[5]);
                                 else if (i == 8)
                                     Paid4 += Convert.ToDecimal(row[8]);
                                 else if (i == 7)
                                     Discount4 += Convert.ToDecimal(row[7]);
                                 else if (i == 9)
                                     Balance4 += Convert.ToDecimal(row[9]);
                                 else if (i == 6)
                                     latefees4 += Convert.ToDecimal(row[6]);



                             }
                             sb.Append("</TR>");
                         }
                     }
                     sb.Append("<TR>");
                     sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                     sb.Append("<Td align='right'><b>" + Total4 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + latefees4 + "</b></td>");
                     //sb.Append("<Td align='right'><b>" + Discount4 + "</b></Td>");
                     
                     sb.Append("<Td align='right'><b>" + Paid4 + "</b></Td>");
                     sb.Append("<Td align='right'><b>" + Balance4 + "</b></Td>");
                     sb.Append("</TR>");

                     sb.Append("</Table>");
                     sb.Append("</font>");
                 }
                 sb.Append("<br/><br/>");

            
            
            decimal AllTotal = Total + Total2 + Total3 + Total4;
            decimal AllPaid = Paid + Paid2 + Paid3 + Paid4;
            decimal AllDiscount = Discount2 +Discount3 + Discount4 + Discount;
            decimal AllBalance = Balance2 +Balance3 + Balance + Balance4;
            decimal Alllatefees = latefees2 + latefees3 + latefees4 + latefees;
          //  decimal Cashall = 0, Chequeall = 0;
           // Cashall = Cash + Cash1 + Cash2 + Cash3;
           // Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
            
            sb.Append("<br/><br/>");
            sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
            sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
            sb.Append("<TR>");

            
                  //  sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>TOTAL AMOUNT&nbsp;:&nbsp;" + AllTotal + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>LATE FEE&nbsp;:&nbsp;" + Alllatefees + "</b></td>");
            //sb.Append("<Td style='text-align:right;font-weight:bold;'><b>CONCESSION&nbsp;:&nbsp;" + AllDiscount + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>PAID FEE&nbsp;:&nbsp;" + AllPaid + "</b></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;'><b>BALANCE&nbsp;:&nbsp;" + AllBalance + "</b></Td>");
                    
                    sb.Append("</TR>");
                     sb.Append("</Table>");



            
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }


    [WebMethod]
    public static List<BusinessEntities> getprimary(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        DataTable dtadmission4 = new DataTable();
        decimal discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();



        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = ""; //student_fee = "";


        try
        {



            // DateTime datestart = new DateTime();
            //DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }

            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pri%' ";


            //            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
            //upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
            //isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
            //isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
            //from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
            //where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
            //isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
            //d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
            //and applicant_type!='NEW' and a.acadmic_year={1} {0} 
            //order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d --, tblfeemaster e
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            dtadmission4 = operation.GetTable4Command(sqladmission);

            if (dtadmission4.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    new DataColumn("CODE") , new DataColumn("Batch_Code") ,
                    });
                DataView dvfilter = new DataView(dtadmission4);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;
                        row[10] = rr["CODE"];
                        row[11] = rr["Batch_Code"];


                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }



                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission4.Rows.Count > 0)
            {
                data = dtadmission4.Clone();

                for (int i = 0; i < dtadmission4.Rows.Count; i++)
                {
                    DataRow row = dtadmission4.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"] == DBNull.Value ? 0 : row["latefees"]);
                    // bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }


                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    }

                    bussiness.DiscountFee = Convert.ToDecimal(row["discount"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? "0" : row["latefee"]);
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount += Convert.ToDecimal(discountamount);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    bussiness.GrandDiscount = discount;

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.dancefee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    // ilist.Add(bussiness);

                }
            }
            if (dtmain.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = ddt1;
                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "CODE", "STD", "RN", "Name", "TOTAL", "LATEFEES", "DISCOUNTAMT", "PAID", "BALANCE", "DISCOUNT", "Batch_Code");
                HttpContext.Current.Session["dtfeechart2"] = null;
                HttpContext.Current.Session["dtfeechart2"] = dta;
                HttpContext.Current.Session["Reportid"] = "7";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    
    [WebMethod]
    public static List<BusinessEntities> getpreprimary(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
          DataTable dtadmission2 =new DataTable ();
          decimal discountamount = 0; //discountamount = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = "";// student_fee = "";

        try
        {
           

            
            
            // datestart = new DateTime();
            //DateTime dateend = new DateTime();

            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";

            condition += "and  ltrim(rtrim(a.Batch_Code)) like 'pre%' ";
          
//            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
//upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
//isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
//isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
//from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
//where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
//isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
//d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
//and applicant_type!='NEW' and a.acadmic_year={1} {0} 
//order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d --,tblfeemaster e
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            dtadmission2 = operation.GetTable4Command(sqladmission);

            if (dtadmission2.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    new DataColumn("CODE") , new DataColumn("Batch_Code") ,
                    });
                DataView dvfilter = new DataView(dtadmission2);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission2, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission2, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
     Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;
                        row[10] = rr["CODE"];
                        row[11] = rr["Batch_Code"];


                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else


                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }


                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission2.Rows.Count > 0)
            {
                data = dtadmission2.Clone();

                for (int i = 0; i < dtadmission2.Rows.Count; i++)
                {
                    DataRow row = dtadmission2.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"] == DBNull.Value ? 0 : row["latefees"]);
                    //bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }
                   

                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
                 Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                    {
                        discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    }




                    // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                    bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    grandlatefee += latefee;





                    //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    //    discount += Convert.ToDecimal(discountamount);
                    //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    //bussiness.GrandDiscount = discount;


                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount = Convert.ToDecimal(discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                        discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                    if (pament == 1)
                    {

                        bussiness.GrandDiscount += discount;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandDiscount += discount;
                        }
                    }

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }

                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }

                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.dancefee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);

                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                   // ilist.Add(bussiness);

                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "CODE", "STD", "RN", "Name", "TOTAL", "LATEFEES", "DISCOUNTAMT", "PAID", "BALANCE", "DISCOUNT", "Batch_Code");
            HttpContext.Current.Session["dtfeechart1"] = null;
            HttpContext.Current.Session["dtfeechart1"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
     
   
     [WebMethod]
    public static List<BusinessEntities> getjrcollege(string student, string batchcode, string ClassID, string Division, Int32 pament)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
             DataTable dtadmission4 =new DataTable ();
             decimal discountamount = 0;//percent = 0,
        List<BusinessEntities> ilist = new List<BusinessEntities>();



        decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
        string condition = "", condition1 = ""; //student_fee = "";


        try
        {
           


               // DateTime datestart = new DateTime();
                //DateTime dateend = new DateTime();

                if (student != "" && student.ToLower() != "yyy")
                {
                    condition1 += " and applicant_no=" + student.Trim();
                    condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
                {
                    condition += " and a.class_name='" + ClassID + "'";
                    condition1 += " and a.class_name='" + ClassID + "'";
                }
                if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
                {
                    condition += " and lower(a.division)='" + Division + "'";
                    condition1 += " and lower(a.division)='" + Division + "'";
                } 
                
                condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'jr%' ";

                condition += "and  ltrim(rtrim(a.Batch_Code)) like 'jr%' ";
       

//            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
//upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
//isnull(IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,isdiscount,
//isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' ,a.latefees
//from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d
//where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
//isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
//d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
//and applicant_type!='NEW' and a.acadmic_year={1} {0} 
//order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

                string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d --, tblfeemaster e
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

         dtadmission4 = operation.GetTable4Command(sqladmission);

            if (dtadmission4.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    new DataColumn("CODE") ,new DataColumn("Batch_Code") ,
                    });
                DataView dvfilter = new DataView(dtadmission4);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission4, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                        //row[9] = rr["latefees"];
                        string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                        row[9] = latefees;
                        row[10] = rr["CODE"];
                        row[11] = rr["Batch_Code"];


                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else

                            if (discountamount == 0)
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }
                            else
                            {
                                row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                            }



                        row[5] = totalpaid;



                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            string sql2 = "";
                            string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                            if (sql == "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }
                            if (sql != "")
                            {
                                sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                if (sql2.ToUpper() == "TRUE")
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                }
                                else
                                {
                                    row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                }
                            }


                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission4.Rows.Count > 0)
            {
                data = dtadmission4.Clone();

                for (int i = 0; i < dtadmission4.Rows.Count; i++)
                {
                    DataRow row = dtadmission4.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }
                    bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                    //bussiness.LateFee = Convert.ToDecimal(row["latefees"] == DBNull.Value ? 0 : row["latefees"]);
                   // bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Std1"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                    if (pament == 1)
                    {

                        grandpaid += paid;
                        grandtotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandpaid += paid;
                            grandtotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandTotal += total;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandTotal += total;
                        }
                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandTotal += total;
                        }

                    }

                    if (pament == 1)
                    {

                        bussiness.GrandPaid += paid;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandPaid += paid;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandPaid += paid;
                        }
                    }
                   

                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    }

                    bussiness.DiscountFee = Convert.ToDecimal(row["discount"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]);
                    //bussiness.LibraryFee += Convert.ToDecimal(row["latefee"] == DBNull.Value ? "0" : row["latefee"]);
                    bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                    decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount += Convert.ToDecimal(discountamount);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    bussiness.GrandDiscount = discount;

                    string str = "";
                    string str2 = "";
                    str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                    if (str == "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (str != "")
                    {
                        str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                        if (str2.ToUpper() == "TRUE")
                        {
                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                        }
                        else
                        {

                            bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                        }
                    }
                    if (pament == 1)
                    {

                        grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                        }
                    }
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    if (pament == 1)
                    {

                        bussiness.GrandBalance = balance;
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {

                            bussiness.GrandBalance += balance;
                        }

                    }
                    else
                    {
                        if ((paid) != 0)
                        {

                            bussiness.GrandBalance += balance;
                        }
                    }

                    bussiness.dancefee = grandtotal;
                    bussiness.MisFee = grandpaid;
                    bussiness.audiovisualfee = grandlatefee;
                    bussiness.calenderfee = grandconsession;
                    bussiness.monthfee = grandbalance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    if (pament == 1)
                    {
                        ilist.Add(bussiness);
                    }
                    else if (pament == 2)
                    {
                        if ((paid) == 0)
                        {
                            ilist.Add(bussiness);
                        }

                    }
                    else
                    {
                        if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                        {

                            if ((paid) != 0)
                            {
                                ilist.Add(bussiness);
                            }
                        }
                    }
                   // ilist.Add(bussiness);

                }
            }
            if (dtmain.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = ddt1;
                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "CODE", "STD", "RN", "Name", "TOTAL", "LATEFEES", "DISCOUNTAMT", "PAID", "BALANCE", "DISCOUNT", "Batch_Code");
                HttpContext.Current.Session["dtfeechart4"] = null;
                HttpContext.Current.Session["dtfeechart4"] = dta;
                HttpContext.Current.Session["Reportid"] = "4";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

     [WebMethod]
     public static List<BusinessEntities> getsecondary(string student, string batchcode, string ClassID, string Division, Int32 pament)
     {
         OperationClass operation = new OperationClass();
         DataTable data = new DataTable();
         DataTable ddt1 = new DataTable();
         DataTable dtmain = new DataTable();
         DataView dvstudentwise = new DataView();
         DataTable dtadmission3 = new DataTable();
         decimal discountamount = 0;//percent = 0,
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         decimal discount = 0, balance = 0, paid = 0, grandconsession = 0, grandtotal = 0, grandpaid = 0, grandlatefee = 0, grandbalance = 0, total = 0;
         string condition = "", condition1 = "";// student_fee = "";
         try
         {
          


               //  DateTime datestart = new DateTime();
                // DateTime dateend = new DateTime();

                 if (student != "" && student.ToLower() != "yyy")
                 {
                     condition1 += " and applicant_no=" + student.Trim();
                     condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                 }
                 if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                 {
                     condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                     condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                 }
                 if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
                 {
                     condition += " and a.class_name='" + ClassID + "'";
                     condition1 += " and a.class_name='" + ClassID + "'";
                 }
                 if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
                 {
                     condition += " and lower(a.division)='" + Division + "'";
                     condition1 += " and lower(a.division)='" + Division + "'";
                 }
                 condition1 += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";

                 condition += "and  ltrim(rtrim(a.Batch_Code)) like 'seco%' ";
            

             string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as code,a.Acadmic_Year,isnull(a.Roll_Number,0) Roll_Number,d.Created_on,
upper(a.Name+' '+a.Surname) as 'Name',a.Batch_Code,a.GR_Number,a.class_name 'STD',convert(varchar,a.created_on,103) date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,a.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',roman_keyword+'/'+a.division 'Std1' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d --,tblfeemaster e
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and 
isnull(a.iscancelled,0)!=1 and a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name 
and applicant_type!='NEW' and a.acadmic_year={1} {0} 
order by a.Batch_Code,d.Created_on,Roll_Number asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);


             dtadmission3 = operation.GetTable4Command(sqladmission);

             if (dtadmission3.Rows.Count > 0)
             {
                 dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT") , new DataColumn("LATEFEES"), //9
                    new DataColumn("CODE"),  new DataColumn("Batch_Code") ,
                    });
                 DataView dvfilter = new DataView(dtadmission3);
                 int counts = 1;
                 DataTable dt = dvfilter.ToTable(true, "code", "Batch_Code", "STD");
                 foreach (DataRow rows in dt.Rows)
                 {
                     if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                         dvstudentwise = new DataView(dtadmission3, " code='" + Convert.ToString(rows["code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                     else
                         dvstudentwise = new DataView(dtadmission3, " code='" + Convert.ToString(rows["code"]) + "' ", "Roll_Number", DataViewRowState.OriginalRows);
                     DataRow row = dtmain.NewRow();
                     row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                     foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                     {
                         string discountpercent = "0"; discountamount = 0;
                         row[0] = counts++; row[1] = rr["Name"];
                         row[2] = rr["Std1"]; row[3] = rr["Roll_Number"]; row[4] = rr["Total"];
                         string latefees = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.latefee),0)+ isnull(sum(b.latefees),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                         string concession = operation.ExecuteScalar4Command(string.Format(@"select isnull(sum(a.Discount),0)+ isnull(sum(b.Discount_Fee),0) from tblfeemaster a,tbladmissionfeemaster b
where b.applicant_type!='new' and Applicant_type=CONVERT(varchar,Applicant_No)
and a.Batch_Code=b.Batch_Code and a.Class_ID=b.Class_Name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Roll_Number=b.Roll_Number and convert(varchar,applicant_no)='{1}' and a.Acadmic_Year={0} and fee_type in (9,3)
and a.Batch_Code='{2}' and a.Class_ID='{3}' and a.Division='{4}'",
  Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"]), batchcode, ClassID, Division));

                         row[9] = latefees;
                         row[10] = rr["CODE"];
                         row[11] = rr["Batch_Code"];


                         string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                          Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));


                         if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                         {
                             discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                             discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                         }
                         else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                             discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                         else

                             if (discountamount == 0)
                             {
                                 row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                             }
                             else
                             {
                                 row[6] = Convert.ToDecimal(discountpercent + Convert.ToDecimal(concession == "" ? "0" : concession == "null" ? "0" : concession == null ? "0" : concession == "0" ? "0" : concession));
                             }


                         row[5] = totalpaid;



                         if (Convert.ToInt32(rr["isdiscount"]) == 1)
                         {
                             row[6] = "RTE";
                             row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                         }
                         else
                         {
                             if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                 row[6] = discountamount;
                             else
                                 row[6] = discountpercent;
                             string sql2 = "";
                             string sql = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                             if (sql == "")
                             {
                                 sql2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                 if (sql2.ToUpper() == "TRUE")
                                 {
                                     row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                 }
                                 else
                                 {
                                     row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                 }
                             }
                             if (sql != "")
                             {
                                 sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));
                                 if (sql2.ToUpper() == "TRUE")
                                 {
                                     row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero) + 500;
                                 }
                                 else
                                 {
                                     row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                                 }
                             }


                         }
                         row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                     }
                     dtmain.Rows.Add(row);
                 }
             }
             if (dtadmission3.Rows.Count > 0)
             {
                 data = dtadmission3.Clone();

                 for (int i = 0; i < dtadmission3.Rows.Count; i++)
                 {
                     DataRow row = dtadmission3.Rows[i];
                     BusinessEntities bussiness = new BusinessEntities();

                     if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                     {
                         discountamount = 0;
                     }
                     bussiness.LateFee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0" : dtmain.Rows[i]["LATEFEES"].ToString());
                   //  bussiness.LateFee = Convert.ToDecimal(row["latefee"] == DBNull.Value ? 0 : row["latefee"]);
                     bussiness.StudentCode = Convert.ToString(row["code"]);
                     bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                     bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                     bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                     bussiness.strClass = Convert.ToString(row["STD"]);
                     bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                     bussiness.strClass1 = Convert.ToString(row["Std1"]);
                     bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                     if (Convert.ToInt32(row["isdiscount"]) == 1)
                         total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                     else
                         total = Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                     bussiness.GrandTotal = total;

                     string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (Fee_Paid - ((isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0)))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}  and isnull(isbounced,0)=0),0)
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                               Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));


                     bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                     paid = Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));



                     if (pament == 1)
                     {

                         grandpaid += paid;
                         grandtotal += total;
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             grandpaid += paid;
                             grandtotal += total;
                         }
                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             grandpaid += paid;
                             grandtotal += total;
                         }

                     }

                     if (pament == 1)
                     {

                         bussiness.GrandTotal += total;
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             bussiness.GrandTotal += total;
                         }
                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             bussiness.GrandTotal += total;
                         }

                     }

                     if (pament == 1)
                     {

                         bussiness.GrandPaid += paid;
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             bussiness.GrandPaid += paid;
                         }

                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             bussiness.GrandPaid += paid;
                         }
                     }
                   

                     bussiness.num = Convert.ToInt32(row["isdiscount"]);
                     string discountconseccion = operation.ExecuteScalar4Command(string.Format(@"select isnull(
(select (isnull(Discount_Fee,0))

 from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
(select isnull(sum(Discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3))",
               Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                     if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                     {
                         discountamount = (Convert.ToDecimal(discountconseccion) / 100) * Convert.ToDecimal(row["Total"]);
                     }
                     else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                     {
                         discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     }
                     else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                     {
                         discountamount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     }




                     // bussiness.DiscountFee = Convert.ToDecimal(row["discount"] == "0.00" ? discountconseccion : row["discount"]);

                     bussiness.DiscountFee = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     grandconsession += Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     //bussiness.LibraryFee += Convert.ToDecimal(row["latefees"] == DBNull.Value ? "0" : row["latefees"]); 
                     bussiness.LibraryFee += Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                     decimal latefee = Convert.ToDecimal(dtmain.Rows[i]["LATEFEES"].ToString() == "" ? "0.00" : dtmain.Rows[i]["LATEFEES"].ToString());
                     grandlatefee += latefee;





                     //if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                     //    discount += Convert.ToDecimal(discountamount);
                     //else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                     //    discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                     //bussiness.GrandDiscount = discount;


                     if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                         discount = Convert.ToDecimal(discountconseccion);
                     else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                         discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     else if (Convert.ToInt32(row["TrustDiscount"]) == 0)
                         discount = Convert.ToDecimal(discountconseccion == "" ? "0.00" : discountconseccion);
                     if (pament == 1)
                     {

                         bussiness.GrandDiscount += discount;
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             bussiness.GrandDiscount += discount;
                         }

                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             bussiness.GrandDiscount += discount;
                         }
                     }

                     string str = "";
                     string str2 = "";
                     str = operation.ExecuteScalar4Command(string.Format(@"select top 1 (receipt_amount) from tblfeemaster where
Acadmic_Year={0} and applicant_no={1}
order by Created_On desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                     if (str == "")
                     {
                         str2 = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0} 
and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                         if (str2.ToUpper() == "TRUE")
                         {
                             bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                         }
                         else
                         {
                             bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                         }
                     }
                     if (str != "")
                     {
                         str2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster  where acadmic_year={0} 
and applicant_no={1} order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));
                         if (str2.ToUpper() == "TRUE")
                         {
                             bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee)) + 500;
                         }
                         else
                         {

                             bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                         }
                     }

                     if (pament == 1)
                     {

                         grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                         }

                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             grandbalance += Convert.ToDecimal(bussiness.balanceamount);
                         }
                     }

                     if (Convert.ToInt32(row["isdiscount"]) == 1)
                         balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                     else
                         balance += Convert.ToDecimal(bussiness.balanceamount);

                     if (pament == 1)
                     {

                         bussiness.GrandBalance = balance;
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {

                             bussiness.GrandBalance += balance;
                         }

                     }
                     else
                     {
                         if ((paid) != 0)
                         {

                             bussiness.GrandBalance += balance;
                         }
                     }

                     bussiness.dancefee = grandtotal;
                     bussiness.MisFee = grandpaid;
                     bussiness.audiovisualfee = grandlatefee;
                     bussiness.calenderfee = grandconsession;
                     bussiness.monthfee = grandbalance;

                     bussiness.Date = Convert.ToString(row["Date"]);
                     if (pament == 1)
                     {
                         ilist.Add(bussiness);
                     }
                     else if (pament == 2)
                     {
                         if ((paid) == 0)
                         {
                             ilist.Add(bussiness);
                         }

                     }
                     else
                     {
                         if (bussiness.balanceamount != 0 || bussiness.balanceamount == 0)
                         {

                             if ((paid) != 0)
                             {
                                 ilist.Add(bussiness);
                             }
                         }
                     }
                     //ilist.Add(bussiness);

                 }
             }
             if (dtmain.Rows.Count > 0)
             {
                 //HttpContext.Current.Session["dt"] = ddt1;
                 DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "CODE", "STD", "RN", "Name", "TOTAL", "LATEFEES", "DISCOUNTAMT", "PAID", "BALANCE", "DISCOUNT", "Batch_Code");
                 HttpContext.Current.Session["dtfeechart3"] = null;
                 HttpContext.Current.Session["dtfeechart3"] = dta;
                 HttpContext.Current.Session["Reportid"] = "4";
             }
         }
         catch (Exception ex)
         {
             return null;
         }
         return ilist;
     }

     public void createhtmlFeechartReg(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, Int32 pament)
     {
         try
         {
             StringBuilder sb = new StringBuilder();
             OperationClass operation = new OperationClass();
             sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
             sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
             sb.Append("<BR><BR><BR>");

             Int32 columncount = dt.Columns.Count - MinusColumn;
             sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
             decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefees = 0;
             if (dt.Rows.Count <= 65536)
             {
                 sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                 string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                 string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                 sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                 sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                 sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                 sb.Append("</td></TR><TR>");
                 sb.Append("<td align='center' ><b>Sr No</b></td>");
                 sb.Append("<td align='center' ><b>Student Code</b></td>");
                 sb.Append("<td align='center' ><b>Standard/Div</b></td>");
                 sb.Append("<td align='center' ><b>Roll No</b></td>");
                 sb.Append("<td align='center' ><b>Student Name</b></td>");
                 sb.Append("<td align='center' ><b>Total Fees</b></td>");
                 sb.Append("<td align='center' ><b>Late Fee</b></td>");
                 //sb.Append("<td align='center' ><b>Concession</b></td>");
                 sb.Append("<td align='center' ><b>Paid Fee</b></td>");
                 sb.Append("<td align='center' ><b>Balance</b></td>");
                 
                 //for (Int32 z = 0; z < columncount; z++)
                 //{
                 //    if (z <= 10)
                 //    {
                 //        sb.Append("<Td align='center'>");
                 //        sb.Append("<B>");
                 //        sb.Append(dt.Columns[z].ColumnName);
                 //        sb.Append("</B>");
                 //        sb.Append("</Td>");
                 //    }
                 //}
                 sb.Append("</TR>");
                 foreach (DataRow row in dt.Rows)
                 {


                     sb.Append("<TR>");
                     for (int i = 0; i <= columncount - 1; i++)
                     {
                         //--if (i != 8)
                         //if (i != 10)
                         //{
                         if (i == 4 || i == 1 || i == 2)
                                 sb.Append("<Td align='left'>");
                             else if (i == 4 ||i == 0 || i == 3)
                                 sb.Append("<Td align='center'>");
                             else if ( i == 5 || i == 6 || i == 7 || i==8 || i == 9)
                                 sb.Append("<Td align='right'>");

                             sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                             sb.Append("</Td>");
                         //}
                         //if (i == 4 && Convert.ToString(row[6]) != "RTE")
                         //    Total += Convert.ToDecimal(row[4]);
                         //else if (i == 5)
                         //    Paid += Convert.ToDecimal(row[5]);
                         //else if (i == 8)
                         //    Discount += Convert.ToDecimal(row[8]);
                         //else if (i == 7)
                         //    Balance += Convert.ToDecimal(row[7]);
                         //else if (i == 9)
                         //    latefees += Convert.ToDecimal(row[9]);
                         
                         if (i == 5 && Convert.ToString(row[8]) != "RTE")
                             Total += Convert.ToDecimal(row[5]);
                         else if (i == 8)
                             Paid += Convert.ToDecimal(row[8]);
                         else if (i == 7)
                             Discount += Convert.ToDecimal(row[7]);
                         else if (i == 9)
                             Balance += Convert.ToDecimal(row[9]);
                         else if (i == 6)
                             latefees += Convert.ToDecimal(row[6]);



                     }
                     sb.Append("</TR>");


                 }

             }
             sb.Append("<TR>");
             sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
            // sb.Append("<Td align='right'></Td>");
             sb.Append("<Td align='right'><b>" + Total + "</b></Td>");
             sb.Append("<Td align='right'><b>" + latefees + "</b></td>");
             sb.Append("<Td align='right'><b>" + Discount + "</b></Td>");
            
             sb.Append("<Td align='right'><b>" + Paid + "</b></Td>");
             sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
            
             sb.Append("</TR>");

             sb.Append("</Table>");
             sb.Append("</font>");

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
         catch (Exception m)
         {

         }
     }

     private void NormalExcelFileFeeChart(string MinusColumn)
     {
         try
         {
             DataTable dt = (DataTable)HttpContext.Current.Session["dtfeechart"];
             //string date = (string)HttpContext.Current.Session["date"];
             OperationClass opera = new OperationClass();
             // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
             if (dt.Rows.Count > 0)
             {
                 HttpContext context = HttpContext.Current;
                 context.Response.Clear();
                 context.Response.ClearContent();
                 context.Response.ClearHeaders();
                 context.Response.Buffer = true;
                 context.Response.ContentType = "application/vnd.ms-excel";
                 context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                 context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
                 context.Response.ContentEncoding = Encoding.UTF8;
                 context.Response.Charset = "";
                 string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                 context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                 context.Response.Write("<BR><BR><BR>");
                 OperationClass operation = new OperationClass();
                 DataTable dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName,Address,acadmicyear from tblcompanymaster where Isselected=1");
                 context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-size:18px; font-family:algerian; margin:0px;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]) + "</div>");
                 context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</font></div>");
                 context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");
                 //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px; font margin:0px;'> Acadmic Yeat :&emsp;" + Acadmicyear + "</div>");
                 context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                 decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;

                 if (dt.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                     //for (int i = 0; i < ColumnNo; i++)
                     //{
                     //    if (i != 8)
                     //    {
                     //        context.Response.Write("<Td>");
                     //        context.Response.Write("<B>");
                     //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                     //        context.Response.Write("</B>");
                     //        context.Response.Write("</Td>");
                     //    }
                     //}

                     context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                     context.Response.Write("<td align='center' ><b>Standard/Div</b></td>");
                     context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                     context.Response.Write("<td align='center' ><b>Total Fees</b></td>");
                     context.Response.Write("<td align='center' ><b>Late Fee</b></td>");
                     //context.Response.Write("<td align='center' ><b>Concession</b></td>");
                     context.Response.Write("<td align='center' ><b>Paid Fee</b></td>");
                     context.Response.Write("<td align='center' ><b>Balance</b></td>");
                     context.Response.Write("</TR>");
                     
                     foreach (DataRow row in dt.Rows)
                     {
                         context.Response.Write("<TR>");
                         for (int i = 0; i < ColumnNo; i++)
                         {
                             //if (i != 8)
                             //{
                             if (i == 4 || i == 1 || i == 2)
                                 context.Response.Write("<Td align='left'>");
                             else if (i == 4 || i == 0 || i == 3)
                                 context.Response.Write("<Td align='center'>");
                             else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                 context.Response.Write("<Td align='right'>");

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                 context.Response.Write("</Td>");

                             //}

                                 if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                     Total += Convert.ToDecimal(row[5]);
                                 else if (i == 8)
                                     Paid += Convert.ToDecimal(row[8]);
                                 else if (i == 7)
                                     Discount += Convert.ToDecimal(row[7]);
                                 else if (i == 9)
                                     Balance += Convert.ToDecimal(row[9]);
                                 else if (i == 6)
                                     latefee += Convert.ToDecimal(row[6]);
                         }
                         context.Response.Write("</TR>");
                     }
                 }
                 context.Response.Write("<TR>");
                 context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                 context.Response.Write("<Td><b>" + Total + "</b></Td>");
                 context.Response.Write("<Td><b>" + latefee + "</b></Td>");
                 context.Response.Write("<Td>" + Discount + "</b></Td>");
               
                 context.Response.Write("<Td><b>" + Paid + "</b></Td>");
                 context.Response.Write("<Td><b>" + Balance + "</b></Td>");

                 context.Response.Write("</TR>");

                 context.Response.Write("</Table>");
                 context.Response.Write("</font>");
                 HttpContext.Current.Session["Reportid"] = "0";
                 context.Response.Flush();
                 context.Response.End();
             }
         }
         catch (Exception e)
         {

         }
     }

     private void NormalExcelFileFeeChart1(string MinusColumn)
     {
         try
         {
             DataTable dt1 = (DataTable)HttpContext.Current.Session["dtfeechart1"];
             DataTable dt2 = (DataTable)HttpContext.Current.Session["dtfeechart2"];
             DataTable dt3 = (DataTable)HttpContext.Current.Session["dtfeechart3"];
             DataTable dt4 = (DataTable)HttpContext.Current.Session["dtfeechart4"];

             decimal Total = 0, Total1 = 0, Total2 = 0, Total3 = 0;
             decimal Paid = 0, Paid2 = 0, Paid3 = 0, Paid4 = 0;
             decimal Discount = 0, Discount2 = 0, Discount3 = 0, Discount4 = 0;
             decimal Balance = 0, Balance2 = 0, Balance3 = 0, Balance4 = 0;
             decimal latefees = 0, latefees2 = 0, latefees3 = 0, latefees4 = 0;

             //string date = (string)HttpContext.Current.Session["date"];
             OperationClass opera = new OperationClass();
             // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
             //if (dt1.Rows.Count > 0)
             //{
             HttpContext context = HttpContext.Current;
             context.Response.Clear();
             context.Response.ClearContent();
             context.Response.ClearHeaders();
             context.Response.Buffer = true;
             context.Response.ContentType = "application/vnd.ms-excel";
             context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
             context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
             context.Response.ContentEncoding = Encoding.UTF8;
             context.Response.Charset = "";
             string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
             context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
             context.Response.Write("<BR><BR><BR>");
             OperationClass operation = new OperationClass();
             DataTable dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName,Address,acadmicyear from tblcompanymaster where Isselected=1");
             context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-size:18px; font-family:algerian; margin:0px;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]) + "</div>");
             context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</font></div>");
             context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");
             //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px; font margin:0px;'> Acadmic Yeat :&emsp;" + Acadmicyear + "</div>");
             context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            // decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;


             if (dt1 != null)
             {
                 context.Response.Write("<TR><TD align='center' colspan='10'>" + dt1.Rows[0]["Batch_Code"] + "</TD></TR>");

                 if (dt1.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt1.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                     //for (int i = 0; i < ColumnNo; i++)
                     //{
                     //    if (i != 8)
                     //    {
                     //        context.Response.Write("<Td>");
                     //        context.Response.Write("<B>");
                     //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                     //        context.Response.Write("</B>");
                     //        context.Response.Write("</Td>");
                     //    }
                     //}
                     context.Response.Write("<tr>");
                     context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                     context.Response.Write("<td align='center' ><b>Standard/Div</b></td>");
                     context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                     context.Response.Write("<td align='center' ><b>Total Fees</b></td>");
                     context.Response.Write("<td align='center' ><b>Late Fee</b></td>");
                     //context.Response.Write("<td align='center' ><b>Concession</b></td>");
                     context.Response.Write("<td align='center' ><b>Paid Fee</b></td>");
                     context.Response.Write("<td align='center' ><b>Balance</b></td>");
                     context.Response.Write("</TR>");

                     foreach (DataRow row in dt1.Rows)
                     {
                         context.Response.Write("<TR>");
                         for (int i = 0; i < ColumnNo-2; i++)
                         {
                             //if (i != 8)
                             //{
                             if (i == 4 || i == 1 || i == 2)
                                 context.Response.Write("<Td align='left'>");
                             else if (i == 4 || i == 0 || i == 3)
                                 context.Response.Write("<Td align='center'>");
                             else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                 context.Response.Write("<Td align='right'>");

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                             context.Response.Write("</Td>");

                             //}

                             if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                 Total += Convert.ToDecimal(row[5]);
                             else if (i == 8)
                                 Paid += Convert.ToDecimal(row[8]);
                             else if (i == 7)
                                 Discount += Convert.ToDecimal(row[7]);
                             else if (i == 9)
                                 Balance += Convert.ToDecimal(row[9]);
                             else if (i == 6)
                                 latefees += Convert.ToDecimal(row[6]);
                         }
                         context.Response.Write("</TR>");
                     }

                     context.Response.Write("<TR>");
                     context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                     context.Response.Write("<Td><b>" + Total + "</b></Td>");
                     context.Response.Write("<Td><b>" + latefees + "</b></Td>");
                     context.Response.Write("<Td>" + Discount + "</b></Td>");

                     context.Response.Write("<Td><b>" + Paid + "</b></Td>");
                     context.Response.Write("<Td><b>" + Balance + "</b></Td>");

                     context.Response.Write("</TR>");
                 }
                 context.Response.Write("</Table>");

             }
             context.Response.Write("<BR><BR><BR>");

             if (dt2 != null)
             {
                 context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                 context.Response.Write("<TR><TD align='center' colspan='10'>" + dt2.Rows[0]["Batch_Code"] + "</TD></TR>");

                 if (dt2.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt2.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                     //for (int i = 0; i < ColumnNo; i++)
                     //{
                     //    if (i != 8)
                     //    {
                     //        context.Response.Write("<Td>");
                     //        context.Response.Write("<B>");
                     //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                     //        context.Response.Write("</B>");
                     //        context.Response.Write("</Td>");
                     //    }
                     //}
                     context.Response.Write("<tr>");
                     context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                     context.Response.Write("<td align='center' ><b>Standard/Div</b></td>");
                     context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                     context.Response.Write("<td align='center' ><b>Total Fees</b></td>");
                     context.Response.Write("<td align='center' ><b>Late Fee</b></td>");
                     //context.Response.Write("<td align='center' ><b>Concession</b></td>");
                     context.Response.Write("<td align='center' ><b>Paid Fee</b></td>");
                     context.Response.Write("<td align='center' ><b>Balance</b></td>");
                     context.Response.Write("</TR>");

                     foreach (DataRow row in dt2.Rows)
                     {
                         context.Response.Write("<TR>");
                         for (int i = 0; i < ColumnNo-2; i++)
                         {
                             //if (i != 8)
                             //{
                             if (i == 4 || i == 1 || i == 2)
                                 context.Response.Write("<Td align='left'>");
                             else if (i == 4 || i == 0 || i == 3)
                                 context.Response.Write("<Td align='center'>");
                             else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                 context.Response.Write("<Td align='right'>");

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                             context.Response.Write("</Td>");

                             //}

                             if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                 Total1 += Convert.ToDecimal(row[5]);
                             else if (i == 8)
                                 Paid2 += Convert.ToDecimal(row[8]);
                             else if (i == 7)
                                 Discount2 += Convert.ToDecimal(row[7]);
                             else if (i == 9)
                                 Balance2 += Convert.ToDecimal(row[9]);
                             else if (i == 6)
                                 latefees2 += Convert.ToDecimal(row[6]);
                         }
                         context.Response.Write("</TR>");
                     }

                     context.Response.Write("<TR>");
                     context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                     context.Response.Write("<Td><b>" + Total1 + "</b></Td>");
                     context.Response.Write("<Td><b>" + latefees2 + "</b></Td>");
                     context.Response.Write("<Td>" + Discount2 + "</b></Td>");

                     context.Response.Write("<Td><b>" + Paid2 + "</b></Td>");
                     context.Response.Write("<Td><b>" + Balance2 + "</b></Td>");

                     context.Response.Write("</TR>");
                 }
                 context.Response.Write("</Table>");

             }
             context.Response.Write("<BR><BR><BR>");

             if (dt3 != null)
             {
                 context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                 context.Response.Write("<TR><TD align='center' colspan='10'>" + dt3.Rows[0]["Batch_Code"] + "</TD></TR>");

                 if (dt3.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt3.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                     //for (int i = 0; i < ColumnNo; i++)
                     //{
                     //    if (i != 8)
                     //    {
                     //        context.Response.Write("<Td>");
                     //        context.Response.Write("<B>");
                     //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                     //        context.Response.Write("</B>");
                     //        context.Response.Write("</Td>");
                     //    }
                     //}
                     context.Response.Write("<tr>");
                     context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                     context.Response.Write("<td align='center' ><b>Standard/Div</b></td>");
                     context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                     context.Response.Write("<td align='center' ><b>Total Fees</b></td>");
                     context.Response.Write("<td align='center' ><b>Late Fee</b></td>");
                     //context.Response.Write("<td align='center' ><b>Concession</b></td>");
                     context.Response.Write("<td align='center' ><b>Paid Fee</b></td>");
                     context.Response.Write("<td align='center' ><b>Balance</b></td>");
                     context.Response.Write("</TR>");

                     foreach (DataRow row in dt3.Rows)
                     {
                         context.Response.Write("<TR>");
                         for (int i = 0; i < ColumnNo-2; i++)
                         {
                             //if (i != 8)
                             //{
                             if (i == 4 || i == 1 || i == 2)
                                 context.Response.Write("<Td align='left'>");
                             else if (i == 4 || i == 0 || i == 3)
                                 context.Response.Write("<Td align='center'>");
                             else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                 context.Response.Write("<Td align='right'>");

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                             context.Response.Write("</Td>");

                             //}

                             if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                 Total2 += Convert.ToDecimal(row[5]);
                             else if (i == 8)
                                 Paid3 += Convert.ToDecimal(row[8]);
                             else if (i == 7)
                                 Discount3 += Convert.ToDecimal(row[7]);
                             else if (i == 9)
                                 Balance3 += Convert.ToDecimal(row[9]);
                             else if (i == 6)
                                 latefees3 += Convert.ToDecimal(row[6]);
                         }
                         context.Response.Write("</TR>");
                     }
                 }
                 context.Response.Write("<TR>");
                 context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                 context.Response.Write("<Td><b>" + Total2 + "</b></Td>");
                 context.Response.Write("<Td><b>" + latefees3 + "</b></Td>");
                 context.Response.Write("<Td>" + Discount3 + "</b></Td>");
                 
                 context.Response.Write("<Td><b>" + Paid3 + "</b></Td>");
                 context.Response.Write("<Td><b>" + Balance3 + "</b></Td>");

                 context.Response.Write("</TR>");

                 context.Response.Write("</Table>");

             }
             context.Response.Write("<BR><BR><BR>");

             if (dt4 != null)
             {
                 context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

                 context.Response.Write("<TR><TD align='center' colspan='10'>" + dt4.Rows[0]["Batch_Code"] + "</TD></TR>");

                 if (dt4.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt4.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                     //for (int i = 0; i < ColumnNo; i++)
                     //{
                     //    if (i != 8)
                     //    {
                     //        context.Response.Write("<Td>");
                     //        context.Response.Write("<B>");
                     //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                     //        context.Response.Write("</B>");
                     //        context.Response.Write("</Td>");
                     //    }
                     //}
                     context.Response.Write("<tr>");
                     context.Response.Write("<td align='center' ><b>Sr No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Code</b></td>");
                     context.Response.Write("<td align='center' ><b>Standard/Div</b></td>");
                     context.Response.Write("<td align='center' ><b>Roll No</b></td>");
                     context.Response.Write("<td align='center' ><b>Student Name</b></td>");
                     context.Response.Write("<td align='center' ><b>Total Fees</b></td>");
                     context.Response.Write("<td align='center' ><b>Late Fee</b></td>");
                     //context.Response.Write("<td align='center' ><b>Concession</b></td>");
                     context.Response.Write("<td align='center' ><b>Paid Fee</b></td>");
                     context.Response.Write("<td align='center' ><b>Balance</b></td>");
                     context.Response.Write("</TR>");

                     foreach (DataRow row in dt4.Rows)
                     {
                         context.Response.Write("<TR>");
                         for (int i = 0; i < ColumnNo-2; i++)
                         {
                             //if (i != 8)
                             //{
                             if (i == 4 || i == 1 || i == 2)
                                 context.Response.Write("<Td align='left'>");
                             else if (i == 4 || i == 0 || i == 3)
                                 context.Response.Write("<Td align='center'>");
                             else if (i == 5 || i == 6 || i == 7 || i == 8 || i == 9)
                                 context.Response.Write("<Td align='right'>");

                             context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                             context.Response.Write("</Td>");

                             //}

                             if (i == 5 && Convert.ToString(row[8]) != "RTE")
                                 Total3 += Convert.ToDecimal(row[5]);
                             else if (i == 8)
                                 Paid4 += Convert.ToDecimal(row[8]);
                             else if (i == 7)
                                 Discount4 += Convert.ToDecimal(row[7]);
                             else if (i == 9)
                                 Balance4 += Convert.ToDecimal(row[9]);
                             else if (i == 6)
                                 latefees4 += Convert.ToDecimal(row[6]);
                         }
                         context.Response.Write("</TR>");
                     }
                 }
                 context.Response.Write("<TR>");
                 context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                 context.Response.Write("<Td><b>" + Total3 + "</b></Td>");
                 context.Response.Write("<Td><b>" + latefees4 + "</b></Td>");
                 
                 context.Response.Write("<Td>" + Discount4 + "</b></Td>");
                 context.Response.Write("<Td><b>" + Paid4 + "</b></Td>");
                 context.Response.Write("<Td><b>" + Balance4 + "</b></Td>");

                 context.Response.Write("</TR>");

                 context.Response.Write("</Table>");

             }
             context.Response.Write("<BR><BR>");

             decimal AllTotal = Total1 + Total2 + Total3 + Total;
             decimal AllPaid = Paid + Paid2 + Paid3 + Paid4;
             decimal AllDiscount = Discount2 + Discount3 + Discount4 + Discount;
             decimal AllBalance = Balance2 + Balance3 + Balance + Balance4;
             decimal Alllatefees = latefees2 + latefees3 + latefees4 + latefees;

             context.Response.Write("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
             context.Response.Write("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
             context.Response.Write("<TR>");


             //  sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
             context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='2'><b>TOTAL AMOUNT&nbsp;:&nbsp;" + AllTotal + "</b></Td>");
             context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='2'><b>LATE FEE&nbsp;:&nbsp;" + Alllatefees + "</b></td>");
             //context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'><b>CONCESSION&nbsp;:&nbsp;" + AllDiscount + "</b></Td>");
             context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='2'><b>PAID FEE&nbsp;:&nbsp;" + AllPaid + "</b></Td>");
             context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='3'><b>BALANCE&nbsp;:&nbsp;" + AllBalance + "</b></Td>");

             context.Response.Write("</TR>");
             context.Response.Write("</Table>");


                 context.Response.Write("</font>");
                 HttpContext.Current.Session["Reportid"] = "0";
                 context.Response.Flush();
                 context.Response.End();
             
         }

         catch (Exception e)
         {

         }
     }

}


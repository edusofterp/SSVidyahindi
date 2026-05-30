using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class MasterPage_Default2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

        if (Request.QueryString["Name"] == "Staff Details")
        {
            NormalExcelFileCollection1("0");
        }
        else if (Request.QueryString["Name"] == "StaffPdf")
        {
            NormalPdfFileCollection1("0");
        }


    }

    [WebMethod]
    public void NormalExcelFileCollection1(string MinusColumn)
    {
        try
        {
            // Get DataTable from session
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            OperationClass operation = new OperationClass();

            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            // EPPlus license context
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            //using (ExcelPackage package = new ExcelPackage())
            //{
            //    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Staff Collection");

            //    int row = 1;

            //    // Heading
            //    ws.Cells[row, 1].Value = SchoolName.ToUpper();
            //    ws.Cells[row, 1, row, 9].Merge = true;
            //    ws.Cells[row, 1].Style.Font.Size = 20;
            //    ws.Cells[row, 1].Style.Font.Bold = true;
            //    ws.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            //    row++;

            //    ws.Cells[row, 1].Value = Address.ToUpper();
            //    ws.Cells[row, 1, row, 9].Merge = true;
            //    ws.Cells[row, 1].Style.Font.Size = 13;
            //    ws.Cells[row, 1].Style.Font.Bold = true;
            //    ws.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            //    row++;

            //    ws.Cells[row, 1].Value = Convert.ToString(HttpContext.Current.Request.QueryString["Heading"]) + " :- " + DateTime.Now.ToString();
            //    ws.Cells[row, 1, row, 9].Merge = true;
            //    ws.Cells[row, 1].Style.Font.Size = 14;
            //    ws.Cells[row, 1].Style.Font.Bold = true;
            //    ws.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            //    row += 2;

            //    // Table Header
            //    ws.Cells[row, 1].Value = "SR NO";
            //    ws.Cells[row, 2].Value = "STAFF NAME";
            //    ws.Cells[row, 3].Value = "DESIGNATION";
            //    ws.Cells[row, 4].Value = "DOB";
            //    ws.Cells[row, 5].Value = "CONTACT NO";
            //    ws.Cells[row, 6].Value = "ADDRESS";
            //    ws.Cells[row, 7].Value = "BLOOD GROUP";
            //    ws.Cells[row, 8].Value = "IMAGE";
            //    ws.Cells[row, 9].Value = "QR CODE";

            //    using (var range = ws.Cells[row, 1, row, 9])
            //    {
            //        range.Style.Font.Bold = true;
            //        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            //        range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            //        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            //        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            //    }

            //    row++;

            //    int count = 0;
            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        count++;
            //        ws.Cells[row, 1].Value = count;
            //        ws.Cells[row, 2].Value = dr["Name"].ToString();
            //        ws.Cells[row, 3].Value = dr["Post"].ToString();
            //        ws.Cells[row, 4].Value = dr["DOB"].ToString();
            //        ws.Cells[row, 5].Value = dr["ContactNo"].ToString();
            //        ws.Cells[row, 6].Value = dr["Address"].ToString();
            //        ws.Cells[row, 7].Value = dr["BloodGroup"].ToString();

            //        // Staff Image
            //        //string imgPath = HttpContext.Current.Server.MapPath(dr["imagePath"].ToString());
            //        //if (File.Exists(imgPath))
            //        //{
            //        //    FileInfo file = new FileInfo(imgPath);
            //        //    var pic = ws.Drawings.AddPicture("StaffImg" + row, file);
            //        //    pic.SetPosition(row - 1, 5, 7, 5); // RowIndex, RowOffset, ColIndex, ColOffset
            //        //    pic.SetSize(80, 60);
            //        //    pic.EditAs = eEditAs.OneCell; // Move with cell
            //        //}
            //        // Staff Image
            //        string imgPath = HttpContext.Current.Server.MapPath(dr["imagePath"].ToString());
            //        if (File.Exists(imgPath))
            //        {
            //            FileInfo file = new FileInfo(imgPath);
            //            var pic = ws.Drawings.AddPicture("StaffImg" + row, file);

            //            // Place image in column 8 (index 7)
            //            pic.From.Row = row - 1;
            //            pic.From.Column = 7;

            //            // Set size (fixed)
            //            pic.SetSize(80, 60);

            //            // ✅ Lock image inside the cell
            //            pic.EditAs = eEditAs.OneCell; // Move/resize with cell
            //            pic.Locked = true;            // Image itself locked (cannot be dragged independently)

            //            // Adjust row/column to fit the image
            //            ws.Row(row).Height = 60 * 0.75;   // ~45 points
            //            ws.Column(8).Width = 80 / 7.0;    // ~11.5 units

            //        }



            //        // QR Code (if stored path exists)
            //        if (dt.Columns.Contains("QRCodePath"))
            //        {
            //            string qrPath = HttpContext.Current.Server.MapPath(dr["QRCodePath"].ToString());
            //            if (File.Exists(qrPath))
            //            {
            //                FileInfo qrFile = new FileInfo(qrPath);
            //                var pic = ws.Drawings.AddPicture("QrImg" + row, qrFile);
            //                pic.SetPosition(row - 1, 5, 8, 5);
            //                pic.SetSize(80, 80);
            //                pic.EditAs = eEditAs.OneCell;
            //            }
            //        }

            //        row++;
            //    }

            //    // AutoFit Columns
            //    ws.Cells[1, 1, row, 9].AutoFitColumns();

            //    // Send to Browser
            //    HttpContext context = HttpContext.Current;
            //    context.Response.Clear();
            //    context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //    context.Response.AddHeader("content-disposition", "attachment; filename=Staff_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx");
            //    context.Response.BinaryWrite(package.GetAsByteArray());
            //    context.Response.End();
            //}
        }
        catch (Exception ex)
        {
            // Handle error (you can log ex.Message)
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [WebMethod]
    public void NormalPdfFileCollection1(string MinusColumn)
    {
        try
        {
            // Get DataTable from session
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            OperationClass operation = new OperationClass();

            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            // Create PDF Document
            Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
            pdfDoc.Open();

            // Title
            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            Paragraph title = new Paragraph(SchoolName.ToUpper(), titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(title);

            // Address
            Paragraph addr = new Paragraph(Address.ToUpper(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9));
            addr.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(addr);

            pdfDoc.Add(new Paragraph(" ")); // blank line
            pdfDoc.Add(new Paragraph(
                Convert.ToString(HttpContext.Current.Request.QueryString["Heading"])
                + " :- " + DateTime.Now.ToString(),
                FontFactory.GetFont(FontFactory.HELVETICA, 9)
            ));
            pdfDoc.Add(new Paragraph(" "));

            // Table with 9 columns
            PdfPTable table = new PdfPTable(9);
            table.WidthPercentage = 100;
            float[] widths = new float[] { 5f, 15f, 15f, 10f, 15f, 20f, 10f, 15f, 15f };
            table.SetWidths(widths);

            // Header Row
            string[] headers = { "SR NO", "STAFF NAME", "DESIGNATION", "DOB", "CONTACT NO", "ADDRESS", "BLOOD GROUP", "IMAGE", "QR CODE" };
            foreach (string head in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(head, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8)));
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

            // Data Rows
            int count = 0;
            foreach (DataRow dr in dt.Rows)
            {
                count++;
                table.AddCell(new Phrase(count.ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Name"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Post"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["DOB"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["ContactNo"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["Address"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                table.AddCell(new Phrase(dr["BloodGroup"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 8)));

                // Staff Image
                //try
                //{
                //    string imgPath = HttpContext.Current.Server.MapPath(dr["imagePath"].ToString());
                //    if (File.Exists(imgPath))
                //    {
                //        iTextSharp.text.Image staffImg = iTextSharp.text.Image.GetInstance(imgPath);
                //        staffImg.ScaleToFit(50f, 50f);
                //        PdfPCell imgCell = new PdfPCell(staffImg, true);
                //        imgCell.HorizontalAlignment = Element.ALIGN_CENTER;
                //        table.AddCell(imgCell);
                //    }
                //    else { table.AddCell(new Phrase("No Image", FontFactory.GetFont(FontFactory.HELVETICA, 8))); }
                //}
                //catch { table.AddCell(new Phrase("Error", FontFactory.GetFont(FontFactory.HELVETICA, 8))); }
                // Staff Image
                try
                {
                    string imgPath = HttpContext.Current.Server.MapPath(dr["imagePath"].ToString());
                    if (File.Exists(imgPath))
                    {
                        iTextSharp.text.Image staffImg = iTextSharp.text.Image.GetInstance(imgPath);
                        staffImg.ScaleToFit(45f, 45f); // slightly smaller to leave margin

                        PdfPCell imgCell = new PdfPCell(staffImg, true);
                        imgCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        imgCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                        // Add padding inside cell (top, right, bottom, left)
                        imgCell.Padding = 4f;

                        // Keep border
                        imgCell.Border = iTextSharp.text.Rectangle.BOX;
                        imgCell.BorderWidth = 0.5f;

                        table.AddCell(imgCell);
                    }
                    else
                    {
                        PdfPCell noImgCell = new PdfPCell(new Phrase("No Image", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                        noImgCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        noImgCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        table.AddCell(noImgCell);
                    }
                }
                catch
                {
                    PdfPCell errCell = new PdfPCell(new Phrase("Error", FontFactory.GetFont(FontFactory.HELVETICA, 8)));
                    errCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    errCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    table.AddCell(errCell);
                }


                // QR Code
                try
                {
                    if (dt.Columns.Contains("QRCodePath"))
                    {
                        string qrPath = HttpContext.Current.Server.MapPath(dr["QRCodePath"].ToString());
                        if (File.Exists(qrPath))
                        {
                            iTextSharp.text.Image qrImg = iTextSharp.text.Image.GetInstance(qrPath);
                            qrImg.ScaleToFit(50f, 50f);
                            PdfPCell qrCell = new PdfPCell(qrImg, true);
                            qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(qrCell);
                        }
                        else { table.AddCell(new Phrase("No QR", FontFactory.GetFont(FontFactory.HELVETICA, 8))); }
                    }
                    else { table.AddCell(new Phrase("N/A", FontFactory.GetFont(FontFactory.HELVETICA, 8))); }
                }
                catch { table.AddCell(new Phrase("Error", FontFactory.GetFont(FontFactory.HELVETICA, 8))); }
            }


            pdfDoc.Add(table);

            pdfDoc.Close();

            // Send to browser
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ContentType = "application/pdf";
            context.Response.AddHeader("content-disposition", "attachment; filename=Staff_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
            context.Response.BinaryWrite(ms.ToArray());
            context.Response.End();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }


    [WebMethod]
    public static string GetDepartmentList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = "SELECT DISTINCT Department FROM tbl_departmentmaster ORDER BY Department;";
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  ", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName =// "MR. " +
                              row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName =// "MRS. " +
                                  row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = //"MISS. " +
                                   row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                }

            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
    {
        System.Diagnostics.Debug.WriteLine("Reached Backend Executing Get Staff Data");
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (!string.IsNullOrEmpty(ID))
        {
            condition += " AND a.ID='" + ID + "'";
        }
        if (!string.Equals(Post, "YYY", StringComparison.OrdinalIgnoreCase))
        {
            condition += " AND a.Post='" + Post + "'";
        }
        if (!string.Equals(Department, "YYY", StringComparison.OrdinalIgnoreCase))
        {
            condition += " AND a.Department='" + Department + "'";
        }

        string selectStatement = string.Format(@"
        SELECT DISTINCT 
       a.ID, a.Name, a.Post, b.imagePath,convert(varchar,b.DOB,103)DOB, a.ContactNo, a.Address [Address], b.BloodGroup,
       ISNULL(a.email,'contact.edusofterp@gmail.com') AS email
        FROM tbl_HRInterviewMasternew a
        INNER JOIN tbl_HRStaffnew b ON a.ID=b.Staff_ID
        WHERE ISNULL(b.iscancelled,0)!=1 {0} 
          AND acadmic_year={1}",
              condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = operation.GetTable4Command(selectStatement);
        HttpContext.Current.Session["dt"] = dt;

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
                business.Email = Convert.ToString(dt.Rows[i]["email"]);

                string photoPath = Convert.ToString(dt.Rows[i]["imagePath"]);

                // ✅ Validate photo path
                if (string.IsNullOrEmpty(photoPath))
                {
                    photoPath = "/Images/Staff/NoPhoto.jpg";
                }
                else
                {
                    string fullPath = HttpContext.Current.Server.MapPath(photoPath);
                    if (!System.IO.File.Exists(fullPath))
                    {
                        photoPath = "/Images/Staff/NoPhoto.jpg";
                    }
                }

                business.Imagepath = photoPath;

                ilist.Add(business);
            }
        }

        return ilist;
    }
}



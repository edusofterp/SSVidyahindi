<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="uploadpdf.aspx.cs" Inherits="Master_uploadpdf"  %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<style>
    body {
        background: linear-gradient(120deg, #e0e7ff 0%, #f3f8ff 100%);
        font-family: 'Poppins', 'Segoe UI', sans-serif;
    }
    .glass-card {
        background: rgba(255,255,255,0.8);
        border-radius: 20px;
        box-shadow: 0 12px 40px rgba(44, 101, 242, 0.08), 0 1.5px 8px #c5d4edcc;
        backdrop-filter: blur(8px);
        padding: 20px 7vw;
        margin: 40px auto 30px auto;
        max-width: 70%;
    }
    .upload-icon {
        font-size: 2.4rem;
        color: #6366f1;
        background: linear-gradient(145deg, #a5b4fc 60%, #c7d2fe 100%);
        border-radius: 50%;
        padding: 15px;
        margin: 0 auto 12px auto;
        display: flex; justify-content: center; align-items: center;
        width: 62px; height: 62px;
        box-shadow: 0 6px 24px #6366f14a;
    }
    h3, h5 {
        color: #4452ff;
        text-align: center;
        font-weight: 800;
        margin-bottom: 16px;
        margin-top: 0px;
        letter-spacing: 1px;
    }
    label {
        font-size: 1.1rem;
        font-weight: 600;
        color: #3b5bdb;
        margin-bottom: 7px;
        letter-spacing: 0.5px;
    }
    .form-control {
        border: none;
        border-bottom: 2px solid #6366f1;
        border-radius: 8px 8px 0 0;
        background: #f5f8ff;
        margin-bottom: 18px;
        font-size: 1.05rem;
        padding: 6px 14px 11px 16px;
        box-shadow: 0 1px 8px #c5d4ed33;
        transition: border-color 0.4s;
    }
    .form-control:focus {
        border-bottom: 2.5px solid #6366f1;
        background: #e6edfa;
        outline: none;
        box-shadow: 0 4px 16px #6366f133;
    }
    .btn-custom {
        background: linear-gradient(120deg, #6366f1 50%, #4f8cff 100%);
        color: #fff;
        border: none;
        padding: 14px 36px;
        font-size: 1.15rem;
        border-radius: 28px;
        font-weight: 700;
        box-shadow: 0 6px 22px #6366f13d;
        transition: transform 0.33s, background 0.34s;
    }
    .btn-custom:hover {
        background: linear-gradient(110deg, #66ffdd, #6366f1);
        transform: scale(1.05);
        box-shadow: 0 12px 36px #6366f16c;
    }
    .upload-drop {
        border: 2.5px dashed #6366f1;
        border-radius: 18px;
        background: linear-gradient(90deg, #dbeafe 40%, #e0e7ff 100%);
        padding: 30px 0;
        text-align: center;
        color: #6574cd;
        font-weight: 600;
        cursor: pointer;
        font-size: 1.15rem;
        margin-bottom: 20px;
        transition: border-color 0.4s, background 0.38s;
    }
    .upload-drop:hover {
        background: #e0e7ff;
        border-color: #4452ff;
    }
    .glass-table-card {
        margin-top: 32px;
    }
    .table {
        width: 100%;
        border-collapse: separate;
        border-radius: 18px;
        box-shadow: 0 8px 24px #6366f13f;
        overflow: hidden;
    }
    .table thead tr {
        background: linear-gradient(100deg, #6366f1 70%, #6991fc 100%);
        color: #fff;
        font-size: 1.1rem;
        letter-spacing: 0.7px;
    }
    .table tbody tr {
        background: rgba(255,255,255,0.85);
        border-bottom: 1.5px solid #d6e7fe;
        transition: background 0.17s;
    }
    .table tbody tr:nth-child(odd) {
        background: #eef2ff;
    }
    .table tbody tr:hover {
        background: #c1d1ff4d;
        box-shadow: 0 2px 8px #6366f15a;
    }
    .btn-sm {
        padding: 7px 16px;
        font-size: 0.98rem;
        border-radius: 20px;
        font-weight: 500;
        transition: background 0.3s;
    }
    .btn-primary {
        background: linear-gradient(110deg, #6366f1 60%, #66ffdd 140%);
        color: white;
        border: none;
    }
    .btn-primary:hover {
        background: #6574cd;
    }
    .btn-success {
        background: linear-gradient(120deg, #32c48d 60%, #66ff99 140%);
        color: #fff;
        border: none;
    }
    .btn-success:hover {
        background: #318957;
    }
</style>

<div class="glass-card">
    <div class="upload-icon">📄</div>
    <h3>Monthly Newsletter Upload</h3>
    <div class="row" style="margin-bottom:22px;">
        <div class="col-md-5">
            <label for="<%= ddlMonth.ClientID %>">Select Month</label>
            <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Select Month --" Value="" />
                <asp:ListItem Text="January" Value="01" />
                <asp:ListItem Text="February" Value="02" />
                <asp:ListItem Text="March" Value="03" />
                <asp:ListItem Text="April" Value="04" />
                <asp:ListItem Text="May" Value="05" />
                <asp:ListItem Text="June" Value="06" />
                <asp:ListItem Text="July" Value="07" />
                <asp:ListItem Text="August" Value="08" />
                <asp:ListItem Text="September" Value="09" />
                <asp:ListItem Text="October" Value="10" />
                <asp:ListItem Text="November" Value="11" />
                <asp:ListItem Text="December" Value="12" />
            </asp:DropDownList>
        </div>

        <div class="col-md-7">
            <label for="<%= FileUpload1.ClientID %>">Select PDF File</label>
            <div class="upload-drop" onclick="document.getElementById('<%= FileUpload1.ClientID %>').click();">
                Drag & Drop PDF here or click to browse
            </div>
            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control d-none" accept=".pdf" />
        </div>
    </div>
    <div class="text-center">
        <asp:Button ID="btnUpload" runat="server" Text="Upload PDF" CssClass="btn-custom" OnClick="btnUpload_Click" />
    </div>
    <div class="text-center mt-3">
        <asp:Label ID="lblMessage" runat="server" Font-Size="Medium" />
    </div>
</div>

<div class="glass-card glass-table-card">
    <h5>Uploaded Newsletters</h5>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table"
        HeaderStyle-CssClass="gridview-header"
        RowStyle-CssClass="gridview-row"
        DataKeyNames="Id"
        OnRowEditing="GridView1_RowEditing"
        OnRowCancelingEdit="GridView1_RowCancelingEdit">
        <Columns>
            <asp:BoundField DataField="FileName" HeaderText="File Name" ReadOnly="true" />
            <asp:BoundField DataField="MonthName" HeaderText="Month" ReadOnly="true" />
            <asp:BoundField DataField="UploadDate" HeaderText="Uploaded On" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="true" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="Edit" CssClass="btn btn-sm btn-primary me-2" />
                    <asp:HyperLink ID="lnkDownload" runat="server"
                        Text="Download" CssClass="btn btn-sm btn-success"
                        Target="_blank" NavigateUrl='<%# Eval("FilePath") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</div>

<asp:Panel ID="pnlUpdate" runat="server" Visible="false" CssClass="glass-card" style="max-width:700px;">
    <h5 class="text-center text-info">Update Selected Newsletter</h5>
    <asp:HiddenField ID="HiddenId" runat="server" />
    <div class="text-center">
        <asp:FileUpload ID="FileUploadUpdate" runat="server" accept=".pdf" CssClass="form-control w-50 d-inline-block" />
        <asp:Button ID="btnUpdatePdf" runat="server" Text="Update PDF" OnClick="btnUpdatePdf_Click" CssClass="btn btn-success ms-2" />
    </div>
</asp:Panel>


</asp:Content>

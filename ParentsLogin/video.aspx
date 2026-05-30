<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="video.aspx.cs" Inherits="Master_video" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
<script src="FlowPlayer/flowplayer-3.2.12.min.js" type="text/javascript"></script>
<script type="text/javascript">
    flowplayer("a.player", "FlowPlayer/flowplayer-3.2.16.swf", {
        plugins: {
            pseudo: { url: "FlowPlayer/flowplayer.pseudostreaming-3.2.12.swf" }
        },
        clip: { provider: 'pseudo', autoPlay: false},
    });
</script>

    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master >>Video Upload</span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
    </div>

    <form runat="server">
          



<%--<asp:FileUpload ID="FileUpload2" runat="server"/>--%>
<%--<asp:Button ID="Button2" runat="server" Text="Upload" OnClick="Upload" />--%>

<asp:GridView ID="GridView1" Width="100%" runat="server" 
        HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
    RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
    AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" 
        BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" 
        EnableModelValidation="false"> 
<AlternatingRowStyle BackColor="White" ForeColor="#000000"></AlternatingRowStyle>
    <Columns>
        <asp:BoundField DataField="Name" HeaderText="File Name"/>
        <asp:TemplateField ItemStyle-HorizontalAlign = "Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkDownload" runat="server" style="
    color: blue;
    font-size: 24px;
" Text="Download" OnClick="DownloadFile"
                    CommandArgument='<%# Eval("Id") %>'></asp:LinkButton>
            </ItemTemplate>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
        </asp:TemplateField>
        <asp:BoundField DataField="batch" HeaderText="Section" />

        <asp:BoundField DataField="classname" HeaderText="Class Name" 
            SortExpression="class_name" />

        <asp:BoundField DataField="book_name" HeaderText="BOOK NAME" 
            SortExpression="book_name" />

    </Columns>
    <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />

<HeaderStyle BackColor="#A55129" ForeColor="White" Font-Bold="True"></HeaderStyle>

    <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
    <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
</asp:GridView>
</form>
  
</asp:Content>


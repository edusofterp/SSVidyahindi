<%@ Page Language="C#" MasterPageFile="~/MasterF/MAIL.master" AutoEventWireup="true" CodeFile="Send_Mail.aspx.cs" Inherits="SMS_Send_by_Group"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>


<script type="text/javascript" language="javascript">
    function btnClear_Click() {
        $('#<%= txtmessage.ClientID %>')[0].value = "";
          
    
    }
    
        
    </script>
    <div align="center">
<div class="well">
        
    
 <table style="width: 83%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
        <tr>
            <td style="width: 272px" align="center">
                <b><span style="font-size: medium; text-align:center; font-family: Book Antiqua;">&nbsp;&nbsp;&nbsp; Email </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </b></td>
            <td style="width: 484px">
                <asp:TextBox ID="txtemail" runat="server" Width="431px" Height="120px" 
                    TextMode="MultiLine" class="form-control" 
                    style="float:left;" 
                    ReadOnly="True" ></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="RequiredFieldValidator" Style="Float:left;" 
                    ControlToValidate="txtemail" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td style="width: 272px" align="center">
                <b><span style="font-size: medium; text-align:center">&nbsp;&nbsp;&nbsp; Subject</span></b></td>
            <td style="width: 484px">
                <asp:TextBox ID="txtSubject" runat="server" Width="403px" Height="37px" 
                    class="form-control" Style=" float:left;"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                    ControlToValidate="txtSubject" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td style="width: 272px" align="center">
                <span style="font-size: medium; text-align:center">&nbsp;&nbsp;&nbsp; <b>Body</b>&nbsp;&nbsp;</span>
            </td>
            <td style="width: 484px">
                <asp:TextBox ID="txtmessage" MaxLength="160" runat="server" Height="124px" Width="431px" 
                    TextMode="MultiLine" class="form-control" 
                    style=" float:left;"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="txtmessage" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large" Style=" float:left;"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" Height="36px" 
                    class="btn btn-primary btn-lg" onclick="btnSubmit_Click"/>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input class= "btn btn-primary btn-lg" value="Clear" type="button" onclick="btnClear_Click();" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="Label1" runat="server" Text=""></asp:Label></td>
        </tr>
    </table>
    </div>
    
    </div>

</asp:Content>


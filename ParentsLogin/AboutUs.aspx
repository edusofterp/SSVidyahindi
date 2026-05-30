
<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="AboutUs.aspx.cs" Inherits="ParentsLogin_AboutUs"  %>

   

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">    
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            fnGetExistingDetails();          
            $('#txtaddress').focus();         
        });    

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "AboutUs.aspx/GetExistingBoardDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else if (msg.d == 0 || msg.d == "0" || msg.d <= 0) {
                        jAlert('Record not found.', 'Information Message', function (r) { $('#txtaddress').focus(); });
                    }                   
                },
                error: function () {
                    jAlert('Loading Error.', 'Error Message', function (r) { $('#txtaddress').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtaddress')[0].innerHTML = item.Code;
            //$('#txtarea')[0].innerHTML = item.Code;
        }

        function ValidateAlpha(evt) {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)

                return false;
            return true;
        }

    </script>  
       <div class="form">
           <br />
           <br />
    <table style="width:80%;" id="table1">
        <tr>          
            <td align="center">   
                <textarea  id="txtaddress" placeholder="Write Something...."  cols="70" rows="10" style="width: 70%;height:100%; margin-left: 250px;" disabled="disabled"></textarea>                    
            </td>
        </tr>
        
       
    </table>
    </div>    
</asp:Content>
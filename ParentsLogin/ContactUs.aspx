
<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="ContactUs.aspx.cs" Inherits="ParentsLogin_ContactUs"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">   
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            fnGetExistingDetails();
            $('#txtaddress').focus();
        });

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "ContactUs.aspx/GetExistingBoardDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else if (msg.d == 0 || msg.d == "0" || msg.d <= 0) {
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
            $('#txtaddress')[0].innerHTML = item.Address;
            $('#txtSchoolName')[0].innerHTML = item.Name;
            $('#txtNumber')[0].innerHTML = item.ContactNo;
            $('#txtNumber1')[0].innerHTML = item.ContactNo1;            
            $('#txtSchoolEmail')[0].innerHTML = item.Email;
            $('#txtManager')[0].innerHTML = item.AC1;
            $('#txtManagerNumber')[0].innerHTML = item.AC;
        }

        function ValidateAlpha(evt) {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)

                return false;
            return true;
        }

    </script> 
    <style>
        .Label{
            background-color:azure;
        }
    </style>
       <div class="form">
           <br />           
    <div class="app-body" id="divdetails" style="font-family: book antiqua;">
        <center>
            <div id="personal" class="tab-section">
                <table id="Table1" class="data-table" style="width: 80%;">                 
                    <tr>
                        <td align="left" colspan="4" style="height: 5px;text-align:center;background-color:#80d5d0;" class="header" id="personaldetail">
                            <b>Contact Us</b>
                        </td>
                    </tr>
                 
                    <tr>
                        <td  style="width: 10%;" align="right" class="Label">
                           <b> Locate Us :</b>
                        </td>
                        <td colspan="4" style="width: 20%; text-transform: capitalize" id="txtaddress" align="left" class="Label">
                        </td>                      
                    </tr>   
                    <tr align="center">
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  School Name:</b>
                        </td>
                        <td style="width: 20%;" id="txtSchoolName" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Office Number1:</b>
                        </td>
                        <td style="width: 20%;" id="txtNumber" align="left" class="Label">
                        </td>
                    </tr>
                     <tr align="center">
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  School Email Us:</b>
                        </td>
                        <td style="width: 20%;" id="txtSchoolEmail" align="left" class="Label">
                        </td>
                      <td style="width: 10%;" align="right" class="Label">
                          <b>  Office Number2:</b>
                        </td>
                        <td style="width: 20%;" id="txtNumber1" align="left" class="Label">
                        </td>
                    </tr>
                    <tr align="center">                        
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Manager Name:</b>
                        </td>
                        <td style="width: 20%;" id="txtManager" align="left" class="Label">
                        </td>
                        <td style="width: 20%;" align="right" class="Label">
                          <b>  Manager Contact Number:</b>
                        </td>
                        <td colspan="4" style="width: 20%;" id="txtManagerNumber" align="left" class="Label">
                        </td>
                    </tr>
                </table>
            </div>
        </center>
    </div>
    </div>    
</asp:Content>

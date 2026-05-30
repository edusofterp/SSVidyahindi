<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CompanyExpensence.aspx.cs" Inherits="Account_CompanyExpensence" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Account Master >>Company Expense</span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <b>COMPANY DETAILS</b>
    </div>
    <div class="RightColumn">
        <%--<table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp&nbsp<input type="radio"
                            value="2" id="Radio2" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>--%>
        <table class="table table-striped table-condensed" id="table1" style="width: 100%">
            <%--<tr>
                <td colspan="2" class="pageheader">
                    Expenditure Details
                </td>
            </tr>--%>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Company ID
                </td>
                <td style="width: 40%;">
                    <input id="txtexpenditurecode" class="form-control input-sm" style="width: 20%;"
                        value="00" disabled="disabled" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Company Name
                </td>
                <td>
                    <input id="txtcompanyname" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Address
                </td>
                <td>
                    <input id="txtaddress" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Phone No.
                </td>
                <td>
                    <input id="txtcompanyno" class="form-control input-sm" style="width: 40%; text-transform: uppercase;"
                        maxlength="10" onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Email ID
                </td>
                <td>
                    <input id="txtcustemailid" style="width: 40%; text-transform: lowercase" placeholder="Enter valid email"
                        onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    <%--<input id="txtcustemailid" class="form-control input-sm" style="width: 40%; text-transform: uppercase;"
                        onkeypress="return ValidateAlpha(event);" />--%>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Service-Tax No.
                </td>
                <td>
                    <input id="txtservicetaxno" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Job of the Company
                </td>
                <td>
                    <input id="txtcompanyjob" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td colspan='2'>
                    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
                        <b>OWNER DETAILS</b>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Owner Name
                </td>
                <td>
                    <input id="txtownername" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Address
                </td>
                <td>
                    <input id="txtowneraddress" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Mobile No.
                </td>
                <td>
                    <input id="txtownerno" class="form-control input-sm" style="width: 40%; text-transform: uppercase;"
                        maxlength="10" onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Email ID
                </td>
                <td>
                    <input id="txtowneremailid" style="width: 40%;" placeholder="Enter valid email" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" class="form-control input-sm text-lowercase" />
                    <%--<input id="txtowneremailid" class="form-control input-sm" style="width: 40%; text-transform: uppercase;"
                        onkeypress="return ValidateAlpha(event);" />--%>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Is Cancel Company
                </td>
                <td align="left">
                    <input type="checkbox" id="chkisselected" name="cancelexpenditure" value="0" />
                </td>
            </tr>
            <%-- </table>
            <table class="data-table">--%>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertCompanyExpensedetails();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="Cleartextdetails();" />
                    <input class="button" id="Button1" value="Exit" type="button"style="background-color:lightgrey" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <table class="table table-striped table-condensed" id="autocomplete" style="width: 100%;
            display: none;">
            <tr>
                <td style="width: 5%;">
                    Sr.No.
                </td>
                <td style="width: 5%;">
                    Company Id
                </td>
                <td style="width: 10%;">
                    Company Name
                </td>
                <td style="width: 30%;">
                    Company Address
                </td>
                <td style="width: 10%;">
                    Owner Name
                </td>
                <td style="width: 5%;">
                    Status
                </td>
                <td style="width: 5%;">
                </td>
            </tr>
        </table>
        <style>
            a
            {
                color: #E8FAFA;
            }
            a:hover
            {
                color: #ABD5DA;
                text-decoration: none;
            }
        </style>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                fngetcode();
            });
            function fngetcode() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "CompanyExpensence.aspx/getcode",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    data: "{}",
                    success: function (msg) {
                        if (msg.d != "") {
                            $('#txtexpenditurecode')[0].value = msg.d;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
            function fninsertCompanyExpensedetails() {
                if ($('#txtcompanyname')[0].value == "") {
                    jAlert('Please Enter Company Name', 'Information Message', function (r) {
                    });
                    return;
                }
                if ($('#txtownername')[0].value == "") {
                    jAlert('Please Enter Owner Name', 'Information Message', function (r) {
                    });
                    return;
                }
                var chk = 0;
                if ($('#chkisselected')[0].checked == true) {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
                var ListDetails = [
            $('#txtexpenditurecode')[0].value, $('#txtcompanyname')[0].value, $('#txtaddress')[0].value,
            $('#txtcompanyno')[0].value, $('#txtcustemailid')[0].value, $('#txtservicetaxno')[0].value,
            $('#txtcompanyjob')[0].value, $('#txtownername')[0].value, $('#txtowneraddress')[0].value,
            $('#txtownerno')[0].value, $('#txtowneremailid')[0].value, $('input[name=radiobutton]:checked').val(),
            chk
            ];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    url: "CompanyExpensence.aspx/insertcompanyexpense",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    data: jsonText,
                    success: function (msg) {
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                switch (msg.d) {
                                    case "150":
                                        jAlert('Company details already exists.', 'Information Message', function (r) {
                                        });
                                        break;
                                    case "100":
                                        jAlert('Company details inserted.', 'Information Message', function (r) {
                                           // $('#btnsubmit').prop('disabled', 'disabled');
                                        });
                                        break;
                                    case "50":
                                        jAlert('Company details updated.', 'Information Message', function (r) {
                                        });
                                        break;
                                    case "200":
                                        jAlert('Company details not updated.', 'Information Message', function (r) {
                                        });
                                        break;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting company details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
                ///$('#btnsubmit').prop('disabled', 'disabled');
            }
            function OnRadioClick(radio) {
                debugger;
                if (radio.value == 2) {
                    $('#autocomplete').show();
                    $('#table1').hide();
                    $('#btnsubmit').hide();
                    $('#btnclear').hide();
                    $('#Button1').hide();
                    getexistingcompanydetails();
                }
                else {
                    $('#autocomplete').hide();
                    $('#table1').show();
                    $('#btnsubmit').show();
                    $('#btnclear').show();
                    $('#Button1').show();
                }
            }
            function getexistingcompanydetails() {
                $.ajax({
                    type: "POST",
                    url: "CompanyExpensence.aspx/existingcompanydeatils",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    data: "{}",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#autocomplete').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                debugger;
                                $('#autocomplete').show();
                                $('#autocomplete').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>"
                        + item.ID + "</td><td align='left'>" + (item.Name).toUpperCase() + "</td><td align='left'>" + item.Address + "</td><td>" + (item.Name1).toUpperCase() + "</td><td>" + (item.Status).toUpperCase() + "</td><td align='center'><button type='button' Id='Update' class='btn btn-primary' onclick=fnCreateFile('" + encodeURI(item.ID) + "');>Update</button></td></tr>");
                               ///                     $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                            });
                        }
                        else {
                            jAlert('Record not found', 'Information Message')
                            $('#autocomplete').hide();
                        }

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
            function fnCreateFile(code) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "CompanyExpensence.aspx/updatedetails",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    data: "{Companycode:'" + code + "'}",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            debugger;
                            $('#autocomplete').hide();
                            $('#table1').show();
                            $('#btnsubmit').show();
                            $('#btnclear').show();
                            $('#Button1').show();
                            $('#btnsubmit')[0].value = "Update";
                            $('#txtexpenditurecode')[0].value = msg.d[0].ID;
                            $('#txtcompanyname')[0].value = msg.d[0].Name;
                            $('#txtaddress')[0].value = msg.d[0].Address;
                            $('#txtcompanyno')[0].value = msg.d[0].ContactNo;
                            $('#txtcustemailid')[0].value = msg.d[0].Email;
                            $('#txtservicetaxno')[0].value = msg.d[0].ServiceTax;
                            $('#txtcompanyjob')[0].value = msg.d[0].Destination;
                            $('#txtownername')[0].value = msg.d[0].Name1;
                            $('#txtowneraddress')[0].value = msg.d[0].ColAddress;
                            $('#txtownerno')[0].value = msg.d[0].FatherMobile;
                            $('#txtowneremailid')[0].value = msg.d[0].ColEmail;
                            if (msg.d[0].NewAmount == 1) {
                                $("#chkisselected").attr('checked', true);
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Describtion:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }

            function Cleartextdetails() {
                $('#autocomplete').hide();
                $('#table1').show();
                $('#btnsubmit').show();
                $('#btnclear').show();
                $('#Button1').show();
                $('#btnsubmit')[0].value = "Submit";
                $('#txtexpenditurecode')[0].value = "";
                $('#txtcompanyname')[0].value = "";
                $('#txtaddress')[0].value = "";
                $('#txtcompanyno')[0].value = "";
                $('#txtcustemailid')[0].value = "";
                $('#txtservicetaxno')[0].value = "";
                $('#txtcompanyjob')[0].value = "";
                $('#txtownername')[0].value = "";
                $('#txtowneraddress')[0].value = "";
                $('#txtownerno')[0].value = "";
                $('#txtowneremailid')[0].value = "";
                $("#chkisselected").attr('checked', false);
                $("#rbtnew").attr('checked', true);
                fngetcode();
            }
        </script>
</asp:Content>

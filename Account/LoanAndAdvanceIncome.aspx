<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoanAndAdvanceIncome.aspx.cs" Inherits="Account_LoanAndAdvanceIncome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>  
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>

    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

            <script type="text/javascript" language="javascript">
                $(document).ready(function () {



                    $('#txtdate')[0].value = fngetDate();
                    $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });



                    $('#txtamount').change(function () {
                        $(this).val(parseFloat($(this).val()).toFixed(2))

                    });
                    $('#txtloandate')[0].value = fngetDate();
                    $('#txtloandate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });



                    $("#tblDisplayAccount").hide();

                });






                function addTableRow(jQtable, msg) {
                    debugger;
                    var Access = '<%= Session["Access"] %>';
                    var table = document.getElementById(jQtable.replace('#', ''));
                    jQtable = $(jQtable);
                    for (var z = 0; z < msg.d.length; z++) {
                        var count = table.rows.length;
                        jQtable.each(function () {
                            var $table = $(this);
                            // Number of td's in the last table row         
                            var n = $('tr:last td', this).length + 1;
                            var tds;
                            if (((count) % 2) === 0)
                                tds = "<tr class='odd'>";
                            else
                                tds = "<tr class='even'>";

                            for (var i = 0; i < n; i++) {
                                switch (i) {
                                    case 0:

                                        tds += "<td style='width:8%;'align='center'>";
                                        tds += count;
                                        tds += "</td>";
                                        break;

                                    case 1:
                                        tds += "<td style='text-transform: UPPERCASE;width:19%;'align='LEFT' >";
                                        tds += msg.d[z].LocalAddress;
                                        tds += "</td>";
                                        break;



                                    case 2:
                                        tds += "<td style='text-transform: UPPERCASE;width:10%;'align='LEFT' >";
                                        tds += msg.d[z].Name;
                                        tds += "</td>";
                                        break;


                                    case 3:
                                        tds += "<td style='text-transform: UPPERCASE;width:15%;'align='LEFT' >";
                                        tds += msg.d[z].Address;
                                        tds += "</td>";
                                        break;



                                    case 4:
                                        tds += "<td style='text-transform: UPPERCASE;width:10%;'align='LEFT' >";
                                        tds += msg.d[z].ContactNo;
                                        tds += "</td>";
                                        break;

                                    case 5:
                                        tds += "<td style='text-transform: UPPERCASE;width:15%;'align='LEFT' >";
                                        tds += msg.d[z].Amount.toFixed(2);
                                        tds += "</td>";
                                        break;

                                    case 6:
                                        debugger;
                                        tds += "<td style='width:5%;' align='center'>";
                                        tds += "<a href='#'  onclick='ConfirmDelete1(" + msg.d[z].LocalAddress + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='btn btn-default'></span></a>"
                                        tds += "</td>";
                                        break;



                                }
                            }
                            tds += '</tr>';

                            if ($('tbody', this).length > 0) {
                                $('tbody', this).append(tds);
                            }
                            else {
                                $(this).append(tds);
                            }
                        });

                        $('#displaydetail input:text').each(function (index) {
                            var textbox = $(this)[0];
                            fnkeydown(textbox);
                        });
                    }

                }



                function ConfirmDelete1(Id) {
                    debugger;
                    jConfirm('Edit Account?', 'Confirm Action', function (r) {
                        if (r) {
                            EditAccount2(Id);

                        }
                    });
                }


                function EditAccount2(Id) {
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{Id: '" + Id + "'}",
                        url: "LoanAndAdvanceIncome.aspx/EditAccount2",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;

                            $("#table1").show();
                            $("#tblDisplayAccount").hide();
                            $('#btnsubmit')[0].value = "Update";
                            $("#txtdate").val(JSON.parse(msg.d)[0].Date);
                            $("#txtloanno").val(JSON.parse(msg.d)[0].LoanAcountNo);
                            $("#txtname").val(JSON.parse(msg.d)[0].Name);
                            $("#txtcontact").val(JSON.parse(msg.d)[0].ContactNo);
                            $("#txtDescription").val(JSON.parse(msg.d)[0].Address);
                            $("#txtemail").val(JSON.parse(msg.d)[0].EmailId);
                            $("#txtloandate").val(JSON.parse(msg.d)[0].Loandate);
                            $("#txtamount").val(JSON.parse(msg.d)[0].LoanAmount.toFixed(2));
                            Dropdownlistbind1();

                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }













                function fngetdata() {
                    debugger;

                    if ($("#txtname")[0].value == "") {
                        jAlert("Please Enter Name", "Information Message", function () {
                            $("#txtname").focus();
                        });
                        return false;
                    }

                    //            if ($("#txtcontact")[0].value == "") {
                    //                jAlert("Please Enter Contact Number", "Information Message", function () {
                    //                    $("#txtcontact").focus();
                    //                });
                    //                return false;
                    //            }

                    if ($("#txtDescription")[0].value == "") {
                        jAlert("Please Enter  Description", "Information Message", function () {
                            $("#txtDescription").focus();
                        });
                        return false;
                    }

                    //            if ($("#txtemail")[0].value == "") {
                    //                jAlert("Please Enter EmailId", "Information Message", function () {
                    //                    $("#txtemail").focus();
                    //                });
                    //                return false;
                    //            }

                    if ($("#txtamount")[0].value == "") {
                        jAlert("Please Enter Amount", "Information Message", function () {
                            $("#txtamount").focus();
                        });
                        return false;
                    }


                    $.ajax({
                        type: "POST",
                        data: "{Date:'" + $('#txtdate')[0].value + "',Name:'" + $('#txtname')[0].value + "',ContactNo:'" + $('#txtcontact')[0].value + "',Description:'" + $('#txtDescription')[0].value + "',EmailId:'" + $('#txtemail')[0].value + "',LoanDate:'" + $('#txtloandate')[0].value + "',LoanAmount:'" + $('#txtamount')[0].value + "',radiobutton:'" + $('input[name=radiobutton]:checked').val() + "',LoanAccountNno:'" + $('#txtloanno')[0].value + "'}",
                        url: "LoanAndAdvanceIncome.aspx/InsertLoanAcount",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            // $('#autocompleteTable').dataTable().fnClearTable();
                            if (msg != "null" && msg != null) {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d.length > 0) {
                                        debugger;
                                        if (msg.d == "200") {
                                            jAlert('Data Details Updated', 'Message', function () {
                                                Clear();
                                            });
                                        }
                                        else if (msg.d == "-200") {
                                            jAlert('Error Occured While updating receipt', 'Message', function () {
                                            });
                                        }
                                        else if (msg.d != "-100") {
                                            jAlert('Data inserted Successfully with Loan A/C No. ' + msg.d + '', 'Message', function () {
                                                $("#txtloanno")[0].value = msg.d;
                                            });
                                        }
                                        else {
                                            jAlert('Error Occured.Please try Again', 'Message', function () {
                                            });
                                        }



                                        //  $('#wait').hide();
                                        //  $('#tabletotal').show();
                                        //   $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee.toFixed(2);
                                        ////   $('#td1')[0].innerHTML = msg.d[msg.d.length - 1].alltotal.toFixed(2);
                                        ///  var BlanceTotal = ($('#tdamount')[0].innerHTML) - ($('#td1')[0].innerHTML);
                                        // $('#td2')[0].innerHTML = BlanceTotal.toFixed(2);
                                        //  $('#btndownload').prop('disabled', null);
                                        //$('#btnview').prop('disabled', null);

                                    } else {
                                        $('#tabletotal').hide();

                                        $('#btndownload').attr('disabled', 'disabled');
                                        //$('#btnview').attr('disabled', 'disabled');
                                        $('#wait').hide();
                                        jAlert('Record not found.', 'Information Message', function (r) {
                                            $('#txtstartdate').focus();
                                        });
                                    }
                                } else {
                                    $('#tabletotal').hide();

                                    $('#btndownload').attr('disabled', 'disabled');
                                    //$('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#txtstartdate').focus();
                                    });
                                }
                            }
                        },
                        error: function (msg) {
                            //  $('#wait').hide();
                            alert(msg.d);
                            $('#tabletotal').hide();
                        }
                    });
                }



                function DisplayAccountInformation() {
                    $.ajax({
                        type: "POST",
                        data: "{}",
                        url: "LoanAndAdvanceIncome.aspx/DisplayAccountInformation",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;

                            $('#tblDisplayAccount').show();
                            addTableRow('#tblDisplayAccount', msg);

                            //    addTableRow('#tableUpdate', msg);

                            //                    $("#tblDisplayAccount").find("tbody").empty();

                            //                    var data = JSON.parse(msg.d);
                            //                    $.each(data, function (index, obj) {
                            //                        debugger;

                            //                        $("#tblDisplayAccount").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style=' text-align:left;'>" + (index + 1) + "</td><td style=' text-align:left;'>" + obj.BankName + "</td> <td style=' text-align:left;'>" + obj.Branch + " </td><td style=' text-align:left;'>" + obj.AccountNo + "</td><td style=' text-align:left;'>" + obj.AccountType + "</td><td style=' text-align:left;'>" + obj.accountholdername + "</td> <td style=' text-align:right;'>" + obj.OpeningBalance.toFixed(2) + "</td><td style=' text-align:right;'> <a href='javascript:void(0);' style='text-decoration: none;background-color:red;'onclick=PromptAlert('" + obj.Id + "')>Delete<span  class='glyphicon glyphicon-trash'></a>&nbsp; </td><td style=' text-align:right;'><a href='javascript:void(0);' style='text-decoration: none;background-color:yellow;' onclick=EditAccount('" + obj.Id + "')>Edit<span  class='glyphicon glyphicon-edit'></a></td></tr>");

                            //                    });
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            });
                            return;

                        }
                    });
                }

                function Clear() {

                    location.reload();
                }
                function OnRadioClick(ratio) {
                    debugger;
                    if (ratio == "1") {

                        $('#table1').show();
                        $('#tblDisplayAccount').hide();
                    }
                    else {
                        $('#table1').hide();
                        $('#tblDisplayAccount').show();
                        DisplayAccountInformation();
                    }
                }
       </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Loan Account </span>


          <table class="data-table">
                        <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1"   class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/LoanAccount.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan & Liability(Expense)</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2"  class="inputRadio1" checked="checked" name="radiobutton2"  onclick="window.location='../Account/LoanAndAdvanceIncome.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan & Advances(incom(Asset))</span>
                </td>
            </tr>
       

        </table>
          <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Addition</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;"> Updation</span>
                </td>
            </tr>
        </table>


        <table class="data-table" id="table1">
            <tr>
            <td colspan="4" class="pagedivheader" align="center" style="text-transform:capitalize;"> 
                   Loan & Advances
            </td>
            </tr>

            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 25%; text-transform:capitalize;" >
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
                Loan A/C No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloanno" disabled=disabled />
            </td>
            </tr>



            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 25%; text-transform:capitalize;" >
                Name
            </td>
            <td>
                 <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;"
                 id="txtname" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
                Contact no.
            </td>
            <td>
                 <input type="text" class="form-control input-sm" style="width: 150px; text-transform: uppercase;"
                  id="txtcontact" maxlength="10" onkeydown="fnNumericvalidation(this);" />
            </td>
            </tr>
            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Description
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 250px;" rows="3" id="txtDescription"></textarea>
            </td>
            </tr>

            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; " >
               EmailId
            </td>
            <td>
                 <input type="text" class="form-control input-sm" style="width: 200px; text-transform:lowercase;"
                  id="txtemail" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 9%; text-transform:capitalize;" >
               Loan Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloandate" />
            </td>

            </tr>

            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
                Loan Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtamount" placeholder="0.00" />
            </td>
            </tr>



            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                     <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display:none"; />
                </td>
            </tr>
        </table>
        <br />

         <table class="data-table table-striped" style="width: 85%;" align="center"id="tblDisplayAccount">
        <thead>
           <tr style="width: 70%; color:Blue;  ">
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:left;">
                Sr.No
                </td>
                 <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:90px">
                    Loan A/C No
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:380px ">
                    Name
                </td>
                   <td style="text-transform:capitalize; font-family:Book Antiqua;text-align:center;width:120px ">
                   Discription
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:90px">
                    Contact No
                </td>
                  
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center;width:100px">
                    Amount   
                </td>
                <td style="text-transform:capitalize;  font-family:Book Antiqua; text-align:center;">
                  Edit
                </td>
            
            </tr>
        </thead>
        </table>
     








</asp:Content>

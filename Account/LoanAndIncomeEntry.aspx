<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoanAndIncomeEntry.aspx.cs" Inherits="Account_LoanAndIncomeEntry" %>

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
<link href="http://code.jquery.com/ui/1.10.2/themes/smoothness/jquery-ui.css" rel="Stylesheet"></link>
 <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
       <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />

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

                 $('#CodeTable').hide();

                 GetBankList();
                 $("#tblDisplayAccount").hide();

                 $("#td1").hide();
                 $("#td2").hide();
                 $("#txtloanno").bind("keyup", function () {
                     debugger;
                     getAutoStudent();
                 });

                 $(".rowRegular").hide();
                 $('#txtAmount').change(function () {
                     $(this).val(parseFloat($(this).val()).toFixed(2))

                 });

                 $("#ddlTransactionMode").on("change", function () {
                     debugger;
                     if ($("#ddlTransactionMode").val() == "1") {

                         $(".rowRegular").hide();
                         $("#td1").show();
                         $("#td2").show();
                     }
                     if ($("#ddlTransactionMode").val() == "2") {


                         $("#td1").hide();
                         $("#td2").hide();
                         $(".rowRegular").show();

                     }
                     if ($("#ddlTransactionMode").val() == "3") {
                         $("#td1").hide();
                         $("#td2").hide();
                         $(".rowRegular").hide();
                         $(".rowRegular").hide();
                         $("#td1").hide();
                         $("#td2").hide();


                     }
                 });


                 $('#Text2').change(function () {
                     $(this).val(parseFloat($(this).val()).toFixed(2))
                 });

                 $('#Text2').change(function () {
                     debugger;


                     var a = $('#Text4')[0].value;
                     var ap = (a - $(this).val());



                     $('#Text3').val(ap);


                 });







                 $("#ddlBank").on("change", function () {
                     debugger;
                     if ($("#ddlBank").val() != "0") {
                         $.ajax({
                             type: "POST",
                             data: "{BankId: '" + $("#ddlBank").val() + "'}",
                             url: "LoanAndIncomeEntry.aspx/GetBranchList",
                             contentType: "application/json;charset=utf-8",
                             dataType: "json",
                             success: function (msg) {
                                 //   $("#ddlBranch").find("option").empty();
                                 //   $("#ddlBranch").find("option").append("<option value='0'>--SELECT--</option>");
                                 var branch = JSON.parse(msg.d);
                                 $.each(branch, function (index, obj) {
                                     $("#ddlBranch").append("<option value='" + obj.Id + "'>" + obj.Branch + "</option>");
                                 });
                             },
                             error: function (msg) {
                                 console.log(msg);
                             }
                         });
                     }
                 });



                 $("#ddlBranch").on("change", function () {
                     debugger;
                     if ($("#ddlBranch").val() != "0") {
                         $.ajax({
                             type: "POST",
                             data: "{BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "'}",
                             url: "LoanAndIncomeEntry.aspx/GetAccountNumbers",
                             contentType: "application/json;charset=utf-8",
                             dataType: "json",
                             success: function (msg) {
                                 // $("#ddlAccountNumber").find("option").empty();
                                 //  $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
                                 var branch = JSON.parse(msg.d);
                                 $.each(branch, function (index, obj) {
                                     $("#ddlAccountNumber").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
                                 });
                             },
                             error: function (msg) {
                                 console.log(msg);
                             }
                         });
                     }
                 });

                 //        $('#txtdate')[0].value = fngetDate();
                 //        $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

                 $('#txtdate')[0].value = fngetDate();
                 $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


             });




             function GetBankList() {
                 $.ajax({
                     type: "POST",
                     data: "{}",
                     url: "LoanAndIncomeEntry.aspx/GetBankList",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         // $("#ddlBank").find("option").empty();
                         //   $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                         var banks = JSON.parse(msg.d);
                         $.each(banks, function (index, obj) {
                             $("#ddlBank").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                         });
                     },
                     error: function (msg) {
                         console.log(msg);
                     }
                 });
             };

             //Autocomplete

             function getAutoStudent() {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{ID:'" + $('#txtloanno')[0].value + "'}",
                     url: "LoanAndIncomeEntry.aspx/GetDetailsOnStudentCode1",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         $("#txtloanno").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtloanno')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtamount')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#Text1')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#Text4')[0].value = LTrim(RTrim(loc_array[4]));

                            var app = LTrim(RTrim(loc_array[3]));

                            if (app == "") {
                                $('#Text3').val("0");
                                $('#Text4')[0].value = LTrim(RTrim(loc_array[2]));
                            }


                            //  $('#Text1')[0].value = LTrim(RTrim(loc_array[3]));
                            return false;
                        }
                    });
                     },
                     error: function (msg) {
                     }
                 });
             }


             function fninsertloanaccountentry() {
                 debugger;

                 if ($('#txtloanno')[0].value == "") {
                     jAlert('Please enter Loan A/C No', 'Warning Message', function (r) {
                         $('#txtloanno').focus();

                     });
                     return;
                 }

                 if ($('#Text2')[0].value == "") {
                     jAlert('Please enter Amount', 'Warning Message', function (r) {
                         $('#Text2').focus();

                     });
                     return;
                 }

                 if ($('#ddlTransactionMode')[0].value == "" || $('#ddlTransactionMode')[0].value == "0" || $('#ddlTransactionMode')[0].value == "--SELECT--") {
                     jAlert('Please Select Payment Mode', 'Warning Message', function (r) {
                         $('#ddlTransactionMode').focus();

                     });
                     return;
                 }

                 if ($("#ddlTransactionMode").val() == "2") {

                     if ($('#ddlBank')[0].value == "" || $('#ddlBank')[0].value == "0" || $('#ddlBank')[0].value == "--SELECT--") {
                         jAlert('Please Select Bank Name', 'Warning Message', function (r) {
                             $('#ddlBank').focus();

                         });
                         return;
                     }

                     if ($('#ddlBranch')[0].value == "" || $('#ddlBranch')[0].value == "0" || $('#ddlBranch')[0].value == "--SELECT--") {
                         jAlert('Please Select Branch Name', 'Warning Message', function (r) {
                             $('#ddlBranch').focus();

                         });
                         return;
                     }


                     if ($('#ddlAccountNumber')[0].value == "" || $('#ddlAccountNumber')[0].value == "0" || $('#ddlAccountNumber')[0].value == "--SELECT--") {
                         jAlert('Please Select Account Number', 'Warning Message', function (r) {
                             $('#ddlAccountNumber').focus();

                         });
                         return;
                     }





                     if ($('#txtChequeNo')[0].value == "") {
                         jAlert('Please Enter Cheque No.', 'Warning Message', function (r) {
                             $('#txtChequeNo').focus();

                         });
                         return;
                     }


                 }


                 if ($('#Text3')[0].value < 0) {
                     jAlert('Loan Is Cleared', 'Warning Message', function (r) {
                         $('#Text3').focus();

                     });
                     return;
                 }




                 var ListDetails = [
                    $('#txtdate')[0].value,  //0
                    $('#txtloanno')[0].value, //1
                    $('#txtname')[0].value, //2
                    $('#txtamount')[0].value, //3
                    $('#Text1')[0].value, //4
                    $('#Text2')[0].value, //5
                    $('#Text3')[0].value, //7
                    $('#ddlTransactionMode option:selected').text(),  //7
                   $('#ddlBank option:selected').text(),  //8                
                   $('#ddlBranch option:selected').text(), //9                  
                   $('#ddlAccountNumber option:selected').text(), //10 
                   $('#txtChequeNo')[0].value, //11
                   $('#txtDescription')[0].value, //12
                   $('#ddlcashtype option:selected').text(), //13

                   $('input[name=radiobutton]:checked').val(), //14 
                   $('#txtid')[0].value  //15     

               ];
                 var jsonText = JSON.stringify({ ilist: ListDetails });
                 $.ajax({
                     type: "POST",
                     data: jsonText,
                     url: "LoanAndIncomeEntry.aspx/InsertInputData",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         if (msg.d != "") {
                             if (msg.d != "Error") {
                                 switch (msg.d) {
                                     case "150":
                                         jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                         });
                                         break;
                                     case "100":
                                         jAlert('Your Data  inserted.', 'Information Message', function (r) {
                                             $('#btnsubmit').prop('disabled', 'disabled');
                                         });
                                         break;
                                     case "50":
                                         jAlert('Your Data  Updated.', 'Information Message', function (r) {
                                             window.location.reload();
                                         });
                                         break;
                                     default:
                                         jAlert('Your Data Not Updated.', 'Information Message', function (r) {
                                         });
                                         break;
                                 }
                             }
                             else {
                                 jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                                 });
                                 return;
                             }
                         }
                         else {
                             jAlert('Your MaineBalance is Insufficient ..', 'Error Message', function (r) {
                             });
                             return;
                         }
                     },
                     error: function (msg) {
                         jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                         });
                         return;
                         $('#btnsubmit').attr('disabled', 'disabled');
                         $('#btndisplay').attr('disabled', 'disabled');
                     }
                 });


             }

             function Clear() {
                 location.reload();

             }




             function addTableRow1(jQtable, msg) {
                 debugger;
                 var table = document.getElementById(jQtable.replace('#', ''));
                 jQtable = $(jQtable);

                 for (var z = 0; z < msg.d.length; z++) {
                     var count = table.rows.length;
                     jQtable.each(function () {
                         var $table = $(this);
                         var n = $('tr:last td', this).length + 1;
                         var tds;
                         if (((count) % 2) === 0)
                             tds = "<tr class='odd'>";
                         else
                             tds = "<tr class='even'>";
                         for (var i = 0; i < n; i++) {
                             switch (i) {
                                 case 0:
                                     tds += "<td style='width:5%;'align='center'>";
                                     tds += count;
                                     tds += "</td>";
                                     break;
                                 case 1:
                                     tds += "<td style='width:5%;'align='center'>";
                                     tds += msg.d[z].CollgCode;
                                     tds += "</td>";
                                     break;
                                 case 2:
                                     tds += "<td style='width:5%;'align='center'>";
                                     tds += msg.d[z].Name;
                                     tds += "</td>";
                                     break;
                                 case 3:
                                     tds += "<td style='width:5%;'align='center'>";
                                     tds += msg.d[z].BranchName;
                                     tds += "</td>";
                                     break;
                                 case 4:
                                     tds += "<td style='width:5%;'align='center'>";
                                     tds += msg.d[z].CreatedDate;
                                     tds += "</td>";
                                     break;
                                 case 5:
                                     tds += "<td style='width:5%;'align='left' >";
                                     tds += msg.d[z].SurName;
                                     tds += "</td>";
                                     break;
                                 case 6:
                                     tds += "<td style='width:5%; 'align='center' >";
                                     var Access = '<%= Session["Access"] %>';
                                     tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + "," + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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
                 }
             }





             function GetTypeList() {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{}",
                     url: "LoanAndIncomeEntry.aspx/GetTypeList",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {

                         debugger;
                         //  $("#ddlcashtype").empty();
                         $("#ddlcashtype").append("<option value='0'>--SELECT--</option>");
                         $.each(JSON.parse(msg.d), function (index, obj) {
                             debugger;
                             $("#ddlcashtype").append("<option value='" + obj.PettyCashType + "'>" + obj.PettyCashType + "</option>");
                         });
                     },
                     error: function (msg) {
                         jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                         });
                     }
                 });
             }
             GetTypeList();


             function fnGetExistingExpenditureDetails() {
                 debugger;
                 $('#autocompleteTable').show();
                 //deleteRow('autocompleteTable');
                 $.ajax({
                     type: "POST",
                     url: "LoanAndIncomeEntry.aspx/GetExistingExpenditureDetailsforAddtable",
                     data: "",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         if (msg.d.length > 0) {
                             // $('#div1').hide();
                             $('#CodeTable').show();
                             // assignmentvalue(msg.d[0]);
                             // deleteRow('#CodeTable');
                             addTableRow1('#CodeTable', msg);
                         }
                         else
                             jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                     },
                     error: function () {
                         jAlert('Loading Error', 'Error Message', function (r) { });
                     }
                 });
             }


             function Update(CollgCode, ID) {
                 // $('#btnsubmit').attr('disabled', 'disabled');
                 $('#tableupdate').hide();
                 $('#btndisplay').attr('disabled', 'disabled');
                 debugger;
                 $.ajax({
                     type: "POST",
                     url: "LoanAndIncomeEntry.aspx/GetExistingExpenditureDetails",
                     data: "{LoanAcountNo:'" + CollgCode + "',Id:'" + ID + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         if (msg.d.length > 0) {
                             $('#autocompleteTable').hide();
                             $('#table1').show();
                             assignmentvalue(msg.d[0]);
                             $('#CodeTable').hide();
                         }
                         else
                             jAlert('Record not found', 'Information Message', function (r) {
                                 $('#txtname').focus();
                             });
                     },
                     error: function () {
                         jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                     }
                 });
             }
             function assignmentvalue(item) {
                 debugger;

                 $('#txtid')[0].value = item.ID;
                 $('#txtloanno')[0].value = item.CollgCode;
                 $('#txtdate')[0].value = item.Address;
                 $('#txtname')[0].value = item.Name;
                 $('#txtamount')[0].value = item.FatherName;
                 $('#Text1')[0].value = item.FatherMail;
                 $('#Text2')[0].value = item.SurName;
                 $('#Text3')[0].value = item.FormNumber;

                 var rr = parseFloat(item.SurName) + parseFloat(item.FormNumber);
                 $('#Text4')[0].value = rr.toFixed(2);
                 $('#txtChequeNo')[0].value = item.cheque;
                 $('#txtDescription')[0].value = item.BranchName;

                 $("#ddlTransactionMode").empty();
                 $("#ddlTransactionMode").append("<option value='NA'>" + (item.CreatedDate) + "</option>").attr("selected", "selected");

                 if (item.CreatedDate == "Cash") {
                     $("#td1").show();
                     $("#td2").show();

                     $("#ddlcashtype").empty();
                     $("#ddlcashtype").append("<option value='NA'>" + (item.ChequeDate) + "</option>").attr("selected", "selected");
                     GetTypeList();
                     $('#ddlTransactionMode').attr('disabled', 'disabled');
                 }


                 if (item.CreatedDate == "Cheque") {
                     $(".rowRegular").show();
                     $("#td1").hide();
                     $("#td2").hide();

                     $("#ddlBank").empty();
                     $("#ddlBank").append("<option value='NA'>" + (item.DueDate) + "</option>").attr("selected", "selected");
                     GetBankList();
                     $("#ddlBranch").empty();
                     $("#ddlBranch").append("<option value='NA'>" + (item.BankName) + "</option>").attr("selected", "selected");

                     $("#ddlAccountNumber").empty();
                     $("#ddlAccountNumber").append("<option value='NA'>" + (item.AccountType) + "</option>").attr("selected", "selected");
                 }

                 $('#CodeTable').hide();
                 $('#ddlTransactionMode').attr('disabled', 'disabled');
                 $('#txtloanno').attr('disabled', 'disabled');



             }




             function OnRadioClick(ratio) {
                 debugger;
                 if (ratio.value == "1") {
                     debugger;
                     $('#rbtnew').attr('checked', 'checked');
                     $('#rbtexisting').prop('checked', null);
                     $('#btnsubmit')[0].value = "SUBMIT";
                     $('#table1').show();
                     $('#CodeTable').hide();
                 }
                 else {
                     $('#btnsubmit')[0].value = "UPDATE";
                     $('#rbtexisting').attr('checked', 'checked');
                     $('#rbtnew').prop('checked', null);
                     $('#table1').hide();
                     $('#CodeTable').show();
                     fnGetExistingExpenditureDetails("0");



                 }
             }
         </script>

            <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Loan & Income(Asset) Entry </span>


              <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1"   class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/LoansAdvancesRecivabal.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan Pyment Entry</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2"  class="inputRadio1" checked="checked" name="radiobutton2"  onclick="window.location='../Account/LoanAndIncomeEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan Recivable Entry</span>
                </td>
            </tr>
        </table>
        <table class=" data-table">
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
                   Income Entry
            </td>
            </tr>

            <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform:capitalize;" >
                Loan A/C No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloanno" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 9%; text-transform:capitalize;;" >
                Date
            </td>
            <td style="width: 19%;">
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>


               </tr>
                <tr>
            
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 25%; text-transform:capitalize;" >
                Name
            </td>
            <td>
                 <input type="text" class="form-control input-sm" style="width: 150px; text-transform: uppercase;"
                 id="txtname" disabled="disabled" />
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
                Loan Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtamount" placeholder="0.00" disabled="disabled" />
            </td>

            </tr>

            <tr>

            

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform:capitalize; " >
                Previous Received 
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text1" placeholder="0.00" disabled="disabled" value="0.00" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize; " >
                Pending Amount 
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text4" placeholder="0.00" disabled="disabled" value="0.00" />
            </td>
            </tr>
           <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
                Received Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text2" placeholder="0.00" />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform:capitalize;" >
               Balance
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text3" placeholder="0.00" disabled="disabled" />
            </td>
            </tr>

            <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Payment Mode
            </td>

            <td    style="width: 3%;">
                <select class="form-control input-sm" id="ddlTransactionMode" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                   <option value="1">Cash</option>
                    <option value="2" id="idd">Cheque</option>
                     <option value="3">Recovery</option>
                </select>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" id="td1">
          Account Holder
                <%-- <label style="color:Red; font-size:small; vertical-align:middle;">*</label>--%>
            </td>
            <td id="td2" >
                <select id="ddlcashtype" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>



            </tr>

           <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Bank Name
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <select class="form-control input-sm" id="ddlBank" style="width: 150px;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>

        <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize ;font-family:Book Antiqua;" >
                <span id="tdcheque" >Cheque No.</span>
<%--              <span id="tdd"> DD No. </span>   
               <span id="tdref"> Reference No.</span>
               <span id="ddslip"> Withdraw Slip No.</span>--%>  
     
            </td>
            <td>
            <input type="text" class="form-control input-sm" style="width: 150px;" id="txtChequeNo" maxlength="6"   />
             <input type="text" class="form-control input-sm" style="width: 150px; Display:none; " id="txtid" maxlength="6"   />
 <%--               <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;" id="txtBankVoucher" />--%>
            </td>
        </tr>
                    <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Description
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 300px;" rows="4" id="txtDescription"></textarea>
            </td>
            </tr>

            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fninsertloanaccountentry();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                     <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display:none"; />
                </td>
            </tr>
        </table>

         <table class="data-table" id="CodeTable" style=" width:80%;">
            <tr>
                <td  style="width: 1%;" align="center">
                </td>
<%--                <td  style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    Sr No
                </td>--%>
                <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                 Loan A/C No
                </td>
                 <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                      Name 
                </td>
                <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                       Description
                </td>
                <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                       Payment Mode
                </td>
                <td  style="width: 10%; font-weight:bold; color:Blue;"  align="center">
                       Amount
                </td>
                  <td  style="width: 10%; font-weight:bold; color:Blue;"  align="center">
                       Update
                </td>
            </tr>
        </table>



</asp:Content>



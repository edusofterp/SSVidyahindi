<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SalesEntry.aspx.cs" Inherits="Account_SalesEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $('#txtbillamt').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });



            $('#txtamounttopay').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });
            debugger;
            BindAcadmicyear();
            //-GetRAte();
            //            $("#txtbillamt").mask("99.99", { placeholder: '__.__' });
            //            $("#txtcgstamt").mask("99.99", { placeholder: '__.__' });
            //            $("#txtsgstamt").mask("99.99", { placeholder: '__.__' });

            $("#txtbillno").focus();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();

            // fngetBatchCode($('#txtbatchcode'));
            $('#txtbillinvoiceno').bind('keyup', function (e) {

                if ($('#txtbillinvoiceno')[0].value != "") {
                    if ($('#txtbillinvoiceno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3") {
                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        }
                        //                        else {
                        //                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        //                        }
                    }
                }
                // alert("aaa");
            });

            $('#txtbillno').bind('keyup', function (e) {
                if ($('#txtbillno')[0].value != "") {
                    if ($('#txtbillno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3") {
                            fngetBill_Invoice_NoOnKeyPress2($('#txtbillno'));
                        }
                    }
                }
            });



            $("#txtcompanyname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtcompanyname').bind('keyup', function (e) {
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length >= 1) {
                        //                        if ($('input[name=radiobutton]:checked').val() == "1") {
                        fngetCompany_NameOnKeyPress2($('#txtcompanyname'));
                        //                        }
                    }
                }
            });
            $("#txtexpendituretype").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtexpendituretype').bind('keyup', function (e) {
                if ($('#txtexpendituretype')[0].value != "") {
                    if ($('#txtexpendituretype')[0].value.length >= 1) {
                        fngetExpenditureTypeOnKeyPress1($('#txtexpendituretype'));
                    }
                }
            });
            $('#txtbillinvoiceno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbillinvoiceno')[0].value != "") {
                        var loc_array = $('#txtbillinvoiceno')[0].value.split('|');
                        $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "2") {
                            fnGetExistingBillEntryDetails();
                        }
                    }
                }
            });
            $('#txtbillinvoiceno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbillinvoiceno')[0].value != "") {
                        var loc_array = $('#txtbillinvoiceno')[0].value.split('|');
                        $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "3") {
                            fnGetExistingBillEntryDetails();
                        }
                    }
                }
            });
            document.getElementById("rbtnew").checked = true;

        })
        function fngetBill_NoOnKeyPress(control) {
            if ($('#txtbillno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "SalesEntry.aspx/GetExistingBillNoDetails",
                    data: "{Bill_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#hiddenBillId")[0].value = loc_array[0];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[1]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[2];
                                $("#txtcompanyname")[0].value = loc_array[3];
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[7]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[10]));


                                if (LTrim(RTrim(loc_array[9])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");
                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    $('#txtcompanyname').prop('disabled', 'disabled');
                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
                                    $('#txtparticulars').prop('disabled', 'disabled');
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', 'disabled');
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                    jAlert("Bill Paid you cannot change the record.", "Error Message");
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', null);
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }

        }
        function fngetBill_Invoice_NoOnKeyPress1(control) {
            //$('#txtdate')[0].value = fngetDate();
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "SalesEntry.aspx/GetExistingBillInvoiceDetails",
                    data: "{Bill_Invoice_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                $("#txtcompanyname")[0].value = loc_array[2];
                                $("#hiddenBillId")[0].value = loc_array[9];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[9]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[11]));




                                if (LTrim(RTrim(loc_array[8])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");
                                    //                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
                                    $('#txtparticulars').prop('disabled', 'disabled');
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', 'disabled');
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                    jAlert("Bill Paid you cannot change the record.", "Error Message");
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', null);
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }

                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }


        function fngetBill_Invoice_NoOnKeyPress2(control) {
            debugger;
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "SalesEntry.aspx/GetExistingBillIdDetails",
                    data: "{Bill_Id:'" + control[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                $("#txtcompanyname")[0].value = loc_array[2];
                                $("#hiddenBillId")[0].value = loc_array[9];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[9]));
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[11]));
                                $("#txtbillamt")[0].value = LTrim(RTrim(loc_array[12]));
                                $("#txtcgstamt")[0].value = LTrim(RTrim(loc_array[13]));
                                $("#txtsgstamt")[0].value = LTrim(RTrim(loc_array[14]));
                                $("#txtamtrate")[0].value = LTrim(RTrim(loc_array[15]));
                                $("#txtrate")[0].value = LTrim(RTrim(loc_array[16]));

                                if (LTrim(RTrim(loc_array[8])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");
                                    //                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', false);
                                    $('#txtparticulars').prop('disabled', false);
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', false);
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', false);
                                    //alert("Bill Paid you cannot change the record.");
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', null);
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }

                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fngetCompany_NameOnKeyPress2(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "SalesEntry.aspx/GetCompany_NamewithDetails2",
                    data: "{CompanyIncome_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                debugger;
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = loc_array[1];
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[0];
                                $("#txtcompanyexpensecode")[0].value = LTrim(RTrim(loc_array[0]));

                                GetRAte();
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }


        function OnRadioClick_Add() {
            document.getElementById("rbtnew").checked = true;
        }
        function fngetExpenditureTypeOnKeyPress1(control) {
            if ($('#txtexpendituretype')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtexpendituretype').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "SalesEntry.aspx/GetExistingExpenditureDetails",
                    data: "{Expenditure_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[1]));
                                $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenExpenditureCode1')[0].value = LTrim(RTrim(loc_array[0]));
                                //$('#' + control.id).focusNextInputField();
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fnValidateRadioButton(control) {
            debugger;
            if (document.getElementById("rbtnew").checked == true) {
                //fninsertbillentrydetails();
                ValidateDate();
            }
            else if (document.getElementById("rbtexisting").checked == true) {
                //fninsertbillentrydetails();
                ValidateDate();
            }
            else {
                if (document.getElementById("rbtdelete").checked == true) {
                    jConfirm("Make sure that you want to delete the record,after clicking on Ok the record will get deleted." + "\n" + "\n" + "Are you sure you want to delete the record?" + "\n", 'Prompt For Delete', function (u) {
                        if (u)
                            fninsertbillentrydetails();
                        else {
                            jAlert('Record not deleted', 'Error Message', function (r) {
                            });
                            return;
                        }
                    });

                }
            }
        }

        //Validate Date
        function ValidateDate() {
            debugger;
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{Date:'" + $("#txtdate")[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                url: "SalesEntry.aspx/GetDayName",
                success: function (msg) {
                    if (msg.d == "-100") {
                        jAlert("Please Select Proper Financial Year", "Warning Message", function (r) {
                            //window.location.reload();
                            $("#txtdate").focus();
                        });
                    }
                    else {
                        fninsertbillentrydetails();
                    }
                },
                error: function (msg) {
                }
            });
        }

        function fninsertbillentrydetails() {
            debugger;
            var chk = 0;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                if ($('#lblpaidunpaid')[0].value == true) {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('input[name=radiobutton]:checked').val() == "2") {
                if ($('#lblpaidunpaid').text() == "Bill Paid") {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }


            var ListDetails = [
               $('#txtcompanyexpensecode')[0].value,    //0
               $('#txtbillno')[0].value,
               $('#txtcompanyname')[0].value,
               $('#txtbillinvoiceno')[0].value,
               $('#txtdate')[0].value,
               $('#ddlforcollegeschool option:selected').val(),     //5
               $('#txtparticulars')[0].value,
               $('#txtamounttopay')[0].value,
               $('#txtexpendituretype')[0].value,
               chk,
               $('input[name=radiobutton]:checked').val(),      //10
               $('#hiddenCompanyExpenseCode')[0].value,
               $('#hiddenExpenditureCode')[0].value,
               $('#hiddenBillId')[0].value,
               $('#hiddenExpenditureCode1')[0].value,
               $('#txtBalanceAmount')[0].value,      //15
               $("#ddlyear option:selected").val(),
                $('#txtbillamt')[0].value, //17
                 $('#txtcgstamt')[0].value,  //18
                 $('#txtsgstamt')[0].value,
                 $('#txtrate')[0].value,   //20
                  $('#txtamtrate')[0].value
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "SalesEntry.aspx/InsertupdateBillEntryDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" || msg.d != null || msg.d != "-1" || msg.d != "NULL") {
                                if (msg.d == "-2") {
                                    jAlert('Sale Entry details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                }
                                else if (msg.d == "0") {
                                    jAlert('THE Sale IS ENTERED AND UNPAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-10") {
                                    jAlert('THE Sale IS ENTERED AND PAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "4") {
                                    jAlert('Sale Entry details not updated.', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "5") {
                                    jAlert('Sale Entry details not deleted.', 'Information Message', function (r) {
                                    });
                                }

                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Sale Entry details inserted with Bill No:' + msg.d, 'Information Message', function (r) {
                                                $('#txtbillno')[0].value = msg.d;

                                                $('#btnsubmit').prop('disabled', 'disabled');
                                            });
                                            break;
                                        case "2":
                                            jAlert('Sale Entry details updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                        case "3":
                                            jAlert('Sale Entry details deleted.', 'Information Message', function (r) {
                                            });
                                            break;
                                        default:
                                            jAlert('Sale Entry details not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Sale Entry details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
            $('#btnsubmit').prop('disabled', 'disabled');
        }

        function fngetCompanyName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCompany_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtcompanyexpensecode")[0].value = LTrim(RTrim(loc_array[0]));

                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function fngetExpenditureName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function OnRadioClick(ratio) {
            debugger;
            if (ratio.value == "1")
                $('#txtdate')[0].value = fngetDate();
            $('#txtdate').prop('disabled', null);
            $('#ddlforcollegeschool').prop('disabled', null);
            $('#txtparticulars').prop('disabled', null);
            $('#txtamounttopay').prop('disabled', null);
            $('#txtexpendituretype').prop('disabled', null);
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#txtbillno').focus();
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length > 1) {
                        //fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            }
            if (ratio.value == "3") {
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length > 1) {
                        //fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            }
            $('#hiddenCompanyExpenseCode')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "2") {
                $('#txtbillno').attr("disabled", false);
                $('#txtbillno').focus();
                $('#btnsubmit')[0].value = "UPDATE";
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#txtbillno').attr("disabled", true);
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#rbtdelete').prop('checked', null);
            }
            if (ratio.value == "3") {
                $('#rbtdelete').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#rbtexisting').prop('checked', null);
                //$('#txtbillno').prop('readonly',true);
                $('#txtbillno').attr("disabled", false);
                $('#btnsubmit')[0].value = "DELETE";
            }
            else if (ratio.value == "2") {
                $('#txtbillno').focus();
                $('#btnsubmit')[0].value = "UPDATE";
            }
            else
                $('#btnsubmit')[0].value = "SUBMIT";
            $('#txtbillno')[0].value = "",
               $('#txtcompanyname')[0].value = "",
                  $('#txtbillinvoiceno')[0].value = "",
            //                   $('#txtdate')[0].value = "",
            //   $('#ddlforcollegeschool')[0].value = "",
                     mysel = document.getElementById('ddlforcollegeschool');
            mysel.selectedIndex = 0;
            $('#txtparticulars')[0].value = "",
                     $('#txtamounttopay')[0].value = "",
                     $('#txtcompanyname')[0].value = "",
                     $('#txtexpendituretype')[0].value = "",
                     $('#lblpaidunpaid').text('');
            //$('#chkisselected')[0].value = "";
            $('#txtbillno').focus();
        }
        function fnGetExistingBillEntryDetails() {
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }

            $.ajax({
                type: "POST",
                url: "SalesEntry.aspx/GetExistingBillEntryDetails",
                data: "{Bill_Invoice_No:'" + $('#txtbillinvoiceno')[0].value + "',CompanyIncome_Name:'" + $('#txtcompanyname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {

                        $('#txtbillinvoiceno').autocomplete(
                        {
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtcompanyname')[0].value = LTrim(RTrim(loc_array[2]));
                                $('#txtdate')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#ddlforcollegeschool option:selected').val = LTrim(RTrim(loc_array[4]));
                                $('#txtparticulars')[0].value = LTrim(RTrim(loc_array[5]));
                                $('#txtamounttopay')[0].value = LTrim(RTrim(loc_array[6]));
                                $('#txtexpendituretype')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#lblpaidunpaid')[0].value = LTrim(RTrim(loc_array[8]));


                                return false;
                            }
                        });


                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtcompanyname').focus(); });
                }
            });
        }

        function BindAcadmicyear() {
            debugger;
            $.ajax({
                type: "POST",
                url: "SalesEntry.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                var selectedyear = "";
                                $.each(msg.d, function (index, item) {
                                    if (item.Isselected) {
                                        selectedyear = item.ID;
                                    }
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);

                                });

                                $("#ddlyear")[0].value = selectedyear;
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                        $('#ddlyear').focus();
                    });
                    return;
                }
            });
        }

        function GetDayName() {
            debugger;
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{Date:'" + $("#txtdate")[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                url: "SalesEntry.aspx/GetDayName",
                success: function (msg) {
                    debugger;
                    if (msg.d == "-100") {
                        jAlert("Please Select Proper Financial Year", "Warning Message", function (r) {
                            //window.location.reload();
                            $("#txtdate").focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    $("#wait").hide();
                    return;
                }
            });
        }
        //Neeraj
        function GetRAte() {
            debugger;
            var Rate = $('#txtcompanyname')[0].value;
            $.ajax({
                type: "POST",
                url: "SalesEntry.aspx/getrate",
                data: "{rate:'" + Rate + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "") {
                        jAlert("Please Enter Rate Of TDS Amount", "Warning Message", function (r) {
                        });
                    }
                    else {
                        $('#txtrate').val(JSON.parse(msg.d)[0].rate);
                    }
                }
            });
        }
        //Neeraj
        function CalculateFee() {
            debugger;

            var Billamt = parseFloat($("#txtbillamt")[0].value);
            var cgst = parseFloat($("#txtcgstamt")[0].value);
            var sgst = parseFloat($("#txtsgstamt")[0].value);
            var rate = parseFloat($("#txtrate")[0].value);
            var AmtofTDS = parseFloat($("#txtamtrate")[0].value);
            var AmttoPay = parseFloat($("#txtamounttopay")[0].value);

            $("#txtamtrate")[0].value = (Billamt * rate) / 100;

            $("#txtamounttopay")[0].value = ((Billamt + cgst + sgst) - AmtofTDS);
        }

    </script>

<%--======================================================================================HTML==================================================================--%>
    <input id="txtcompanyexpensecode" type="hidden" />
    <input id="txtBalanceAmount" type="hidden" />
    <input type="hidden" id="hiddenExpenditureCode1" enableviewstate="true" />
    <input type="hidden" id="hiddenCompanyExpenseCode" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBillId" enableviewstate="true" />
   
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Account >>   Sales Entry </span>

    <div class="LeftColumn">
    </div>
    <div class="RightColumn">

              <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1"  class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/BillEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Bill Entry</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2" checked="checked" class="inputRadio1" name="radiobutton2"  onclick="window.location='../Account/SalesEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Sales Entry</span>
                </td>
            </tr>
        </table>

        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp&nbsp<input
                        type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                    <input type="radio" value="3" id="rbtdelete" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="2" class="pageheader">
                    Sales Details
                </td>
            </tr>

            <tr>
                <td class="Label" align="right">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select class="inputText" id="ddlyear">
                        <option>Select</option>
                    </select>
                </td>
            </tr>


            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Sale Serial No&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" disabled="disabled"
                        style="width: 20%;" value="00" />
                </td>
            </tr>
          
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Sale/Invoice No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbillinvoiceno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform: uppercase;" />
                    <label id="Label1" style="color: Red">
                        *</label>
                </td>
            </tr>
              <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="GetDayName();" class="inputText"
                        style="width: 50%;" />
                    <label id="Label2" style="color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Company Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 90%; text-transform: capitalize;" />
                    <label id="lblstar" style="color: Red">
                        *</label>
                </td>
            </tr>
          
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    For School&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool" class="inputText" onchange='GetDayName();' disabled='disabled' style="width: 50%;">
                        <option value="0">SHREE SANATAN DHARAM VIDYALAYA & JR.COLLEGE</option>
                        <%--<option value="1"></option>--%>
         
                    </select>
                    <label id="Label3" style="color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Particulars&nbsp;&nbsp;
                </td>
                <td>
                    <textarea id="txtparticulars" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 70%; height: 100px; text-transform: capitalize;" >
                        </textarea>
                </td>
            </tr>

             <tr>
                <td class="col-sm-2" style="width:35%;"align="right">
                    Sale Amount&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtbillamt" style="width:300px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"  value="0.00" onblur="CalculateFee()" />
                </td>
            </tr> 
             <tr>
                <td class="col-sm-2" style="width:35%;" align="right">
                    CGST Amount&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtcgstamt" style="width:300px;" onkeydown="fnNumericvalidation(this);"  class="form-control input-sm" value="00.00" />
                </td>
            </tr> 
             <tr>
                <td class="col-sm-2" style="width:35%;"   align="right">
                    SGST Amount&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtsgstamt" style="width:300px;" onkeydown="fnNumericvalidation(this);"   class="form-control input-sm" value="00.00" onblur="CalculateFee()" />
                </td>
            </tr> 
             <tr>
                <td class="col-sm-2" style="width:35%;" align="right">
                    RATE OF TDS&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtrate" style="width:300px;" onkeydown="fnNumericvalidation(this);" class="form-control input-sm" value="00.00"  />
                </td>
            </tr> 
            <tr>
                <td class="col-sm-2" style="width:35%;" align="right">
                    Amount OF TDS&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtamtrate" style="width:300px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"   value="00.00" disabled="disabled" />
                </td>
            </tr> 
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Amount To Pay &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtamounttopay" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" disabled="disabled"
                        style="width: 50%;" />
                    <label id="Label4" style="color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Expenditure Type &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtexpendituretype" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform: capitalize;" />
                    <label id="Label5" style="color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    SalePaid/UnPaid &nbsp;&nbsp;
                </td>
                <td align="left">
                    <label id="lblpaidunpaid" style="color: Red">
                    </label>
                </td>
            </tr>
        </table>
        <table class="data-table">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="fnValidateRadioButton(this);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnclear" value="CLEAR" type="button" onclick="window.location.reload();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>


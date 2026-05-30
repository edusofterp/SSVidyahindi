<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BillEntry.aspx.cs" Inherits="Account_BillEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $("#txtbillno").focus();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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
            //                if ($('input[name=radiobutton]:checked').val() == "1") 
            //                {
            //                    $('#txtbillno')[0].value = "00";
            //                    $('#txtbillno').prop('readonly', true);
            //                }
            GETAompanyname();
            GetExpanditureType();
            $('#txtbillno').bind('keyup', function (e) {

                if ($('#txtbillno')[0].value != "") {
                    if ($('#txtbillno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3") {
                            fngetBill_Invoice_NoOnKeyPress2($('#txtbillno'));
                        }
                    }
                }
                // alert("aaa");
            });


            //            $('#txtbillinvoiceno').bind('keyup', function(e) {

            //                if ($('#txtbillinvoiceno')[0].value != "") {
            //                    if ($('#txtbillinvoiceno')[0].value.length >= 1) {
            //                        if ($('input[name=radiobutton]:checked').val() == "3") {
            //                            fngetBill_Invoice_NoOnKeyPress2($('#txtbillinvoiceno'));
            //                        }
            //                        //                        else {
            //                        //                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
            //                        //                        }
            //                    }
            //                }
            //                // alert("aaa");
            //            });
            //            $('#txtbillno').bind('keyup', function(e) {

            //                if ($('#txtbillno')[0].value != "") {
            //                    if ($('#txtbillno')[0].value.length >= 1) {
            //                        if ($('input[name=radiobutton]:checked').val() == "2") {
            //                            fngetBill_NoOnKeyPress($('#txtbillno'));
            //                        }
            //                        //                        else {
            //                        //                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
            //                        //                        }
            //                    }
            //                }
            //                // alert("aaa");
            //            });


            $("#txtcompanyname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtcompanyname').bind('keyup', function (e) {
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "1") {
                            fngetCompany_NameOnKeyPress2($('#txtcompanyname'));
                        }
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
            debugger;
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
            $('#txtdate')[0].value = fngetDate();
        })
        function fngetBill_NoOnKeyPress(control) {
            debugger;
            if ($('#txtbillno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillNoDetails",
                    data: "{Bill_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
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
                                //                                 $("#txtbillno")[0].value = LTrim(RTrim(loc_array[9]));
                                //$("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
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

                                //txtprofessorname
                                // if ($('input[name=radiobutton]:checked').val() == "1")
                                //addTableRow1('#CodeTable',1);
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
            debugger;
            //$('#txtdate')[0].value = fngetDate();
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillInvoiceDetails",
                    data: "{Bill_Invoice_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                debugger;
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[2];
                                $("#txtcompanyname")[0].value = loc_array[1];
                                $("#hiddenBillId")[0].value = loc_array[9];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[9]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[7]));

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

                                //txtprofessorname
                                // if ($('input[name=radiobutton]:checked').val() == "1") 
                                //addTableRow1('#CodeTable',1);                           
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
        //        function fngetBill_Invoice_NoOnKeyPress2(control) {
        //            //$('#txtdate')[0].value = fngetDate();
        //            if ($('#txtbillinvoiceno')[0].value == "") {
        //                jAlert('Please enter value', 'Warning Message', function(r) {
        //                    $('#txtbillinvoiceno').focus();
        //                });
        //                return;
        //            }
        //            if (control[0].value != "") {
        //                $.ajax({
        //                    type: "POST",
        //                    url: "BillEntry.aspx/GetExistingBillInvoiceDetails1",
        //                    data: "{Bill_Invoice_No:'" + control[0].value + "'}",
        //                    contentType: "application/json; charset=utf-8",
        //                    dataType: "json",
        //                    success: function(msg) {
        //                        $(control).autocomplete({ source: msg.d, selectFirst: true,
        //                            select: function(event, ui) {
        //                                var loc_array = ui.item.value.split('|');
        //                                //alert("ab"+loc_array[1]);
        //                                control[0].value = loc_array[0];
        //                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
        //                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
        //                                $("#txtcompanyname")[0].value = loc_array[2];
        //                                $("#hiddenBillId")[0].value = loc_array[9];
        //                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[9]));
        //                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
        //                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));
        //                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[4]));
        //                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[5]));
        //                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[6]));
        //                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[11]));

        //                                if (LTrim(RTrim(loc_array[8])) == "0") {
        ////                                    $("#lblpaidunpaid").text("Bill UnPaid");
        //                                    //                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
        ////                                    $('#txtdate').prop('disabled', 'disabled');
        ////                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
        ////                                    $('#txtparticulars').prop('disabled', 'disabled');
        ////                                    $('#txtamounttopay').prop('disabled', 'disabled');
        ////                                    $('#txtexpendituretype').prop('disabled', 'disabled');
        ////                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
        ////                                    $('#btnsubmit').prop('disabled', 'disabled');
        ////                                    jAlert("Bill Paid you cannot change the record.", "Error Message");
        ////                                }
        ////                                else {
        //                                    $('#lblpaidunpaid').text("Bill UnPaid");
        //                                    //$('#chkisselected')[0].checked = false;
        //                                    $('#txtdate').prop('disabled', null);
        //                                    $('#ddlforcollegeschool').prop('disabled', null);
        //                                    $('#txtparticulars').prop('disabled', null);
        //                                    $('#txtamounttopay').prop('disabled', null);
        //                                    $('#txtexpendituretype').prop('disabled', null);
        //                                    $('#lblpaidunpaid').prop('disabled', null);
        //                                    $('#btnsubmit').prop('disabled', null);
        //                                    //fngetCompany_NameOnKeyPress1();
        //                                }

        //                                //txtprofessorname
        //                                // if ($('input[name=radiobutton]:checked').val() == "1") 
        //                                //addTableRow1('#CodeTable',1);                           
        //                                return false;
        //                            }
        //                        });

        //                    },
        //                    error: function(msg) {
        //                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
        //                            control.focus();
        //                        });
        //                        return;
        //                    }
        //                });
        //            }
        //        }


        function fngetBill_Invoice_NoOnKeyPress2(control) {
            //$('#txtdate')[0].value = fngetDate();
            //            if ($('#txtbillinvoiceno')[0].value == "") {
            //                jAlert('Please enter value', 'Warning Message', function(r) {
            //                $('#txtbillinvoiceno').focus();
            //                });
            //                return;
            //            }
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillIdDetails",
                    data: "{Bill_Id:'" + control[0].value + "'}",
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
                                    alert("Bill Paid you cannot change the record.");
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

                                //txtprofessorname
                                // if ($('input[name=radiobutton]:checked').val() == "1") 
                                //addTableRow1('#CodeTable',1);                           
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
            //            if ($('#txtcompanyname')[0].value == "") {
            //                jAlert('Please enter value', 'Warning Message', function(r) {
            //                    $('#txtcompanyname').focus();
            //                });
            //                return;
            //            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetCompany_NamewithDetails2",
                    data: "{CompanyExpense_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[1];
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[0];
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
        }
        //        function fnValidateBillInvoiceNumber(value) {
        //            var BillinvoiceNum = $('#txtbillinvoiceno')[0].value;
        //                
        //                if ($('input[name=radiobutton]:checked').val() == "2") {
        //                   // var professor_id = $('#hiddenProfessorId')[0].value;
        //                }
        //                $.ajax
        //                ({
        //                    type: "POST",
        //                    url: "ProfessorMaster.aspx/ValidatePhoneNum",
        //                    data: "{Professor_PhoneNo:'" + phoneNum + "',professorid:" + $('#hiddenProfessorId')[0].value + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
        //                    contentType: "application/json; charset=utf-8",
        //                    dataType: "json",
        //                    success: function(msg) {
        //                        if (msg.d != null || msg.d != "null") {
        //                            if (msg.d == 0) {
        //                                // if ($('input[name=radiobutton]:checked').val() == "1") {
        //                                jAlert('PhoneNumber Already Exists', 'Error Message', function(r) { });
        //                                $('#btnsubmit').prop('disabled', 'disabled');
        //                                //}
        //                            }
        //                            else {
        //                                $('#btnsubmit').prop('disabled', null);
        //                            }
        //                        }
        //                    },
        //                    error: function(msg) {
        //                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
        //                        });
        //                        return;
        //                    }
        //                });
        //            }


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
                    url: "BillEntry.aspx/GetExistingExpenditureDetails",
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
                fninsertbillentrydetails();
            }
            else if (document.getElementById("rbtexisting").checked == true) {
                fninsertbillentrydetails();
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
        function fninsertbillentrydetails() {
            debugger;
            var chk = 0;
            if ($('#lblpaidunpaid')[0].value == true) {
                chk = 1;
            }
            else {
                chk = 0;
            }
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }


            var ListDetails = [
            $('#txtcompanyexpensecode')[0].value,                                        //0
            $('#txtbillno')[0].value,                                                   //1
//               $('#txtcompanyname')[0].value,
                $('#txtcompanyname option:selected').val(),                           //2
                  $('#txtbillinvoiceno')[0].value,                                   //3
                   $('#txtdate')[0].value,                                          //4
                    $('#ddlforcollegeschool option:selected').val(),               //5
                     $('#txtparticulars')[0].value,                               //6
                     $('#txtamounttopay')[0].value,                              //7
            //                     $('#txtexpendituretype')[0].value,
                        $('#txtexpendituretype option:selected').val(),        //8
                      chk,                                                    //9
               $('input[name=radiobutton]:checked').val(),                   //10
            //               $('#hiddenCompanyExpenseCode')[0].value,      //1
              $('#txtcompanyname option:selected').val(),                   //11
              // $('#hiddenExpenditureCode')[0].value,                      
                $('#txtexpendituretype option:selected').val(),            //12
               $('#hiddenBillId')[0].value,                               //13
               $('#hiddenExpenditureCode1')[0].value,                    //14
               $('#txtBalanceAmount')[0].value                          //15
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BillEntry.aspx/InsertupdateBillEntryDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" || msg.d != null || msg.d != "-1" || msg.d != "NULL") {
                                if (msg.d == "-2") {
                                    jAlert('Bill Entry details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                }
                                else if (msg.d == "0") {
                                    jAlert('THE BILL IS ENTERED AND UNPAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-10") {
                                    jAlert('THE BILL IS ENTERED AND PAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "4") {
                                    jAlert('Bill Entry details not updated.', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "5") {
                                    jAlert('Bill Entry details not deleted.', 'Information Message', function (r) {
                                    });
                                }

                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Bill Entry details inserted with Bill No:' + msg.d, 'Information Message', function (r) {
                                                $('#txtbillno')[0].value = msg.d;

                                                $('#btnsubmit').prop('disabled', 'disabled');
                                            });
                                            break;
                                        case "2":
                                            jAlert('Bill Entry details updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                        case "3":
                                            jAlert('Bill Entry details deleted.', 'Information Message', function (r) {
                                            });
                                            break;
                                        default:
                                            jAlert('Bill Entry details not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Bill Entry details', 'Error Message', function (r) {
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
            if (ratio.value == "1")
                $('#txtdate')[0].value = fngetDate();
            $('#txtdate').prop('disabled', null);
            $('#ddlforcollegeschool').prop('disabled', null);
            $('#txtparticulars').prop('disabled', null);
            $('#txtamounttopay').prop('disabled', null);
            $('#txtexpendituretype').prop('disabled', null);
            //$('#chkisselected').prop('disabled', null);
            //$('#txtbillno')[0].value = "00";
            //$('#txtbillno').prop('readonly', true);
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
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
            //            deleteRow('CodeTable', 0);
            //            $('#table1 input:text,textarea').each(function(index) {
            //                var textbox = $(this)[0];
            //                textbox.value = "";
            //$('#ddlsemester').val("0");
            $('#btnsubmit').prop('disabled', null);
            //$('#tdbatchfor')[0].innerHTML = "";
            //$('#tdclassdivision')[0].innerHTML = "";

            if (ratio.value == "2") {
                //                $('#rbtexisting').prop('checked', true);
                //                $('#rbtnew').prop('checked', null);
                //                $('#rbtdelete').prop('checked', null);
                //                $('#btnsubmit')[0].value = "UPDATE";

                //                $('#rbtdelete').attr('checked', 'checked');
                //                $('#rbtnew').prop('checked', null);
                //                $('#rbtexisting').prop('checked', null);
                //$('#txtbillno').prop('readonly',false);
                $('#btnsubmit')[0].value = "UPDATE";
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#rbtdelete').prop('checked', null);
            }
            if (ratio.value == "3") {
                $('#rbtdelete').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#rbtexisting').prop('checked', null);
                //$('#txtbillno').prop('readonly',true);
                $('#btnsubmit')[0].value = "DELETE";
            }
            else if (ratio.value == "2") {
                //$('#txtbillno').prop('readonly', false);
                $('#btnsubmit')[0].value = "UPDATE";
                //                $('#rbtnew').attr('checked', 'checked');
                //                $('#rbtexisting').prop('checked', null);
                //                $('#rbtdelete').prop('checked', null);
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
                     $('#txtexpendituretype')[0].value = "",
                     $('#lblpaidunpaid').text('');
            //$('#chkisselected')[0].value = "";
            $('#txtbillinvoiceno').focus();
        }
        function GetExpanditureType() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BillEntry.aspx/GetBranchList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#txtexpendituretype").empty();
                    $("#txtexpendituretype").append("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#txtexpendituretype").append("<option value='" + obj.Expenditure_code + "'>" + obj.Expenditure_Name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function GETAompanyname() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BillEntry.aspx/DropdownlistForAcademic",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtcompanyname").empty();
                    $("#txtcompanyname").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#txtcompanyname").append("<option value='" + obj.CompanyExpense_Code + "'>" + obj.CompanyExpense_name + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Company name cannot be Find. Try again.', 'Error Message', function (r) {
                    });
                }
            });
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
                url: "BillEntry.aspx/GetExistingBillEntryDetails",
                data: "{Bill_Invoice_No:'" + $('#txtbillinvoiceno')[0].value + "',CompanyExpense_Name:'" + $('#txtcompanyname')[0].value + "'}",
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
        //        function AssignvalueTextBoxes(item) {
        //               $('#hiddenExpenditureCode')[0].value=item.Expenditure_Code;
        //               $('#txtexpenditurename')[0].value=item.Expenditure_Name;
        //               $('#chkisselected')[0].value=item.Is_Cancel_Expenditure;
        //        }


    </script>
    <input id="txtcompanyexpensecode" type="hidden" />
    <input id="txtBalanceAmount" type="hidden" />
    <input type="hidden" id="hiddenExpenditureCode1" enableviewstate="true" />
    <input type="hidden" id="hiddenCompanyExpenseCode" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBillId" enableviewstate="true" />
     <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Bill Entry </span>
    <div>
        <table class="data-table" style="margin-bottom:0px;">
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
                <td style="width:25%;padding-left: 5%;"  >
                    Bill Serial No&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 20%;" value="00" readonly/>
                </td>
            </tr>
            <%--<tr>
                <%--<td   >
                    Company Expense Code&nbsp;&nbsp;
                </td>--%>
            <%-- <td >
                    <input id="txtcompanyexpensecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                         class="form-control input-sm" style="width: 20%;" readonly="readonly" type="hidden" />
                </td>
            </tr>--%>
            <tr >
                <td style="width:25%;padding-left: 5%;" >
                    Bill/Invoice No&nbsp;<label id="Label1" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                    <input id="txtbillinvoiceno" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 50%; text-transform: uppercase;" />
                    
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    Company Name&nbsp; <label id="lblstar" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                  <select id="txtcompanyname" class="form-control input-sm" style="width: 150px;">
                </select>
                   <%-- <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="text-transform: capitalize; width: 50%; " />--%>
                   
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    Date&nbsp; <label id="Label2" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 25%;" />
                   
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    For organization&nbsp; <label id="Label3" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool"  class="form-control input-sm" style="width: 50%; ">
                        <option value="0">--SELECT--</option>
                        <option value="1">IRIS INTERNATIONAL SCHOOL AND COLLEGE</option>
                    </select>
                   
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    Particulars&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtparticulars" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 60%; height: 100px; text-transform: capitalize;" />
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    Amount To Pay &nbsp;<label id="Label4" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                    <input id="txtamounttopay" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 50%;" />
                    
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"   >
                    Expenditure Type &nbsp;<label id="Label5" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                   <select id="txtexpendituretype" class="form-control input-sm" style="width: 150px;">
                </select>
                   <%-- <input id="txtexpendituretype" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 50%; text-transform: capitalize;" />--%>
                    
                </td>
            </tr>
            <tr>
                <td style="width:25%;padding-left: 5%;"  >
                    BillPaid/UnPaid &nbsp;&nbsp;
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
                    <input class="btn btn-github"  id="btnsubmit" value="SUBMIT" type="button" onclick="fnValidateRadioButton(this);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github"  id="btnclear" value="CLEAR" type="button" onclick="OnRadioClick(rbtnew);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github"  id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomPg.aspx'"/>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

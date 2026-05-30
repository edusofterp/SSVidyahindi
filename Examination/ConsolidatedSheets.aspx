<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ConsolidatedSheets.aspx.cs" Inherits="Examination_ConsolidatedSheets" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
              <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.18.5/xlsx.full.min.js"></script>
        <style>
            a {
                color: #E8FAFA;
            }

            a:hover {
                color: #ABD5DA;
                text-decoration: none;
            }

            .tooltip-cell {
                position: relative;
                cursor: help;
            }

            .tooltip-cell:hover::after {
                content: attr(data-title);
                position: absolute;
                bottom: 110%;
                left: 50%;
                transform: translateX(-50%);
                background: #2c3e50;
                color: #fff;
                padding: 5px 10px;
                border-radius: 4px;
                font-size: 11px;
                font-weight: normal;
                white-space: nowrap;
                z-index: 10000;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.3);
                pointer-events: none;
                display: block;
            }

            .tooltip-cell:hover::before {
                content: '';
                position: absolute;
                bottom: 100%;
                left: 50%;
                transform: translateX(-50%);
                border: 6px solid transparent;
                border-top-color: #2c3e50;
                z-index: 10000;
                pointer-events: none;
                display: block;
            }
            #tbl_data thead {
                position: sticky;
                top: 0;
                z-index: 10;
            }
            #tbl_data thead td {
                padding: 5px 15px !important;
                border: 1px solid #ffffff;
            }
        </style>
        <script language="javascript" type="text/javascript">
            $(document).ready(function () {
                $('#wait').hide();
                debugger;
                fngetsem_();
                $('#ddlsemester').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {
                        GetSubject();
                        $("#tbl_data").empty();
                    }
                });
                $('#txtstudent').bind('keydown', function (e) {
                    var key = e.which;
                    if (key == 13) {
                        fngetdata();
                    }
                    else {
                        $("#tbl_data").empty();
                    }

                });
                $('#ddlclass').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {

                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                        // GetSubject();
                    }
                });

                fngetbatchcode();

                $('#ddlbatch').bind('change', function () {
                    if ($(this).val() != "0") {

                        fngetStandard($('#ddlbatch option:selected').text());

                    }

                });







                $('#ddlsubjectCode').bind('change', function () {
                    if ($(this).val() != "0") {

                        fngetdata();


                    }
                    else {
                        $("#tbl_data").empty();
                    }
                });

                $('#ddldivision').bind("change", function () {
                    debugger;
                    if ($(this).val() != "0") {
                        fngetsem1();

                        $("#tbl_data").empty();
                    }
                });

            });

            function fngetsem1() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "Newgracemarkentry.aspx/fngetsem_",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Div:'" + $('#ddldivision option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            $('#ddlsemester').children('option').remove();
                            $("#ddlsemester").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                            }

                        }
                        else {
                            jAlert('Please insert marks on the marks entry page and then apply Greece marks.', 'Alert', function (r) {
                            });

                        }

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            }

            function fngetbatchcode() {
                debugger;
                $('#wait').show();
                $.ajax({
                    type: "POST",
                    url: "Newgracemarkentry.aspx/GetBatchcodemaster",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            //                            $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="0">SELECT</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }


                        $('#wait').hide();
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        $('#wait').hide();
                        return;
                    }
                });
            }

            function GetSubject() {
                debugger;
                $.ajax
                    ({
                        type: "POST",
                        url: "marksentry.aspx/GetSubjectType",
                        data: "{Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d.length > 0) {
                                $('#ddlsubjectCode').get(0).options.length = 0
                                $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
                                $.each(msg.d, function (index, item) {
                                    $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
                                });
                            }
                            else {
                                //		            jAlert('select standard', 'Error Message', function (r) {
                                //		                $('#ddlsubjectCode').focus();
                                //		            });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
                                $('#ddlsubjectCode').focus();
                            });
                            return;
                        }
                    });
            }
            var exceldatahtml = "";

            function fngetdata() {
                debugger;
                $("#tbl_data").empty();
                exceldatahtml = "";
                if ($('#ddlbatch option:selected').val() == "1") {
                    jAlert('Please select section', 'Information Message', function (r) {

                        $('#ddlbatch').focus();

                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select Standard', 'Information Message', function (r) {

                        $('#ddlclass').focus();

                    });
                    return;
                }
                if ($('#ddldivision option:selected').val() == "0") {
                    jAlert('Please select Deivision', 'Information Message', function (r) {

                        $('#ddldivision').focus();

                    });
                    return;
                }
                if ($('#ddlsubjectCode option:selected').val() == "0") {
                    jAlert('Please select Subject', 'Information Message', function (r) {

                        $('#ddlsubjectCode').focus();

                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    url: "ConsolidatedSheets.aspx/getdata",
                    data: "{ ClassID:'" + $('#ddlclass option:selected').val() + "', Semester: 0,  Division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudent')[0].value + "', type:'" + ($('#marksheet_type option:selected').val() == 0 ? false : true) + "'}",

                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        debugger;
                        if (msg.d.status) {
                            debugger;
                      
                            $('#tbl_data').append(msg.d.html);
                            exceldatahtml = msg.d.Excel;
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function (r) { $('#txtfeetype').focus(); });

                        }
                    },

                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }
            function fngetsem_() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "subject_green_sheet.aspx/fngetsem_",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlsemester').children('option').remove();
                            //                        $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                            }

                        }


                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            } function fngetsem_() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "subject_green_sheet.aspx/fngetsem_",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlsemester').children('option').remove();
                            //                        $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                            }

                        }


                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });

            }


            function fngetdataexcel() {
                debugger
                $('#wait').show();

                var excelContent =
                    `<html xmlns:o="urn:schemas-microsoft-com:office:office"
                   xmlns:x="urn:schemas-microsoft-com:office:excel"
                   xmlns="http://www.w3.org/TR/REC-html40">
                <head>
                    <meta charset="utf-8">
                </head>
                <body>
                    ${exceldatahtml}
                </body>
            </html>`;

                var blob = new Blob([excelContent], {
                    type: "application/vnd.ms-excel"
                });

                var url = URL.createObjectURL(blob);

                var a = document.createElement("a");
                a.href = url;
                a.download = "ExamReport.xls";

                document.body.appendChild(a);
                a.click();

                document.body.removeChild(a);
                URL.revokeObjectURL(url);

                $('#wait').hide();

            }
        </script>
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            EXAMINATION >> Grace Mark Entry For Result Secondary Marks </span>


        <div class="header" style="padding-left: 0%;">
            <table style="font-size: 16px;" align="center">
            </table>
        </div>
        <div class="form">
            <table width="100%" id="table1" class="data-table">
                <tr style="display:none;">
                    <td class="col-sm-2" align="right" style="width: 35%;">
                        Section&nbsp;
                    </td>
                    <td class="Label" style="width: 130px;">
                        <select id="" style="width: 134px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" id="Td1" colspan="2">
                    </td>
                </tr>


                <tr>
                    <td class="Label" align="right" style="width: 35%;">
                        Section&nbsp;
                    </td>
                    <td style="width: 15%;">
                        <select id="ddlbatch" style="width: 134px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                    </td>


                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left">
                        <select id="ddlclass" style="width: 135px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>

                </tr>


                <tr>


                    <td class="Label" align="right" style="width: 15px;">
                        Division&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" style="width: 35px;">
                        <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </td>

                    <td class="Label" align="right">
                        Student For&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left">
                        <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                            class="form-control input-sm" style="width: 135px" value="YYY" />
                    </td>


                </tr>
                <tr>




                    <td class="Label" align="right">
                        MARKSHEET TYPE&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="1">
                        <select id="marksheet_type" style="width: 145px;" class="form-control input-sm ddlbox">

                            <option value="1">MARKS</option>
                            <option value="0">GRADE</option>
                        </select>

                    </td>





                </tr>


                <tr>
                    <td colspan="4" align="center" style="padding: 10px;">
                        <input type="button" id="btnShow" value="Show Report" class="btn btn-primary"
                            style="background-color: #00868a; color: white; font-weight: bold; padding: 5px 20px;"
                            onclick="fngetdata();" />
                        <input class="btn-custom btn btn-primary" id="btnEXCEL" value="Download Excel" type="button"
                            onclick="fngetdataexcel();">
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button"
                            onclick="location.reload();" />
                        <input class="button" id="btnexit" value="Exit" type="button"
                            onclick="window.location='../Home/HomPg.aspx'" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <span style="color:Red; font-weight:bold;">Note :Press Enter key After Enter The
                            Value.&emsp;&emsp;</span>
                    </td>


                </tr>

            </table>

            <div style="width: 100%; max-height: 600px; overflow: auto; margin-top: 20px; border: 1px solid #ccc;">
                <table id="tbl_data" class="data-table" style="width: 100%">
                    <%--<tr>
                        <td>data</td>
                        </tr>--%>

                </table>
            </div>
        </div>
    </asp:Content>
<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="StudentAttendanceReport.aspx.cs" Inherits="Reports_StudentAttendanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            fngetdata2();
            var today = new Date();
            var dd = today.getDate();
            var mm = today.getMonth() + 1; //January is 0!

            var yyyy = today.getFullYear();
            if (dd < 10) {
                dd = '0' + dd;
            }
            if (mm < 10) {
                mm = '0' + mm;
            }
            var today = dd + '/' + mm + '/' + yyyy;
            document.getElementById("txtstartdate").value = today;
            document.getElementById("txtenddate").value = today;
            $('#txtstartdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
            $('#txtenddate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
            $('#txtstudent')[0].value =<%=Session["StudentCode"]%>
//            fngetbatchcode("1");
            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");
                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
                $("#txtstartdate").datepicker({ dateFormat: 'dd/mm/yy' });
            });
            $('#btnview').show();
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            //            $("#txtstartdate").datepicker({ dateFormat: 'dd/mm/yy' });
            //            $("#txtenddate").datepicker({ dateFormat: 'dd/mm/yy' });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    getlastupdateddate($('#ddlbatch option:selected').text());
                }
            });
            //            $("#txtstartdate")[0].value = fngetDate();
            ////            $("#txtenddate")[0].value = fngetDate();
            //            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            //            $('#txtbatchno')[0].value = "YYY";
            //$('#txtcorsecode')[0].value = "YYY";
            //$('#txtprofessorname')[0].value = "YYY";
            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            //            $("#txtstartdate").focus();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });
            var offset1 = 220
            var duration1 = 500;
            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });
            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });
            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });
            $('#ddlbatch').focus();
        });
        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[0]));
                                fngetStandard($('#txtbatchno')[0].value);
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
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClass",
                data: "{surname:'" + $(control)[0].value + "',Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            //                            $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));
                            //                            $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));

                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        var TP = 0, TW = 0;
        function fnGetstudent() {
            var item;
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',studentCode:'" + $('#txtstudent')[0].value + "'}",
                url: "StudentAttendanceReport.aspx/GetStudents",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            item = msg.d;
                        }
                    }
                },
                error: function (msg) {
                }
            });
            return item;
        }
        function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                //                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#hiddenbatchid')[0].value = msg.d[0].BatchID;
                                //                            $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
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



        function fnGetExistingDetails() {
            if ($('#txtprofessorname')[0].value == "") {
                jAlert('Please enter value', 'Information Message', function (r) {
                    $('#txtprofessorname').focus();
                });
                return;
            }
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExistingProfessorDetails",
                data: "{Professor_Name:'" + $('#txtprofessorname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtprofessorname').autocomplete
                        ({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtprofessorname')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#hiddenProfessorId')[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                            }
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtprofessorname').focus(); });
                }
            });
        }
        //}

        function getlastupdateddate(control) {
            $.ajax({
                type: "POST",
                url: "StudentAttendanceReport.aspx/GetPreviousDate",
                //                data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',semester:" + $('#semester option:selected').val() + ",Class:'" + $('#ddlclass option:selected').text() + "'}",
                data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',semester:" + $('#semester option:selected').val() + ",Class:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtpreDate')[0].innerHTML = msg.d[0].Date;
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //                        control.focus();
                    });
                    return;
                }
            });
        }
        function setArrayList(jQtable, item) {
            var item;
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',studentCode:'" + $('#txtstudent')[0].value + "'}",
                url: "StudentAttendanceReport.aspx/GetDate",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        debugger;
                        if (msg.d.length > 0) {
                            $('#autocompleteTable').show();
                            $('#autocompleteTable').html('');
                            $('#autocompleteTable').append(" <tr><td style='width: 5%;'><input id='chkselectall' type='checkbox' /></td><td class='Label'>SR NO</td><td class='Label'>Roll Number</td><td class='Label' align='center'>Student Name</td></tr>");
                            for (var z = 0; z < msg.d.length; z++) {
                                count = msg.d.length;
                                $('#datecount')[0].value = count;
                                $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>(" + msg.d[z].DayStatus + ")" + msg.d[z].Day + "</td>");
                            }
                            $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>TP/TW</td>");
                            $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>Attendance(%)</td>");
                            addTableRow(jQtable, item, msg.d);
                            $('#btnview').attr('disabled', null);
                            $('#btndownload').attr('disabled', null);
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
        function addTableRow(jQtable, msg, item) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            array = fnGetstudent();
            jQtable = $(jQtable);
            //for(var t=0;t<item.length;t++){
            for (var z = 0; z < array.length; z++) {
                var count = table.rows.length;
                //if(msg.d[z].Date==item[t].Date){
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
                        if (i == 0) {
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                            tds += "</td>";
                            tds += "<td style='width:1%;'align='left' >";
                            tds += count;
                            tds += "</td>";
                        }
                        else if (i == 1) {
                            tds += "<td style='width:1%;'align='left' >";
                            tds += array[z].RollNumber;
                            tds += "</td>";
                        }
                        else if (i == 2) {
                            tds += "<td style='width:5%;' >";
                            tds += array[z].Name;
                            tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                            tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                            tds += "</td>";
                        }
                        else {
                            //loop on data column
                            var isDone = false;
                            for (var t = (i - 3) ; t < item.length; t++) {
                                for (var y = 0; y < msg.d.length; y++) {
                                    if (item[t].Date == msg.d[y].Date && array[z].StudentCode == msg.d[y].StudentCode) {
                                        if (i == (t + 3)) {
                                            tds += "<td style='width:5%;' >";
                                            tds += msg.d[y].Present;
                                            if (msg.d[y].Present == "p" || msg.d[y].Present == "P") {
                                                TP = TP + 1;
                                                TW = TW + 1;
                                            }
                                            else if (msg.d[y].Present != "H" && msg.d[y].Present != "U") {
                                                TW = TW + 1;
                                            }
                                            tds += "</td>";
                                            isDone = true;
                                            break;
                                        }
                                    }
                                }
                                if (i == (t + 3)) {
                                    if (isDone == false) {
                                        tds += "<td style='width:5%;' >";
                                        tds += "-";
                                        tds += "</td>";
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    tds += "<td style='width:1%;'align='left' >";
                    tds += TP + "/" + TW;
                    tds += "</td>";
                    tds += "<td style='width:1%;'align='left' >";
                    var total = (TP / TW) * 100;
                    //                               tds += total.toPrecision(2);
                    tds += Math.round(total);
                    tds += "</td>";
                    //                                tds="</td>"
                    TW = 0, TP = 0;
                    tds += '</tr>';
                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
                //}
            }
            //}     
        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            } catch (e) {
                alert(e);
            }
        }
        function press(control) {
            var splitValue = control.id.split('_');
            if (control.value != "") {
                fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                //$('#' + control.id).focusNextInputField();
                //return false;
            }
        }
        function fnkeydown(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if ((key == 65 || key == 80 || key == 72 || key == 8)) {
                        //                      
                        //                  press(this); 

                        return true;
                    }
                    else {
                        return false;
                    }
                }
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    //alert(splitValue[0]+','+splitValue[1]+','+splitValue[2]+','+splitValue[3]);
                    if (control.value != "") {
                        fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                        //$('#' + control.id).focusNextInputField();
                        //return false;
                    }
                }
            });
        }
        function onBlurDate(fld) {
            //            $('#txtbatchno')[0].value = "";
            $('#txtpreDate')[0].innerHTML = "";
            fld.className = 'normalfld';
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    //                    if (day.toLowerCase() == "sunday") {
                    //                        alert('This day is sunday, please change the date.');
                    //                        fld.className = 'focusfld';
                    //                        $('#txtdate').focus();
                    //                    }

                }
            }
        }
        function keypress(control) {
            // if (event.keyCode == 13) {
            $(control).bind('keyup', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    // alert(aa[0]+','+aa[1]+','+aa[2]+','+aa[3]);
                    if (control.value != "") {
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                        //$('#' + control.id).focusNextInputField();
                    }
                }
            });
        }
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                }
                return false;
            });
        };
        function ShowmodaldialogueBoxMod() {
            window.location = "../Reports/attendncecrystal.aspx";
        }

        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            deleteRow('autocompleteTable');
            $('#ddlbatch').val("0");
            $('#txtstudent')[0].value = "YYY";
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            //            $('#autocompleteTable').hide();
            $('#btnsubmit').attr('disabled', null);

            //            for (var z = 3; z <= $('#datecount')[0].value.length + 3; z++) {

            //                $('#autocompleteTable').find('td:eq(z),tr:eq(z)').remove();
            //            }

        }

        function ShowmodaldialogueBox() {
            //window.showModalDialog('../reports/ReportViewer.aspx?FileName=attendenceRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
            $.ajax({
                type: "POST",
                url: "StudentAttendanceReport.aspx/ViewFile",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.showModalDialog('../reports/ReportViewer.aspx?FileName=AttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (e) {
                    alert(e);
                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fngetdata() {
            deleteRow('autocompleteTable');
            if ($('#txtstartdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtstartdate').focus();
                });
                return;
            }
            if ($('#txtenddate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtenddate').focus();
                });
                return;
            }


            //            if ($("#txtstartDate")[0].innerHTML == "") {
            //                $("#txtstartDate")[0].innerHTML = 0;
            //            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "StudentAttendanceReport.aspx/GetStudentDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            setArrayList('#autocompleteTable', msg);
                            //                            $('#btnsubmit').attr('disabled', true);
                            //                            $('#btndownload').attr('disabled', null);
                            // $('#btnview').attr('disabled', null);                                                     
                        } else {

                            //                            $('#btndownload').attr('disabled', 'disabled');
                            //                            // $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    // $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata2() {
            debugger;
            /*  deleteRow('autocompleteTable2');
              if ($('#txtstartdate')[0].value == "") {
                  jAlert('Please enter date', 'Information Message', function (r) {
                      $('#txtstartdate').focus();
                  });
                  return;
              }
              if ($('#txtenddate')[0].value == "") {
                  jAlert('Please enter date', 'Information Message', function (r) {
                      $('#txtenddate').focus();
                  });
                  return;
              }   */
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StudentAttendanceReport.aspx/GetStudentDetails2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            $('#autocompleteTable2').html('');
                            $('#autocompleteTable2').append("<tr > <td colspan=5 align=center style=font-weight:800;></td> </tr><tr>  </tr><tr style=''><td style='font-weight:700;color:blue;' align=center>Month</td> <td style='font-weight:700;color:green;' align=center>Total Days</td> <td style='font-weight:700;color:#5f5fd7;' align=center>Present</td> <td style='font-weight:700;color:red' align=center>Absent</td> <td style=font-weight:700; align=center>Average</td></tr>"
                                );

                            for (var z = 0; z < msg.d.length; z++) {
                                //  count = msg.d.length;
                                //  $('#datecount')[0].value = count;
                                $('#autocompleteTable2').append("<tr><td style = font-weight:700; align=center >" + msg.d[z].institute + "</td> <td style=font-weight:700; align=center onclick=fndailyattendence(" + msg.d[z].totalcardAmount + ")>" + msg.d[z].GrandUniform + "</td> <td style=font-weight:700; align=center onclick=fndailypresentattendence(" + msg.d[z].totalcardAmount + ")>" + msg.d[z].SingleMonthFee + "</td> <td style=font-weight:700; align=center onclick=fndailyabsentattendence(" + msg.d[z].totalcardAmount + ")>" + msg.d[z].GrandBook + "</td> <td style=font-weight:700; align=center>" + msg.d[z].ComputerMonth + "</td></tr> ");
                            }


                        }
                    }

                },
                error: function (msg) {
                    debugger;

                }
            });
        }

        function fndailyattendence(id) {
            var a = 0;
            debugger;
            $.ajax({
                type: "POST",
                data: "{val:'" + id + "'}",
                url: "StudentAttendanceReport.aspx/GetStudentattendenceDetails2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#Attendencetotal').html('');

                    $('#Attendencetotal').append("<tr> <td colspan=3 align=center> Total Days </td> </tr>"
                        );
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            $('#Attendencetotal').show();


                            for (var z = 0; z < msg.d.length; z++) {
                                //  count = msg.d.length;
                                //  $('#datecount')[0].value = count;
                                a++;

                                $('#Attendencetotal').append("<tr><td style='font-weight: 700; text-align: center;'>" + a + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].state + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].AM + "</td></tr> ");
                            }


                        }
                    }

                },
                error: function (msg) {
                    debugger;

                }
            });

        } 

        function fndailypresentattendence(id) {
            var a = 0;
            debugger;
            $.ajax({
                type: "POST",
                data: "{val:'" + id + "'}",
                url: "StudentAttendanceReport.aspx/GetStudentpresentattendenceDetails2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#Attendencetotal').html('');

                    $('#Attendencetotal').append("<tr> <td colspan=3 align=center> Present </td> </tr>"
                        );
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            $('#Attendencetotal').show();


                            for (var z = 0; z < msg.d.length; z++) {
                                //  count = msg.d.length;
                                //  $('#datecount')[0].value = count;
                                a++;

                                $('#Attendencetotal').append("<tr><td style='font-weight: 700; text-align: center;'>" + a + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].state + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].AM + "</td></tr> ");
                            }


                        }
                    }

                },
                error: function (msg) {
                    debugger;

                }
            });

        }

        function fndailyabsentattendence(id) {
            var a = 0;
            debugger;
            $.ajax({
                type: "POST",
                data: "{val:'" + id + "'}",
                url: "StudentAttendanceReport.aspx/GetStudentabsentattendenceDetails2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#Attendencetotal').html('');

                    $('#Attendencetotal').append("<tr> <td colspan=3 align=center> Absent </td> </tr>"
                        );
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            $('#Attendencetotal').show();


                            for (var z = 0; z < msg.d.length; z++) {
                                //  count = msg.d.length;
                                //  $('#datecount')[0].value = count;
                                a++;

                                $('#Attendencetotal').append("<tr><td style='font-weight: 700; text-align: center;'>" + a + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].state + "</td> <td style=font-weight: 700; text-align: center;'>" + msg.d[z].AM + "</td></tr> ");
                            }


                        }
                    }

                },
                error: function (msg) {
                    debugger;

                }
            });

        }
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "StudentAttendanceReport.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "StudentAttendanceReport.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
    </script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    <input type="hidden" id="datecount" enableviewstate="true" />    
    <div class="RightColumn"> 
        <br />
     <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                   &emsp;&emsp; STUDENT ATTENDENCE DETAILS
                </td>
            </tr>
        </table>    
           <div id="attend2" style="width: 100%; height: 100%; overflow: scroll; "> 
             <table class="data-table" id="autocompleteTable2" style="width: 100%;">
                <tr style=""> 
                    <td colspan="5"> </td> </tr>
                   <tr> <td style="font-weight: 700; text-align: center;color:blue;">
                    Month</td>
                    <td style="font-weight: 700; text-align: center;color:green;">
                    Total Days</td>
                    <td style="font-weight: 700; text-align: center;color:#5f5fd7;">
                    Present</td>
                    <td style="font-weight: 700; text-align: center;color:red;">
                    Absent</td>
                    <td style="font-weight: 700; text-align: center">
                    Average</td>


                </tr> </table>
               <span style="color: red;font-size: 14pt;">&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;  Click On The Number To View In Detail..  </span>

        </div>
        <div id="AttendenceTotal">
        <table style="width: 40%; color: black; font-weight: bold; margin-top: 50px; display:none;" class="data-table" id="Attendencetotal" align="center" border="0">
             <!--<tr> 
                <td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;">Total Days</td>
            </tr>-->

        </table>
           
            
            
            </div>
        <!--<div id="name" style="width: 100%; height: 100%; overflow: scroll;">
            <table class="data-table" id="autocompleteTable" style="width: 100%;">
                <tr>
                    <td style="width: 5%;">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                    <td class="Label">
                        SR NO
                    </td>
                    <td class="Label">
                        Roll Number
                    </td>
                    <td class="Label" align="center">
                        Student Name
                    </td>
                    <%-- <td class="Label" id="tdinternal"">
                    Present (Y/N)
                </td>--%>
                    <%--     <td class="Label" id="tdprsntdtails">
                    &nbsp;
                    TP/TW 
                </td>
                 <td class="Label" id="td1">
                   ATTENDANCE(%)
                </td>--%>
                </tr>
            </table>
        </div>-->
        <div id="test">
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%; display:none;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable', 1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable', 1);" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

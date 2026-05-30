<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Personaldetailsnew.aspx.cs" Inherits="ParentsLogin_Personaldetailsnew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            getPersonalDetail();
            $("#outerDiv").hide();
            $("#outerDiv").click(function () {
                $("#outerDiv").hide();
            });
            $("#img1").click(function () {
                debugger;
                $("#outerDiv").show();
                $("#InnerImageDiv").css('background-image', 'url("' + $("#img1").attr("src") + '")');
                $("#InnerImageDiv").css({ "width": "250px", "height": "250px" });
                $("#InnerImageDiv").css("background-repeat", "no-repeat");
                $("#InnerImageDiv").show();               
                $("#InnerImageDiv").css("background-size", "100%");
            });
        });
        function getPersonalDetail() {
            $.ajax({ 
                type: "POST",
                url: "Personaldetailsnew.aspx/PersonalDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
//                    if (msg != null) {
//                        if (msg.d != "null") {
//                            if (msg.d.length > 0) {
//                                $('#acadmic').hide();
//                                $('#hdstudentcode')[0].value = msg.d[0].StudentCode;
//                                $('#STD')[0].innerHTML = msg.d[0].strClass;
//                                $('#roll')[0].innerHTML = msg.d[0].RollNumber;
//                                $('#grno')[0].innerHTML = msg.d[0].GRNumber;
//                                $('#form')[0].innerHTML = msg.d[0].FormNumber;
//                                $('#name')[0].innerHTML = msg.d[0].Name;
//                                $('#tdselfmobile')[0].innerHTML = msg.d[0].SelfMobile;
//                                $('#tdfathername')[0].innerHTML = msg.d[0].FatherName;
//                                $('#tdfathermobile')[0].innerHTML = msg.d[0].FatherMobile;
//                                $('#mother')[0].innerHTML = msg.d[0].MotherName;
//                                $('#tdmothermobile')[0].innerHTML = msg.d[0].MotherMobile;
//                                //$('#MotherName')[0].innerHTML = msg.d[0].MotherName;
//                                $('#ResAddress')[0].innerHTML = msg.d[0].LocalAddress;
//                                $('#PerAddress')[0].innerHTML = msg.d[0].Address;
//                                $('#gender')[0].innerHTML = msg.d[0].Gender;
//                                $('#BD')[0].innerHTML = msg.d[0].BirthDate;
//                                $('#BP')[0].innerHTML = msg.d[0].BirthPlace;
//                                //$('#Addr')[0].innerHTML = msg.d[0].Address;
//                                $('#tdyear')[0].innerHTML = msg.d[0].Acadmicyear;
//                                $('#tdcaste')[0].innerHTML = msg.d[0].Caste;
//                                $('#tdsubcaste')[0].innerHTML = msg.d[0].SubCaste;
//                                $('#height')[0].innerHTML = msg.d[0].Height;
//                                $('#weight')[0].innerHTML = msg.d[0].Weight;
//                                $('#MT')[0].innerHTML = msg.d[0].MotherTongue;
//                                $('#aadhar')[0].innerHTML = msg.d[0].Remark1;

//                                $('#Email')[0].innerHTML = msg.d[0].Email;
//                                $('#Blood')[0].innerHTML = msg.d[0].BloodGroup;
//                                $('#code')[0].innerHTML = msg.d[0].StudentCode;
//                                $('#date')[0].innerHTML = msg.d[0].Date;
//                                $('#btnDownload').prop('disabled', null);
//                                $('#btnDownload').focus();
//                                document.body.style.cursor = "default";
//                            }
//                            else {
//                                $('#personal').hide();
//                                $('#Message').show();
//                                $('#Message')[0].innerHTML = "Record not found.";
//                                $('#btnDownload').attr('disabled', 'disabled');
//                                $('#btnDownload').hide();
//                                document.body.style.cursor = "default";
//                            }
//                        }
//                        else {
//                            $('#personal').hide();
//                            $('#Message')[0].innerHTML = "Record not found.";
//                            $('#Message').show();

//                            $('#btnDownload').attr('disabled', 'disabled');
//                            $('#btnDownload').hide();
//                            document.body.style.cursor = "default";
//                        }
//                    }
//                    else {
//                        $('#personal').hide();
//                        $('#Message').show();
//                        $('#Message')[0].innerHTML = "Record not found.";
//                        $('#btnDownload').attr('disabled', 'disabled');
//                        $('#btnDownload').hide();
//                        document.body.style.cursor = "default";
                    //                    }
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#acadmic').hide();
                                $('#hdstudentcode')[0].value = msg.d[0].StudentCode;
                                $('#STD')[0].innerHTML = msg.d[0].strClass;
                                $('#roll')[0].innerHTML = msg.d[0].RollNumber;
                                $('#grno')[0].innerHTML = msg.d[0].GRNumber;
                                $('#form')[0].innerHTML = msg.d[0].FormNumber;
                                $('#name')[0].innerHTML = msg.d[0].Name;
                                $('#date')[0].innerHTML = msg.d[0].Date;
                                $('#tdStudentSurname')[0].innerHTML = msg.d[0].SurName;
                                
                                $('#tdselfmobile')[0].innerHTML = msg.d[0].SelfMobile;
                                $('#tdfathername')[0].innerHTML = msg.d[0].FatherName;
                                $('#tdfathermobile')[0].innerHTML = msg.d[0].FatherMobile;
                                $('#mother')[0].innerHTML = msg.d[0].MotherName;
                                $('#tdmothermobile')[0].innerHTML = msg.d[0].MotherMobile;
                                //$('#MotherName')[0].innerHTML = msg.d[0].MotherName;
                                $('#ResAddress')[0].innerHTML = msg.d[0].LocalAddress;
                                $('#PerAddress')[0].innerHTML = msg.d[0].Address;
                                $('#gender')[0].innerHTML = msg.d[0].Gender;
                                $('#BD')[0].innerHTML = msg.d[0].BirthDate;
                                $('#BP')[0].innerHTML = msg.d[0].BirthPlace;
                                //$('#ResAddress')[0].innerHTML = msg.d[0].Address;
                                $('#tdyear')[0].innerHTML = msg.d[0].Acadmicyear;
                                $('#tdcaste')[0].innerHTML = msg.d[0].Caste;
                                $('#tdsubcaste')[0].innerHTML = msg.d[0].SubCaste;
                                $('#height')[0].innerHTML = msg.d[0].Height;
                                $('#weight')[0].innerHTML = msg.d[0].Weight;
                                $('#MT')[0].innerHTML = msg.d[0].MotherTongue;
                                $('#aadhar')[0].innerHTML = msg.d[0].Remark1;

                                $('#Email')[0].innerHTML = msg.d[0].Email;
                                $('#Blood')[0].innerHTML = msg.d[0].BloodGroup;
                                $('#code')[0].innerHTML = msg.d[0].StudentCode;                                
                                $('#date')[0].innerHTML = msg.d[0].Date;                                
                                debugger;
                                $('#saralid')[0].innerHTML = msg.d[0].Uid;
                                $('#religion')[0].innerHTML = msg.d[0].HandicapId;
                                $('#userida')[0].innerHTML = msg.d[0].StudentCode;
                                $('#passd')[0].innerHTML = msg.d[0].LeaveReason;

                                $('#btnDownload').prop('disabled', null);
                                $('#btnDownload').focus();
                                document.body.style.cursor = "default";

                                if (msg.d[0].Imagepath !== "" && msg.d[0].Imagepath != null && msg.d[0].Imagepath != "NULL") {
                                    $('#img1')[0].src = msg.d[0].Imagepath;
                                }

//                                if (msg.d[0].AC != "" && msg.d[0].AC != null && msg.d[0].AC != "NULL") {
//                                    $('#img2')[0].src = msg.d[0].AC;
//                                }

//                                if (msg.d[0].Author != "" && msg.d[0].Author != null && msg.d[0].Author != "NULL") {
//                                    $('#img3')[0].src = msg.d[0].Author;
//                                }

//                                if (msg.d[0].ATD != "" && msg.d[0].ATD != null && msg.d[0].ATD != "NULL") {
//                                    $('#img4')[0].src = msg.d[0].ATD;
//                                }

//                                if (msg.d[0].ISBN !== "" && msg.d[0].ISBN != null && msg.d[0].ISBN != "NULL") {
//                                    $('#img5')[0].src = msg.d[0].ISBN;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img6')[0].src = msg.d[0].institute;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img7')[0].src = msg.d[0].EmailAddress;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img8')[0].src = msg.d[0]._StuAddress;
//                                }

                            }
                            else {
                                $('#personal').hide();
                                $('#Message').show();
                                $('#Message')[0].innerHTML = "Record not found.";
                                $('#btnDownload').attr('disabled', 'disabled');
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                            }
                        }
                        else {
                            $('#personal').hide();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#Message').show();

                            $('#btnDownload').attr('disabled', 'disabled');
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#personal').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').attr('disabled', 'disabled');
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                    }
                },
                error: function () {
                    $('#personal').hide();
                    $('#Message').show();

                    $('#btnDownload').hide();
                    $('#btnDownload').attr('disabled', 'disabled');

                    document.body.style.cursor = "default";
                }
            });
        }
        function fnPersonalDetailOfStudent() {
            debugger;
            var id = $(".inactive").attr('href');
            if (id == "#fee") {
                document.body.style.cursor = "wait";
                $.ajax
            ({
                type: "POST",
                url: "Personaldetailsnew.aspx/CreateStudentdeatilsinHtml",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    Type = 1;
                    getExcelFilep(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
                //                window.open("PersonalDetailsCrystalReportViewer.aspx");
            }
            else {
                $("#btnDownloadServer").click();
            }
        }

        function addTableRow2(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' class='Label'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' class='Label'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                tds += msg.d[z].Remark1;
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
            var count = msg.d.length - 1;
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
                        case 5:
                            tds += "<td colspan='5' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;
                        case 6:
                            tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                            tds += msg.d[count].TotalFee;
                            //tds += msg.d[msg.d.length-1].GrandTermI;
                            tds += "</strong></td>";
                            break;
                        //                    case 7:              
                        //                        tds += "<td style='width:2%;'align='center' >";              
                        //                        tds += totpendingbal;              
                        //                        //tds += msg.d[msg.d.length-1].GrandTermI;              
                        //                        tds += "</td>";              
                        //                        break;              
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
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
            }
            catch (e) {
                alert(e);
            }
        }

        function fnDownloadDetails() {
            debugger;
            document.body.style.cursor = "wait";
            $.ajax
            ({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentListinHtml",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    Type = 2;
                    getExcelFile(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function fnPersonalDetailOfStudent() {
            debugger;
            var id = $(".inactive").attr('href');
            document.body.style.cursor = "wait";
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentdeatilsinHtml",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    Type = 1;
                    getExcelFilep(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });                //                window.open("PersonalDetailsCrystalReportViewer.aspx");


        }

        function getExcelFilep(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }
        function getExcelFilep(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            var docName = frmWindow.document.getElementById("docName1");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }


        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }


        function getIFrameWindow() {
            debugger;
            var ifr = document.getElementById("fileFrame");
            ifr = "";
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            debugger;
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "";
            if (Type == "2")
                content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentRecordDetails.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            else if (Type == "1")
                content = "<form id='frmFile1' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentPersonalDetails.html'><input type='text' id='fileId1' name='fileId1' /><input type='text' id='docName1' name='docName1' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>
    <input type="hidden" id="hiddenreceipt" runat="server" />
    <input type="hidden" id="hiddenyear" runat="server" />
    <input id="hdreceipt" type="hidden" />
    <input id="hdyear" type="hidden" />
    <input id="hdstudentcode" type="hidden" />
    <%--   <div class="app-body" id="divdetails">
        <center>            
            <div id="personal" class="tab-section">
                <table id="Table1" class="data-table" style="width: 100%;">
                    <tr>
                        <td align="center" colspan="4" style="height: 5px;" class="header"
                            id="personaldetail">
                            PERSONAL DETAILS
                        </td>
                    </tr>
                     <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Student Code:
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="code" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                           Admission Date:
                        </td>
                        <td style="width: 20%;" id="date" align="left" class="Label">
                        </td>
                    </tr>
                    <tr align="center">
                        <td style="width: 10%;" align="right" class="Label">
                            STD:
                        </td>
                        <td style="width: 20%;" id="STD" align="left" class="Label" >
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Roll Number:
                        </td>
                        <td style="width: 20%;" id="roll" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Gr No:
                        </td>
                        <td style="width: 20%;" id="grno" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Form Number:
                        </td>
                        <td style="width: 20%;" id="form" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Student Name:
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="name" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Self Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdselfmobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Father's Name:
                        </td>
                        <td style="width: 20%;" id="tdfathername" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Father Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdfathermobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Mother Name:
                        </td>
                        <td style="width: 20%;" id="mother" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Mother Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdmothermobile" align="left" class="Label">
                        </td>
                    </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Residential Address:
                </td>
                <td style="width: 20%;" id="ResAddress" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Permanent Address:
                </td>
                <td style="width: 20%;" id="PerAddress" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Gender:
                </td>
                <td style="width: 20%;" id="gender" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Birth Date:
                </td>
                <td style="width: 20%;" id="BD" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Birth Place:
                </td>
                <td style="width: 20%;" id="BP" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Acadmic year:
                </td>
                <td style="width: 20%;" id="tdyear" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Caste:
                </td>
                <td style="width: 20%;" id="tdcaste" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Sub Caste:
                </td>
                <td style="width: 20%;" id="tdsubcaste" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Height:
                </td>
                <td style="width: 20%;" id="height" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Weight:
                </td>
                <td style="width: 20%;" id="weight" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Mother Tongue:
                </td>
                <td style="width: 20%;" id="MT" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Aadhaar Card:
                </td>
                <td style="width: 20%;" id="aadhar" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Email ID:
                </td>
                <td style="width: 20%;" id="Email" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Blood Group:
                </td>
                <td style="width: 20%;" id="Blood" align="left" class="Label">
                </td>
            </tr>
        </table>
        </div>
        </center>
    </div>--%>
    <div class="app-body" id="divdetails" style="font-family: book antiqua;">
        <center>
            <div id="personal" class="tab-section">
                <table id="Table1" class="data-table" style="width: 100%;">
                    <br />
                    <tr>
                        <td align="center" colspan="4" style="height: 5px;text-align:center;" class="header" id="personaldetail">
                           <b> PROFILE DETAILS</b>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                           <b> Student Code :</b>
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="code" align="left" class="Label">
                        </td>
                         <td style="width: 10%;" align="right" class="Label">
                          <b>  Roll Number:</b>
                        </td>
                        <td style="width: 20%;" id="roll" align="left" class="Label">
                        </td>
                        <td style="width: 10%;display:none;" align="right" class="Label">
                           <b> Admission Date:</b>
                        </td>
                        <td style="width: 20%;display:none;" id="date" align="left" class="Label">
                        </td>
                    </tr>
                    <tr align="center">
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Standard:</b>
                        </td>
                        <td style="width: 20%;" id="STD" align="left" class="Label">
                        </td>
                       
                    </tr>
                    <tr style="display:none;">
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Gr No:</b>
                        </td>
                        <td style="width: 20%;" id="grno" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                           <b> Form Number:</b>
                        </td>
                        <td style="width: 20%;" id="form" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Student Name:</b>
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="name" align="left" class="Label">
                        </td>
                        <td style="width: 10%;display:none;" align="right" class="Label">
                          <b>  Self Mobile Number:</b>
                        </td>
                        <td style="width: 20%;display:none;" id="tdselfmobile" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Student Surname:</b>
                        </td>
                        <td style="width: 20%;" id="tdStudentSurname" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Father's Name:</b>
                        </td>
                        <td style="width: 20%;" id="tdfathername" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Father Mobile Number:</b>
                        </td>
                        <td style="width: 20%;" id="tdfathermobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Mother Name:</b>
                        </td>
                        <td style="width: 20%;" id="mother" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Mother Mobile Number:</b>
                        </td>
                        <td style="width: 20%;" id="tdmothermobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                           <b> Residential Address:</b>
                        </td>
                        <td style="width: 20%;" id="ResAddress" align="left" class="Label">
                        </td>
                        <td style="width: 10%;display:none;" align="right" class="Label">
                           <b> Permanent Address:</b>
                        </td>
                        <td style="width: 20%;display:none;" id="PerAddress" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                           <b> Gender:</b>
                        </td>
                        <td style="width: 20%;" id="gender" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Birth Place:</b>
                        </td>
                        <td style="width: 20%;" id="BP" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Birth Date:</b>
                        </td>
                        <td style="width: 20%;" id="BD" align="left" class="Label">
                        </td>
                         
                    </tr>
                    <tr>
                       <td style="width: 10%;" align="right" class="Label">
                         <b>   Email ID:</b>
                        </td>
                        <td style="width: 20%;" id="Email" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Blood Group:</b>                          
                        </td>
                        <td style="width: 20%;" id="Blood" align="left" class="Label">
                        </td>
                        <td style="width: 10%;display:none;" align="right" class="Label">
                           <b> Acadmic year:</b>
                        </td>
                        <td style="width: 20%;display:none;" id="tdyear" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                         <td style="width: 10%;" align="right" class="Label">
                             <b> Religion:</b> 
                        </td>
                        <td style="width: 20%;" id="religion" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Caste:</b>
                        </td>
                        <td style="width: 20%;" id="tdcaste" align="left" class="Label">
                        </td>
                        <td style="width: 10%;display:none;" align="right" class="Label">
                           <b> Sub Caste:</b>
                        </td>
                        <td style="width: 20%;display:none;" id="tdsubcaste" align="left" class="Label">
                        </td>
                        
                    </tr>
                    <tr style="display:none;">
                        <td style="width: 10%;" align="right" class="Label">
                         <b>   Height:</b>
                        </td>
                        <td style="width: 20%;" id="height" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Weight:</b>
                        </td>
                        <td style="width: 20%;" id="weight" align="left" class="Label">
                        </td>
                    </tr>
                    <tr style="display:none;">
                        <td style="width: 10%;" align="right" class="Label">
                          <b>  Mother Tongue:</b>
                        </td>
                        <td style="width: 20%;" id="MT" align="left" class="Label">
                        </td>
                       
                    </tr>                  
                     <tr>
                          <td style="width: 10%;" align="right" class="Label">
                          <b>  Aadhaar Card:</b>
                        </td>
                        <td style="width: 20%;" id="aadhar" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                             <b>Saral ID No:</b> 
                        </td>
                        <td style="width: 20%;" id="saralid" align="left" class="Label">
                        </td>
                       
                    </tr>
                    <tr style="display:none;">
                        <td style="width: 10%;" align="right" class="Label">
                            <b> User Id:</b> 
                        </td>
                        <td style="width: 20%;" id="userida" align="left" class="Label">

                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            <b> Password:</b> 
                        </td>
                        <td style="width: 20%;" id="passd" align="left" class="Label">
                        </td>
                    </tr>
                </table>
            </div>
        </center>
    </div>
    <div id="imgt">
        <table border="0px" align="center">
            <tr>
                <td>
                    <center>
                        <b>Student Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>               
            </tr>
            <tr>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 140px; height: 140px; border: 1px dotted #1593c7;"
                        alt="" id="img1" />
                </td>               
            </tr>
      
            
        </table>
    </div>
     <div id="outerDiv" style="position: absolute; top: 10px; width: 100%; height: 98%; z-index: 1; background: rgba(0,0,0,0.5);">
        <div style="width: 50%; height: 250px; position: relative; top: 100px; margin: 0 auto; border: 10px ridge white;" id="InnerImageDiv">
        </div>       
    </div>
   <%-- <div id="imgt">
        <table border="0px" align="center">
            <tr>
                <td>
                    <center>
                        <b>Student Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Admission Form</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Leaving Certificate</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Birth Certificate</b></center>
                </td>
            </tr>
            <tr>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img1" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img2" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img3" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img4" />
                </td>
            </tr>
            <br />
            <tr>
                <td>
                    <center>
                        <b>Father Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Mother Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Adhar Card</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Address Proof</b></center>
                </td>
            </tr>
            <tr>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img5" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img6" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img7" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img8" />
                </td>
            </tr>
        </table>
    </div>--%>
    <div id="Message" class="header" style="display: none;">
        Record not Found
    </div>
    <%--<asp:Button ID="btnDownloadServer" CssClass="downloadButtonHiddent" OnClick="Button1_Click"
        runat="server" Text="Button" />--%>
    <input class="button" id="btnautocompleteTable" value="DownLoad File" style=" display:none;" type="button"
        onclick="fnPersonalDetailOfStudent()" />
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Result.aspx.cs" Inherits="Document_PrePrimaryResultNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
 <%--       <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>--%>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtstudent')[0].value=<%=Session["StudentCode"]%>;
                    $('#Table2').hide();
           fngetbatchcodes121(0);
           fngetbatchcodes121111(0);
             fngetbatchcodes1divisiomn(0);
//            $('#txtdate')[0].innerHTML = fngetTodaysDate();
//            fngetbatchcodes("1");
            $('#ddlbatch').prop('disabled', 'disabled');
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
//                            fngetStudentCode($('#txtstudent'));

                        }
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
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
            $('#ddlclass').focus();
        });

         function fngetbatchcodes(cnt) {
         debugger;
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetBatchcodemastercourse",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('select[name="ddlsemester"]').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] != "") {
                    debugger;
                        fnGreesheet111(msg.d);
                        $('#btnsubmit').attr('disabled', 'disabled');

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }

          function fngetbatchcodes121(cnt) {
         debugger;
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetBatchcodemastercourse",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('select[name="ddlsemester"]').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] != "") {
                    debugger;
                     
                        functionsemester(msg.d);
                      

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        

         function fngetbatchcodes1divisiomn(cnt) {
         debugger;
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetBatchcodemastercourse2",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('select[name="ddlsemester"]').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] != "") {
                    debugger;
                     
                      //  functionsemester(msg.d);  autocompleteTablesjr
                        var classs1=msg.d;
                     $('#Hiddendivision')[0].value=classs1.toUpperCase();
                     
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
         function fngetbatchcodes121111(cnt) {
         debugger;
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetBatchcodemastercourse1",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('select[name="ddlsemester"]').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] != "") {
                    debugger;
                     
                      //  functionsemester(msg.d);
                        var classs=msg.d;
                     $('#Hiddenclasss')[0].value=classs.toUpperCase();
                     
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        function functionsemester(sem){
        debugger;
         var batchesggg1212=sem.toUpperCase();

         

          $('#Hiddenbatch')[0].value=batchesggg1212;
         
         
         if(batchesggg1212=="PRIMARY"){
          $('#primary').show();
          $('#preprimary').hide();
           $('#secondary').hide();
            $('#jrcollege').hide();

         }
         else if(batchesggg1212=="PRE-PRIMARY"){
         $('#primary').hide();
          $('#preprimary').show();
           $('#secondary').hide();
            $('#jrcollege').hide();

         }
          else if(batchesggg1212=="SECONDARY"){
      $('#primary').hide();
          $('#preprimary').hide();
           $('#secondary').show();
            $('#jrcollege').hide();

       

            
             
        }
        else if(batchesggg1212=="JR.COLLEGE"){
       $('#primary').hide();
          $('#preprimary').hide();
           $('#secondary').hide();
            $('#jrcollege').hide();

        }
        
        }
        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 81 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "81")
                                pre = 1;
                            if (parseInt(ad) == "82")
                                pri = 1;
                            if (parseInt(ad) == "83")
                                sec = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 81; k < 84; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];
                        if (data == "PrePrimaryResultNew.aspx" && parseInt(pre) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Document/PrePrimaryResultNew.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Document/PrimaryResultNew.aspx";
                        else if (parseInt(pre) != "1" && parseInt(sec) == "1")
                            window.parent.location = "../Document/SecondaryResultNew.aspx";
                    }
                    else {
                        for (var k = 81; k < 84; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                //$('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                //$('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
                                //fnGetClass(msg.d[0].Class);
                                $('#txtdivision')[0].value = msg.d[0].Division;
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
        function fngetStudentCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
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
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4])); ;
                            $('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));
                            fngetSubjectCode($('#txtsubjectCode'));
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
           function fnGreesheet111(batch) {
           debugger;
        var batchesggg=batch.toUpperCase();
        if(batchesggg=="PRIMARY")
        {
          $('#Div1').hide();
            $('#Div2').hide();
         fnGreesheet();
        $('#autocompleteTable').show();
        $('#Table2').hide();
         
        }else if(batchesggg=="PRE-PRIMARY"){
          $('#Div1').hide();
            $('#Div2').hide();
                fnpreprimaryresult();
                $('#autocompleteTable').hide();
                 $('#Table2').show();
        }
        else if(batchesggg=="SECONDARY"){
        
      $('#autocompleteTablesec').show();
      $('#autocompleteTablefinalsec').show();
      $('#autocompleteTable').hide();

      $('#Table2').hide();

          if ($('#ddlsemester2 option:selected').val() == "6") {
          debugger;
           $('#Div1').show();
            $('#Div2').hide();
             }else{   $('#Div1').hide();
            $('#Div2').show();
            }
      
              fnGreesheetsecondary();
      
 
                       
        }
        else if(batchesggg=="JR.COLLEGE"){
        $('#Div3').show();
       
        $('#Div1').hide();
        $('#Div2').hide();
        $('#autocompleteTablesec').hide();
        $('#autocompleteTablefinalsec').hide();
        $('#autocompleteTable').hide();
        $('#Table2').hide();
           fnGreesheetjr();
        }
           
           
           
      }

        function fnGreesheetjr() {
        debugger;
  
        //delete row from table
       deleteRow('autocompleteTablejr');

        $.ajax({
            type: "POST",
          //  data: "{ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'" + $('#txtdate')[0].value + "'}",
            data: "{studentCode:'" + $('#txtstudent')[0].value + "',ClassID:'" +  $('#Hiddenclasss')[0].value + "',Division:'" +  $('#Hiddendivision')[0].value    + "'}",
            url: "Result.aspx/GetResultDetailsJuniorjr",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            debugger;
                            $('#autocompleteTablejr').show();
                            addTableRowjr('#autocompleteTablejr', msg);
                            GetResult();
                           
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                              
                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Junior result not ready.', 'Information Message', function (r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                     
                        }); return;
                    }
                }
                else {
                    $('#wait').hide();
                    jAlert('Record not found.', 'Information Message', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    }); return;
                }
            },
            error: function (msg) {
                $('#wait').hide();
                jAlert('Error while result.', 'Error generation', 'Error Message', function (r) {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                });
                return;
            }
        });
    }


    
    function GetResult() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ClassID:'" + $('#Hiddenclasss')[0].value + "',Division:'" + $('#Hiddendivision')[0].value  + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'10/10/2018',BAtchcode:'" + $('#Hiddenbatch')[0].value + "'}",
            url: "Result.aspx/GetResultjr",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {debugger;
           // fndownload();
            },
            error: function (msg) {
            }
        });
    }
    

    

    function fndownload() {
               debugger;
       
        $.ajax({
            type: "POST",
            url: "Result.aspx/Juniour_Resultjr",
            data: "{ClassID:'" + $('#Hiddenclasss')[0].value + "',Division:'" + $('#Hiddendivision')[0].value  + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'10/10/2018'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
               // jAlert('File Created Sucessfully:' + msg.d, 'Information Message', function (r) {
                     getExcelFile(0);
                     debugger;
               // });
               // return;
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });

    }

    function addTableRowjr(jQtable, msg) {
debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = msg.d.length;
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
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            if (z == 0) {
                                tds += msg.d[z].Name;
                                tds += "</td>";
                            }
                            else {
                                if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name; ;
                                    tds += "</td>";

                                }
                                else {
                                    tds += "-";
                                    tds += "</td>";

                                }

                            }

                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SubjectCode;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;' >";
                            tds += msg.d[z].Title;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].FirstUnitMarks;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].FirstSemMarks;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SecondUnitMarks;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].SecondSemMarks;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].PracticalMarks;
                            tds += "</td>";
                            break;
//                        case 10:
//                            tds += "<td style='width:5%;'align='left' >";
//                            tds += msg.d[z].PE;
//                            tds += "</td>";
//                            break;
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
       function fnGreesheetsecondary() {
            debugger;
       
            var url = "";
      
            if ($('#Hiddenclasss')[0].value == "NINTH" || $('#Hiddenclasss')[0].value == "TENTH") {
                if ($('#ddlsemester2 option:selected').val() == "1") {

                    
                    url = "Result.aspx/GetResultDetailsPrimarysec";
                }
                else {
                    url = "Result.aspx/GetResultDetailsSecondaryFinalNinthsec";
                }
            }
            else {
                if ($('#ddlsemester2 option:selected').val() == "6") {

                    url = "Result.aspx/GetResultDetailsSecondaryFinalsec";
                   
                }
                else {
                    url = "Result.aspx/GetResultDetailsPrimarysec";
                }
            }
            if ($('#ddlsemester2 option:selected').val() == "6") {
                $('#autocompleteTablefinalsec').show();
                $('#txtlabel').show();
                deleteRow('autocompleteTablefinalsec');
            }
            else {
                $('#autocompleteTablesec').show();
                deleteRow('autocompleteTablesec');
            }
            $.ajax({
                type: "POST",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester2 option:selected').val() + "'}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {

                                if ($('#Hiddenclasss')[0].value == "NINTH" || $('#Hiddenclasss')[0].value == "TENTH") {
                                    if ($('#ddlsemester2 option:selected').val() == "1") {
                                        debugger;
                                        $('#autocompleteTablesec').show();
                                        addTableRow2('#autocompleteTablesec', msg);
                                        //fndownload();
                                        //enable download button
                                        $('#btndownload').prop('disabled', null);
                                        $('#btnview').prop('disabled', null);
                                        $('#btnsubmit').prop('disabled', 'disabled');



                                    }
                                    else {
                                     $('#autocompleteTablefinalsec').show();
                                        addTableRowfinal2('#autocompleteTablefinalsec', msg);
                                      // fndownload();
                                      
                                        $('#autocompleteTable').hide();
                                        //enable download button
                                        $('#btndownload').prop('disabled', null);
                                        $('#btnview').prop('disabled', null);
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    }
                                }
                                else {
                                      $('#autocompleteTablefinalsec').show();
                                    if ($('#ddlsemester2 option:selected').val() == "6") {
                                        addTableRowfinal2('#autocompleteTablefinalsec', msg);
                                       // fndownload();
                                       
                                        $('#autocompleteTablesec').hide();
                                        //enable download button
                                        $('#btndownload').prop('disabled', null);
                                        $('#btnview').prop('disabled', null);
                                        $('#btnsubmit').prop('disabled', 'disabled');

                                    }
                                    else {
                                        $('#autocompleteTablesec').show();
                                        addTableRow2('#autocompleteTablesec', msg);
                                      //  fndownload();
                                        //enable download button
                                        $('#btndownload').prop('disabled', null);
                                        $('#btnview').prop('disabled', null);
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    }
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('result not ready.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#btnsubmit').prop('disabled', 'disabled');
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#btnsubmit').prop('disabled', 'disabled');
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#btnsubmit').prop('disabled', 'disabled');
                    });
                    return;
                }
            });
        }

         function addTableRowfinal2(jQtable, msg) {
            debugger;

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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
       function fnpreprimaryresult() {
            debugger;
            if ($('#ddlsemester1 option:selected').val() == "6") {

                url = "Result.aspx/GetResultDetailsJuniorfinalpreprimary";
            }
            else {
                url = "Result.aspx/GetResultDetailsJuniorpreprimary";
            }
            if ($('#ddlsemester1 option:selected').val() == "6") {
                $('#autocompleteTablefinal').show();
                deleteRow('autocompleteTablefinal');
            }
            else {
                $('#Table2').show();
                deleteRow('Table2');
            }

            $.ajax({
                type: "POST",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester1 option:selected').val() + "'}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlsemester1 option:selected').val() == "6") {
                                    addTableRowfinal1('#autocompleteTablefinal', msg);
                                    $('#final').show();
                                   //  fndownload();
                                    $('#autocompleteTable').hide();
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                   
                                }
                                else {
                                    addTableRow1('#Table2', msg);
                                  //   fndownload();
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                   
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                               
                                }); return;
                            }
                        }
                        else {
                            jAlert('result not ready.', 'Information Message', function (r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                       
                    });
                    return;
                }
            });
        }
          function addTableRowfinal1(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].UNM;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BHR;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SBM;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ATD;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRACT;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].WRT;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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

         function addTableRow1(jQtable, msg) {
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].UNM;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BHR;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SBM;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ATD;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRACT;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].WRT;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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

        function fnGreesheet() {
        debugger;
            if ($('select[name="ddlsemester"]').val() == "6") {

                url = "Result.aspx/GetResultDetailsPrimaryFinal";
            }
            else {
                url = "Result.aspx/GetResultDetailsPrimary";
            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
              type: "POST",
       
               url: url,
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('select[name="ddlsemester"]').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
 
                success: function (msg) {
                debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                //fndownload();
//                                $('#btndownload').prop('disabled', null);
//                                $('#btnview').prop('disabled', null);
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
//                                    $('#btndownload').attr('disabled', 'disabled');
//                                    $('#btnview').attr('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('result not ready.', 'Information Message', function (r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
           // fngetbatchcodes("1");
            $('#txtname')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#ddldivision').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
           // fngetbatchcodes("1");
            $('#ddlsemester').focus();
            //            $('#txtdivision')[0].value=""; 
        }
        function fndownload() {
            getExcelFile(0);
        }

        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            if($('#Hiddenbatch')[0].value=="PRIMARY"){
             generateIFrameContentprimary();
            }
            else if($('#Hiddenbatch')[0].value=="PRE-PRIMARY"){
            generateIFrameContentpreprimary();
            }
            else if($('#Hiddenbatch')[0].value=="SECONDARY"){
             generateIFrameContentsec();
            }
            else if($('#Hiddenbatch')[0].value=="JR.COLLEGE"){
            generateIFrameContentjr();
            }
             

           
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }

         function generateIFrameContentpreprimary() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrePrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

        function generateIFrameContentprimary() {
            var frameWindow = window.frames["fileFrame"];
//            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrePrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
           var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
                function generateIFrameContentsec() {
            var frameWindow = window.frames["fileFrame"];

            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=SecondaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
         function generateIFrameContentjr() {
        var frameWindow = window.frames["fileFrame"];
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=JR_Result.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }
        function fnClearsubjectocde() {
//            fngetBatchCode($('#ddlbatch option:selected').text());
            if ($('#ddlbatch option:selected').val() != "0")
                $('#ddlclass').focus();
            else
                $('#ddlsemester').focus();
        }
    
    </script>
   <input type="hidden" id="Hiddenbatch" enableviewstate="true" />
      <input type="hidden" id="Hiddenclasss" enableviewstate="true" />
       <input type="hidden" id="Hidden1batchses" enableviewstate="true" />
       <input type="hidden" id="Hiddendivision" enableviewstate="true" />
<%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Documents >> Pre-Primary Result</span>--%>
    <%--<div class="header" style="padding-left:38%;background-color:#060613">
        <table style="font-size: 16px;">
        <tr>
            <td id="g81" style="">
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g82" style="">
            <a href="ResultPrimary28.aspx"><input type="radio" value="3" id="rbtcomputer"  class="inputRadio" 
                   name="menu" onclick="window.open('ResultPrimary28.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g83" style="">
            <a href="ResultSecondary28.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>
        </tr>
    </table>
    </div>--%>
    <div class="form">
     <table style="width: 100%;">
            <tr align="center">
                <br />
                <td align="center" class="header">
                   &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; Student Result
                </td>
            </tr>
        </table>
        <table class="data-table" width="90%" id="table1">
            <tr style="display:none;">
                <td class="Label" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="">
                </td>
                <td class="Label" align="right">
                  Semester&nbsp;&nbsp;  
                </td>
                <td colspan="" style="">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="display:none;">
              &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;display:none;">
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
  
            </tr>
            <tr style="display:none;">
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width:145px" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" disabled="disabled" />
                </td>

                <td class="Label" align="right">
                  Semester&nbsp;&nbsp;  
                </td>
                <td id="primary" style="">
                    <select class="form-control input-sm" id="ddlsemester4" name="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">       
                         <option value="3">First Unit</option>       
                        <option value="1">First Term</option>
                          <option value="4">Second Unit</option>
                        <option value="2">Second Term</option>
                        <%--<option value="6">Final Report</option>--%>
                    </select>
                </td>
                  <td id="preprimary" style="">
                    <select class="form-control input-sm" id="ddlsemester1" name="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">         
                        <option value="3">Ist Term</option>
                        <option value="1">2nd Term</option>
                        <option value="6">Final Report</option>
                    </select>
                </td>
                  <td id="secondary" style="">
                    <select class="form-control input-sm" id="ddlsemester2" name="ddlsemester"style="width: 150px;" onchange="fnClearsubjectocde();">         
                      <option value="3">First Unit Test</option>
                        <option value="1">First Semester</option>
                        <option value="4">Second Unit Test</option>
                        <option value="2">Second Semester</option>
                        <option value="4">First Preliminary</option>
                        <option value="2">Second Preliminary</option>
                        <option value="6">Final Report</option>
                    </select>
                </td>
                  <td id="jrcollege" style="">
                    <select class="form-control input-sm" id="ddlsemester3" name="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">         
                        <option value="3">Ist Term</option>
                        <option value="1">2nd Term</option>
                        <option value="6">Final Report</option>
                    </select>
                </td>


                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetbatchcodes();" />
                    <input class="button" style="display:none;" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button" id="btnclear" style="display:none;" value="Clear" type="button" onclick="ClearForm();" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td class="Label">
                    Sr
                </td>
                <td class="Label">
                    RN
                </td>
                <td class="Label">
                    Code
                </td>
                <td class="Label" align="center">
                    Name
                </td>
                <td class="Label" align="center">
                    STD
                </td>
                <td class="Label">
                    Subject
                </td>
                <td class="Label" id="tdCheckBox1">
                    UNM</td>
                <td class="Label" id="tdCheckBox2">
                    BHR
                </td>
                <td class="Label" id="tdCheckBox3">
                    SBM
                </td>
                <td class="Label" id="td1">
                    ATD
                </td>
                <td class="Label" id="tdCheckBox4">
                    PRAC
                </td>
                <td class="Label" id="tdCheckBox5">
                    WRT
                </td>
                <td class="Label" id="tdCheckBox6">
                    ORAL
                </td>
                <td class="Label">
                    Total
                </td>
                <td class="Label">
                    Grade
                </td>
            </tr>
        </table>

        <table id="Table2" class="data-table" style="width: 100%;">
            <tr>
                <td class="Label">
                    Sr.No
                </td>
                <td class="Label">
                    Roll No
                </td>
                <td class="Label">
                    Code
                </td>
                <td class="Label" align="center">
                    Name
                </td>
                <td class="Label" align="center">
                    STD
                </td>
                <td class="Label">
                    Subject
                </td>
                <td class="Label" id="td2">
                    DDO</td>
                <td class="Label" id="td3">
                    BHR
                </td>
                <td class="Label" id="td4">
                    SBM
                </td>
                <td class="Label" id="td5">
                    ATD
                </td>
                <td class="Label" id="td6">
                    PRAC
                </td>
                <td class="Label" id="td7">
                    WRT
                </td>
                <td class="Label" id="td8">
                    ORAL
                </td>
                <td class="Label">
                    Total
                </td>
                <td class="Label">
                    Grade
                </td>
            </tr>
        </table>

        <div id="final" style="display:none;">
          <div style="text-align:center;background-color:ButtonFace;font-size:medium"><strong>I-Term & II-Term</strong></div>
          <div>
           <table id="autocompleteTablefinal" class="data-table" style="width: 100%;">
             <tr>
                <td class="Label">
                    Sr.No
                </td>
                <td class="Label">
                    Roll No
                </td>
                <td class="Label">
                    Code
                </td>
                <td class="Label" align="center">
                    Name
                </td>
                <td class="Label" align="center">
                    STD
                </td>
                <td class="Label">
                    Subject
                </td>
                <td class="Label" id="td9">
                    DDO</td>
                <td class="Label" id="td10">
                    BHR
                </td>
                <td class="Label" id="td11">
                    SBM
                </td>
                <td class="Label" id="td12">
                    ATD
                </td>
                <td class="Label" id="td13">
                    PRAC
                </td>
                <td class="Label" id="td14">
                    WRT
                </td>
                <td class="Label" id="td15">
                    ORAL
                </td>
                <td class="Label">
                    Total
                </td>
                <td class="Label">
                    Grade
                </td>
            </tr>
           
           </table>
          </div>

        </div>

        <div  id="Div2" style="display:none;">
           <table id="autocompleteTablesec" class="data-table" style="width: 100%;">
            <tr>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Sr
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    RN
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Code
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Name
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    STD
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Subject
                </td>
                <td class="style1" id="td16" style="text-align:center;font-weight:bold;">
                    OW
                </td>
                <td class="style1" id="td17" style="text-align:center;font-weight:bold;">
                    PE
                </td>
                <td class="style1" id="td18" style="text-align:center;font-weight:bold;">
                    ACT
                </td>
                <td class="style1" id="td19" style="text-align:center;font-weight:bold;">
                    PRO
                </td>
                <td class="style1" id="td20" style="text-align:center;font-weight:bold;">
                    TOB
                </td>
                <td class="style1" id="td21" style="text-align:center;font-weight:bold;">
                    HCW
                </td>
                <td class="style1" id="td22" style="text-align:center;font-weight:bold;">
                    UT
                </td>
                <td class="style1" id="tdCheckBox7" style="text-align:center;font-weight:bold;">
                    OTH
                </td>
                <td class="style1" id="tdCheckBox8" style="text-align:center;font-weight:bold;">
                    THE
                </td>
                <td class="style1" id="tdCheckBox9" style="text-align:center;font-weight:bold;">
                    OP
                </td>
                <td class="style1" id="td23" style="text-align:center;font-weight:bold;">
                    PRA
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Total
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;">
                    Grade
                </td>
            </tr>
        </table>
         </div>

        <div  id="Div1" style="display:none;">
      
      <div style="text-align:center;background-color:ButtonFace;font-size:medium"><strong>Semester-I & Semester-II</strong></div>
        <div>
         <table id="autocompleteTablefinalsec" class="data-table" style="width: 100%;">
     
            <tr>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Sr
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    RN
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Code
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Name
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    STD
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Subject
                </td>
                <td class="Label" id="td24" style="text-align:center;font-weight:bold;">
                    OW
                </td>
                <td class="Label" id="td25" style="text-align:center;font-weight:bold;">
                    PE
                </td>
                <td class="Label" id="td26" style="text-align:center;font-weight:bold;">
                    ACT
                </td>
                <td class="Label" id="td27" style="text-align:center;font-weight:bold;">
                    PRO
                </td>
                <td class="Label" id="td28" style="text-align:center;font-weight:bold;">
                    TOB
                </td>
                <td class="Label" id="td29" style="text-align:center;font-weight:bold;">
                    HCW
                </td>
                <td class="Label" id="td30" style="text-align:center;font-weight:bold;">
                    UT
                </td>
                <td class="Label" id="td31" style="text-align:center;font-weight:bold;">
                    OTH
                </td>
                <td class="Label" id="td32" style="text-align:center;font-weight:bold;">
                    THE
                </td>
                <td class="Label" id="td33" style="text-align:center;font-weight:bold;">
                    OP
                </td>
                <td class="Label" id="td34" style="text-align:center;font-weight:bold;">
                    PRA
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Total
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Grade
                </td>
            </tr>
        </table>
        </div>
    </div>
        
        <div  id="Div3" style="display:none;">
        <table id="autocompleteTablejr" class="data-table" style="width: 100%;">
            <tr>
                <td align="center" style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 5%;">
                    Code
                </td>
                <td style="width: 40%;">
                    Student Name
                </td>
                <td style="width: 10%;">
                    Subject Code
                </td>
                <td style="width: 20%;">
                    Title
                </td>
                <td align="center" style="width: 5%;">
                    F.U
                </td>
                <td align="center" style="width: 5%;">
                    F.S.
                </td>
                <td align="center" style="width: 5%;">
                    S.U.
                </td>
                <td align="center" style="width: 5%;">
                    S.S.
                </td>
                <td>
                    PA
                </td>
            </tr>
        </table>
        </div>
    </div>

</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="MyNotice.aspx.cs" Inherits="ParentsLogin_MyNotice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>    
    <style type="text/css">
        .zoom
        {
            padding: 50px;
            transition: transform .2s;
            width: 200px;
            height: 200px;
            margin: 0 auto;
        }
    </style>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                debugger;
                getexistingnews();
                $(".zoom").click(function () {
                    if ($(this).css("transform") == 'none') {
                        $(this).css("transform", "scale(5.5)");
                    } else {
                        $(this).css("transform", "");
                    }
                });
                var currentZoom = 1;
                $(".zoom").click(function () {
                    currentZoom += 0.1;
                    $('body').css({
                        zoom: currentZoom,
                        '-moz-transform': 'scale(' + currentZoom + ')'
                    });
                });
            });
            function getexistingnews() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "MyNotice.aspx/getdetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg !== "") {
                            if (msg.d != "" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    addTableRow('#newsupdation', msg);                                    
                                    //$('#newsupdation').find("tr:gt(0)").remove();
                                    //$.each(msg.d, function (index, item) {                                
                                    //    $('#newsupdation').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td align='center'>" + (item.School).toUpperCase() + "</td><td align='center'><img src=" + item.Imagepath + " class='zoom'></td></tr>");
                                    //});
                                }
                                else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                    });
                                }
                            }
                        }
                        else {
                            jAlert('Record not found', 'Information Message');
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Describe', 'Error Message');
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
                            tds = "<tr class='odd' style=background-color:#E5E4E2;>";
                        else
                            tds = "<tr class='even' style=backgruond-color:#FFFFFF;>";
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:10%;' align='center'>";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:20%;' align='center'>";
                                    tds += msg.d[z].Subject;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:20%;' align='center'>";
                                    tds += msg.d[z].School;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    //<td align='center'>
                                    tds += "<td style='width:10%;' align='center' >";
                                    if (msg.d[z].Imagepath == "")                                        
                                        tds += "";
                                    else {
                                        tds += "<td style='width:10%;color: RED;' align='left' >";
                                        tds += "<img src=" + msg.d[z].Imagepath + " class='zoom'>";
                                    }
                                    //tds += msg.d[z].StudentCode;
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

        </script>    
    <form>
    <table style="width: 100%;">
        <br />
            <tr align="left">
                <td align="left" class="header">
                   &emsp;&emsp;Notice
                </td>
            </tr>
        </table>
        <table id="newsupdation"  align="center" class="table table-condensed table-bordered data-table" style="width: 90%;">
        <tr align="center" style=" color:Blue;">
            <td style="width: 1%; font-weight: bold;" align="center">
                Sr.No
            </td>
            <td style="width: 3%; font-weight: bold;" align="center">
                Date
            </td>
           
            <td style="width: 8%; font-weight: bold;" align="center">
                Subject
            </td>
            <td style="width: 20%; font-weight: bold;" align="center">
                Message
            </td> 
               <td style="width: 10%; font-weight: bold;" align="center">
                
            </td>          
        </tr>
    </table>
    </form> 
</asp:Content>


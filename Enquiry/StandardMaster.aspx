<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StandardMaster.aspx.cs" Inherits="Enquiry_StandardMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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
<%--===============================================================JavaScript==========================================================================--%>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#Autotable").hide();
        });

        function OnRadioClick(control) {
            $("#btnsubmit").attr("disabled", false);
            $("#txtstd")[0].value = "";
            $("#hiddenID")[0].value = "0";

            if (control.value == "1") {
                $("#Autotable").hide();
                $("#table2").show();
                $("#btnsubmit")[0].value = "SUBMIT";
            }
            else {
                $("#Autotable").show();
                $("#table2").hide();
                $("#btnsubmit")[0].value = "UPDATE";
                fnGetAllstd();
            }
        }

        function fninsert() {
            if ($("#txtstd")[0].value == "") {
                jAlert("Please Enter Standard", "Message", function (r) {
                });
                return false;
            }

            $.ajax({
                type: "POST",
                data: "{Standard:'" + $("#txtstd")[0].value + "',ID:'" + $("#hiddenID")[0].value + "',Radioval:'" + $("input[name='radiobutton']:checked").val() + "'}",
                url: "StandardMaster.aspx/Insertupdate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Standard saved successfully", "Message", function (r) {
                            $("#btnsubmit").attr("disabled", "disabled");
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Standard Already Exists", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "200") {
                        $("#btnsubmit").attr("disabled", "disabled");
                        jAlert("Standard Updated successfully", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-200") {
                        jAlert("Standard Could not be updated", "Message", function (r) {
                       
                        });
                    }
                    else {
                        jAlert("Error Occured,Please try again", "Message", function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Loading Error", "Message", function (r) {
                    });
                }
            });


        }


        function fnGetAllstd() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StandardMaster.aspx/Getstandard",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "[]") {
                        jAlert("Record Not Found", "Message", function (r) {
                        });
                    }
                    else {
                        $("#Autotable").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {
                            $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style='text-align:left;'>" + (index + 1) + "</td><td style='text-align:left;'>" + obj.standard_name + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Edit(this)' id='" + obj.std_code + "_" + obj.standard_name + "'  class='btn btn-primary'>EDIT</a></td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Delete(this)' id='" + obj.std_code + "' class='btn btn-primary'>DELETE</a></td></tr>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }


        function Edit(control) {
            debugger;
            var string = control.id.split('_');
            $("#Autotable").hide();
            $("#table2").show();
            $("#hiddenID")[0].value = string[0];
            $("#txtstd")[0].value = string[1];
        }
        function Delete(control) {
            debugger;
            var ID = control.id;
            jConfirm('Are You Sure Want to Delete', 'Warning Message', function (r) {
                if (r == true) {
                    $.ajax({
                        type: "POST",
                        data: "{Id: '" + ID + "'}",
                        url: "StandardMaster.aspx/GetDelete",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            jAlert('Record Delete Successfully', 'Warning Message', function (r) {
                                window.location.reload();
                            });
                        }
                    });
                }
            });
        }
     </script>
<%--===============================================================HTML==========================================================================--%>

    <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
    <input type="hidden" value="Library" class="pageHead" />
    <div class="RightColumn">
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Enquiry >> Standard Master </span>
        <table class="data-table" id="table1" style=" font-family:Book Antiqua;">
            <tr>
                <td align="center" class="pageheader" colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;"><span style=" font-family:Book Antiqua;">ADDITION</span></span>&nbsp;
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;"><span style=" font-family:Book Antiqua;">UPDATION</span></span>&nbsp;
                </td>
            </tr>
        </table>



        <table class="data-table" id="table2" style=" font-family:Book Antiqua;">
            <tr>
                <td align="right" id="RAck" style="width: 40%;">
                   Standard :&nbsp;&nbsp
                </td>
                <td align="left">
                    <input type="text" id="txtstd" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 40%" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                    <input type="button" id="btnClear" class="btn btn-info" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>


        <table class="data-table" id="Autotable">
        <thead>
        <tr style="text-align:center; Color:Blue; font-family:Book Antiqua;">
        <td>Sr No</td>
        <td>Standard</td>
        <td>UPDATE</td>
        <td>Delete</td>
         
        </tr>
        </thead>
        <tbody align="center">
        </tbody>
        </table>

    </div>


</asp:Content>


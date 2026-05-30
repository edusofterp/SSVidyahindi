<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="HandicapMaster.aspx.cs" Inherits="Master_HandicapMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(function () {

            $("#txthandicap").focus();
        });

        function radioClick(control) {
            if (control.value == "1") {
                $("#table1").show();
                $("#table2").hide();
                $('#btnSubmit').html("Submit");
                $("#txthandicap")[0].value = "";
                $("#txthandicap").focus();
            }
            else {
                $("#table1").hide();
                getExistingDetails("0");
                $("#table2").show();
            }
        }

        function fnInsert() {
            debugger;
            if ($("#txthandicap")[0].value == "" || $("#txthandicap")[0].value == "null" || $("#txthandicap")[0].value == "undefined") {
                jAlert("Please Add Content To Insert Data", "Information Message", function (i) {
                    $("#txthandicap")[0].value = "";
                    $("#txthandicap").focus();
                    return false;
                });
            }
            $('#btnsubmit').prop('disabled', 'disabled');
            var ListItem = [
                   $("#txthandicap")[0].value,
                   $('input[name=radio]:checked').val(),
                   $("#hiddenhandicapid")[0].value
                    ];
            debugger;
            var jsonText = JSON.stringify({ ilist: ListItem });

            $.ajax({
                type: "POST",
                url: "HandicapMaster.aspx/InserUpdate",
                data: jsonText,
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    if (data.d = "10") {
                        jAlert("Record Inserted Successfully", "Information Message", function (r) {
                            $("#txthandicap")[0].value = "";
                            $("#txthandicap").focus();
                        });
                    }
                    else if (data.d == "-10") {
                        jAlert("Record Already Exists", "Information Message");
                    }
                    else if (data.d == "20") {
                        jAlert("Record UPdated  Successfully", "Information Message");
                    }
                    else if (data.d == "-20") {
                        jAlert("Record Not Updated ", "Information Message");
                        $("#rbtaddition").attr("checked", "checked");
                        $("#txthandicap")[0].value = "";
                        $("#txthandicap").focus();
                    }
                },
                error: function (r) {
                    jAlert("Error Description", "Information Message", r);
                }
            });

        }

        function getExistingDetails(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id:'" + Id + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                url: "HandicapMaster.aspx/GetExistingDetails",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (Id == "0") {
                            $("#table2 tr:not(:first)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#table2').append("<tr><td style='width:10%'>" + parseInt(index + 1) + "</td><td style='width:80%'>" + item.HelperName + "</td><td style='width:20%'><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=getExistingDetails(" + item.ID + ")>UPDATE</button></td></tr>");
                            });
                        }

                        else {
                            $('#table1').show();
                            $('#table2').hide();
                            $('#btnSubmit').html("Update");
                            $('#txthandicap')[0].value = msg.d[0].HelperName;
                            $('#hiddenhandicapid')[0].value = msg.d[0].ID;
                        }
                    }
                },
                error: function (r) {

                }

            });
        }
              
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Masters  >> Handicap Type Details </span>
    <div class="header" style="font-family:Book Antiqua">
    
        <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition" checked="checked" onclick="radioClick(this)" />&nbsp;ADDITION</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" onclick="radioClick(this)" />&nbsp;UPDATION</label>
    </div>
    <div>
        <input type="hidden" id="hiddenhandicapid" value="0" />
        <table class=" data-table " id="table1" align="center" style="width:90%; font-family:Book Antiqua">
            <tr>
                <td class="col-lg-2" style="height: 53px; width:30%;" align="right">
                    <label for="txthandicap"  >
                        Handicap Type</label>
                </td>
                <td class="col-lg-2" style="height: 53px;  width:70%;">
                    <input style="width:70%;" type="text" class="form-control" id="txthandicap" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" />
                </td>
            </tr>
            <tr>
                 &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<td colspan="2" align="center">
                    <button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
                        submit</button>
                    <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="$('#rbtaddition').click();">
                        clear</button>
                    <button type="button" id="btnexit" class="btn btn-primary text-capitalize" onclick="window.href=~/Home/HomPg.aspx">
                        exit</button>
                </td>
            </tr>
        </table>
        <table class="table table-bordered text-capitalize" id="table2" align="center" style="width: 70%;font-family:Book Antiqua;
            display: none; ">
            <tr>
                <td class="col-lg-1" style=" color:Blue; font-weight:bold;">
                  <b>SR.</b>  
                </td>
                <td class="col-lg-2" style=" color:Blue; font-weight:bold;">
                   <b> HANDICAP TYPE</b>
                </td>
                <td class="col-lg-2" style=" color:Blue; font-weight:bold;">
                   <b>UPDATE</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

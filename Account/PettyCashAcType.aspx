<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PettyCashAcType.aspx.cs" Inherits="Account_PettyCashAcType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(function () {


            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });


            $("#txtPettyCash").focus();


            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


        });


//        var Access = '<%= Session["Access"] %>';
//        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")





        function radioClick(control) {
            if (control.value == "1") {
                $("#table1").show();
                $("#table2").hide();
                $('#btnSubmit').html("Submit");
                $("#txtPettyCash")[0].value = "";
                $("#txtPettyCash").focus();
                $('#btnSubmit').prop('disabled', false);
            }
            else {
                $("#table1").hide();
                DisplayAccountInformation("0");
                $("#table2").show();
            }
        }

        function fnInsert() {
            debugger;
            if ($("#txtPettyCash")[0].value == "" || $("#txtPettyCash")[0].value == "null" || $("#txtPettyCash")[0].value == "undefined") {
                jAlert("Please Add Content To Insert Data", "Information Message", function (i) {
                    $("#txtPettyCash")[0].value = "";
                    $("#txtPettyCash").focus();
                    return false;
                });
            }
            $('#btnsubmit').prop('disabled', 'disabled');
            var ListItem = [
                   $("#txtPettyCash")[0].value,//0
                   $('input[name=radio]:checked').val(), //1
                    $("#txtAmount")[0].value, //2
                   $("#hiddenhandicapid")[0].value,//3
                  $("#txtdate")[0].value//4

                    ];
            debugger;
            var jsonText = JSON.stringify({ ilist: ListItem });

            $.ajax({
                type: "POST",
                url: "PettyCashAcType.aspx/NewPettyCashEntry",
                data: jsonText,
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    debugger;
                    if (data.d == "100") {
                        jAlert("Record Inserted Successfully", "Information Message", function (r) {
                            $("#txtPettyCash")[0].value = "";
                            $("#txtAmount")[0].value = "";
                            $("#txtdate")[0].value = "";
                            $("#txtPettyCash").focus();
                        });
                    }
                    else if (data.d == "-10") {
                        jAlert("Record Already Exists", "Information Message");
                    }
                    else if (data.d == "110") {
                        jAlert("Record Updated  Successfully", "Information Message", function (r) {
   
                        $('#btnSubmit').prop('disabled', 'disabled');
                        $("#txtPettyCash")[0].value = "";
                        $("#txtAmount")[0].value = "";
                        $("#txtdate")[0].value = "";
                        window.location.reload();
                    });

                    }
                    else if (data.d == "-20") {
                        jAlert("Record Not Updated ", "Information Message");
                        $("#rbtaddition").attr("checked", "checked");
                        $("#txtPettyCash")[0].value = "";
                        $("#txtAmount")[0].value = "";
                        $("#txtPettyCash").focus();
                    }
                },
                error: function (r) {
                    jAlert("Error Description", "Information Message", r);
                }
            });

        }




        function DisplayAccountInformation1(Id) {
            debugger;
            jConfirm('Edit Type?', 'Confirm Action', function (r) {
                if (r) {
                    DisplayAccountInformation(Id);
                }
                else if (dtadmission == "2") {
                    jConfirm('you can not Edit Type?', 'Confirm Action', function (r) {
                        
                    });
                }
            });
        }

        function DisplayAccountInformation(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID:'" + ID + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                url: "PettyCashAcType.aspx/DisplayAccountInformation",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;


                        if (ID == "0") {
                            $("#table2 tr:not(:first)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#table2').append("<tr><td style='font-weight:bold;'>" + parseInt(index + 1) + "</td><td style='font-weight:bold; text-transform: capitalize;'>" + item.Name + "</td><td style='font-weight:bold; text-transform: capitalize; text-align:right;'>" + item.FatherName + "</td><td><button class='btn btn-info text-capitalize'  type='button' id='#btn" + item.ID + "' onclick=DisplayAccountInformation1(" + item.ID + ")>update</button></td><td><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=fndeletebatch1(" + item.ID + ")>Delete</button></td></tr>");
                            });
                        }
                        else if (msg.d[0].ID == "566") {
                            jAlert("you can not Edit", "Information Message");
                        }

                        else {
                            $('#table1').show();
                            $('#table2').hide();
                            $('#btnSubmit').html("Update");
                            $('#txtPettyCash')[0].value = msg.d[0].Name;
                            $('#txtAmount')[0].value = msg.d[0].FatherName;
                            $('#txtdate')[0].value = msg.d[0].BirthDate;
                            $('#hiddenhandicapid')[0].value = msg.d[0].ID;
                        }
                    }
                },
                error: function (r) {

                }

            });
        }

        function fndeletebatch1(Id) {
            debugger;
            jConfirm('You Want To Delete This Type?', 'Confirm Action', function (r) {
                if (r) {
                    fndeletebatch(Id);
                }
            });
        }
        function fndeletebatch(Id) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "PettyCashAcType.aspx/Deletebatch",
                   data: "{Id:'" + Id + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {

                       jAlert('Type deleted successfully', 'Record deleted', function (r) {
                           window.location.reload();
                       });
                         if (msg.d[0].ID == "66") {
                             jAlert("you can't deleted", "Information Message");
                        }
                   },
                   error: function (msg) {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }
                  
    </script>
        <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Account >> Account Holder </span>

    <div class="header">
        <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition" checked="checked" onclick="radioClick(this)" />&nbsp;ADDITION</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" onclick="radioClick(this)" />&nbsp;UPDATION</label>
    </div>
    <div>
        <input type="hidden" id="hiddenhandicapid" value="0" />
        <table class="table table-bordered" id="table1" align="center" style="width: 100%;
            margin: 0px;">

                    <tr>
           <td td class="col-lg-2" style="height: 53px; width:9%">

            &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; <label for="txtPettyCash"  align="center">
                     Opening Date</label>
            </td>
            <td class="col-lg-2" style="height: 53px">
                <input type="text" class="form-control" style="width: 150px;" id="txtdate" />
            </td>
        </tr>
            <tr>
                <td class="col-lg-2" style="height: 53px; width:9%">
                   &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; <label for="txtPettyCash"  align="center">
                    Account Holder Name</label>
                </td>
                <td class="col-lg-2" style="height: 53px">
                    <input type="text" class="form-control" id="txtPettyCash" style="width: 40%;" />
                </td>
            </tr>
              <tr>
                <td class="col-lg-2" style="height: 53px; width:9%">
                    &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; <label for="txtPettyCash"  align="center">
                    Cash In Hand</label>
                </td>
                <td class="col-lg-2" style="height: 53px">
                    <input type="text" class="form-control" id="txtAmount" style="width: 30%;" />
                </td>
            </tr>




            <tr>
                 &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<td colspan="2" align="center">
                     &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
                        submit</button>
                    <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="$('#rbtaddition').click();">
                        clear</button>
                    <button type="button" id="btnexit" class="btn btn-primary text-capitalize" onclick="window.href=~/Home/HomPg.aspx">
                        exit</button>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table2" align="center" style="width: 70%;
            display: none; ">
            <tr>
                <td class="col-lg-1" style=" color:blue; font-weight:bold; width:1%;">
                    SR.
                </td>
                <td class="col-lg-2" style=" color:blue; font-weight:bold;">
                    TYPE
                </td>

               <td class="col-lg-2" style=" color:blue; font-weight:bold; text-align:center; width:4%; text-align:center;">
                    AMOUNT
                </td>
                <td class="col-lg-1" style=" color:blue; font-weight:bold;width:3%;">
                   UPDATE
                </td>
                 <td class="col-lg-1" style=" color:blue; font-weight:bold;width:3%;">
                   DELETE
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

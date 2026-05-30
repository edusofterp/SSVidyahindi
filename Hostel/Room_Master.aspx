<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Room_Master.aspx.cs" Inherits="HOSTEL_Room_Master" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
 <%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>
 <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../Menus/HostelMenu.aspx");
//            $('#subHead').text('ROOM MASTER');


            $('#btnUpdate').hide();


            $('#txtDate')[0].value = fngetDate();

            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#radioAddition").attr("checked", true);
            $("#txtVendorName").focus();

            if ($("#radioAddition").is(":checked")) {
                $("#tableAddition").show();
                $("#tableUpdation").hide();

                $("#btnSubmit").show();
                $("#btnUpdate").hide();

                $("#txtVendorName").focus();
            }

            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    $("#txtVendorName").focus();
                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();

                    DisplayRoomInformation();
                }
                else {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#txtRoomNo").val() == "") {
                    jAlert('Enter Room Number', 'Information Message', function (r) {
                        $("#txtRoomNo").focus();
                    });
                    return;
                }
                else if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date', 'Information Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtMaximumStudent").val() == "") {
                    jAlert('Enter Maximum Student', 'Information Message', function (r) {
                        $("#txtMaximumStudent").focus();
                    });
                    return;
                }
                else if ($("#txtboysfees").val() == "") {
                    jAlert('Enter Fees', 'Information Message', function (r) {
                        $("#txtboysfees").focus();
                    });
                    return;
                }
                else if ($("#txtgirlsfees").val() == "") {
                    jAlert('Enter Duration Of Month', 'Information Message', function (r) {
                        $("#txtgirlsfees").focus();
                    });
                    return;
                }
                else if ($("#txtSecurityDeposite").val() == "") {
                    jAlert('Enter Security Deposite', 'Information Message', function (r) {
                        $("#txtSecurityDeposite").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Room_Master.aspx/InsertData",
                        //                        data: "{RoomNo: '" + $("#txtRoomNo").val() + "',Date: '" + $("#txtDate").val() + "',MaxStd: '" + $("#txtMaximumStudent").val() + "',Fees: '" + $("#txtboysfees").val() + "',Duration: '" + $("#txtgirlsfees").val() + "',SecurityDeposite: '" + $("#txtSecurityDeposite").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        data: "{RoomNo: '" + $("#txtRoomNo").val() + "',Date: '" + $("#txtDate").val() + "',MaxStd: '" + $("#txtMaximumStudent").val() + "',BoysFees: '" + $("#txtboysfees").val() + "',GirlsFees: '" + $("#txtgirlsfees").val() + "',SecurityDeposite: '" + $("#txtSecurityDeposite").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',TotalGirl:'" + $('#txtTotalGirl').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d == -2) {
                                jAlert('Room No. Already Exists.', 'Information Message', function (r) {
                                    $("#txtRoomNo").focus();
                                });
                                return;
                            }
                           
                             else  if (msg.d != "" && msg.d >= 1) {

                                    jAlert('Details Inserted', 'Information Message', function (r) {
                                        $("#txtRoomNo").focus();
                                        $("#btnSubmit").attr("disabled", true);
                                        window.location = '../HOSTEL/Room_Master.aspx';
                                    });
                                    return;

                                }
                                else {
                                    jAlert(' Details Not Inserted', 'Information Message', function (r) {
                                        $("#txtRoomNo").focus();
                                        $("#btnSubmit").attr("disabled", false);
                                        btnClear();
                                    });
                                    return;
                                }
                            
                        },
                        error: function (msg) {
                            jAlert('Error unable to add product type', 'Information Message', function (r) {
                                $("#txtRoomNo").focus();
                            });
                            return;
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                if ($("#txtRoomNo").val() == "") {
                    jAlert('Enter Room Number', 'Information Message', function (r) {
                        $("#txtRoomNo").focus();
                    });
                    return;
                }
                else if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date', 'Information Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtMaximumStudent").val() == "") {
                    jAlert('Enter Maximum Student', 'Information Message', function (r) {
                        $("#txtMaximumStudent").focus();
                    });
                    return;
                }
                else if ($("#txtboysfees").val() == "") {
                    jAlert('Enter Fees', 'Information Message', function (r) {
                        $("#txtboysfees").focus();
                    });
                    return;
                }
                else if ($("#txtgirlsfees").val() == "") {
                    jAlert('Enter Duration Of Month', 'Information Message', function (r) {
                        $("#txtgirlsfees").focus();
                    });
                    return;
                }
                else if ($("#txtSecurityDeposite").val() == "") {
                    jAlert('Enter Security Deposite', 'Information Message', function (r) {
                        $("#txtSecurityDeposite").focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Room_Master.aspx/UpdateRoomInfo",
                        data: "{RoomNo: '" + $("#txtRoomNo").val() + "',Date: '" + $("#txtDate").val() + "',MaxStd: '" + $("#txtMaximumStudent").val() + "',BoysFees: '" + $("#txtboysfees").val() + "',GirlsFees: '" + $("#txtgirlsfees").val() + "',SecurityDeposite: '" + $("#txtSecurityDeposite").val() + "',Total:'" + $('#txtTotal').val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',ID:'" + $('#txtID').val() + "',TotalGirl:'" + $('#txtTotalGirl').val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                debugger;
                                jAlert('Room Details Not Updated', 'Information Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert('Room Details Updated', 'Information Message', function (r) {
                                    window.location = '../HOSTEL/Room_Master.aspx';
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Room Details not updated', 'Information Message', function (r) {

                            });
                        }
                    });
                }
            });
        });

        function OnBlurCalculation(amt) {
            debugger;
            if ($('#txtSecurityDeposite')[0].value == "" || $('#txtSecurityDeposite')[0].value == "0" || $('#txtSecurityDeposite')[0].value == "0.00") {
                // $('#txtQuantity').value= "0.00";
                $('#txtTotal')[0].value = "0.00";
            }
            else {
                debugger;
                $('#txtTotal')[0].value = parseFloat($('#txtboysfees')[0].value)+ parseFloat($('#txtSecurityDeposite')[0].value);
                $('#txtTotalGirl')[0].value = parseFloat($('#txtgirlsfees')[0].value) + parseFloat($('#txtSecurityDeposite')[0].value);
            }
        }



        function DisplayRoomInformation() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Room_Master.aspx/DisplayRoomInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        //                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.RoomNo + "</td><td>" + obj.MaximumStudent + "</td><td>" + obj.Fees + "</td><td>" + obj.Duration + "</td><td>" + obj.SecurityDeposite + "</td><td>" + obj.Total + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditRoomInfo('" + obj.ID + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.RoomNo + "</td><td>" + obj.MaximumStudent + "</td><td>" + obj.BoysFees + "</td><td>" + obj.GirlsFees + "</td><td>" + obj.SecurityDeposite + "</td><td>" + obj.Total + "</td><td>" + obj.TotalGirlFee + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditRoomInfo('" + obj.ID + "')>Edit</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function EditRoomInfo(ID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditRoomInfo2(ID);
                }
            });
        }
        function EditRoomInfo2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            // $("#btnSubmit").val('Update');
            EditRoomInfo3(ID);
        }

        function EditRoomInfo3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "Room_Master.aspx/EditRoomInfo3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtID").val(JSON.parse(msg.d)[0].ID);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtRoomNo").val(JSON.parse(msg.d)[0].RoomNo);
                    $("#txtMaximumStudent").val(JSON.parse(msg.d)[0].MaximumStudent);
                    $("#txtboysfees").val(JSON.parse(msg.d)[0].BoysFees);
                    $("#txtgirlsfees").val(JSON.parse(msg.d)[0].GirlsFees);
                    $("#txtSecurityDeposite").val(JSON.parse(msg.d)[0].SecurityDeposite);
                    $("#txtTotal").val(JSON.parse(msg.d)[0].Total);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


    </script>

      <input type="hidden" value="HOSTEL" class="pageHead"  />
      <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Room Master </span>

        <div class="header"style="padding-left:0px;color:White;font-family:Book Antiqua;">
        <center>
        <table id="table1">
            <tr>
                <td colspan="4">
                    <input type="radio" value="1" id="radioAddition" checked="checked" class="inputRadio"
                        name="Chknewupdate" />
                    <label for="radioAddition">
                        CREATE</label>
                    <input type="radio" value="2" id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                    <label for="radioUpdation">
                        UPDATE</label>
                </td>
            </tr>
        </table>
        </center>
        
        </div>

    <table style="width: 90%; font-family:Book Antiqua;" class="data-table" id="tableAddition" align="center"
        border="0">
        
         <tr>
            <td  style="vertical-align: middle; text-align: right; width: 18px;">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right; width:18px;">
              <input type="text" class="form-control input-sm" id="txtDate"/>
              </td>

 <%--          <td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 18px;" >
                ID:  
            </td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right; width: 18px;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
            </td>--%>
            <td></td>
            <td></td>
           </tr>

        <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
               Room  No :
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtRoomNo" style="width: 15%; text-align:left;
                    text-transform: uppercase;" />
            </td>
           <td style="vertical-align: middle; text-align: right; width: 15%;">
              Maximum  Student :
            </td>
            <td style="width:35%">
                <input type="text" class="form-control input-sm" id="txtMaximumStudent" style="width: 250px; text-align:left;
                    text-transform: uppercase;" />
            </td>
        </tr>

         <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
            <%-- Fees :--%>
            For Boys Fees :
            </td>
            <td>
               <%-- <input type="text" class="form-control input-sm" id="txtFees" style="width: 250px; text-align:left;
                    text-transform: uppercase;" />--%>
                     <input type="text" class="form-control input-sm" id="txtboysfees" value="0.00" style="width: 250px; text-align:left; text-transform: uppercase;" />
            </td>

             <td style="vertical-align: middle; text-align: right; width: 35%;">
             <%-- Duration(Month):--%>
             For Girls Fees
            </td>
            <td>
                <%--<input type="text" class="form-control input-sm" id="txtDurationMonth" style="width: 250px; text-align:left;
                    text-transform: uppercase;" />--%>
                <input type="text" class="form-control input-sm" id="txtgirlsfees" value="0.00" style="width: 250px; text-align:left;text-transform: uppercase;" />

            </td>

            </tr>
            <tr>
              <td style="vertical-align: middle; text-align: right; width: 35%;">
              Security  Deposite:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtSecurityDeposite" style="width: 250px; text-align:left;" value="0.00" onblur="OnBlurCalculation(this);" />
              </td>

               
           </tr>
           <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
              Total Boys:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtTotal" style="width: 250px; text-align:left;" value="0.00" readonly="readonly" />
              </td>
               <td style="vertical-align: middle; text-align: right; width: 35%;">
              Total Girls:
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtTotalGirl" style="width: 250px; text-align:left;" value="0.00" readonly="readonly" />
              </td>
           </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-secondary btn-sm" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    <table style="width: 90%; font-family:Book Antiqua;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                    Sr.No
                </td>
                <td>
                  Room No.
                </td>
                <td>
                  Max Student
                </td>
                <td>
                  Boys Fees
                </td>
                <td>
                  Girls Fees
                </td>
               <%-- <td>
                   Duration
                </td>--%>
                 <td>
                   Security Deposite
                </td>
                <td>
                Total for Boy 
                </td>
                  <td>
                Total for Girl 
                </td>
                <td>
               UPDATE
                </td>
                <%--<td>
                DELETE
                </td>--%>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

</asp:Content>


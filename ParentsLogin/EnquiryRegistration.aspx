<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="EnquiryRegistration.aspx.cs" Inherits="ParentsLogin_EnquiryRegistration" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#tableUpdation').hide();
            fndestination();

            $("#txtdate")[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });


            $("#txtbirthdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstudentname").focus();

            $('#ddlclass').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });


            $('#txtdestination').change(function () {
                debugger;
                getformnumber();
            });
            function getformnumber() {
                debugger;
                $.ajax({
                    type: "post",
                    url: "enquiryregistration.aspx/getformfee",
                    data: "{batch:'" + $('#txtdestination option:selected').text() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            $('#txtformfee')[0].value = msg.d[0].AccountId;
                        }
                        else {
//                            jAlert('Create Form Fee Master', 'Information Message', function () {
//                            });
                        }

                    },
                    error: function () {
                    }

                });
            }



            $('#txtbirthdate').change(function (e) {
                e.preventDefault();
                if ($('#txtbirthdate')[0].value == "") {
                }
                else {
                    var myarray = $('#txtbirthdate')[0].value.split('/');
                    var y = myarray[2];
                    var m = myarray[1];
                    var d = myarray[0];
                    var now = new Date();
                    var nowYear = now.getFullYear();
                    var age = nowYear - y;
                    $("#txtage")[0].value = age;
                    //                $('#txtage')[0].innerHTML = age;
                }
            });

            fngetStandardcode();
        });


    function OnRadioClick(radio) {
        debugger;
        $('#HiddenCode')[0].value = "";
        if (radio.value == "2") {
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#tbladdition').hide();
            $('#tableUpdation').show();
            $('#btnsubmit')[0].value = "Update";
            fnGetExistingdetails("0");
        }
        else 
        {
            $('#btnsubmit')[0].value = "Submit";
            $('#rbtnew').attr('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('#tbladdition').show();
            $('#tableUpdation').hide();
        }
     }

     

     function fngetStandardcode() {
         debugger;
        $.ajax({
            type: "post",
            url: "EnquiryRegistration.aspx/getstandard",
            data: jsonText,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
             if(msg.d !="")
               {
                jAlert('Get Standard','information message',function (r) {
                   $('#ddlclass').focus();
                 });
                 return;
                 }
                 },
               
              
               error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
               
                    });
                    return;

               

            }

        });
    }


    function fnupdate() {
        debugger;
          
        if ($("#txtdate")[0].value == "") {
            jAlert('Enter Date', 'Information Message', function (r) {
                $("txtdate").focus();
            });
            return;
        }
        if ($("#txtstudentname")[0].value == "") {
            jAlert('Enter Name', 'Information Message', function (r) {
                $("#txtstudentname").focus();
            });
            return;
        }


        if ($('#txtdestination option:selected').val() == "" || $('#txtdestination option:selected').val() == "0") {
            jAlert('Please select class.', 'Information Message', function (r) {
                $('#txtdestination').focus();
            });
            return;
        }

        if ($('#txtbirthdate').val() == "") {
            jAlert('Enter Date of Birth ', 'Information Message', function (r) {
                $('#txtbirthdate').focus();
            });
            return;
        }

//        if ($('#txtschool').val() == "") {
//            jAlert('Enter School Name', 'Error Meaasge', function (r) {
//                $('$txtschool').focus();
//            });
//            return;
//        }
        if ($('#txtage').val() == "") {
            jAlert('Enter Age ', 'Information Message', function (r) {
                $('#txtage').focus();
            });
            return;
        }
        if ($('#txtparent').val() == "") {

            jAlert('Enter Parent Name', 'Information Message', function (r) {
                $('#txtparent').focus();
            });
            return;
        }

        if ($('#txtstudentMobileNumber')[0].value == "") {
            jAlert('Enter Contact Number', 'Information Message', function (r) {
                $('#txtstudentMobileNumber').focus();
            });
            return;
        }

//        if ($('#txtaddress').val() == "") {
//            jAlert('Enter Address', 'Error Message', function (r) {
//                $('#txtaddress').focus();
//            });
//            return;
//        }

//        if ($('#txtcomment').val() == "") {
//            jAlert('Enter Comment', 'Error Message', function (r) {
//                $('#txtcomment').focus();
//            });
//            return;
//        }
        var confirm = "";
        if ($('input[name=confirm]:checked').val() == "on") {
            confirm = "1";
        }
        else {
            confirm = "0";
        }
        var ListDetails =
           [
            $('#txtdate')[0].value,  //0
            $('#txtstudentname')[0].value, //1
            $('input[name=Chkcashcheque]:checked').val(), //2 
//            $('#txtdestination')[0].value, //3
            $('#txtdestination option:selected').text(),
            $('#txtbirthdate')[0].value, //4
            $('#txtschool')[0].value, //5
            $('#txtage')[0].value, //6
            $('#txtparent')[0].value,  //7
            $('#txtstudentMobileNumber')[0].value,  //8
            $('#txtaddress')[0].value, //9
            $('#txtcomment')[0].value, //10
             confirm,
            $('input[name=rbtnew]:checked').val(), //12   
            $('#txtenquiry')[0].value
           
            ];

        var jsonText = JSON.stringify({ ilist: ListDetails });
        $.ajax({
            type: "POST",
            url: "EnquiryRegistration.aspx/InsertEnquiryData",
            data: jsonText,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "") {
                    if (msg.d != "error") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                jAlert('Enquiry Details Updated', 'Information Message', function (r) {
                                    window.location.reload();
                                    $('#btnsubmit').attr('disabled', true);

                                });
                                return;
                            }

                            else {
                                jAlert('Enquiry Details Not Updated', 'Information Message', function (r) {
                                    window.location.reload();
                                });
                                return;
                            }

                        }
                        else {

                            jAlert('Error occured, please Enter Valid', 'Error Message', function (r) {
                                $('#txtapplicant').focus();
                            });
                            return;
                        }

                    }

                }
                else {

                    jAlert('Error occured while inserting  fees  details', 'Error Message', function (r) {
                    });
                    return;
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    //                            $("#txtRoomNo").focus();
                });
                return;

            }
        });

    }

    function Update(Enqid) {
        debugger;
        $.ajax({
            type: "POST",
            url: "EnquiryRegistration.aspx/GetExistingExpencesDetailsUpdate",
            data: "{Enq_Id:'" + Enqid + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "" || msg.d != null) {
                    if (msg.d.length > 0) {
                        $('#tbladdition').show();
                        $('#autocompleteTable').hide();
                        $('#tableUpdation').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                }
                else
                    jAlert('Record not found', 'Information Message', function (r) {
                        $('#txtstudentname').focus();
                    });
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtstudentname').focus(); });
            }
        });
    }

    function AssignvalueTextBoxes(item) {
        debugger;
        $('#txtenquiry')[0].value = item.Enqid;
        $('#txtdate')[0].value = item.EnqDate;
        //  $('#txtreference')[0].value = item.Fax;
       
        
        $('#txtstudentname')[0].value = item.EnyStuName;
        if (item.StuGender == "1") {
            $('#rbtboy').prop('checked', 'checked');
        }
        else {
            $('#rbtgirl').prop('checked', 'checked');
        }
      // $('#input[name=Chkcashcheque]:checked').val() = item.StuGender;
        // $('#txtdestination') = item.StuStand;
       // $('#txtdestination')[0].value = item.StuStand;
        // $('#txtdestination').val(item.Stdand);
        $('#txtdestination').empty();
        $('#txtdestination').append("<option value='" + item.Stdand + "'>" + item.Stdand + "</option>");
        $('#txtbirthdate')[0].value = item.StuDob;
        $('#txtschool')[0].value = item.StuSchool;
        $('#txtage')[0].value = item.StuAge;
        $('#txtparent')[0].value = item.ParentName;
        $('#txtstudentMobileNumber')[0].value = item.ContactNo;
        $('#txtaddress')[0].value = item.StuAddress;
        $('#txtcomment')[0].value = item.StuComment;
       // $('#txtformnumber')[0].value = item.FormNumber;
        $('#txtreference')[0].value = item.FormNumber;
//        if (item.StuAddmissionConfirm == "1") {
//          //  $('input[name=confirm]:checked') == true;
//            $('#txtadmissionconfirm').prop('checked', 'checked');
//            
//        }
//        else {
//            $('#txtadmissionconfirm').prop('checked', null);
//        }
       
    }

    function fnGetExistingdetails(Enqid) {
        debugger;
        $.ajax
		({
		    type: "POST",
		    data: "{ID: '" + Enqid + "'}",
		    url: "EnquiryRegistration.aspx/DisplayFeesRegistration",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            if (msg.d.length!=null) {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').show();
		                addTableRow('#tableUpdation', msg);
		                $('#tableUpdation').show();
		            }
		            else {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').hide();
		                AssignvalueTextBoxes(msg.d[0]);
		            }
		        }
		        else {
		            jAlert('Record not found', 'Information Message', function (r) { });
		        }
		    },
		    error: function () {
		        jAlert('Loading Error', 'Error Message', function (r) { });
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
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].Enqid;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].EnqDate;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].EnyStuName.toUpperCase();
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].Access.toUpperCase();
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Stdand.toUpperCase();
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].StuDob;
                            tds += "</td>";
                            break;
                       case 7:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].StuSchool.toUpperCase();
                            tds += "</td>";
                            break;
                       case 8:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].StuAge;
                            tds += "</td>";
                            break;
                       case 9:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ParentName.toUpperCase();
                            tds += "</td>";
                            break;
                       case 10:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;
                       case 11:
                            tds += "<td style='width:30%;' align='left'>";
                            tds += msg.d[z].StuAddress.toUpperCase();
                            tds += "</td>";
                            break;
                       case 12:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].StuComment.toUpperCase();
                            tds += "</td>";
                            break;

                       case 13:
                           tds += "<td style='width:15%;display:none' align='left'>";
                            tds += msg.d[z].Confirm.toUpperCase();
                            tds += "</td>";
                            break;

                        case 14:
                            tds += "<td style='width:5%; 'align='center' >";
                            var Access = '<%= Session["Access"] %>';
                            tds += "<a href='#' onclick='Update(" + msg.d[z].Enqid + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            tds += "</td>";
                            break;
//                            tds += "<td style='width:5%;'align='center' >";
//                            var Access = '<%= Session["Access"] %>';
//                            var username = '<%= Session["UserName"] %>'

//                            if ($('input[name=Chknewupdate]:checked').val() == "2") {
//                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

//                                    tds += "<a href='#' onclick='Update(" + msg.d[z].Enqid + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
//                            }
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




   function fninsert() {
       debugger;
 

//         if ($("#txtenquiry").val() == "") {
//              jAlert('Enter Enquiry Number ', 'Error Message', function (r) {
//                  $("txtenquiry").focus();
//              });
//              return;
//          }

          if ($("#txtdate")[0].value== "") {
              jAlert('Enter Date', 'Information Message', function (r) {
                  $("txtdate").focus();
              });
              return;
          }
          if ($("#txtstudentname")[0].value == "") {
              jAlert('Enter Name', 'Information Message', function (r) {
                  $("#txtstudentname").focus();
              });
              return;
          }


          if ($('#txtdestination option:selected').val() == "" || $('#txtdestination option:selected').val() == "0") {
              jAlert('Please select class.', 'Information Message', function (r) {
                  $('#txtdestination').focus();
              });
              return;
          }

         if ($('#txtbirthdate').val() == "" ) {
             jAlert('Enter Date of Birth ', 'Information Message', function (r) {
                 $('#txtbirthdate').focus();
              });
              return;
             }

//          if ($('#txtschool').val() == "") {
//                  jAlert('Enter School Name','Error Meaasge', function(r) {
//                  $('$txtschool').focus();
//              });
//              return;
//              }
          if ($('#txtage').val() == "") {
              jAlert('Enter Age ', 'Information Message', function (r) {
                $('#txtage').focus();
                });
                return;
              }
           if ($('#txtparent').val() == "") {

               jAlert('Enter Parent Name', 'Information Message', function (r) {
              $('#txtparent').focus();
              });
              return;
            }

          if ($('#txtstudentMobileNumber')[0].value == "") {
              jAlert('Enter Contact Number', 'Information Message', function (r) {
                 $('#txtstudentMobileNumber').focus();
             });
             return;
            }

//         if ($('#txtaddress').val() == "") {
//            jAlert('Enter Address','Error Message', function (r) {
//            $('#txtaddress').focus();
//            });
//            return;
//           }

//        if ($('#txtcomment').val() == "") {
//         jAlert('Enter Comment','Error Message', function(r) {
//           $('#txtcomment').focus();
//           });
//             return;
//         }
         var confirm = "";
         if ($('input[name=confirm]:checked').val() == "on") { 
            confirm="1";
          }
          else {
           confirm="0";
           }
           var ListDetails = 
           [
            $('#txtdate')[0].value,  //0
            $('#txtstudentname')[0].value, //1
            $('input[name=Chkcashcheque]:checked').val(), //2 
           //            $('#txtdestination')[0].value, //3
            $('#txtdestination option:selected').text(),
            $('#txtbirthdate')[0].value, //4
            $('#txtschool')[0].value , //5
            $('#txtage')[0].value, //6
            $('#txtparent')[0].value,  //7
            $('#txtstudentMobileNumber')[0].value,  //8
            $('#txtaddress')[0].value, //9
            $('#txtcomment')[0].value, //10
             confirm,
            $('input[name=rbtnew]:checked').val(),//12   
            $('#txtenquiry')[0].value,
            $('#txtformfee')[0].value,
            $('#txtreference')[0].value,
            $('#txtformnumber')[0].value
            ];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "EnquiryRegistration.aspx/InsertEnquiryData",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "") {
                        if (msg.d != "error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    jAlert('Enquiry Details Inserted', 'Information Message', function (r) {
                                        window.location.reload();
                                        $('#btnsubmit').attr('disabled', true);

                                    });
                                    return;
                                }

                                else {
                                    jAlert('Enquiry Details Not Inserted', 'Information Message', function (r) {
                                        window.location.reload();

                                    });
                                    return;
                                }

                            }
                            else {

                                jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                    $('#txtapplicant').focus();
                                });
                                return;
                            }

                        }

                    }
                    else {

                        jAlert('Error occured while inserting  fees  details', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
             
                    });
                    return;

                }
            });

        }

    
         function fndestination() {
             $.ajax({
                 type: "post",
                 url: "EnquiryRegistration.aspx/getdestionation",
                 data: "",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     $('#txtdestination').empty();
                     $('#txtdestination').append("<option value='0'>--Select--</option>");
                     $.each(JSON.parse(msg.d), function (index, obj) {
                         $('#txtdestination').append("<option value='" + obj.ID + "'>" + obj.Class_Name + "</option>");
                     });

                 },
                 Error: function () {
                 }
             });
         }

         function GetReceipt() {
             $.ajax({
                 type: "post",
                 url: "enquiryregistration.aspx/viewfile",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     window.open('../reports/ReportViewer.aspx?FileName=Enquiry.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                 },
                 error: function () {
                 }

             });
         }
   
         

</script>
<input type="hidden" id="HiddenCode" enableviewstate="true" />
<input type="hidden" id="Hiddengender" enableviewstate="true"/>
<div id="breadcrumb" style="display:none;">
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Enquiry >> Enquiry Registration</span>
        <div class="header" style=" padding-left:0px;color: FloralWhite;">
        <center>
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="rbtnew" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                    class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;UPDATE</center>
        </div>
    </div>&nbsp;&nbsp;&nbsp;
     <table width="100%" id="tbladdition" class="table table-bordered text-capitalize">
           <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                   <%-- Enquiry No:--%>
                       Date:
                </td>
                <td style="width:220px;">
                     <input id="txtdate" class="form-control input-sm" "  onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:200px;" placeholder="DD/MM/YYYY"  onclick="return txtdate_onclick()" />
                    <input id="txtenquiry" class="form-control input-sm" "  style="width:200px; display:none;"  disabled="disabled"  />
                </td>
                <%--<td style="width: 103px">
                 Date:
                </td>
                <td style="width: 60%;">
                  
                </td>--%>
           </tr>

              <tr>
              <td class="col-sm-2" align="right" style="width: 30%;">
                    Student Name: <span style="color:Red;">*</span>
                </td>
                 <td style="width:220px;" colspan="2">
                    <input id="txtstudentname" class="form-control input-sm" "  style="width: 333px;" />
                </td>
                <td class="Label" align="left" style="width: 270px;">
                    <input type="radio" value="1" id="rbtboy" checked="checked" class="inputRadio" onclick="OnCashRadioClick(this);"
                        name="Chkcashcheque" />&nbsp;&nbsp;Boy&nbsp;&nbsp;<input type="radio" value="2"
                            id="rbtgirl" class="inputRadio" onclick="OnCashRadioClick(this);" name="Chkcashcheque" />&nbsp;&nbsp;Girl
                  </td>
              </tr>

                <tr>
                 <td class="col-sm-2" align="right" style="width: 30%;">
                   Class/Standard: <span style="color:Red;">*</span>
                </td>
                 <td style="width: 220px">
                    <select id="txtdestination" style="width: 200px"  class="form-control input-sm" >
                        <option>Select</option>
                    </select>
                </td>
                <td style="width: 105px;text-transform: math-auto;" >
                Date of Birth: <span style="color:Red;">*</span>
                </td>
                <td style="width: 60%;">
                   <input id="txtbirthdate" class="form-control input-sm" "  onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="DD/MM/YYYY" style="width:200px;" />
                </td>
               </tr>
             <tr style="display:none">
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Form Fee
                </td>
                <td style="width:220px;">
                    <input id="txtformfee" class="form-control input-sm" "  style="width:200px;" disabled="disabled"  />
                </td>
               
             <td style="width: 103px" >
                 Form Number
                </td>
                <td style="width: 60%;">
                   <input id="txtformnumber" class="form-control input-sm" "  onfocus="DoFocus(this);" onblur="DoBlur(this);"  style="width:200px;" onkeydown="fnNumericvalidation(this);" />
                </td>
                
           </tr>

               <tr>
                      <td align="right" style="width: 30%;">
                        Current School Name:
                      </td>
                     <td style="width:220px;">
                     <input id="txtschool" class="form-control input-sm"   style="width:200px;" />
                     </td>
                     <td style="width: 103px" >
                     Age:
                     </td>
                     <td style="width:210px;">
                     <input id="txtage" class="form-control input-sm" disabled="disabled"  style="width:200px;"  />
                     </td>
               </tr>

                <tr>
                               <td align="right" style="width: 30%;">
                                Parent Name: <span style="color:Red;">*</span>
                                </td >
                                <td style="width:220px;">
                                    <input id="txtparent" class="form-control input-sm" "  style="width:200px;"  />
                                 </td >

                               <td style="width: 103px">
                                Contact No: <span style="color:Red;">*</span>
                                </td >
                                <td style="width:210px;">
                                <input id="txtstudentMobileNumber" style="width:200px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                                 maxlength="10" onkeydown="fnNumericvalidation(this);" value="" />
                    
                                 <%--   <input id="txtcontact" class="form-control input-sm" "  style="text-align:center;width:200px;" />--%>                                 </td >
                </tr>
                <tr>
                               <td align="right" style="width: 30%;">
                              Address:
                              </td>
                              <td style="width: 220px">
                             <textarea id="txtaddress" cols="25" rows="3"></textarea>
                              </td>
                              <td>
                               Comment :
                               </td>
                               <td>
                               
                               <textarea id="txtcomment" cols="25" rows="3"></textarea>
                            </td>
                                   
                </tr>
                <tr>
                <td align="right" style="width: 30%;">
                 Reference:
                </td>
                 <td style="width:220px;">
                   <input id="txtreference" class="form-control input-sm" "  onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:200px;"   onclick="return txtdate_onclick()" /> 
                </td>
                <td colspan="4" >
                                        <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />                                       
                       </td>
                </tr>
                             <tr style="display:none">
                             <td></td>
                             <td align="right">
                             <input type="checkbox" name="confirm" id="txtadmissionconfirm"  value="on" style="zoom:1.5" />
                             </td>
                             <td>
                              Admission Confirmation
                             </td>
                             </tr>
               
              
              
            
     </table>

      <table style="width: 100%;" class="table table-bordered" id="tableUpdation" align="center" border="0">
        <thead>
            <tr style="color:Blue">
             <td>
                    Sr.No
                </td>
             <td>
                    Enquiry ID
                </td>

                <td>
                    Date
                </td>
                <td>
                   Student Name
                </td>
                <td>
                Gender
                </td>
                <td>
                   Class/Standard
                </td>
                 <td>
                  Date of Birth
                </td>
                <td>
                 School Name
                </td>
                <td>
                Age
                </td>
                <td>
                Parent Name
                </td>
                <td>
                Contact No.
               </td>
               <td>
               Address
              </td>
              <td>
              Comment
              </td>
            <%--  <td>
              AdmissionConfirm
              </td>--%>
              <td>
             Update              
              </td>
            
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

    








</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffDetailsDownload.aspx.cs" Inherits="MasterPage_Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <style>
        a {
            color: #E8FAFA;
        }

            a:hover {
                color: #ABD5DA;
                text-decoration: none;
            }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#autocompleteTable").hide();
            loadDepartments();
            loadPosts();

            // Handle submit button
            $("#btnSubmit").click(function (e) {
                e.preventDefault();
                getStaffData();
            });

            // Handle radio change (create/view)
            //$("input[name='radiobutton']").change(function () {
            //    getStaffData();
            //});
        });

        // ===== Load Departments =====
        function loadDepartments() {
            $.ajax({
                type: "POST",
                url: "StaffDetailsDownload.aspx/GetDepartmentList",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    var data = JSON.parse(res.d);
                    var ddl = $("#ddlDept");
                    //ddl.empty().append('<option value="0">-- Select Department --</option>');
                    ddl.empty().append('<option value="YYY">-- All Departments --</option>'); // ✅ default YYY
                    $.each(data, function (i, item) {
                        ddl.append($("<option></option>").val(item.Department).text(item.Department));
                    });
                },
                error: function (xhr) {
                    alert("Error loading Departments: " + xhr.statusText);
                }
            });
        }

        // ===== Load Posts =====
        function loadPosts() {
            $.ajax({
                type: "POST",
                url: "StaffDetailsDownload.aspx/GetPostList",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    var data = JSON.parse(res.d);
                    var ddl = $("#ddlPost");
                    //ddl.empty().append('<option value="0">-- Select Post --</option>');
                    ddl.empty().append('<option value="YYY">-- All Posts --</option>'); // ✅ default YYY
                    $.each(data, function (i, item) {
                        ddl.append($("<option></option>").val(item.Post).text(item.Post));
                    });
                },
                error: function (xhr) {
                    alert("Error loading Posts: " + xhr.statusText);
                }
            });
        }

        // ===== Get Staff Data =====
        function getStaffData() {
            var dept = $("#ddlDept").val();
            var post = $("#ddlPost").val();

            $.ajax({
                type: "POST",
                url: "StaffDetailsDownload.aspx/getStaffData",
                data: JSON.stringify({ ID: "", Post: post, Department: dept }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    var data = (typeof res.d === "string") ? JSON.parse(res.d) : res.d;
                    console.log(data);

                    var tbody = $("#autocompleteTable tbody");
                    tbody.empty();

                    if (data.length === 0) {
                        jAlert("No staff found.");
                        return;
                    }

                    $.each(data, function (i, item) {
                        var photoPath = item.Imagepath || "/Images/Staff/NoPhoto.jpg";
                        var row = "<tr>" +
                            "<td>" + item.Applicant + "</td>" +
                            "<td>" + item.Name + "</td>" +
                            "<td>" + item.GroupName + "</td>" +
                            "<td>" + item.ContactNo + "</td>" +
                            "<td>" + item.Email + "</td>" +
                            "<td><img id='img_" + item.Applicant + "' src='" + photoPath + "' width='60' height='60' style='border:1px solid #ccc; border-radius:4px;' /></td>";
                        row += "</tr>";
                        tbody.append(row);
                    });

                    $("#autocompleteTable").show();
                },
                error: function (xhr) {
                    alert("Error: " + xhr.statusText);
                }
            });
        }


        function fngetdataexcel() {
            $('#wait').show();
            debugger;

            window.location = 'StaffDetailsDownload.aspx?Name=Staff Details';
            $('#wait').hide();
        }

        function fngetdatapdf() {
            $('#wait').show();
            debugger;

            window.location = 'StaffDetailsDownload.aspx?Name=StaffPdf';
            $('#wait').hide();
        }


    </script>
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Entry >>Upload Student's /Parent's Photo </span>

    <div class="form">
        <input type="hidden" id="StaffID" />
        <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Staff User ID & Password </span>--%>

        <table style="width: 100%; font-family: Book Antiqua" class="table table-bordered" id="tableAdd" align="center"
            border="0">
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 40%;">Department
                </td>
                <td style="width: 60%;">
                    <select id="ddlDept" class="form-control input-sm" style="width: 225px;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Designation
                </td>
                <td>
                    <select id="ddlPost" class="form-control input-sm" style="width: 225px;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Staff Name
                </td>
                <td>
                    <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" value='YYY' />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: left; padding-left: 530px;">
                    <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="getStaffData();" />
                    <input type="button" class="btn btn-danger  btn-sm" id="btnclear" value="CLEAR" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="fngetdataexcel();" />
                    <input class="btn btn-danger" id="btndownloadpdf" value="PDF" type="button" onclick="fngetdatapdf();" />
                    <input type="button" class="btn btn-success  btn-sm" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

        </table>
        <div id="name">

            <table id="autocompleteTable" class="data-table" style="width: 90%; font-family: Book Antiqua; border-collapse: collapse;" border="1">
                <thead style="background-color: #D6E5F5; color: #050D14;">
                    <tr>
                        <th style="width: 5%; text-align: center;">Sr No</th>

                        <th style="width: 20%;">Name</th>
                        <th style="width: 15%;">Department</th>
                        <th style="width: 15%;">Contact No</th>
                        <th style="width: 15%;">Email</th>
                        <th style="width: 10%;">Photo</th>

                    </tr>
                </thead>
                <tbody>
                    <!-- Staff data rows will be dynamically appended here -->
                </tbody>
            </table>

        </div>
    </div>

</asp:Content>

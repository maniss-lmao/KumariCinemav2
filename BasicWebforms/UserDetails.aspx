<%@ Page Title="User Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="KumariCinemas.UserDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-wrapper {
            display: flex;
            gap: 20px;
            max-width: 1400px;
            margin: 20px auto;
            align-items: flex-start;
        }

        .form-container {
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            border: 1px solid #dddddd;
            width: 350px;
            flex-shrink: 0;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
        }

        .table-container {
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            border: 1px solid #dddddd;
            flex-grow: 1;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
            overflow-x: auto;
        }

        .form-container h2,
        .table-container h3 {
            margin-top: 0;
            color: #333333;
        }

        .form-group {
            margin-bottom: 15px;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 600;
            font-size: 14px;
            color: #333333;
        }

        .form-group input,
        .form-group textarea,
        .form-group select,
        .form-group .aspNetDisabled,
        .form-group input[type="text"] {
            width: 100%;
            padding: 10px;
            border-radius: 4px;
            border: 1px solid #dddddd;
            box-sizing: border-box;
            font-size: 14px;
            color: #333333;
        }

        .form-group input:focus {
            outline: none;
            border-color: #4f46e5;
            box-shadow: 0 0 0 2px rgba(79, 70, 229, 0.2);
        }

        .btn-group {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 20px;
        }

        .btn {
            padding: 10px 15px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            color: white;
            font-weight: 600;
            flex: 1;
            text-align: center;
            transition: background-color 0.2s;
        }

        .btn-insert {
            background-color: #4f46e5;
        }

        .btn-insert:hover {
            background-color: #4338ca;
        }

        .btn-update {
            background-color: #4f46e5;
        }

        .btn-update:hover {
            background-color: #4338ca;
        }

        .btn-delete {
            background-color: #ef4444;
        }

        .btn-delete:hover {
            background-color: #dc2626;
        }

        .btn-clear {
            background-color: #9ca3af;
        }

        .btn-clear:hover {
            background-color: #6b7280;
        }

        .grid-view {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }

        .grid-view th,
        .grid-view td {
            padding: 12px;
            border: 1px solid #dddddd;
            text-align: left;
        }

        .grid-view th {
            background-color: #f5f5f5;
            font-weight: 600;
        }

        .grid-view tr:hover {
            background-color: #f9fafb;
        }

        .message-label {
            display: block;
            margin-bottom: 15px;
            font-weight: bold;
        }
    </style>

    <div class="page-wrapper">

        <div class="form-container">
            <h2>User Details</h2>
            <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>

            <div class="form-group">
                <label>User ID:</label>
                <asp:TextBox ID="txtUserId" runat="server" placeholder="Enter User ID"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Username:</label>
                <asp:TextBox ID="txtUsername" runat="server" placeholder="Enter Username"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Address:</label>
                <asp:TextBox ID="txtAddress" runat="server" placeholder="Enter Address"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Phone Number:</label>
                <asp:TextBox ID="txtPhone" runat="server" placeholder="Enter Phone Number"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" placeholder="Enter Email Address"></asp:TextBox>
            </div>

            <div class="btn-group">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" CssClass="btn btn-insert" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-clear" OnClick="btnClear_Click" />
            </div>
        </div>

        <div class="table-container">
            <h3>Users List</h3>
            <asp:GridView ID="gvUsers" runat="server" CssClass="grid-view" AutoGenerateSelectButton="True"
                DataKeyNames="USERID" OnSelectedIndexChanged="gvUsers_SelectedIndexChanged">
                <SelectedRowStyle BackColor="#e0e7ff" Font-Bold="True" ForeColor="#333333" />
            </asp:GridView>
        </div>

    </div>

</asp:Content>
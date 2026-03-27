<%@ Page Title="Theater & Hall Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallDetails.aspx.cs" Inherits="KumariCinemas.TheaterCityHallDetails" %>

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

        .section-title {
            font-size: 16px;
            color: #4f46e5;
            border-bottom: 2px solid #e0e7ff;
            padding-bottom: 5px;
            margin-top: 20px;
            margin-bottom: 15px;
        }

        .form-group {
            margin-bottom: 12px;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 600;
            font-size: 13px;
            color: #333333;
        }

        .form-group input,
        .form-group textarea,
        .form-group select {
            width: 100%;
            padding: 8px;
            border-radius: 4px;
            border: 1px solid #dddddd;
            box-sizing: border-box;
            font-size: 13px;
            color: #333333;
        }

        .form-group input:focus,
        .form-group textarea:focus,
        .form-group select:focus {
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
        }

        .btn-insert {
            background-color: #4f46e5;
        }

        .btn-update {
            background-color: #4f46e5;
        }

        .btn-delete {
            background-color: #ef4444;
        }

        .btn-clear {
            background-color: #9ca3af;
        }

        .btn-insert:hover,
        .btn-update:hover {
            background-color: #4338ca;
        }

        .btn-delete:hover {
            background-color: #dc2626;
        }

        .btn-clear:hover {
            background-color: #6b7280;
        }

        .grid-view {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .grid-view th,
        .grid-view td {
            padding: 10px;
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
            <h2>Theater & Hall Details</h2>
            <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>

            <div class="section-title">Theatre Information</div>

            <div class="form-group">
                <label>Theatre ID:</label>
                <asp:TextBox ID="txtTheatreId" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Theatre Name:</label>
                <asp:TextBox ID="txtTheatreName" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Location:</label>
                <asp:TextBox ID="txtTheatreLocation" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Theatre Number:</label>
                <asp:TextBox ID="txtTheatreNumber" runat="server"></asp:TextBox>
            </div>

            <div class="section-title">Hall Information</div>

            <div class="form-group">
                <label>Hall ID:</label>
                <asp:TextBox ID="txtHallId" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Hall Name:</label>
                <asp:TextBox ID="txtHallName" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Hall Type (e.g., IMAX, 3D):</label>
                <asp:TextBox ID="txtHallType" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Hall Number:</label>
                <asp:TextBox ID="txtHallNumber" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Capacity:</label>
                <asp:TextBox ID="txtHallCapacity" runat="server"></asp:TextBox>
            </div>

            <div class="btn-group">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" CssClass="btn btn-insert" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Deleting will cascade and remove related ticket and show records. Continue?');" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-clear" OnClick="btnClear_Click" />
            </div>
        </div>

        <div class="table-container">
            <h3>Theatres and Halls List</h3>
            <asp:GridView ID="gvTheaterHall" runat="server" CssClass="grid-view" AutoGenerateSelectButton="True"
                OnSelectedIndexChanged="gvTheaterHall_SelectedIndexChanged">
                <SelectedRowStyle BackColor="#e0e7ff" Font-Bold="True" ForeColor="#333333" />
            </asp:GridView>
        </div>

    </div>

</asp:Content>
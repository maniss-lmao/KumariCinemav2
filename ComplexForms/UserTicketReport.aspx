<%@ Page Title="User Ticket Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicketReport.aspx.cs" Inherits="KumariCinemas.UserTicketReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-wrapper {
            max-width: 1400px;
            margin: 20px auto;
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .filter-container {
            background-color: #ffffff;
            padding: 20px 25px;
            border-radius: 8px;
            border: 1px solid #dddddd;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
            display: flex;
            align-items: flex-end;
            gap: 15px;
        }

        .form-group {
            margin-bottom: 0;
            flex-grow: 1;
            max-width: 400px;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 600;
            font-size: 14px;
            color: #333333;
        }

        .form-group select {
            width: 100%;
            padding: 10px;
            border-radius: 4px;
            border: 1px solid #dddddd;
            font-size: 14px;
            color: #333333;
        }

        .form-group select:focus {
            outline: none;
            border-color: #4f46e5;
            box-shadow: 0 0 0 2px rgba(79, 70, 229, 0.2);
        }

        .btn {
            padding: 10px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            color: white;
            font-weight: 600;
            background-color: #4f46e5;
            transition: background-color 0.2s;
            height: 40px;
        }

        .btn:hover {
            background-color: #4338ca;
        }

        .table-container {
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            border: 1px solid #dddddd;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
            overflow-x: auto;
        }

        .grid-view {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .grid-view th,
        .grid-view td {
            padding: 12px;
            border: 1px solid #dddddd;
            text-align: left;
            white-space: nowrap;
        }

        .grid-view th {
            background-color: #4f46e5;
            color: white;
            font-weight: 600;
        }

        .grid-view tr:nth-child(even) {
            background-color: #f9fafb;
        }

        .grid-view tr:hover {
            background-color: #f0f4ff;
        }

        .message-label {
            font-weight: bold;
            margin-bottom: 15px;
            display: block;
        }
    </style>

    <div class="page-wrapper">

        <div class="filter-container">
            <div style="width: 100%; display: flex; align-items: flex-end; gap: 15px;">
                <div class="form-group">
                    <label>Select User:</label>
                    <asp:DropDownList ID="ddlUsers" runat="server"></asp:DropDownList>
                </div>

                <asp:Button ID="btnGenerateReport" runat="server"
                    Text="Generate Report"
                    CssClass="btn"
                    OnClick="btnGenerateReport_Click" />
            </div>
        </div>

        <div class="table-container">
            <h3>Ticket History (Last 6 Months)</h3>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="message-label"
                ForeColor="Red"></asp:Label>

            <asp:GridView ID="gvUserTickets" runat="server"
                CssClass="grid-view"
                AutoGenerateColumns="True"
                EmptyDataText="No tickets found for this user in the last 6 months.">
            </asp:GridView>
        </div>

    </div>

</asp:Content>
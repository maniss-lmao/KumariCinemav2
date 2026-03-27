<%@ Page Title="Top Occupancy Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OccupancyReport.aspx.cs" Inherits="KumariCinemas.OccupancyReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-wrapper {
            max-width: 1200px;
            margin: 20px auto;
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .filter-container {
            background-color: #ffffff;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #dddddd;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
            display: flex;
            gap: 20px;
            align-items: flex-end;
        }

        .form-group {
            flex: 1;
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
        }

        .form-group select:focus {
            outline: none;
            border-color: #4f46e5;
            box-shadow: 0 0 0 2px rgba(79, 70, 229, 0.2);
        }

        .btn {
            padding: 10px 25px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            color: white;
            background-color: #4f46e5;
            font-weight: 600;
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
        }

        .grid-view {
            width: 100%;
            border-collapse: collapse;
        }

        .grid-view th,
        .grid-view td {
            padding: 12px;
            border: 1px solid #dddddd;
            text-align: left;
        }

        .grid-view th {
            background-color: #4f46e5;
            color: white;
        }
    </style>

    <div class="page-wrapper">

        <h3>Top 3 Theatre Occupancy Report</h3>

        <div class="filter-container">
            <div class="form-group">
                <label>Select Movie to Analyze:</label>
                <asp:DropDownList ID="ddlMovies" runat="server"></asp:DropDownList>
            </div>

            <asp:Button ID="btnCalculate" runat="server" Text="Get Top 3 Performers"
                CssClass="btn" OnClick="btnCalculate_Click" />
        </div>

        <div class="table-container">
            <asp:GridView ID="gvOccupancy" runat="server" CssClass="grid-view"
                EmptyDataText="No paid tickets found for this movie.">
            </asp:GridView>
        </div>

    </div>

</asp:Content>
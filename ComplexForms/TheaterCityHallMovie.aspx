<%@ Page Title="Theatre & Hall Movie Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallMovie.aspx.cs" Inherits="KumariCinemas.TheaterCityHallMovie" %>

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

        <h3>Theatre and Hall Movie Schedule</h3>

        <div class="filter-container">

            <div class="form-group">
                <label>Select Theatre:</label>
                <asp:DropDownList ID="ddlTheatre" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlTheatre_SelectedIndexChanged">
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Select Hall:</label>
                <asp:DropDownList ID="ddlHall" runat="server">
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnShowMovies" runat="server" Text="View Schedule"
                CssClass="btn" OnClick="btnShowMovies_Click" />

        </div>

        <div class="table-container">
            <asp:Label ID="lblInfo" runat="server" Font-Bold="true" ForeColor="#4f46e5"></asp:Label>
            <br /><br />

            <asp:GridView ID="gvSchedule" runat="server" CssClass="grid-view"
                EmptyDataText="No movies scheduled for this hall.">
            </asp:GridView>
        </div>

    </div>

</asp:Content>
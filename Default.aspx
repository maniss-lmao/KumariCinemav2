<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KumariCinemav2.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Centered Header Section */
        .welcome-section { 
            background: white; border-radius: 15px; border: 1px solid #dee2e6; 
            padding: 40px; margin-bottom: 30px; box-shadow: 0 4px 12px rgba(0,0,0,0.03);
        }

        /* Analytics Stat Cards */
        .stat-card { border: none; border-radius: 12px; color: white; transition: 0.3s; padding: 25px; }
        .stat-card:hover { transform: translateY(-5px); }
        .bg-indigo { background-color: #4f46e5; }
        .bg-success { background-color: #10b981; }
        .bg-warning { background-color: #f59e0b; }
        .bg-info { background-color: #0ea5e9; }

        /* Visualization Containers */
        .chart-box { 
            background: white; border-radius: 15px; border: 1px solid #dee2e6; 
            padding: 20px; margin-bottom: 30px; height: 380px; box-shadow: 0 4px 12px rgba(0,0,0,0.03);
        }

        /* Navigation Cards Styling */
        .group-title { font-size: 13px; font-weight: 800; color: #4f46e5; text-transform: uppercase; letter-spacing: 1.5px; margin: 40px 0 20px 0; }
        .admin-card { 
            background: white; border: 1px solid #eee; border-radius: 12px; padding: 25px; 
            text-decoration: none !important; color: inherit; display: flex; align-items: center; gap: 20px;
            transition: 0.3s; box-shadow: 0 2px 4px rgba(0,0,0,0.02);
        }
        .admin-card:hover { 
            transform: translateY(-5px); border-color: #4f46e5; 
            box-shadow: 0 10px 20px rgba(79, 70, 229, 0.08); 
        }
        .icon-box { 
            width: 60px; height: 60px; background: #f0f4ff; border-radius: 10px; 
            display: flex; align-items: center; justify-content: center; 
            font-size: 24px; color: #4f46e5; flex-shrink: 0;
        }
        .card-info h5 { margin: 0; font-size: 17px; font-weight: 700; }
        .card-info p { margin: 5px 0 0 0; font-size: 13px; color: #6c757d; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <!-- Header -->
    <div class="row justify-content-center">
        <div class="col-md-10 text-center">
            <div class="welcome-section">
                <h1 class="fw-bold">Kumari Cinema Admin Dashboard</h1>
                <p class="text-muted">Real-time system overview, performance analytics, and management.</p>
            </div>
        </div>
    </div>

    <!-- Live Analytics Row -->
    <div class="row g-4 mb-4">
        <div class="col-md-3">
            <div class="stat-card bg-indigo shadow-sm">
                <h6 class="text-uppercase small opacity-75">Total Users</h6>
                <h2 class="fw-bold mb-0"><asp:Literal ID="litTotalUsers" runat="server" Text="0" /></h2>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-success shadow-sm">
                <h6 class="text-uppercase small opacity-75">Movies Active</h6>
                <h2 class="fw-bold mb-0"><asp:Literal ID="litTotalMovies" runat="server" Text="0" /></h2>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-warning shadow-sm">
                <h6 class="text-uppercase small opacity-75">Tickets Sold</h6>
                <h2 class="fw-bold mb-0"><asp:Literal ID="litTotalTickets" runat="server" Text="0" /></h2>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-info shadow-sm">
                <h6 class="text-uppercase small opacity-75">System Halls</h6>
                <h2 class="fw-bold mb-0"><asp:Literal ID="litTotalHalls" runat="server" Text="0" /></h2>
            </div>
        </div>
    </div>

    <!-- Visualization Row -->
    <div class="row mb-4">
        <div class="col-md-8">
            <div class="chart-box">
                <h6 class="group-title mt-0 mb-3">Ticket Sales by Movie</h6>
                <canvas id="movieChart"></canvas>
            </div>
        </div>
        <div class="col-md-4">
            <div class="chart-box">
                <h6 class="group-title mt-0 mb-3">Ticket Distribution</h6>
                <canvas id="statusChart"></canvas>
            </div>
        </div>
    </div>

    <!-- Navigation Modules -->
    <h6 class="group-title">Core Management</h6>
    <div class="row g-4">
        <div class="col-md-4"><a href="BasicWebforms/UserDetails.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-user-check"></i></div><div class="card-info"><h5>Users</h5><p>Edit accounts.</p></div></a></div>
        <div class="col-md-4"><a href="BasicWebforms/MovieDetails.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-clapperboard"></i></div><div class="card-info"><h5>Movies</h5><p>Update catalog.</p></div></a></div>
        <div class="col-md-4"><a href="BasicWebforms/TheaterCityHallDetails.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-building"></i></div><div class="card-info"><h5>Theatres</h5><p>Venue setup.</p></div></a></div>
        <div class="col-md-4"><a href="BasicWebforms/ShowtimesDetails.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-clock"></i></div><div class="card-info"><h5>Showtimes</h5><p>Daily plans.</p></div></a></div>
        <div class="col-md-4"><a href="BasicWebforms/TicketDetails.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-ticket"></i></div><div class="card-info"><h5>Tickets</h5><p>Pricing.</p></div></a></div>
    </div>

    <h6 class="group-title">Business Intelligence</h6>
    <div class="row g-4 mb-5">
        <div class="col-md-4"><a href="ComplexForms/OccupancyReport.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-chart-line"></i></div><div class="card-info"><h5>Occupancy</h5><p>Top performers.</p></div></a></div>
        <div class="col-md-4"><a href="ComplexForms/TheaterCityHallMovie.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-list-check"></i></div><div class="card-info"><h5>Schedules</h5><p>Hall movie lists.</p></div></a></div>
        <div class="col-md-4"><a href="ComplexForms/UserTicketReport.aspx" class="admin-card"><div class="icon-box"><i class="fa-solid fa-receipt"></i></div><div class="card-info"><h5>Ticket History</h5><p>6-Month logs.</p></div></a></div>
    </div>

    <!-- Chart Scripts -->
    <script>
        const movieLabels = <%= MovieLabels %>;
        const movieData = <%= MovieData %>;
        const statusLabels = <%= StatusLabels %>;
        const statusData = <%= StatusData %>;

        // Sales Bar Chart
        new Chart(document.getElementById('movieChart'), {
            type: 'bar',
            data: {
                labels: movieLabels,
                datasets: [{ label: 'Tickets Sold', data: movieData, backgroundColor: '#4f46e5', borderRadius: 6 }]
            },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: false } } }
        });

        // Status Doughnut Chart
        new Chart(document.getElementById('statusChart'), {
            type: 'doughnut',
            data: {
                labels: statusLabels,
                datasets: [{ data: statusData, backgroundColor: ['#10b981', '#f59e0b', '#ef4444', '#3b82f6'] }]
            },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } } }
        });
    </script>
</asp:Content>
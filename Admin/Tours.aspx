<%@ Page Title="Tours" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Tours.aspx.cs" Inherits="Admin_Tours" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .admin-card-container {
            background-color: #ffffff !important;
            border: 1px solid #eef2f6 !important;
            border-radius: 16px !important;
            padding: 32px !important;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04) !important;
            width: 100% !important;
            box-sizing: border-box !important;
        }

        .admin-card-header {
            display: flex !important;
            justify-content: space-between !important;
            align-items: flex-start !important;
            margin-bottom: 24px !important;
            gap: 16px !important;
            flex-wrap: wrap !important;
        }

        .admin-page-heading {
            font-size: 1.45rem !important;
            font-weight: 700 !important;
            color: #111827 !important;
            margin: 0 0 6px 0 !important;
            letter-spacing: -0.02em !important;
        }

        .admin-page-subheading {
            font-size: 0.88rem !important;
            color: #64748b !important;
            margin: 0 !important;
            font-weight: 400 !important;
        }

        .btn-admin-add {
            background-color: #2563eb !important;
            color: #ffffff !important;
            font-size: 0.88rem !important;
            font-weight: 600 !important;
            padding: 10px 20px !important;
            border-radius: 8px !important;
            text-decoration: none !important;
            display: inline-flex !important;
            align-items: center !important;
            justify-content: center !important;
            border: none !important;
            cursor: pointer !important;
            box-shadow: 0 1px 2px rgba(37, 99, 235, 0.2) !important;
        }

        .btn-admin-add:hover {
            background-color: #1d4ed8 !important;
            color: #ffffff !important;
        }

        .admin-filters-bar {
            display: flex !important;
            gap: 14px !important;
            align-items: center !important;
            margin-bottom: 28px !important;
            flex-wrap: wrap !important;
        }

        .admin-search-wrapper {
            position: relative !important;
            width: 280px !important;
        }

        .admin-search-wrapper .admin-search-icon {
            position: absolute !important;
            left: 14px !important;
            top: 50% !important;
            transform: translateY(-50%) !important;
            color: #94a3b8 !important;
            font-size: 0.85rem !important;
            pointer-events: none !important;
        }

        .admin-search-input {
            width: 100% !important;
            height: 42px !important;
            padding: 8px 14px 8px 38px !important;
            border: 1px solid #e2e8f0 !important;
            border-radius: 8px !important;
            font-size: 0.85rem !important;
            color: #111827 !important;
            background-color: #ffffff !important;
            outline: none !important;
            box-sizing: border-box !important;
        }

        .admin-search-input:focus {
            border-color: #2563eb !important;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12) !important;
        }

        .admin-select-wrapper {
            position: relative !important;
        }

        .admin-select-control {
            height: 42px !important;
            padding: 8px 32px 8px 16px !important;
            border: 1px solid #e2e8f0 !important;
            border-radius: 8px !important;
            font-size: 0.85rem !important;
            color: #374151 !important;
            background-color: #ffffff !important;
            outline: none !important;
            cursor: pointer !important;
        }

        .admin-table-wrap {
            width: 100% !important;
            overflow-x: auto !important;
        }

        .admin-data-table {
            width: 100% !important;
            border-collapse: collapse !important;
            font-size: 0.88rem !important;
        }

        .admin-data-table th {
            text-align: left !important;
            padding: 14px 18px !important;
            font-size: 0.75rem !important;
            font-weight: 700 !important;
            color: #64748b !important;
            background-color: #f8fafc !important;
            border-bottom: 1px solid #e2e8f0 !important;
            text-transform: uppercase !important;
        }

        .admin-data-table td {
            padding: 16px 18px !important;
            border-bottom: 1px solid #f1f5f9 !important;
            vertical-align: middle !important;
            color: #334155 !important;
        }

        .admin-data-table tbody tr:hover td {
            background-color: #fafcff !important;
        }

        .tour-info-cell {
            display: flex !important;
            align-items: center !important;
            gap: 14px !important;
        }

        .tour-thumb-box {
            width: 58px !important;
            height: 40px !important;
            border-radius: 8px !important;
            overflow: hidden !important;
            background-color: #f1f5f9 !important;
            flex-shrink: 0 !important;
        }

        .tour-thumb-img {
            width: 58px !important;
            height: 40px !important;
            object-fit: cover !important;
            border-radius: 8px !important;
        }

        .tour-name {
            font-size: 0.92rem !important;
            font-weight: 600 !important;
            color: #111827 !important;
            margin-bottom: 2px !important;
        }

        .tour-id {
            font-size: 0.76rem !important;
            color: #94a3b8 !important;
            font-weight: 500 !important;
        }

        .text-dest, .text-duration {
            color: #64748b !important;
            font-size: 0.88rem !important;
        }

        .text-price {
            font-weight: 700 !important;
            color: #111827 !important;
            font-size: 0.92rem !important;
        }

        .status-pill {
            display: inline-flex !important;
            align-items: center !important;
            gap: 6px !important;
            padding: 4px 12px !important;
            border-radius: 20px !important;
            font-size: 0.76rem !important;
            font-weight: 600 !important;
        }

        .status-active {
            background-color: #dcfce7 !important;
            color: #15803d !important;
        }

        .status-inactive {
            background-color: #f1f5f9 !important;
            color: #475569 !important;
        }

        .status-dot {
            width: 6px !important;
            height: 6px !important;
            border-radius: 50% !important;
            display: inline-block !important;
        }

        .status-active .status-dot {
            background-color: #22c55e !important;
        }

        .status-inactive .status-dot {
            background-color: #64748b !important;
        }

        .action-buttons-group {
            display: flex !important;
            align-items: center !important;
            gap: 8px !important;
        }

        .action-btn {
            width: 32px !important;
            height: 32px !important;
            border-radius: 6px !important;
            background-color: #ffffff !important;
            border: 1px solid #e2e8f0 !important;
            color: #64748b !important;
            display: inline-flex !important;
            align-items: center !important;
            justify-content: center !important;
            cursor: pointer !important;
            text-decoration: none !important;
            font-size: 0.82rem !important;
            transition: all 0.15s ease !important;
        }

        .action-btn:hover {
            color: #2563eb !important;
            border-color: #2563eb !important;
            background-color: #eff6ff !important;
        }

        .action-btn.action-btn-activate:hover {
            color: #16a34a !important;
            border-color: #16a34a !important;
            background-color: #f0fdf4 !important;
        }

        .action-btn.action-btn-delete:hover {
            color: #dc2626 !important;
            border-color: #dc2626 !important;
            background-color: #fef2f2 !important;
        }

        .admin-pagination-row {
            display: flex !important;
            justify-content: space-between !important;
            align-items: center !important;
            margin-top: 24px !important;
            padding-top: 18px !important;
            border-top: 1px solid #f1f5f9 !important;
        }

        .pagination-count {
            font-size: 0.85rem !important;
            color: #64748b !important;
            font-weight: 500 !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Tours
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Top Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Manage Tour Packages</h2>
                <p class="admin-page-subheading">View, edit, and organize all available tour packages across your platform.</p>
            </div>
            <div>
                <a href='<%= ResolveUrl("~/Admin/AddTour.aspx") %>' class="btn-admin-add">+ Add New Tour</a>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtTourSearch" runat="server" CssClass="admin-search-input"
                    placeholder="Search by tour name or location..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Categories" Value="" />
                </asp:DropDownList>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All" Value="" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Tours Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>TOUR INFO</th>
                        <th>DESTINATION</th>
                        <th>DURATION</th>
                        <th>BASE PRICE</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptTours" runat="server" OnItemCommand="rptTours_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="tour-info-cell">
                                        <div class="tour-thumb-box">
                                            <img src='<%# ResolveUrl(Eval("CoverImage").ToString()) %>' alt='<%# Eval("TourName") %>' class="tour-thumb-img" />
                                        </div>
                                        <div>
                                            <div class="tour-name"><%# Eval("TourName") %></div>
                                            <div class="tour-id">ID: TR-<%# Eval("TourId") %></div>
                                        </div>
                                    </div>
                                </td>
                                <td class="text-dest"><%# Eval("Location") %></td>
                                <td class="text-duration"><%# Eval("Duration") %></td>
                                <td class="text-price">&#8377;<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %></td>
                                <td>
                                    <span class='status-pill <%# Eval("Status").ToString() == "Active" ? "status-active" : "status-inactive" %>'>
                                        <span class="status-dot"></span><%# Eval("Status") %>
                                    </span>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <button type="button" class="action-btn" title="View Details"
                                            data-title='<%# Eval("TourName") %>'
                                            data-id='TR-<%# Eval("TourId") %>'
                                            data-location='<%# Eval("Location") %>'
                                            data-duration='<%# Eval("Duration") %>'
                                            data-price='&#8377;<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %>'
                                            data-status='<%# Eval("Status") %>'
                                            data-category='<%# Eval("CategoryName") %>'
                                            data-img='<%# ResolveUrl(Eval("CoverImage").ToString()) %>'
                                            data-overview='<%# GetCleanOverview(Eval("Description")) %>'
                                            data-link='<%# ResolveUrl("~/Admin/AddTour.aspx?id=" + Eval("TourId")) %>'
                                            onclick="openTourModalFromBtn(this)">
                                            <i class="far fa-eye"></i>
                                        </button>
                                        <a href='<%# ResolveUrl("~/Admin/AddTour.aspx?id=" + Eval("TourId")) %>' class="action-btn" title="Edit Tour">
                                            <i class="far fa-edit"></i>
                                        </a>
                                        <asp:LinkButton ID="btnToggle" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("TourId") %>'
                                            CssClass='<%# Eval("Status").ToString() == "Active" ? "action-btn" : "action-btn action-btn-activate" %>'
                                            ToolTip='<%# Eval("Status").ToString() == "Active" ? "Deactivate" : "Activate" %>'>
                                            <i class='<%# Eval("Status").ToString() == "Active" ? "fas fa-ban" : "fas fa-check" %>'></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteTour" CommandArgument='<%# Eval("TourId") %>'
                                            CssClass="action-btn action-btn-delete" ToolTip="Delete Tour"
                                            OnClientClick="return confirm('Are you sure you want to delete this tour package?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoTours" runat="server" Visible="false">
                        <tr>
                            <td colspan="6" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-search" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No tour packages found</div>
                                <div style="font-size: 0.82rem;">Click "+ Add New Tour" to create your first package.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <span class="pagination-count"><asp:Label ID="lblTourCount" runat="server">Showing 0 tours</asp:Label></span>
            </div>
        </div>
    </div>
</asp:Content>

<%@ Page Title="Tour Schedules" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="TourSchedules.aspx.cs" Inherits="Admin_TourSchedules" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .status-badge-upcoming { background-color: #dbeafe !important; color: #1e40af !important; }
        .status-badge-upcoming .status-dot { background-color: #3b82f6 !important; }
        .status-badge-ongoing { background-color: #fef3c7 !important; color: #b45309 !important; }
        .status-badge-ongoing .status-dot { background-color: #f59e0b !important; }
        .status-badge-completed { background-color: #f1f5f9 !important; color: #475569 !important; }
        .status-badge-completed .status-dot { background-color: #64748b !important; }
        .btn-status-toggle {
            cursor: pointer;
            border: none;
            background: transparent;
            padding: 0;
            display: inline-block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Tour Schedules
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Card Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Manage Schedules &amp; Inventory</h2>
                <p class="admin-page-subheading">Organize departure dates, assign seat capacity, and manage schedule availability.</p>
            </div>
            <div>
                <a href='<%= ResolveUrl("~/Admin/AddSchedule.aspx") %>' class="btn-admin-add">+ Add New Schedule</a>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper" style="width: 320px;">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtScheduleSearch" runat="server" CssClass="admin-search-input" placeholder="Search by tour name or location..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlTourFilter" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Filter by Tour Package..." Value="" />
                </asp:DropDownList>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlScheduleStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All" Value="" />
                    <asp:ListItem Text="Upcoming" Value="Upcoming" />
                    <asp:ListItem Text="Ongoing" Value="Ongoing" />
                    <asp:ListItem Text="Completed" Value="Completed" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Schedules Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>SCH ID</th>
                        <th>TOUR PACKAGE</th>
                        <th>LOCATION</th>
                        <th>DATES &amp; TIMING</th>
                        <th>INVENTORY</th>
                        <th>PRICE OVERRIDE</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptSchedules" runat="server" OnItemCommand="rptSchedules_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td style="font-weight: 700; color: #2563eb;">SCH-<%# Eval("ScheduleId") %></td>
                                <td style="font-weight: 600; color: #111827;"><%# Eval("TourName") %></td>
                                <td style="color: #64748b;"><%# Eval("Location") %></td>
                                <td style="color: #64748b;"><%# FormatScheduleDates(Eval("DepartureDate"), Eval("ReturnDate")) %></td>
                                <td style="font-weight: 600; color: #111827;">
                                    <%# Eval("AvailableSeats") %> / <%# Eval("TotalSeats") %> seats
                                </td>
                                <td style="color: #059669; font-weight: 600;">
                                    <%# Eval("PriceOverride") != DBNull.Value && Convert.ToDecimal(Eval("PriceOverride")) > 0 ? "₹ " + string.Format("{0:N0}", Eval("PriceOverride")) : "Default" %>
                                </td>
                                <td>
                                    <asp:LinkButton ID="btnToggleStatus" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("ScheduleId") %>' CssClass="btn-status-toggle" ToolTip="Click to cycle status (Upcoming -> Ongoing -> Completed)">
                                        <span class='status-pill <%# GetStatusBadgeClass(Eval("Status")) %>'>
                                            <span class="status-dot"></span><%# Eval("Status") %>
                                        </span>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <button type="button" class="action-btn" title="View Schedule Details"
                                            data-title='<%# Eval("TourName") %> (SCH-<%# Eval("ScheduleId") %>)'
                                            data-id='SCH-<%# Eval("ScheduleId") %>'
                                            data-location='<%# Eval("Location") %>'
                                            data-lbl1="Tour Package"
                                            data-duration='<%# FormatScheduleDates(Eval("DepartureDate"), Eval("ReturnDate")) %>'
                                            data-lbl2="Dates"
                                            data-price='<%# Eval("AvailableSeats") %> / <%# Eval("TotalSeats") %> Seats Available'
                                            data-lbl3="Inventory"
                                            data-category='<%# Eval("Status") %>'
                                            data-lbl4="Status"
                                            data-status='<%# Eval("Status") %>'
                                            data-img='<%# ResolveUrl(Eval("CoverImage").ToString()) %>'
                                            data-desctitle="Schedule Summary"
                                            data-overview='<%# "Active schedule for " + Eval("TourName") + " departing " + (Eval("DepartureDate") != DBNull.Value ? Convert.ToDateTime(Eval("DepartureDate")).ToString("dd MMM yyyy") : "") + ". Total capacity: " + Eval("TotalSeats") + " seats." %>'
                                            onclick="openTourModalFromBtn(this)">
                                            <i class="far fa-eye"></i>
                                        </button>
                                        <asp:LinkButton ID="btnDeleteSchedule" runat="server" CommandName="DeleteSchedule" CommandArgument='<%# Eval("ScheduleId") %>' CssClass="action-btn action-btn-delete" ToolTip="Delete Schedule" OnClientClick="return confirm('Are you sure you want to delete this schedule?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoSchedules" runat="server" Visible="false">
                        <tr>
                            <td colspan="8" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-calendar-times" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No tour schedules found</div>
                                <div style="font-size: 0.82rem;">Create a new schedule or adjust your search filters.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <asp:Label ID="lblScheduleCount" runat="server" CssClass="pagination-count" Text="Showing 0 schedules" />
            </div>
        </div>
    </div>
</asp:Content>

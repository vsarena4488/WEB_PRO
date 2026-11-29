<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Admin_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- 3 KPI Cards -->
    <style type="text/css">
        .admin-kpi-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 24px;
            margin-bottom: 32px;
        }
        @media (max-width: 900px) {
            .admin-kpi-grid {
                grid-template-columns: 1fr;
                gap: 16px;
            }
        }
        .dashboard-table th {
            white-space: nowrap;
        }
        .dashboard-table td {
            white-space: nowrap;
        }
    </style>

    <div class="admin-kpi-grid">
        <!-- KPI 1: Total Users -->
        <div class="card" style="display: flex; align-items: center; gap: 20px; padding: 22px 24px; border-radius: 14px;">
            <div style="width: 52px; height: 52px; border-radius: 12px; background-color: #EFF6FF; color: #2563EB; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <svg class="icon-svg" style="width: 26px; height: 26px;" viewBox="0 0 24 24"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
            </div>
            <div>
                <div style="font-size: 13px; font-weight: 500; color: var(--text-muted); margin-bottom: 2px;">Total Users</div>
                <div style="font-size: 30px; font-weight: 700; color: var(--text-heading); line-height: 1.1;"><asp:Label ID="lblTotalUsers" runat="server" Text="3"></asp:Label></div>
            </div>
        </div>

        <!-- KPI 2: Active Tours -->
        <div class="card" style="display: flex; align-items: center; gap: 20px; padding: 22px 24px; border-radius: 14px;">
            <div style="width: 52px; height: 52px; border-radius: 12px; background-color: #FAF5FF; color: #7C3AED; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <svg class="icon-svg" style="width: 26px; height: 26px;" viewBox="0 0 24 24"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"></polygon></svg>
            </div>
            <div>
                <div style="font-size: 13px; font-weight: 500; color: var(--text-muted); margin-bottom: 2px;">Active Tours</div>
                <div style="font-size: 30px; font-weight: 700; color: var(--text-heading); line-height: 1.1;"><asp:Label ID="lblActiveTours" runat="server" Text="6"></asp:Label></div>
            </div>
        </div>

        <!-- KPI 3: Total Bookings -->
        <div class="card" style="display: flex; align-items: center; gap: 20px; padding: 22px 24px; border-radius: 14px;">
            <div style="width: 52px; height: 52px; border-radius: 12px; background-color: #FFF7ED; color: #EA580C; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <svg class="icon-svg" style="width: 26px; height: 26px;" viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
            </div>
            <div>
                <div style="font-size: 13px; font-weight: 500; color: var(--text-muted); margin-bottom: 2px;">Total Bookings</div>
                <div style="font-size: 30px; font-weight: 700; color: var(--text-heading); line-height: 1.1;"><asp:Label ID="lblTotalBookings" runat="server" Text="2"></asp:Label></div>
            </div>
        </div>
    </div>

    <!-- Section 1: Recently Registered Users -->
    <div class="card" style="padding: 24px; margin-bottom: 32px; border-radius: 14px;">
        <div class="card-section-header" style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px;">
            <h3 class="card-section-title" style="font-size: 1.15rem; font-weight: 700; color: #0f172a; margin: 0;">Recently Registered Users</h3>
            <a href='<%= ResolveUrl("~/Admin/Users.aspx") %>' class="kpi-link" style="font-weight: 600; font-size: 0.85rem; color: #2563eb; text-decoration: none;">View All Users &rarr;</a>
        </div>

        <div class="table-responsive" style="border: none;">
            <table class="data-table dashboard-table">
                <thead>
                    <tr>
                        <th>USER ID</th>
                        <th>NAME</th>
                        <th>EMAIL ADDRESS</th>
                        <th>MOBILE NUMBER</th>
                        <th>LOCATION</th>
                        <th>STATUS</th>
                        <th>ACTION</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRecentUsers" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="font-semibold" style="color: #0f172a;"><%# Eval("UserId") %></td>
                                <td style="font-weight: 500;"><%# Eval("FullName") %></td>
                                <td style="color: #64748b;"><%# Eval("Email") %></td>
                                <td><%# Eval("Phone") != DBNull.Value && !string.IsNullOrEmpty(Eval("Phone").ToString()) ? Eval("Phone") : "-" %></td>
                                <td><%# Eval("Address") != DBNull.Value && !string.IsNullOrEmpty(Eval("Address").ToString()) ? Eval("Address") : "-" %></td>
                                <td>
                                    <span class='status-pill <%# Eval("Status").ToString() == "Active" ? "status-active" : "status-inactive" %>'>
                                        <span class="status-dot"></span><%# Eval("Status") %>
                                    </span>
                                </td>
                                <td><a href='<%= ResolveUrl("~/Admin/Users.aspx") %>' class="btn btn-secondary btn-sm" style="border-radius: 6px; font-weight: 500; padding: 5px 12px;">View Users</a></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoRecentUsers" runat="server" Visible="false">
                        <tr>
                            <td colspan="7" style="text-align: center; color: #94a3b8; padding: 24px;">No registered users found.</td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Section 2: Recent Booking Requests -->
    <div class="card" style="padding: 24px; border-radius: 14px;">
        <div class="card-section-header" style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px;">
            <h3 class="card-section-title" style="font-size: 1.15rem; font-weight: 700; color: #0f172a; margin: 0;">Recent Booking Requests</h3>
            <a href='<%= ResolveUrl("~/Admin/Bookings.aspx") %>' class="kpi-link" style="font-weight: 600; font-size: 0.85rem; color: #2563eb; text-decoration: none;">View All &rarr;</a>
        </div>

        <div class="table-responsive" style="border: none;">
            <table class="data-table dashboard-table">
                <thead>
                    <tr>
                        <th>BOOKING ID</th>
                        <th>CUSTOMER</th>
                        <th>TOUR PACKAGE</th>
                        <th>TRAVEL DATE</th>
                        <th>AMOUNT</th>
                        <th>STATUS</th>
                        <th>ACTION</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRecentBookings" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="font-semibold text-primary" style="font-weight: 700; color: #2563eb;"><%# Eval("BookingCode") %></td>
                                <td style="font-weight: 500;"><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                                <td style="color: #0f172a; font-weight: 500;"><%# Eval("TourName") %></td>
                                <td style="color: #64748b;"><%# FormatDate(Eval("DepartureDate")) %></td>
                                <td class="font-semibold" style="font-weight: 700;">&#8377;<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %></td>
                                <td><span class='status-pill <%# GetStatusClass(Eval("BookingStatus")) %>'><span class="status-dot"></span><%# Eval("BookingStatus") %></span></td>
                                <td>
                                    <a href='<%= ResolveUrl("~/Admin/Bookings.aspx") %>' class="btn btn-secondary btn-sm" style="border-radius: 6px; font-weight: 500; padding: 5px 12px;">Manage</a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoRecentBookings" runat="server" Visible="false">
                        <tr>
                            <td colspan="7" style="text-align: center; color: #94a3b8; padding: 24px;">No bookings found.</td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>

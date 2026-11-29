<%@ Page Title="Users" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Users.aspx.cs" Inherits="Admin_Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .user-initials-badge {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            background: #e0e7ff;
            color: #2563eb;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 0.75rem;
            font-weight: 700;
        }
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
    Users
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Card Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Manage Traveler Accounts</h2>
                <p class="admin-page-subheading">View registered users, track booking history, and manage account access statuses.</p>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper" style="width: 340px;">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtUserSearch" runat="server" CssClass="admin-search-input" placeholder="Search by name, email, phone, or location..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlUserStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All Users" Value="" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Users Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>USER ID</th>
                        <th>CUSTOMER</th>
                        <th>CONTACT INFO</th>
                        <th>LOCATION</th>
                        <th>BOOKINGS</th>
                        <th>JOINED DATE</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td style="font-weight: 700; color: #2563eb;">USR-<%# Eval("UserId") %></td>
                                <td>
                                    <div style="display: flex; align-items: center; gap: 10px;">
                                        <div class="user-initials-badge"><%# GetInitials(Eval("FullName")) %></div>
                                        <span style="font-weight: 600; color: #111827;"><%# Eval("FullName") %></span>
                                    </div>
                                </td>
                                <td>
                                    <div style="color: #111827; font-weight: 500;"><%# Eval("Email") %></div>
                                    <div style="font-size: 0.78rem; color: #94a3b8;"><%# Eval("Phone") != DBNull.Value && !string.IsNullOrEmpty(Eval("Phone").ToString()) ? Eval("Phone") : "No phone" %></div>
                                </td>
                                <td style="color: #64748b;">
                                    <%# Eval("Address") != DBNull.Value && !string.IsNullOrEmpty(Eval("Address").ToString()) ? Eval("Address") : "Not specified" %>
                                </td>
                                <td style="font-weight: 600; color: #111827;">
                                    <%# Eval("BookingCount") %> bookings
                                </td>
                                <td style="color: #64748b;">
                                    <%# Eval("CreatedAt") != DBNull.Value ? Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") : "-" %>
                                </td>
                                <td>
                                    <asp:LinkButton ID="btnToggle" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("UserId") %>' CssClass="btn-status-toggle" ToolTip="Click to toggle Active / Inactive status">
                                        <span class='status-pill <%# Eval("Status").ToString().ToLower() == "active" ? "status-active" : "status-inactive" %>'>
                                            <span class="status-dot"></span><%# Eval("Status") %>
                                        </span>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <!-- View Details Modal -->
                                        <button type="button" class="action-btn" title="View Profile"
                                            data-title='Customer USR-<%# Eval("UserId") %> Profile'
                                            data-id='USR-<%# Eval("UserId") %>'
                                            data-location='<%# Eval("Address") != DBNull.Value ? Eval("Address") : "India" %>'
                                            data-lbl1="Registered Name"
                                            data-duration='<%# Eval("FullName") %>'
                                            data-lbl2="Contact Email"
                                            data-price='<%# Eval("Email") %>'
                                            data-lbl3="Phone Number"
                                            data-category='<%# Eval("Phone") %>'
                                            data-lbl4="Total Bookings"
                                            data-status='<%# Eval("Status") %>'
                                            data-img='<%= ResolveUrl("~/Assets/images/logo.png") %>'
                                            data-desctitle="User Account Information"
                                            data-overview='<%# "Full Name: " + Eval("FullName") + " | Email: " + Eval("Email") + " | Phone: " + Eval("Phone") + " | Address: " + Eval("Address") + " | Total Bookings: " + Eval("BookingCount") %>'
                                            data-inclusions='<%# "Account ID: USR-" + Eval("UserId") + "|Status: " + Eval("Status") + "|Registration Date: " + (Eval("CreatedAt") != DBNull.Value ? Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy hh:mm tt") : "N/A") %>'
                                            data-link='<%= ResolveUrl("~/Admin/Users.aspx") %>'
                                            data-actiontext="Close Profile"
                                            onclick="openTourModalFromBtn(this)">
                                            <i class="far fa-eye"></i>
                                        </button>

                                        <!-- Toggle Status button -->
                                        <asp:LinkButton ID="btnBan" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("UserId") %>' CssClass="action-btn" ToolTip="Toggle Account Status">
                                            <i class='<%# Eval("Status").ToString().ToLower() == "active" ? "fas fa-ban" : "fas fa-check" %>'></i>
                                        </asp:LinkButton>

                                        <!-- Delete User -->
                                        <asp:LinkButton ID="btnDeleteUser" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("UserId") %>' CssClass="action-btn action-btn-delete" ToolTip="Delete User Account" OnClientClick="return confirm('Permanently delete this user and all related records?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoUsers" runat="server" Visible="false">
                        <tr>
                            <td colspan="8" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-users-slash" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No traveler accounts found</div>
                                <div style="font-size: 0.82rem;">Adjust your search query or status filter.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <asp:Label ID="lblUserCount" runat="server" CssClass="pagination-count" Text="Showing 0 users" />
            </div>
        </div>
    </div>
</asp:Content>

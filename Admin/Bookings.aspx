<%@ Page Title="Bookings" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Bookings.aspx.cs" Inherits="Admin_Bookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .status-badge-confirmed { background-color: #dcfce7 !important; color: #15803d !important; }
        .status-badge-confirmed .status-dot { background-color: #22c55e !important; }
        .status-badge-pending { background-color: #fef3c7 !important; color: #b45309 !important; }
        .status-badge-pending .status-dot { background-color: #f59e0b !important; }
        .status-badge-cancelled { background-color: #fee2e2 !important; color: #b91c1c !important; }
        .status-badge-cancelled .status-dot { background-color: #ef4444 !important; }
        .btn-action-icon {
            border: none;
            background: #f1f5f9;
            color: #475569;
            width: 32px;
            height: 32px;
            border-radius: 6px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.2s;
            text-decoration: none;
        }
        .btn-action-icon:hover {
            background: #e2e8f0;
            color: #1e293b;
        }
        .btn-action-confirm:hover {
            background: #dcfce7;
            color: #15803d;
        }
        .btn-action-cancel:hover {
            background: #fee2e2;
            color: #b91c1c;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Bookings
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Card Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Manage Customer Bookings</h2>
                <p class="admin-page-subheading">View, confirm, and manage all traveler reservations and payment statuses.</p>
            </div>
            <div>
                <a href='<%= ResolveUrl("~/User/BrowseTours.aspx") %>' target="_blank" class="btn-admin-add">+ Create Booking</a>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper" style="width: 320px;">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtBookingSearch" runat="server" CssClass="admin-search-input" placeholder="Search by ID, customer, phone, or tour..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlPackageFilter" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Tour Packages" Value="" />
                </asp:DropDownList>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All" Value="" />
                    <asp:ListItem Text="Confirmed" Value="Confirmed" />
                    <asp:ListItem Text="Pending" Value="Pending" />
                    <asp:ListItem Text="Cancelled" Value="Cancelled" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Bookings Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>BOOKING ID</th>
                        <th>CUSTOMER DETAILS</th>
                        <th>TOUR &amp; TRAVEL DATE</th>
                        <th>PAX</th>
                        <th>TOTAL AMOUNT</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td class="font-semibold" style="color: #2563eb; font-weight: 700;">
                                    <%# Eval("BookingCode") %>
                                </td>
                                <td>
                                    <div style="font-weight: 600; color: #111827;">
                                        <%# Eval("FirstName") %> <%# Eval("LastName") %>
                                    </div>
                                    <div style="font-size: 0.78rem; color: #94a3b8;">
                                        <%# Eval("Phone") %>
                                    </div>
                                    <div style="font-size: 0.75rem; color: #64748b;">
                                        <%# Eval("Email") %>
                                    </div>
                                </td>
                                <td>
                                    <div style="font-weight: 500; color: #111827;">
                                        <%# Eval("TourName") %>
                                    </div>
                                    <div style="font-size: 0.78rem; color: #64748b;">
                                        <%# FormatBookingDates(Eval("DepartureDate"), Eval("ReturnDate")) %>
                                    </div>
                                </td>
                                <td style="color: #64748b; font-weight: 500;">
                                    <%# Eval("Adults") %> Adults<%# Convert.ToInt32(Eval("Children")) > 0 ? ", " + Eval("Children") + " Kids" : "" %>
                                </td>
                                <td>
                                    <div style="font-weight: 700; color: #111827;">
                                        ₹<%# string.Format("{0:N0}", Eval("TotalAmount")) %>
                                    </div>
                                    <div style='font-size: 0.75rem; font-weight: 600; color: <%# Eval("PaymentStatus").ToString().ToLower() == "paid" ? "#16a34a" : "#d97706" %>;'>
                                        <%# Eval("PaymentStatus") %> (<%# Eval("PaymentMethod") %>)
                                    </div>
                                </td>
                                <td>
                                    <span class='status-pill <%# GetStatusBadgeClass(Eval("BookingStatus")) %>'>
                                        <span class="status-dot"></span><%# Eval("BookingStatus") %>
                                    </span>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <!-- View Modal -->
                                        <button type="button" class="action-btn" title="View Booking Details"
                                            data-title='Booking <%# Eval("BookingCode") %> Details'
                                            data-id='<%# Eval("BookingCode") %>'
                                            data-location='<%# Eval("TourName") %>'
                                            data-lbl1="Tour Package"
                                            data-duration='<%# FormatBookingDates(Eval("DepartureDate"), Eval("ReturnDate")) %>'
                                            data-lbl2="Travel Dates"
                                            data-price='<%# "₹" + string.Format("{0:N0}", Eval("TotalAmount")) + " (" + Eval("PaymentStatus") + ")" %>'
                                            data-lbl3="Payment"
                                            data-category='<%# Eval("FirstName") + " " + Eval("LastName") + " (" + Eval("Adults") + " Adults)" %>'
                                            data-lbl4="Customer"
                                            data-status='<%# Eval("BookingStatus") %>'
                                            data-img='<%# ResolveUrl(Eval("CoverImage").ToString()) %>'
                                            data-desctitle="Booking Summary & Customer Information"
                                            data-overview='<%# "Customer: " + Eval("FirstName") + " " + Eval("LastName") + " | Phone: " + Eval("Phone") + " | Email: " + Eval("Email") + " | Package: " + Eval("TourName") + " | Total Amount: ₹" + string.Format("{0:N0}", Eval("TotalAmount")) + " | Requests: " + (Eval("SpecialRequests") != DBNull.Value ? Eval("SpecialRequests") : "None") %>'
                                            data-inclusions='<%# "Confirmed Booking Reference: " + Eval("BookingCode") + "|Payment: " + Eval("PaymentStatus") + " via " + Eval("PaymentMethod") + "|Passengers: " + Eval("Adults") + " Adults, " + Eval("Children") + " Children|Booking Placed: " + Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy hh:mm tt") %>'
                                            data-link='<%= ResolveUrl("~/Admin/Bookings.aspx") %>'
                                            data-actiontext="Close Details"
                                            onclick="openTourModalFromBtn(this)">
                                            <i class="far fa-eye"></i>
                                        </button>

                                        <!-- Quick Confirm if not confirmed -->
                                        <asp:LinkButton ID="btnConfirm" runat="server" CommandName="ConfirmBooking" CommandArgument='<%# Eval("BookingId") %>' CssClass="btn-action-icon btn-action-confirm" ToolTip="Confirm Booking & Mark Paid" Visible='<%# Eval("BookingStatus").ToString() != "Confirmed" %>'>
                                            <i class="fas fa-check"></i>
                                        </asp:LinkButton>

                                        <!-- Quick Cancel if not cancelled -->
                                        <asp:LinkButton ID="btnCancel" runat="server" CommandName="CancelBooking" CommandArgument='<%# Eval("BookingId") %>' CssClass="btn-action-icon btn-action-cancel" ToolTip="Cancel Booking" OnClientClick="return confirm('Are you sure you want to cancel this booking?');" Visible='<%# Eval("BookingStatus").ToString() != "Cancelled" %>'>
                                            <i class="fas fa-times"></i>
                                        </asp:LinkButton>

                                        <!-- Delete Record -->
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteBooking" CommandArgument='<%# Eval("BookingId") %>' CssClass="action-btn action-btn-delete" ToolTip="Delete Booking Record" OnClientClick="return confirm('Delete this booking permanently?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoBookings" runat="server" Visible="false">
                        <tr>
                            <td colspan="7" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-ticket-alt" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No customer bookings found</div>
                                <div style="font-size: 0.82rem;">Adjust your filters or wait for new bookings from customers.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <asp:Label ID="lblBookingCount" runat="server" CssClass="pagination-count" Text="Showing 0 bookings" />
            </div>
        </div>
    </div>
</asp:Content>

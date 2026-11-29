<%@ Page Title="My Bookings" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="MyBookings.aspx.cs" Inherits="User_MyBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function downloadTicket(code, tour, amount, status) {
            var printWin = window.open('', '_blank', 'width=650,height=500');
            printWin.document.write('<html><head><title>Booking Ticket - ' + code + '</title>');
            printWin.document.write('<style>body{font-family:Arial,sans-serif;padding:30px;color:#1e293b;} .ticket{border:2px dashed #2563eb;border-radius:12px;padding:24px;background:#f8fafc;} h2{color:#2563eb;margin-top:0;} .row{display:flex;justify-content:space-between;margin:12px 0;padding-bottom:8px;border-bottom:1px solid #e2e8f0;} .label{color:#64748b;font-weight:600;} .val{font-weight:700;} .status{color:#16a34a;font-weight:700;}</style>');
            printWin.document.write('</head><body>');
            printWin.document.write('<div class="ticket">');
            printWin.document.write('<h2>Tour Travel E-Ticket Confirmation</h2>');
            printWin.document.write('<div class="row"><span class="label">Booking Code:</span><span class="val">' + code + '</span></div>');
            printWin.document.write('<div class="row"><span class="label">Tour Package:</span><span class="val">' + tour + '</span></div>');
            printWin.document.write('<div class="row"><span class="label">Total Paid:</span><span class="val">₹' + amount + '</span></div>');
            printWin.document.write('<div class="row"><span class="label">Payment Status:</span><span class="status">' + status + '</span></div>');
            printWin.document.write('<div style="text-align:center;margin-top:24px;"><button onclick="window.print()" style="padding:10px 20px;background:#2563eb;color:#fff;border:none;border-radius:6px;cursor:pointer;font-weight:600;">Print Ticket</button></div>');
            printWin.document.write('</div></body></html>');
            printWin.document.close();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    My Bookings
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Success Alert if redirected from payment -->
    <asp:Panel ID="pnlBookingSuccess" runat="server" Visible="false" CssClass="badge badge-confirmed" style="padding: 14px 20px; font-size: 14px; margin-bottom: 24px; width: 100%; border-radius: var(--radius-md); display:flex; align-items:center;">
        <svg class="icon-svg" style="width:18px; height:18px; margin-right:8px;" viewBox="0 0 24 24"><polyline points="20 6 9 17 4 12"></polyline></svg>
        <asp:Label ID="lblSuccessMsg" runat="server" Text="Payment Successful! Your tour booking has been confirmed."></asp:Label>
    </asp:Panel>

    <!-- Filter Tabs -->
    <div style="display: flex; gap: 10px; margin-bottom: 24px;">
        <button type="button" class="btn btn-primary js-filter-tab active" data-filter="all">All Bookings</button>
        <button type="button" class="btn btn-secondary js-filter-tab" data-filter="upcoming">Upcoming</button>
        <button type="button" class="btn btn-secondary js-filter-tab" data-filter="completed">Completed</button>
        <button type="button" class="btn btn-secondary js-filter-tab" data-filter="cancelled">Cancelled</button>
    </div>

    <!-- Booking Cards List -->
    <div class="bookings-list">
        <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
            <ItemTemplate>
                <div class="booking-item-card js-filterable-item" data-category='<%# GetCategory(Eval("BookingStatus")) %>'>
                    <img src='<%# ResolveUrl(Eval("CoverImage").ToString()) %>' alt='<%# Eval("TourName") %>' class="booking-item-thumb" />
                    <div class="booking-item-details">
                        <h3 style="font-size: 18px; font-weight: 700; color: var(--text-heading); margin-bottom: 4px;"><%# Eval("TourName") %></h3>
                        <div style="font-size: 13px; color: var(--text-muted); margin-bottom: 8px;">
                            Booking ID: <strong class="text-primary"><%# Eval("BookingCode") %></strong>
                        </div>
                        <div class="booking-item-meta">
                            <span style="display: flex; align-items: center; gap: 6px;">
                                <svg class="icon-svg" style="width:14px; height:14px;" viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                <%# FormatDates(Eval("DepartureDate"), Eval("ReturnDate")) %>
                            </span>
                            <span style="display: flex; align-items: center; gap: 6px;">
                                <svg class="icon-svg" style="width:14px; height:14px;" viewBox="0 0 24 24"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle></svg>
                                <%# Eval("Adults") %> Adult<%# Convert.ToInt32(Eval("Adults")) > 1 ? "s" : "" %><%# Convert.ToInt32(Eval("Children")) > 0 ? ", " + Eval("Children") + " Child" : "" %>
                            </span>
                        </div>
                    </div>

                    <div class="booking-item-actions">
                        <div>
                            <span class='badge <%# GetStatusBadgeClass(Eval("BookingStatus"), Eval("PaymentStatus")) %>'>
                                <span class="badge-dot"></span><%# Eval("BookingStatus") %>
                            </span>
                        </div>
                        <div style="text-align: right;">
                            <div style="font-size: 11px; color: var(--text-muted);">Total Amount</div>
                            <div style="font-size: 20px; font-weight: 700; color: var(--primary);">₹<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %>/-</div>
                            <div style="font-size: 11px; color: #16a34a; font-weight:600;"><%# Eval("PaymentStatus") %> (<%# Eval("PaymentMethod") %>)</div>
                        </div>
                        <div style="display: flex; gap: 10px; margin-top: 6px;">
                            <%# Eval("BookingStatus").ToString() != "Cancelled" ? "<asp:LinkButton ID='btnCancel' runat='server' CommandName='CancelBooking' CommandArgument='" + Eval("BookingId") + "' CssClass='btn btn-secondary btn-sm' OnClientClick=\"return confirm('Are you sure you want to cancel booking " + Eval("BookingCode") + "?');\">Cancel Booking</asp:LinkButton>" : "" %>
                            <a href="javascript:void(0)" onclick='downloadTicket("<%# Eval("BookingCode") %>", "<%# Eval("TourName") %>", "<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %>", "<%# Eval("PaymentStatus") %>")' class="btn btn-primary btn-sm">Download Ticket</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlNoBookings" runat="server" Visible="false" style="text-align:center; padding: 48px 24px; background:#fff; border-radius:12px; border:1px solid var(--border-color);">
            <div style="font-size: 48px; margin-bottom: 12px; color: #2563eb;"><i class="fas fa-umbrella-beach"></i></div>
            <h3 style="font-size: 18px; font-weight: 700; margin-bottom: 6px;">No Bookings Found</h3>
            <p style="color: var(--text-muted); font-size: 14px; margin-bottom: 20px;">You haven't made any tour reservations yet. Explore our curated destinations!</p>
            <a href='<%= ResolveUrl("~/User/BrowseTours.aspx") %>' class="btn btn-primary">Browse Tours</a>
        </asp:Panel>
    </div>
</asp:Content>


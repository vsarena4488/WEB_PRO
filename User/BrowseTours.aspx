<%@ Page Title="Browse Tours" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="BrowseTours.aspx.cs" Inherits="User_BrowseTours" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .wishlist-toggle-btn {
            position: absolute;
            top: 10px;
            right: 10px;
            width: 34px;
            height: 34px;
            border-radius: 50%;
            background: rgba(255, 255, 255, 0.92);
            border: 1px solid #e2e8f0;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.2s ease;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
            z-index: 5;
        }
        .wishlist-toggle-btn:hover {
            transform: scale(1.08);
            background: #ffffff;
        }
        .wishlist-toggle-btn.is-active i {
            color: #ef4444 !important;
        }
        .wishlist-toggle-btn i {
            color: #94a3b8;
            font-size: 14px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Browse Tours
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Filter Bar -->
    <div class="browse-filter-bar">
        <div class="browse-search-row">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by tour name, location, or description..."></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
        </div>

        <div class="browse-filters-row">
            <div class="browse-filter-item">
                <asp:DropDownList ID="ddlDestination" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Destinations" Value="" />
                </asp:DropDownList>
            </div>

            <div class="browse-filter-item">
                <asp:DropDownList ID="ddlPrice" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Prices" Value="" />
                    <asp:ListItem Text="Under ₹10,000" Value="1" />
                    <asp:ListItem Text="₹10,000 - ₹20,000" Value="2" />
                    <asp:ListItem Text="Above ₹20,000" Value="3" />
                </asp:DropDownList>
            </div>

            <div class="browse-filter-item">
                <asp:DropDownList ID="ddlDuration" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Durations" Value="" />
                    <asp:ListItem Text="3 - 4 Days" Value="short" />
                    <asp:ListItem Text="5 - 6 Days" Value="medium" />
                    <asp:ListItem Text="7+ Days" Value="long" />
                </asp:DropDownList>
            </div>

            <div class="browse-filter-item">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Categories" Value="" />
                </asp:DropDownList>
            </div>

            <div>
                <asp:LinkButton ID="btnReset" runat="server" CssClass="btn-icon" ToolTip="Reset Filters" OnClick="btnReset_Click">
                    <svg class="icon-svg" viewBox="0 0 24 24"><path d="M23 4v6h-6"></path><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"></path></svg>
                </asp:LinkButton>
            </div>
        </div>
    </div>

    <!-- Tours Count Header -->
    <div style="font-size: 13px; color: var(--text-muted); margin-bottom: 20px;">
        <asp:Label ID="lblTourCount" runat="server" Text="Showing all tours"></asp:Label>
    </div>

    <!-- Dynamic Tours Grid -->
    <div class="tours-grid-3">
        <asp:Repeater ID="rptTours" runat="server" OnItemCommand="rptTours_ItemCommand">
            <ItemTemplate>
                <div class="tour-card">
                    <div class="tour-card-image-box">
                        <asp:LinkButton ID="btnWishlist" runat="server" CommandName="ToggleWishlist" CommandArgument='<%# Eval("TourId") %>' CssClass='<%# "wishlist-toggle-btn " + (Convert.ToInt32(Eval("IsInWishlist")) == 1 ? "is-active" : "") %>' ToolTip='<%# Convert.ToInt32(Eval("IsInWishlist")) == 1 ? "Remove from Wishlist" : "Save to Wishlist" %>'>
                            <i class='<%# Convert.ToInt32(Eval("IsInWishlist")) == 1 ? "fas fa-heart" : "far fa-heart" %>'></i>
                        </asp:LinkButton>
                        <img src='<%# ResolveUrl(Eval("CoverImage").ToString()) %>' alt='<%# Eval("TourName") %>' />
                    </div>
                    <h3 class="tour-card-title"><%# Eval("TourName") %></h3>
                    <p class="tour-card-duration"><%# Eval("Duration") %></p>
                    <div class="tour-card-bottom">
                        <span class="tour-card-price"><%# string.Format("{0:N0}", Eval("BasePrice")) %> /-</span>
                        <a href='<%# ResolveUrl("~/User/TourDetails.aspx?tourId=" + Eval("TourId")) %>' class="btn btn-outline btn-sm">View Details</a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlNoTours" runat="server" Visible="false" style="text-align: center; padding: 60px 20px; background: #ffffff; border-radius: 16px; border: 1px solid #e2e8f0; margin-top: 10px;">
        <i class="fas fa-compass" style="font-size: 2.5rem; color: #cbd5e1; margin-bottom: 14px; display: block;"></i>
        <h3 style="font-size: 1.15rem; font-weight: 700; color: #334155; margin-bottom: 6px;">No tours match your search criteria</h3>
        <p style="font-size: 0.9rem; color: #94a3b8; margin-bottom: 20px;">Try adjusting your destination, category, or budget filters.</p>
        <asp:Button ID="btnResetEmpty" runat="server" Text="Reset All Filters" CssClass="btn btn-primary" OnClick="btnReset_Click" />
    </asp:Panel>
</asp:Content>

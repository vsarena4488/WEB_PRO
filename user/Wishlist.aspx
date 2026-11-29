<%@ Page Title="Wishlist" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="Wishlist.aspx.cs" Inherits="User_Wishlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .wishlist-remove-btn {
            position: absolute;
            top: 10px;
            right: 10px;
            width: 34px;
            height: 34px;
            border-radius: 50%;
            background: rgba(255, 255, 255, 0.94);
            border: 1px solid #fee2e2;
            color: #ef4444;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.2s ease;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
            z-index: 5;
        }
        .wishlist-remove-btn:hover {
            transform: scale(1.08);
            background: #ef4444;
            color: #ffffff;
            border-color: #ef4444;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Wishlist
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div style="font-size: 20px; font-weight: 700; color: var(--text-heading); margin-bottom: 24px; display: flex; align-items: center; gap: 8px;">
        Your Saved Tours <asp:Label ID="lblItemCount" runat="server" style="font-size: 15px; font-weight: 500; color: var(--text-muted);">(0 items)</asp:Label>
    </div>

    <!-- Dynamic Wishlist Grid -->
    <div class="tours-grid-3">
        <asp:Repeater ID="rptWishlist" runat="server" OnItemCommand="rptWishlist_ItemCommand">
            <ItemTemplate>
                <div class="tour-card">
                    <div class="tour-card-image-box">
                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveWishlist" CommandArgument='<%# Eval("WishlistId") %>' CssClass="wishlist-remove-btn" ToolTip="Remove from Wishlist" OnClientClick="return confirm('Remove this tour from your wishlist?');">
                            <i class="fas fa-trash-alt"></i>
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

    <asp:Panel ID="pnlEmptyWishlist" runat="server" Visible="false" style="text-align: center; padding: 60px 20px; background: #ffffff; border-radius: 16px; border: 1px solid #e2e8f0; margin-top: 10px;">
        <i class="far fa-heart" style="font-size: 2.8rem; color: #cbd5e1; margin-bottom: 14px; display: block;"></i>
        <h3 style="font-size: 1.15rem; font-weight: 700; color: #334155; margin-bottom: 6px;">Your Wishlist is Empty</h3>
        <p style="font-size: 0.9rem; color: #94a3b8; margin-bottom: 20px;">Save holiday packages you love so you can quickly review and book them later.</p>
        <a href='<%= ResolveUrl("~/User/BrowseTours.aspx") %>' class="btn btn-primary">Explore Tours</a>
    </asp:Panel>
</asp:Content>

<%@ Page Title="Wishlist" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="Wishlist.aspx.cs" Inherits="User_Wishlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Wishlist
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div style="font-size: 20px; font-weight: 700; color: var(--text-heading); margin-bottom: 24px;">
        Your Saved Tours <span style="font-size: 15px; font-weight: 500; color: var(--text-muted);">(3 items)</span>
    </div>

    <div class="tours-grid-3">
        <!-- Wishlist Tour 1: Manali Tour -->
        <div class="tour-card" id="wish1">
            <div class="tour-card-image-box">
                <button type="button" class="wishlist-remove-btn" title="Remove from Wishlist" onclick="document.getElementById('wish1').style.display='none';">
                    <i class="fas fa-trash-alt"></i>
                </button>
                <img src='<%= ResolveUrl("~/Assets/images/manali.jpg") %>' alt="Manali Tour" />
            </div>
            <h3 class="tour-card-title">Manali Tour</h3>
            <p class="tour-card-duration">4 Days | 3 Nights</p>
            <div class="tour-card-bottom">
                <span class="tour-card-price">12,999 /-</span>
                <a href='<%= ResolveUrl("~/User/TourDetails.aspx?tourId=2") %>' class="btn btn-outline btn-sm">View Details</a>
            </div>
        </div>

        <!-- Wishlist Tour 2: Goa Beach Tour -->
        <div class="tour-card" id="wish2">
            <div class="tour-card-image-box">
                <button type="button" class="wishlist-remove-btn" title="Remove from Wishlist" onclick="document.getElementById('wish2').style.display='none';">
                    <i class="fas fa-trash-alt"></i>
                </button>
                <img src='<%= ResolveUrl("~/Assets/images/goa.jpg") %>' alt="Goa Beach Tour" />
            </div>
            <h3 class="tour-card-title">Goa Beach Tour</h3>
            <p class="tour-card-duration">3 Days | 2 Nights</p>
            <div class="tour-card-bottom">
                <span class="tour-card-price">8,999 /-</span>
                <a href='<%= ResolveUrl("~/User/TourDetails.aspx?tourId=1") %>' class="btn btn-outline btn-sm">View Details</a>
            </div>
        </div>

        <!-- Wishlist Tour 3: Rajasthan Tour -->
        <div class="tour-card" id="wish3">
            <div class="tour-card-image-box">
                <button type="button" class="wishlist-remove-btn" title="Remove from Wishlist" onclick="document.getElementById('wish3').style.display='none';">
                    <i class="fas fa-trash-alt"></i>
                </button>
                <img src='<%= ResolveUrl("~/Assets/images/rajasthan.jpg") %>' alt="Rajasthan Tour" />
            </div>
            <h3 class="tour-card-title">Rajasthan Tour</h3>
            <p class="tour-card-duration">6 Days | 5 Nights</p>
            <div class="tour-card-bottom">
                <span class="tour-card-price">18,999 /-</span>
                <a href='<%= ResolveUrl("~/User/TourDetails.aspx?tourId=4") %>' class="btn btn-outline btn-sm">View Details</a>
            </div>
        </div>
    </div>
</asp:Content>

<%@ Page Title="Offers & Promotions" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="Offers.aspx.cs" Inherits="User_Offers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .offer-code-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background: #f1f5f9;
            border: 1px dashed #cbd5e1;
            padding: 4px 10px;
            border-radius: 6px;
            font-size: 13px;
            font-weight: 700;
            color: #2563eb;
            cursor: pointer;
            margin-bottom: 12px;
            transition: all 0.15s;
        }
        .offer-code-pill:hover {
            background: #e0e7ff;
            border-color: #93c5fd;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Offers &amp; Promotions
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="offers-page-header">
        <h2 class="offers-page-title">Exclusive Offers &amp; Promo Codes</h2>
        <p class="offers-page-subtitle">Apply these promo codes during booking checkout to save instantly on your holiday packages.</p>
    </div>

    <!-- Dynamic Offers Grid -->
    <div class="offers-page-grid">
        <asp:Repeater ID="rptOffers" runat="server">
            <ItemTemplate>
                <div class="offer-card-item">
                    <div class="offer-card-thumb" style="background: linear-gradient(135deg, #eff6ff 0%, #dbeafe 100%); display: flex; align-items: center; justify-content: center;">
                        <i class="fas fa-tags" style="font-size: 2.8rem; color: #2563eb;"></i>
                    </div>
                    <div class="offer-card-info">
                        <h3 class="offer-info-title"><%# Eval("Title") %></h3>
                        <p class="offer-info-desc">
                            <%# Eval("Description") != DBNull.Value && !string.IsNullOrEmpty(Eval("Description").ToString()) ? Eval("Description") : "Exclusive discount promo code for TourBook travelers." %>
                        </p>
                        
                        <div class="offer-code-pill" title="Click to copy promo code" onclick='copyCode("<%# Eval("OfferCode") %>", this)'>
                            <i class="far fa-copy"></i>
                            <span><%# Eval("OfferCode") %></span>
                        </div>

                        <span class="offer-info-valid"><%# FormatValidUntil(Eval("ValidUntil")) %></span>
                        <div class="offer-info-discount"><%# FormatDiscount(Eval("DiscountPercent"), Eval("MaxDiscountAmount")) %></div>
                        
                        <div class="offer-info-actions">
                            <a href='<%= ResolveUrl("~/User/BrowseTours.aspx") %>' class="btn-offer-primary" style="width: 100%; text-align: center;">Explore &amp; Book Tour</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlNoOffers" runat="server" Visible="false" style="text-align: center; padding: 60px 20px; background: #ffffff; border-radius: 16px; border: 1px solid #e2e8f0; margin-top: 10px;">
        <i class="fas fa-percent" style="font-size: 2.8rem; color: #cbd5e1; margin-bottom: 14px; display: block;"></i>
        <h3 style="font-size: 1.15rem; font-weight: 700; color: #334155; margin-bottom: 6px;">No Active Promotional Offers</h3>
        <p style="font-size: 0.9rem; color: #94a3b8; margin-bottom: 20px;">Check back soon for festive discounts, seasonal promo codes, and special packages.</p>
        <a href='<%= ResolveUrl("~/User/BrowseTours.aspx") %>' class="btn btn-primary">Browse All Tours</a>
    </asp:Panel>

    <script type="text/javascript">
        function copyCode(code, el) {
            navigator.clipboard.writeText(code).then(function() {
                var original = el.innerHTML;
                el.innerHTML = '<i class="fas fa-check" style="color:#16a34a;"></i> <span style="color:#16a34a;">Copied!</span>';
                setTimeout(function() {
                    el.innerHTML = original;
                }, 1800);
            });
        }
    </script>
</asp:Content>

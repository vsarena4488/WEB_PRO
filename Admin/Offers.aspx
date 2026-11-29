<%@ Page Title="Offers" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Offers.aspx.cs" Inherits="Admin_Offers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .status-badge-expired { background-color: #fee2e2 !important; color: #b91c1c !important; }
        .status-badge-expired .status-dot { background-color: #ef4444 !important; }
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
    Offers
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Card Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Manage Promotional Offers</h2>
                <p class="admin-page-subheading">Create discount codes, set validity periods, and monitor active promotional campaigns.</p>
            </div>
            <div>
                <a href='<%= ResolveUrl("~/Admin/AddOffer.aspx") %>' class="btn-admin-add">+ Add New Offer</a>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper" style="width: 320px;">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtOfferSearch" runat="server" CssClass="admin-search-input" placeholder="Search by promo code or offer title..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlOfferStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All" Value="" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                    <asp:ListItem Text="Expired" Value="Expired" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Offers Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>PROMO CODE &amp; TITLE</th>
                        <th>DISCOUNT VALUE</th>
                        <th>TERMS / DESCRIPTION</th>
                        <th>VALID UNTIL</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptOffers" runat="server" OnItemCommand="rptOffers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="tour-info-cell">
                                        <div style="width: 42px; height: 42px; border-radius: 8px; background: #e0e7ff; color: #2563eb; display: flex; align-items: center; justify-content: center; font-size: 1.1rem;">
                                            <i class="fas fa-tag"></i>
                                        </div>
                                        <div>
                                            <div class="tour-name" style="font-weight: 700; color: #111827;"><%# Eval("Title") %></div>
                                            <div class="tour-id" style="color: #2563eb; font-weight: 600;">CODE: <%# Eval("OfferCode") %></div>
                                        </div>
                                    </div>
                                </td>
                                <td style="font-weight: 700; color: #2563eb; font-size: 0.95rem;">
                                    <%# FormatDiscount(Eval("DiscountPercent"), Eval("MaxDiscountAmount")) %>
                                </td>
                                <td style="color: #64748b; max-width: 250px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                                    <%# Eval("Description") != DBNull.Value && !string.IsNullOrEmpty(Eval("Description").ToString()) ? Eval("Description") : "No conditions specified" %>
                                </td>
                                <td style="color: #64748b;">
                                    <%# Eval("ValidUntil") != DBNull.Value ? Convert.ToDateTime(Eval("ValidUntil")).ToString("dd MMM yyyy") : "Lifetime" %>
                                </td>
                                <td>
                                    <asp:LinkButton ID="btnToggle" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("OfferId") %>' CssClass="btn-status-toggle" ToolTip="Click to toggle Active / Inactive">
                                        <span class='status-pill <%# GetStatusClass(Eval("Status"), Eval("ValidUntil")) %>'>
                                            <span class="status-dot"></span><%# GetEffectiveStatus(Eval("Status"), Eval("ValidUntil")) %>
                                        </span>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <a href='<%# ResolveUrl("~/Admin/AddOffer.aspx?id=" + Eval("OfferId")) %>' class="action-btn" title="Edit Offer">
                                            <i class="far fa-edit"></i>
                                        </a>
                                        <asp:LinkButton ID="btnDeleteOffer" runat="server" CommandName="DeleteOffer" CommandArgument='<%# Eval("OfferId") %>' CssClass="action-btn action-btn-delete" ToolTip="Delete Offer" OnClientClick="return confirm('Are you sure you want to delete this offer?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoOffers" runat="server" Visible="false">
                        <tr>
                            <td colspan="6" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-tags" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No promotional offers found</div>
                                <div style="font-size: 0.82rem;">Create a new promo code or adjust your search filter.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <asp:Label ID="lblOfferCount" runat="server" CssClass="pagination-count" Text="Showing 0 offers" />
            </div>
        </div>
    </div>
</asp:Content>

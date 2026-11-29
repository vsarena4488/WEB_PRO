<%@ Page Title="Reviews" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeFile="Reviews.aspx.cs" Inherits="Admin_Reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .status-badge-approved { background-color: #dcfce7 !important; color: #15803d !important; }
        .status-badge-approved .status-dot { background-color: #22c55e !important; }
        .status-badge-pending { background-color: #fef3c7 !important; color: #b45309 !important; }
        .status-badge-pending .status-dot { background-color: #f59e0b !important; }
        .status-badge-hidden { background-color: #fee2e2 !important; color: #b91c1c !important; }
        .status-badge-hidden .status-dot { background-color: #ef4444 !important; }
        .star-gold { color: #f59e0b; margin-right: 2px; }
        .star-gray { color: #cbd5e1; margin-right: 2px; }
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
        .btn-action-approve:hover {
            background: #dcfce7;
            color: #15803d;
        }
        .btn-action-hide:hover {
            background: #fee2e2;
            color: #b91c1c;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Reviews
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-card-container">
        <!-- Card Header -->
        <div class="admin-card-header">
            <div>
                <h2 class="admin-page-heading">Monitor Customer Feedback</h2>
                <p class="admin-page-subheading">Approve, hide, or moderate customer ratings and written reviews across all tours.</p>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div class="admin-filters-bar">
            <div class="admin-search-wrapper" style="width: 320px;">
                <i class="fas fa-search admin-search-icon"></i>
                <asp:TextBox ID="txtReviewSearch" runat="server" CssClass="admin-search-input" placeholder="Search by customer, tour, or comment..." AutoPostBack="true" OnTextChanged="Filter_Changed"></asp:TextBox>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlRatingFilter" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Rating: All Stars" Value="" />
                    <asp:ListItem Text="5 Stars" Value="5" />
                    <asp:ListItem Text="4 Stars" Value="4" />
                    <asp:ListItem Text="3 Stars &amp; Below" Value="3" />
                </asp:DropDownList>
            </div>
            <div class="admin-select-wrapper">
                <asp:DropDownList ID="ddlReviewStatus" runat="server" CssClass="admin-select-control" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="Status: All" Value="" />
                    <asp:ListItem Text="Approved" Value="Approved" />
                    <asp:ListItem Text="Pending" Value="Pending" />
                    <asp:ListItem Text="Hidden" Value="Hidden" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Reviews Table -->
        <div class="admin-table-wrap">
            <table class="admin-data-table">
                <thead>
                    <tr>
                        <th>CUSTOMER</th>
                        <th>TOUR PACKAGE</th>
                        <th>RATING &amp; REVIEW</th>
                        <th>DATE</th>
                        <th>STATUS</th>
                        <th>ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div style="font-weight: 600; color: #111827;"><%# Eval("FullName") %></div>
                                    <div style="font-size: 0.78rem; color: #94a3b8;"><%# Eval("Email") %></div>
                                </td>
                                <td>
                                    <div style="font-weight: 600; color: #111827;"><%# Eval("TourName") %></div>
                                    <div style="font-size: 0.78rem; color: #64748b;"><%# Eval("Location") %></div>
                                </td>
                                <td style="max-width: 300px;">
                                    <div style="margin-bottom: 4px;">
                                        <%# RenderStars(Eval("Rating")) %>
                                    </div>
                                    <div style="font-size: 0.82rem; color: #475569; line-height: 1.4;">
                                        &ldquo;<%# Eval("Comment") %>&rdquo;
                                    </div>
                                </td>
                                <td style="color: #64748b;">
                                    <%# Eval("CreatedAt") != DBNull.Value ? Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") : "-" %>
                                </td>
                                <td>
                                    <span class='status-pill <%# GetStatusClass(Eval("Status")) %>'>
                                        <span class="status-dot"></span><%# Eval("Status") %>
                                    </span>
                                </td>
                                <td>
                                    <div class="action-buttons-group">
                                        <!-- View Details Modal -->
                                        <button type="button" class="action-btn" title="View Review"
                                            data-title='Customer Review - <%# Eval("TourName") %>'
                                            data-id='REV-<%# Eval("ReviewId") %>'
                                            data-location='<%# Eval("Location") %>'
                                            data-lbl1="Tour"
                                            data-duration='<%# Eval("TourName") %>'
                                            data-lbl2="Customer"
                                            data-price='<%# Eval("FullName") %>'
                                            data-lbl3="Rating"
                                            data-category='<%# Eval("Rating") %> / 5 Stars'
                                            data-lbl4="Status"
                                            data-status='<%# Eval("Status") %>'
                                            data-img='<%# ResolveUrl(Eval("CoverImage").ToString()) %>'
                                            data-desctitle="Customer Feedback"
                                            data-overview='<%# "Customer: " + Eval("FullName") + " (" + Eval("Email") + ")\nRating: " + Eval("Rating") + " Stars\n\nComment: \"" + Eval("Comment") + "\"" %>'
                                            data-inclusions='<%# "Tour: " + Eval("TourName") + "|Submitted: " + (Eval("CreatedAt") != DBNull.Value ? Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy hh:mm tt") : "N/A") + "|Moderation Status: " + Eval("Status") %>'
                                            data-link='<%= ResolveUrl("~/Admin/Reviews.aspx") %>'
                                            data-actiontext="Close"
                                            onclick="openTourModalFromBtn(this)">
                                            <i class="far fa-eye"></i>
                                        </button>

                                        <!-- Approve Link -->
                                        <asp:LinkButton ID="btnApprove" runat="server" CommandName="ApproveReview" CommandArgument='<%# Eval("ReviewId") %>' CssClass="btn-action-icon btn-action-approve" ToolTip="Approve Review" Visible='<%# Eval("Status").ToString() != "Approved" %>'>
                                            <i class="fas fa-check"></i>
                                        </asp:LinkButton>

                                        <!-- Hide Link -->
                                        <asp:LinkButton ID="btnHide" runat="server" CommandName="HideReview" CommandArgument='<%# Eval("ReviewId") %>' CssClass="btn-action-icon btn-action-hide" ToolTip="Hide / Reject Review" Visible='<%# Eval("Status").ToString() != "Hidden" %>'>
                                            <i class="fas fa-eye-slash"></i>
                                        </asp:LinkButton>

                                        <!-- Delete Link -->
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteReview" CommandArgument='<%# Eval("ReviewId") %>' CssClass="action-btn action-btn-delete" ToolTip="Delete Review" OnClientClick="return confirm('Permanently delete this customer review?');">
                                            <i class="far fa-trash-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlNoReviews" runat="server" Visible="false">
                        <tr>
                            <td colspan="6" style="text-align: center; padding: 40px 20px; color: #94a3b8;">
                                <i class="fas fa-comment-slash" style="font-size: 2rem; margin-bottom: 12px; display: block; color: #cbd5e1;"></i>
                                <div style="font-size: 0.95rem; font-weight: 600; color: #475569; margin-bottom: 4px;">No customer reviews found</div>
                                <div style="font-size: 0.82rem;">Adjust your filter options or wait for customer feedback.</div>
                            </td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>

            <!-- Table Pagination Footer -->
            <div class="admin-pagination-row">
                <asp:Label ID="lblReviewCount" runat="server" CssClass="pagination-count" Text="Showing 0 reviews" />
            </div>
        </div>
    </div>
</asp:Content>

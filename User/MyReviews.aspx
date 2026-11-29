<%@ Page Title="My Reviews" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="MyReviews.aspx.cs" Inherits="User_MyReviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .review-modal-overlay {
            position: fixed;
            top: 0; left: 0; right: 0; bottom: 0;
            background: rgba(15, 23, 42, 0.55);
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 9999;
            padding: 20px;
        }
        .review-modal-box {
            background: #ffffff;
            border-radius: 16px;
            max-width: 520px;
            width: 100%;
            padding: 28px;
            box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.15);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    My Reviews
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header with Action -->
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px;">
        <!-- Tabs -->
        <div style="display: flex; gap: 10px;">
            <button type="button" class="btn btn-primary js-filter-tab active" data-filter="submitted">
                <asp:Label ID="lblSubmittedTabCount" runat="server" Text="Submitted (0)"></asp:Label>
            </button>
            <button type="button" class="btn btn-secondary js-filter-tab" data-filter="pending">
                <asp:Label ID="lblPendingTabCount" runat="server" Text="To Review (0)"></asp:Label>
            </button>
        </div>
        <div>
            <asp:Button ID="btnOpenWriteModal" runat="server" Text="+ Write New Review" CssClass="btn btn-primary" OnClick="btnOpenWriteModal_Click" />
        </div>
    </div>

    <!-- Submitted Reviews Container -->
    <div id="submittedReviewsList" style="display: flex; flex-direction: column; gap: 20px; margin-bottom: 36px;">
        <asp:Repeater ID="rptSubmittedReviews" runat="server" OnItemCommand="rptSubmittedReviews_ItemCommand">
            <ItemTemplate>
                <div class="card" style="padding: 24px;">
                    <div style="display: flex; gap: 20px; align-items: flex-start;">
                        <img src='<%# ResolveUrl(Eval("CoverImage").ToString()) %>' alt='<%# Eval("TourName") %>' style="width: 140px; height: 90px; border-radius: var(--radius-md); object-fit: cover; flex-shrink: 0;" />
                        <div style="flex: 1;">
                            <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 4px;">
                                <h3 style="font-size: 18px; font-weight: 700; color: var(--text-heading);"><%# Eval("TourName") %></h3>
                                <div style="display: flex; gap: 8px;">
                                    <asp:LinkButton ID="btnDeleteReview" runat="server" CommandName="DeleteReview" CommandArgument='<%# Eval("ReviewId") %>' CssClass="btn btn-danger btn-sm" ToolTip="Delete Review" OnClientClick="return confirm('Are you sure you want to delete this review?');">
                                        Delete
                                    </asp:LinkButton>
                                </div>
                            </div>
                            <div style="font-size: 12px; color: var(--text-muted); margin-bottom: 8px;">
                                Reviewed on <%# Eval("CreatedAt") != DBNull.Value ? Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") : "-" %>
                            </div>
                            <div class="star-rating" style="margin-bottom: 10px;">
                                <%# RenderStars(Eval("Rating")) %>
                            </div>
                            <p style="font-size: 13px; color: var(--text-muted); line-height: 1.6; font-style: italic;">
                                &ldquo;<%# Eval("Comment") %>&rdquo;
                            </p>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlNoSubmitted" runat="server" Visible="false" style="text-align: center; padding: 48px 20px; background: #ffffff; border-radius: 16px; border: 1px solid #e2e8f0;">
            <i class="far fa-star" style="font-size: 2.5rem; color: #cbd5e1; margin-bottom: 12px; display: block;"></i>
            <h4 style="font-size: 1.05rem; font-weight: 700; color: #334155; margin-bottom: 4px;">No reviews submitted yet</h4>
            <p style="font-size: 0.85rem; color: #94a3b8;">Share your holiday experiences and help fellow travelers choose their ideal tours!</p>
        </asp:Panel>
    </div>

    <!-- Pending Reviews Section -->
    <asp:Panel ID="pnlPendingSection" runat="server" Visible="false">
        <div style="font-size: 18px; font-weight: 700; color: var(--text-heading); margin-bottom: 16px;">
            Pending Reviews <asp:Label ID="lblPendingSectionCount" runat="server" Text="(0)"></asp:Label>
        </div>

        <asp:Repeater ID="rptPendingReviews" runat="server" OnItemCommand="rptPendingReviews_ItemCommand">
            <ItemTemplate>
                <div class="card" style="padding: 24px; margin-bottom: 16px;">
                    <div style="display: flex; gap: 20px; align-items: center;">
                        <img src='<%# ResolveUrl(Eval("CoverImage").ToString()) %>' alt='<%# Eval("TourName") %>' style="width: 140px; height: 90px; border-radius: var(--radius-md); object-fit: cover; flex-shrink: 0;" />
                        <div style="flex: 1;">
                            <h3 style="font-size: 18px; font-weight: 700; color: var(--text-heading); margin-bottom: 4px;"><%# Eval("TourName") %></h3>
                            <div style="font-size: 12px; color: var(--text-muted); margin-bottom: 6px;"><%# Eval("Location") %></div>
                            <div style="font-size: 13px; color: var(--primary);">How was your trip? Rate your experience to help other travelers!</div>
                        </div>
                        <div>
                            <asp:LinkButton ID="btnWritePending" runat="server" CommandName="WriteReview" CommandArgument='<%# Eval("TourId") %>' CssClass="btn btn-primary">
                                Write a Review
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </asp:Panel>

    <!-- Write / Submit Review Modal -->
    <asp:Panel ID="pnlWriteReviewModal" runat="server" Visible="false" CssClass="review-modal-overlay">
        <div class="review-modal-box">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 18px; padding-bottom: 12px; border-bottom: 1px solid #f1f5f9;">
                <h3 style="font-size: 18px; font-weight: 700; color: #111827; margin: 0;">Write a Tour Review</h3>
                <asp:LinkButton ID="btnCloseX" runat="server" OnClick="btnCloseModal_Click" style="font-size: 20px; color: #94a3b8; text-decoration: none;">&times;</asp:LinkButton>
            </div>

            <asp:Label ID="lblReviewError" runat="server" ForeColor="#dc2626" style="display:block; margin-bottom:12px; font-size:13px; font-weight:600;"></asp:Label>

            <div class="form-group" style="margin-bottom: 16px;">
                <label class="form-label" style="font-size: 13px; font-weight: 600; color: #374151; display: block; margin-bottom: 6px;">Select Tour Package</label>
                <asp:DropDownList ID="ddlReviewTour" runat="server" CssClass="form-control" style="width: 100%; height: 42px; border-radius: 8px; border: 1px solid #e2e8f0; padding: 0 12px;"></asp:DropDownList>
            </div>

            <div class="form-group" style="margin-bottom: 16px;">
                <label class="form-label" style="font-size: 13px; font-weight: 600; color: #374151; display: block; margin-bottom: 6px;">Your Rating</label>
                <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-control" style="width: 100%; height: 42px; border-radius: 8px; border: 1px solid #e2e8f0; padding: 0 12px;">
                    <asp:ListItem Text="⭐⭐⭐⭐⭐ (5 Stars - Outstanding)" Value="5" Selected="True" />
                    <asp:ListItem Text="⭐⭐⭐⭐ (4 Stars - Very Good)" Value="4" />
                    <asp:ListItem Text="⭐⭐⭐ (3 Stars - Average)" Value="3" />
                    <asp:ListItem Text="⭐⭐ (2 Stars - Poor)" Value="2" />
                    <asp:ListItem Text="⭐ (1 Star - Very Poor)" Value="1" />
                </asp:DropDownList>
            </div>

            <div class="form-group" style="margin-bottom: 24px;">
                <label class="form-label" style="font-size: 13px; font-weight: 600; color: #374151; display: block; margin-bottom: 6px;">Your Review / Experience</label>
                <asp:TextBox ID="txtReviewComment" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" style="width: 100%; border-radius: 8px; border: 1px solid #e2e8f0; padding: 10px; font-family: inherit;" placeholder="Tell other travelers about your stay, guide, transport, and overall holiday..."></asp:TextBox>
            </div>

            <div style="display: flex; justify-content: flex-end; gap: 10px;">
                <asp:Button ID="btnCancelModal" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCloseModal_Click" />
                <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review" CssClass="btn btn-primary" OnClick="btnSubmitReview_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

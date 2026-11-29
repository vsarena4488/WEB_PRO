<%@ Page Title="Booking" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeFile="Booking.aspx.cs" Inherits="User_Booking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleContent" runat="server">
    Booking
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="checkout-layout">
        <!-- Left: Traveler Details Form -->
        <div>
            <!-- Step 1: Traveler Details -->
            <div class="checkout-step-box">
                <div class="step-header">
                    <span class="step-number">1</span>
                    <h2 class="step-title">Traveler Details</h2>
                </div>

                <asp:ValidationSummary ID="vsBooking" runat="server" CssClass="validation-summary-errors" DisplayMode="BulletList" HeaderText="Please check traveler details:" />

                <div class="form-row">
                    <div class="form-col form-group">
                        <label class="form-label">First Name <span class="required">*</span></label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ErrorMessage="First name is required" CssClass="val-error" Display="Dynamic" />
                    </div>
                    <div class="form-col form-group">
                        <label class="form-label">Last Name <span class="required">*</span></label>
                        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName" ErrorMessage="Last name is required" CssClass="val-error" Display="Dynamic" />
                    </div>
                </div>

                <div class="form-row">
                    <div class="form-col form-group">
                        <label class="form-label">Email Address <span class="required">*</span></label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email address"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" CssClass="val-error" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ErrorMessage="Valid email required" CssClass="val-error" Display="Dynamic" />
                    </div>
                    <div class="form-col form-group">
                        <label class="form-label">Phone Number <span class="required">*</span></label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter phone number"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone" ErrorMessage="Phone number is required" CssClass="val-error" Display="Dynamic" />
                    </div>
                </div>

                <div class="form-row">
                    <div class="form-col form-group">
                        <label class="form-label">ID Proof Type <span class="required">*</span></label>
                        <asp:DropDownList ID="ddlIdType" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Aadhar Card" Value="Aadhar" Selected="True" />
                            <asp:ListItem Text="Passport" Value="Passport" />
                            <asp:ListItem Text="Voter ID" Value="VoterID" />
                            <asp:ListItem Text="Driving License" Value="DrivingLicense" />
                        </asp:DropDownList>
                    </div>
                    <div class="form-col form-group">
                        <label class="form-label">ID Number <span class="required">*</span></label>
                        <asp:TextBox ID="txtIdNumber" runat="server" CssClass="form-control" placeholder="Enter ID number"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvIdNumber" runat="server" ControlToValidate="txtIdNumber" ErrorMessage="ID number is required" CssClass="val-error" Display="Dynamic" />
                    </div>
                </div>

                <div class="form-row">
                    <div class="form-col form-group">
                        <label class="form-label">Adults <span class="required">*</span></label>
                        <asp:TextBox ID="txtAdults" runat="server" CssClass="form-control" Text="2" AutoPostBack="true" OnTextChanged="Guests_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAdults" runat="server" ControlToValidate="txtAdults" ErrorMessage="Number of adults is required" CssClass="val-error" Display="Dynamic" />
                        <asp:RangeValidator ID="rvAdults" runat="server" ControlToValidate="txtAdults" MinimumValue="1" MaximumValue="20" Type="Integer" ErrorMessage="Adults must be 1 to 20" CssClass="val-error" Display="Dynamic" />
                    </div>
                    <div class="form-col form-group">
                        <label class="form-label">Children</label>
                        <asp:TextBox ID="txtChildren" runat="server" CssClass="form-control" Text="0" AutoPostBack="true" OnTextChanged="Guests_TextChanged"></asp:TextBox>
                        <asp:RangeValidator ID="rvChildren" runat="server" ControlToValidate="txtChildren" MinimumValue="0" MaximumValue="10" Type="Integer" ErrorMessage="Children must be 0 to 10" CssClass="val-error" Display="Dynamic" />
                    </div>
                </div>

                <div class="form-check" style="margin-top: 8px;">
                    <asp:CheckBox ID="chkSaveDetails" runat="server" Checked="true" />
                    <label for="<%= chkSaveDetails.ClientID %>">Save traveler details for future bookings</label>
                </div>
            </div>

            <!-- Step 2: Special Requests -->
            <div class="checkout-step-box">
                <div class="step-header">
                    <span class="step-number" style="background-color: var(--text-light);">2</span>
                    <h2 class="step-title">Special Requests (Optional)</h2>
                </div>

                <div class="form-group" style="margin-bottom: 0;">
                    <asp:TextBox ID="txtSpecialRequests" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="E.g., Vegetarian meals, early check-in, wheelchair access..."></asp:TextBox>
                </div>
            </div>
        </div>

        <!-- Right: Tour Summary Card -->
        <div>
            <div class="order-summary-card">
                <div class="summary-tour-info">
                    <asp:Image ID="imgTourThumb" runat="server" ImageUrl="~/Assets/images/goa.jpg" AlternateText="Tour Image" CssClass="summary-thumb" />
                    <div>
                        <h3 style="font-size: 16px; font-weight: 700; color: var(--text-heading); margin-bottom: 4px;">
                            <asp:Label ID="lblTourTitle" runat="server" Text="Goa Beach Adventure"></asp:Label>
                        </h3>
                        <div style="font-size: 12px; color: var(--text-muted); margin-bottom: 2px;">
                            <strong>Date:</strong> <asp:Label ID="lblTourDates" runat="server" Text="15 Nov '26 &ndash; 17 Nov '26"></asp:Label>
                        </div>
                        <div style="font-size: 12px; color: var(--text-muted);">
                            <strong>Guests:</strong> <asp:Label ID="lblTourGuests" runat="server" Text="2 Adults, 0 Children"></asp:Label>
                        </div>
                    </div>
                </div>

                <!-- Price Details Breakdown -->
                <div style="margin-bottom: 16px;">
                    <div style="font-weight: 600; font-size: 14px; color: var(--text-heading); margin-bottom: 12px;">Price Details</div>
                    <div class="price-breakdown-row">
                        <span>Base Price (<asp:Label ID="lblPaxSummary" runat="server" Text="2 Adults"></asp:Label>)</span>
                        <span class="font-semibold text-dark"><asp:Label ID="lblBasePriceSummary" runat="server" Text="17,998/-"></asp:Label></span>
                    </div>
                    <div class="price-breakdown-row">
                        <span>Taxes &amp; Fees (18% GST)</span>
                        <span class="font-semibold text-dark"><asp:Label ID="lblGstSummary" runat="server" Text="3,239/-"></asp:Label></span>
                    </div>
                    <div class="price-total-row">
                        <span>Total Payable</span>
                        <span class="text-primary font-bold"><asp:Label ID="lblTotalPayableSummary" runat="server" Text="21,237/-"></asp:Label></span>
                    </div>
                </div>

                <asp:HiddenField ID="hfTourId" runat="server" Value="1" />
                <asp:HiddenField ID="hfScheduleId" runat="server" Value="1" />
                <asp:HiddenField ID="hfBasePrice" runat="server" Value="8999" />
                <asp:HiddenField ID="hfTotalAmount" runat="server" Value="21237.00" />

                <asp:Button ID="btnConfirmPay" runat="server" Text="Confirm & Pay" CssClass="btn btn-dark btn-block btn-lg" OnClick="btnConfirmPay_Click" />
            </div>
        </div>
    </div>
</asp:Content>

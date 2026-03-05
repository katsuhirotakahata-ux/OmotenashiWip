<%@ Page Title="お知らせ詳細"Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10102.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10109" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div  class="body_area4">
        <p style="border-bottom:groove;width:1090px;text-align:center;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;display:flex;justify-content:space-between;align-items:center">
            <asp:Label ID="Label1" runat="server" Font-Size="20px"></asp:Label>
        </p>
        <div style="overflow-y: auto; overflow-x: hidden; height: 100%">
        <div style="height: 1.5em;"></div>
        <asp:Label ID="Label2" runat="server" Font-Size="16px" style="white-space: pre-line;"></asp:Label>
        <div style="height: 1.5em;"></div>
        <asp:Label ID="Label3" runat="server" Font-Size="16px" Text="詳細は以下リンクより" Visible="false"></asp:Label>
        <asp:Repeater ID="rptTenpu" runat="server">
            <ItemTemplate>
                <div>
                    <a href='<%# ResolveUrl(Eval("MJ_TENPFILE").ToString()) %>'
                       target="_blank">
                        <%# System.IO.Path.GetFileName(Eval("MJ_TENPFILE").ToString()) %>
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
            </div>
        <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
    </div>
</asp:Content>

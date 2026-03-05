<%@ Page Title="マニュアルダウンロード" Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10503.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10503" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">
        .btnRegister {
            width: 160px;
            padding: 0.8em;
            text-align: center;
            text-decoration: none;
            color: #fff;
            background-color: #C8161D;
        }
        .btnRegister:hover {
            cursor: pointer;
            text-decoration: none;
            background-color:#E60012;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="body_area4">
        <p style="border-bottom:groove;width:1090px;text-align:left;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;"><asp:Label ID="lbl_DownloadTitle" runat="server" Font-Size="20px" Text="マニュアルダウンロード"></asp:Label></p>
        <asp:Label ID="MSG" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
        <table id="DlList_Header" class="tableHeader" runat=server style="width:1090px;">
            <tr>
                <td style="width: 265px; height:20px;text-align: center;vertical-align: middle;font-size:10pt; padding-left:4px; padding-right:4px;"></td>
                <td style="width: 434px; height:20px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;"></td>
                <td colspan="3" style="height:20px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">対象端末</td>
                <td style="width: 90px; height:20px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;"></td>
            </tr>
            <tr>
                <td style="width: 265px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">文書名</td>
                <td style="width: 434px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">用途</td>
                <td style="width: 59px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">受付端末<br />(PC)</td>
                <td style="width: 100px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">iPhone<br />AppleWatch</td>
                <td style="width: 59px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">洗車端末<br />(iPad)</td>
                <td style="width: 90px; height:40px;text-align: center;vertical-align: middle;font-size:10pt;padding-left:4px; padding-right:4px;">更新日付</td>
            </tr>
        </table>
        <asp:GridView id="dgv_DlList" runat="server" AutoGenerateColumns="False" Width="1090px" AllowPaging="True" GridLines="None" CellPadding="4" ForeColor="#333333" HorizontalAlign="Left" OnPageIndexChanging="dgv_DlList_PageIndexChanging" PageSize="15" OnRowDataBound="dgv_DlList_RowDataBound" ShowHeader="False">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <%--文書名--%>
                <asp:TemplateField ControlStyle-Width="265px">
                    <ItemTemplate>
                            <a href="#" onclick="return false;" >
                                <asp:Label ID="lbl_fileTitle" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_FILETITLE")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                            </a>
                        </ItemTemplate>
                    <ControlStyle Width="265px"></ControlStyle>
                </asp:TemplateField>

                <%--用途--%>
                <asp:TemplateField ControlStyle-Width="434px">
                    <ItemTemplate>
                            <asp:Label ID="lbl_fileYouto" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_YOUTO")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="434px"></ControlStyle>
                </asp:TemplateField>
                
                <%--受付端末(PC)--%>
                <asp:TemplateField ControlStyle-Width="59px">
                    <ItemTemplate>
                            <asp:Label ID="lbl_UKTK_FLG" Text='<%# DataBinder.Eval(Container.DataItem, "UKTK_FLG")%>' runat="server"  Font-Size="10pt" style="text-align:center;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="59px"></ControlStyle>
                </asp:TemplateField>

                <%--AppleWatch--%>
                <asp:TemplateField ControlStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="lbl_WATCH_FLG" Text='<%# DataBinder.Eval(Container.DataItem, "WATCH_FLG")%>' runat="server"  Font-Size="10pt" style="text-align:center;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="100px"></ControlStyle>
                </asp:TemplateField>

                <%--洗車端末--%>
                <asp:TemplateField ControlStyle-Width="59px">
                    <ItemTemplate>
                            <asp:Label ID="lbl_SENSYA_FLG" Text='<%# DataBinder.Eval(Container.DataItem, "SENSYA_FLG")%>' runat="server"  Font-Size="10pt" style="text-align:center;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="59px"></ControlStyle>
                </asp:TemplateField>

                <%--更新日付--%>
                <asp:TemplateField ControlStyle-Width="90px">
                    <ItemTemplate>
                            <asp:Label ID="lbl_koshinDate" Text='<%# DataBinder.Eval(Container.DataItem, "DT_KOSIN")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="90px"></ControlStyle>
                </asp:TemplateField>
            </Columns>
            <EditRowStyle BackColor="#2461BF" />
            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Center" />
            <RowStyle BackColor="#EFF3FB" />
            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F5F7FB" />
            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
            <SortedDescendingCellStyle BackColor="#E9EBEF" />
            <SortedDescendingHeaderStyle BackColor="#4870BE" />
        </asp:GridView>
        <asp:Label ID="lbl_message" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
        <div style="height:auto; width: 1090px; text-align:center;margin-top:10px;">
            <asp:Button ID="SaveBtn" runat="server" Text="登録" CssClass="btnRegister" Style="display:none;" OnClientClick="if(!confirm('マニュアルを反映しますが、よろしいでしょうか。'))return false;" OnClick="SaveBtn_Click" />
        </div>
            <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
    </div>

</asp:Content>

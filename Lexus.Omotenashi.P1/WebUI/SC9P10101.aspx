<%@ Page Title="お知らせ" Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10101.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10101" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .midokuCheck input[type="checkbox"] {
            transform: scale(1.5);
            margin-right: 6px;
        }

        .kidokuCheck input[type="checkbox"]  {
            transform: scale(1.5);
        }

        .midokuCheck label {
            font-size: 20px;
        }

        .gridpager {
            text-align: left;
        }

        /* 通常の販売店あり */
        .contentLabel {
            display: -webkit-box;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 3;
            overflow: hidden;
            white-space: pre-line;
            text-align: left;
            padding-left: 10px;
            width: 500px; /* 通常幅 */
        }

        /* 対象販売店非表示時 */
        .contentLabel.wide {
            width: 620px; /* 500 + 120 */
        }

        .blink {
          animation: blink 1s infinite;
        }

        @keyframes blink {
          0%   { opacity: 1; }
          50%  { opacity: 0; }
          100% { opacity: 1; }
        }

        .td-center-top {
            display: flex;              /* td を flex にする */
            flex-direction: column;
            align-items: center;        /* 横中央 */
            justify-content: flex-start;/* 縦は上寄せ */
            padding-top: 4px;
        }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div  class="body_area4">
    <p style="border-bottom:groove;width:1090px;text-align:center;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;display:flex;justify-content:space-between;align-items:center"><asp:Label ID="Label1" runat="server" Font-Size="20px" Text="お知らせ一覧"></asp:Label><asp:CheckBox ID="chkSelectMidoku" runat="server" CssClass="midokuCheck" Text="未読のみ" Font-Size="20px" style="text-align:center;" AutoPostBack="true" OnCheckedChanged="ChkSelectMidoku_CheckedChanged" /><asp:Button ID="btnSignup" runat="server" Text="新規登録" style="margin-right: 10px" OnClick="btnSignup_Click"/></p>
&nbsp;<asp:GridView id="dgv_OshiraseArea" runat="server" AutoGenerateColumns="False" Width="1090px" AllowPaging="True" GridLines="None" CellPadding="0" ForeColor="#333333" OnRowDataBound="dgv_OshiraseArea_RowDataBound" OnPageIndexChanging="dgv_OshiraseArea_PageIndexChanging" OnRowCommand="dgv_DlList_RowCommand" PageSize="10" ShowHeader="true" DataKeyNames="CD_TUTI">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="掲載日" style="font-weight:normal;" Font-Size="14px"></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div style="display:flex; align-items:center; justify-content:flex-start; flex-direction: column">
                                <asp:Label ID="Lbl_Date" Text='<%# DataBinder.Eval(Container.DataItem, "DD_TUTIFROM", "{0:yyyy.MM.dd}") %>' runat="server" Font-Size="10pt" style="text-align:center;word-wrap: break-word; margin-bottom:5px; display: block"/>
                            </div>
                            <asp:Image ID="Image2" runat="server" CssClass="blink" Height="20px" Width="46px" ImageUrl="~/WebUI/images/icon_new_2.png"/>
                        </ItemTemplate>
                        <ItemStyle Width="90px" CssClass="td-center-top"/>
                    </asp:TemplateField>

                    <asp:TemplateField>
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="分類" style="font-weight:normal;" Font-Size="14px"></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div style="display:flex; align-items:center; justify-content:center;">
                                <asp:Image ID="Img_Bunrui" ImageUrl='<%# Eval("MJ_TUTIBUNIMG") %>' runat="server" Width="80px"/>
                            </div>
                        </ItemTemplate>
                        <ItemStyle Width="80px"/>
                    </asp:TemplateField>
                    
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="添付" style="font-weight:normal;" Font-Size="14px"></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                                <asp:Image ID="Image1" runat="server" Height="18px" Width="18px" ImageUrl="~/WebUI/images/icon_clip.png"/>
                        </ItemTemplate>
                        <ItemStyle Width="40px" HorizontalAlign="Center" />
                    </asp:TemplateField> 

                    <asp:TemplateField>
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="件名" Font-Size="14px" style="font-weight:normal; padding-left: 10px; "></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div style="text-align:left;padding-left:10px;word-wrap: break-word;">
                                <asp:HyperLink ID="Link_SYOSAI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_TUTITLE")%>' Font-Size="10pt" />
                            </div>
                        </ItemTemplate>
                        <ItemStyle Width="340px"　VerticalAlign="Top" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="内容" Font-Size="14px" style="font-weight:normal; padding-left: 10px;"></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                                <asp:Label ID="Label2" CssClass="contentLabel" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_TUTIMESSAGE")%>' runat="server" Font-Size="10pt" />
                        </ItemTemplate>
                        <ItemStyle VerticalAlign="Top" />
                    </asp:TemplateField>
                    <asp:TemplateField >
                        <HeaderTemplate>
                            <asp:Label runat="server" Text="対象販売店" Font-Size="14px" style="font-weight:normal;"></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                                <asp:Label ID="Lbl_HANBAITEN_COUNT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "HANBAITEN_COUNT")%>'  Font-Size="10pt" style="padding-right: 16px"/>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle  Width="120px" HorizontalAlign="Right" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkKidoku" runat="server" CssClass="kidokuCheck" style="text-align:center;" AutoPostBack="true" OnCheckedChanged="ChkSelectKidoku_CheckedChanged"/>
                            <asp:Button ID="btnEdit" runat="server" Text="編集" CommandName="Hensyu" />
                        </ItemTemplate>
                        <ItemStyle  Width="70px" HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <EditRowStyle BackColor="#2461BF" />
                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="White" ForeColor="Black" Font-Bold="false" HorizontalAlign="Left" CssClass="grid-header" />
                <RowStyle BackColor="#EFF3FB" Height="50px" />
                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                <PagerStyle  HorizontalAlign="Center" CssClass="gridpager" Font-Size="15px" />
                <PagerSettings Mode="NumericFirstLast" Position="Bottom" />
            </asp:GridView>
        <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
    </div>

</asp:Content>

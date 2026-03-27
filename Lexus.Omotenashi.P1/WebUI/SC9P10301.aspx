<%@ Page Title="申請書類ダウンロード" Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10301.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10301" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../Jsc/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.10.4.custom.min.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.12.1.js"></script>
    <script type="text/javascript">
        $(function () {
            $('a').each(function () {
                var Linkurl = $(this).attr('href');
                if (Linkurl) {
                    if (!Linkurl.match(/.aspx/) && !Linkurl.match(/mailto:/)) {
                        var url = location.href;
                        if (url.match(/masterMaintenance/)) {
                            var index = url.lastIndexOf('/');
                            var urlInfo = url.substring(0, index);
                            var urlInfo_new = urlInfo.replace('/masterMaintenance/', '/website/');
                            $(this).attr('href', Linkurl.replace('.', urlInfo_new));
                        }
                    }
                }
            });
        });
    </script>
    <link type="text/css" rel="stylesheet" href="../Css/jquery-ui-1.10.4.custom.css" />
    
    <div  class="body_area4">
        <p style="border-bottom:groove;width:1090px;text-align:left;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;"><asp:Label ID="lbl_DownloadTitle" runat="server" Font-Size="20px" Text="申請書類ダウンロード"></asp:Label></p>
        <div style="position: relative;height:30px;">
            <asp:Button ID="btnSignup" runat="server" Text="新規登録" style="position: absolute; right: 0;top:3px" OnClick="btnSignup_Click"/>
        </div>
        &nbsp;<asp:GridView id="dgv_DlList" runat="server" AutoGenerateColumns="False" Width="1090px" AllowPaging="True" GridLines="None" CellPadding="4" ForeColor="#333333" HorizontalAlign="Left" OnPageIndexChanging="dgv_DlList_PageIndexChanging" PageSize="15" OnRowCommand="dgv_DlList_RowCommand">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                
                <asp:TemplateField ControlStyle-Width="165px">
                    <HeaderTemplate>
                            <asp:Label ID="lbl_header_FileTitle" Text='文書名' runat="server"  Font-Size="10pt" style="text-align:center"/>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a href="<%# DataBinder.Eval(Container.DataItem, "MJ_TENPFILE")%>"  target="_blank">
                            <asp:Label ID="lbl_fileTitle" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_FILETITLE")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                        </a>
                        </ItemTemplate>
                    <ControlStyle Width="165px"></ControlStyle>
                </asp:TemplateField>
                <asp:TemplateField ControlStyle-Width="400px">
                    <HeaderTemplate>
                        <asp:Label ID="lbl_header_fileYouto" Text='用途' runat="server"  Font-Size="10pt" style="text-align:center"/>
                    </HeaderTemplate>
                    <ItemTemplate>
                            <asp:Label ID="lbl_fileYouto" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_YOUTO")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="400px"></ControlStyle>
                </asp:TemplateField>

                <asp:TemplateField ControlStyle-Width="90px">
                    <HeaderTemplate>
                        <asp:Label ID="lbl_header_fileYouto" Text='更新日付' runat="server"  Font-Size="10pt" style="text-align:center"/>
                    </HeaderTemplate>
                    <ItemTemplate>
                            <asp:Label ID="lbl_koshinDate" Text='<%# DataBinder.Eval(Container.DataItem, "DT_KOSIN")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="90px"></ControlStyle>
                </asp:TemplateField>
                
                <asp:TemplateField ControlStyle-Width="100px">
                    <HeaderTemplate>
                        <asp:Label ID="lbl_header_souhuName" Text='送付先' runat="server"  Font-Size="10pt" style="text-align:center"/>
                    </HeaderTemplate>
                    <ItemTemplate>
                            <asp:Label ID="lbl_souhuName" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_SOUHUNAME")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                    </ItemTemplate>
                    <ControlStyle Width="100px"></ControlStyle>
                </asp:TemplateField>
                
                <asp:TemplateField ControlStyle-Width="250px">
                    <HeaderTemplate>
                        <asp:Label ID="lbl_header_souhuMail" Text='送付方法' runat="server"  Font-Size="10pt" style="text-align:center"/>
                    </HeaderTemplate>
                    <ItemTemplate>
                            <a href="mailto:<%# DataBinder.Eval(Container.DataItem, "MJ_SOUHUMAIL")%>">
                                <asp:Label ID="lbl_souhuMail" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_SOUHUMAIL")%>' runat="server"  Font-Size="10pt" style="text-align:left;word-wrap: break-word;"/>
                            </a>
                    </ItemTemplate>
                    <ControlStyle Width="250px"></ControlStyle>
                </asp:TemplateField>
                
                <asp:ButtonField ButtonType="Button" Text="編集" CommandName="Hensyu" ControlStyle-Width="50px">
                
<ControlStyle Width="50px"></ControlStyle>
                </asp:ButtonField>
                <asp:TemplateField>
                        <ItemTemplate>
                                <asp:Label ID="Lbl_CD_FILE" Text='<%# DataBinder.Eval(Container.DataItem, "CD_FILE")%>' runat="server" Font-Size="10pt" style="display:none" />
                        </ItemTemplate>
                </asp:TemplateField>
                
            </Columns>
            <EditRowStyle BackColor="#2461BF" />
            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BorderStyle="None" Height="0px"  Font-Bold="True"  />
            <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Center" />
            <RowStyle BackColor="#EFF3FB" />
            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F5F7FB" />
            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
            <SortedDescendingCellStyle BackColor="#E9EBEF" />
            <SortedDescendingHeaderStyle BackColor="#4870BE" />
        </asp:GridView>
        <asp:Label ID="lbl_message" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
        
    </div>

</asp:Content>

<%@ Page Title="お知らせ" Language="C#" MasterPageFile="~/WebUI/Master.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div  class="body_area4">
    <p style="border-bottom:groove;width:1090px;text-align:left;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;"><asp:Label ID="Label1" runat="server" Font-Size="20px" Text="お知らせ"></asp:Label></p>
&nbsp;<asp:GridView id="dgv_OshiraseArea" runat="server" AutoGenerateColumns="False" Width="1090px" AllowPaging="True" GridLines="None" CellPadding="0" ForeColor="#333333" OnRowDataBound="dgv_OshiraseArea_RowDataBound" OnRowCreated="dgv_OshiraseArea_RowCreated" OnPageIndexChanging="dgv_OshiraseArea_PageIndexChanging" PageSize="15">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:TemplateField ControlStyle-Width="150px">
                        <ItemTemplate>
                            <asp:Label ID="Lbl_Date" Text='<%# DataBinder.Eval(Container.DataItem, "KOSIN") %>' runat="server" Font-Size="10pt" style="text-align:center;word-wrap: break-word; margin-bottom:5px;"/>
                        </ItemTemplate>
                        <ControlStyle Width="150px"></ControlStyle>
                        <ItemStyle VerticalAlign="Middle" />
                    </asp:TemplateField>

                    <asp:TemplateField ControlStyle-Width="100px">
                        <ItemTemplate>
                            <asp:Label ID="Lbl_Bunrui" Text='<%# DataBinder.Eval(Container.DataItem, "KB_TUTIBUN")%>' runat="server"  Font-Size="10pt" style="text-align:center;word-wrap: break-word; margin-bottom:5px;" />
                        </ItemTemplate>
                        <ControlStyle Width="100px"></ControlStyle>
                        <ItemStyle VerticalAlign="Middle" />
                    </asp:TemplateField>
                    
                    <asp:TemplateField ControlStyle-Width="18px">
                        <ItemTemplate>
                            <a href="<%# DataBinder.Eval(Container.DataItem, "MJ_TENPFILE")%>" Target="_blank">
                                <asp:Image ID="Image1" runat="server" Height="18px" Width="18px" ImageUrl="~/WebUI/images/icon_clip.png"/>
                            </a>
                        </ItemTemplate>

<ControlStyle Width="18px"></ControlStyle>
                        <ItemStyle VerticalAlign="Middle" />
                    </asp:TemplateField>

                    <asp:TemplateField ControlStyle-Width="720px">
                        <ItemTemplate>
                                <asp:Label ID="Lbl_Title" Text='<%# DataBinder.Eval(Container.DataItem, "MJ_TUTITLE")%>' runat="server" Font-Size="10pt" style="text-align:left;padding-left:10px;word-wrap: break-word; margin-bottom:5px;" />
                        </ItemTemplate>
                        <ControlStyle Width="720px"></ControlStyle>
                        <ItemStyle VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField ControlStyle-Width="10px">
                        <ItemTemplate>
                                <asp:Label ID="Lbl_IMAGE_VISIBLE" Text='<%# DataBinder.Eval(Container.DataItem, "IMAGE_VISIBLE")%>' runat="server" Font-Size="10pt" style="text-align:left;padding-left:10px;word-wrap: break-word;" />
                        </ItemTemplate>
                        <ControlStyle Width="10px"></ControlStyle>
                        <ItemStyle  VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField ControlStyle-Width="10px">
                        <ItemTemplate>
                                <asp:Label ID="Lbl_TUTIFROM_VISIBLE" Text='<%# DataBinder.Eval(Container.DataItem, "TUTIFROM")%>' runat="server" Font-Size="10pt" style="text-align:left;padding-left:10px;word-wrap: break-word;" />
                        </ItemTemplate>
                        <ControlStyle Width="10px"></ControlStyle>
                        <ItemStyle  VerticalAlign="Middle" />
                    </asp:TemplateField>
                </Columns>
                <EditRowStyle BackColor="#2461BF" />
                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BorderStyle="None" Height="0px" />
                <RowStyle BackColor="#EFF3FB" />
                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                <SortedDescendingHeaderStyle BackColor="#4870BE" />
            </asp:GridView>
        <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
    </div>

</asp:Content>

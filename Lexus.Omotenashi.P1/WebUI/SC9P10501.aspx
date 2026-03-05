<%@ Page Title="ファイルアップロード" Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10501.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10501" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <style type="text/css">
        .auto-style1 {
            height: 511px;
            width: 1090px;
            float: left;
            padding-left: 20px;
            padding-right: 20px;
        }
        .auto-style2 {
            width: 75px;
            height: 27px;
        }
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
    <script type="text/javascript" src="../Jsc/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.10.4.custom.min.js"></script>
    <script type="text/javascript" src="../Jsc/FileUpload.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.12.1.js"></script>
    <script type="text/javascript">
        window.onload = function () {
            var file = document.getElementById("ContentPlaceHolder1_dmyfile");
            var text = document.getElementById("ContentPlaceHolder1_txt_TempFile");
            var button = document.getElementById("Btn_Sansyo");

            file.onchange = function () {
                text.value = this.value;
            }

            text.onclick = button.onclick = function () {
                //type="file"要素のclickイベントを発生させる
                file.click();
            }
        }
    </script>
    <link type="text/css" rel="stylesheet" href="./../Css/Form.css">
    <link type="text/css" rel="stylesheet" href="../Css/jquery-ui-1.10.4.custom.css" />
    <asp:ScriptManager ID="sm1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
<div  class="auto-style1">
    <p style="border-bottom:groove;width:1090px;text-align:left;margin-bottom:0px;padding-bottom:0px;padding-left:10px;margin-top:20px;"><asp:Label ID="lblHeader" runat="server" Font-Size="20px" Text="ファイルアップロード"></asp:Label></p>
    



      <table class="form-table" style="table-layout:fixed;" runat="server" id="tblForm">
        <tbody>
          <tr>
            <th><asp:Label ID="lbl_Kbn" runat="server" Text="区分"></asp:Label></th>
            <td><asp:DropDownList ID="ddl_Kubun" runat="server" OnSelectedIndexChanged="ddl_Kubun_SelectedIndexChanged" AutoPostBack="true"  autofocus="autofocus"></asp:DropDownList></td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_SofuKbn" runat="server" Text="送付先"></asp:Label></th>
            <td><asp:DropDownList ID="ddl_SofuKbn" runat="server"></asp:DropDownList></td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_Bunsyo" runat="server" Text="文書名"></asp:Label></th>
            <td><asp:TextBox ID="txt_Bunsyo" runat="server" Width="261px" placeholder="来店･店内管理の基本操作マニュアル" required="required"></asp:TextBox>
            </td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_TempFile" runat="server" Text="添付ファイル" ></asp:Label></th>
            <td style="white-space:nowrap;">
                <input id="txt_TempFile" type="text" style="width:400px" runat="server" readonly="readonly" />
                <input id="Btn_Sansyo" type="button" value="参照" class="auto-style2" />
                <input type="file" id="dmyfile" name="TempFile" runat="server" style="display:none"/>
            </td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_Yoto" runat="server" Text="用途"></asp:Label></th>
            <td><asp:TextBox ID="txt_Yoto" runat="server"  Rows="5" Columns="10" TextMode="MultiLine" placeholder="来店・店内管理機能に関する操作マニュアルです。" required="required"></asp:TextBox>
            </td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_TaisyoTanmatsu" runat="server" Text="対象端末" ></asp:Label></th>
            <td>
                <div class="checkbox">
                    <asp:CheckBox ID="chk_UktkFlg" runat="server" Text="受付端末" /><br />
                    <asp:CheckBox ID="chk_WatchFlg" runat="server" Text="iPhone/AppleWatch"/><br />
                    <asp:CheckBox ID="chk_SensyaFlg" runat="server" Text="洗車端末"/>
                </div>
            </td>
          </tr>
          <tr>
            <th><asp:Label ID="lbl_Del" runat="server" Text="削除"></asp:Label></th>
            <td><asp:CheckBox ID="chk_DelFlg" runat="server" Text="削除" />
            </td>
          </tr>
        </tbody>
      </table>
    
    <div style="height:auto; width: 1090px; color:red;">
        <asp:Label ID="lbl_UploadMes" runat="server" Text=""></asp:Label>
    </div>
    <div style="height:auto; width: 1090px; text-align:center;margin-top:10px;" >
        <input id="btnCheck" type="button" value="確認" onclick="InputCheck()" class="btnRegister" runat="server"/>
        <asp:Button ID="btnConf" runat="server" Text="確認" style="display:none;" CssClass="btnConfirm" OnClick="btnConf_Click"   />
    </div>
    <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
</div>
</asp:Content>
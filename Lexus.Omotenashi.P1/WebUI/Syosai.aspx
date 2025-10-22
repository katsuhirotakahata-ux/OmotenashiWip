<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Syosai.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.Syosai" %>

<!DOCTYPE html>
<style type="text/css">
        .body_area1 {
            height: 130px;
            text-align:center;
            width: 250px;
            float: left;
        }
       .body_area2 {
            height: 130px;
            text-align:center;
            width: 650px;
            float: left;
            clear:right;
        }
       .area1Lbl {
            width: 200px;
            height: 30px;
            text-align: center;
            vertical-align: middle;
        }
       .area3_table {
           border: solid 1px black; 
           border-collapse: collapse; 
           width: 900px; 
           left:200px; 
           height: 468px; 
           text-align: center; 
           margin-right: auto; 
           margin-left: auto;
       }

       .body_area3 {
            height:600px;
            text-align: center; 
            width: 1000px; 
            float: left; 
            clear: left; 
            left:100px
        }

    .auto-style1 {
        height: 29px;
    }

    </style>
<script type="text/javascript">
    function btnReturn_click() {
        location.href = "./Home.aspx"; return false;
    }

</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>

<body>
    <form id="form1" runat="server" onload="Page_Load">
    <div id="div1"  class="body_area1">
        <table>
            <tr>
                <td><div class="area1Lbl" style="font-size:24pt;">おもてなし</div></td>
            </tr>
            <tr>
                <td><div class="area1Lbl"  style="font-size:18pt;">ポータルサイト</div></td>
            </tr>
        </table>
    </div>
    <div id="div2"   class="body_area2" style=" font-size:32px;">お知らせ詳細
    </div>
    <div id="div3" class="body_area3" >
        <asp:Label ID="lblBunrui" runat="server" Text="分類" Font-Size="18"></asp:Label>
        <asp:RadioButton ID="chkSyogai" runat="server"  Text="障害" Font-Size="18"/>
        <asp:RadioButton ID="chkKinkyu" runat="server"  Text="緊急" Font-Size="18"/>
        <asp:RadioButton ID="chkInfo" runat="server"  Text="お知らせ" Font-Size="18"/>
        <asp:RadioButton ID="chkSystem" runat="server"  Text="システム" Font-Size="18"/>
        <asp:RadioButton ID="chkFAQ" runat="server"  Text="FAQ" Font-Size="18"/>
        <span style="margin-right: 22.5em;"></span>
        <input id="btnReturn" type="button" value="戻る" onClick="btnReturn_click()" style="height: 30px; width: 60px; font-size: 20px;" />
        <table id="tab1" class="area3_table" >
            <tr>
                <td id="td_title1" style="border: solid 1px black;" class="auto-style1">
                    <div id="ErrInfo" style="width: 200px;height: 30px;text-align: center;vertical-align: middle;font-size:18pt;">タイトル</div></td>
                <td style="border: solid 1px black;border-right-style:none;" class="auto-style1">
                    <asp:Label ID="lbl_ErrInfo_Item" runat="server" Text="" Height="30px" Width="650px" style="font-size: 26px; text-align: left;" ></asp:Label></td>
                <td class="auto-style1"><asp:Button ID="btnTempu" runat="server" Text="添付" Height="30px" Width="60px" OnClick="btnTempu_Click"  Font-Size="20px" /></td>
            </tr>
            <tr>
                <td id="td_title2" style="border: solid 1px black; vertical-align: middle; font-size: 24px;"  >本文</td>
                <td id="td_Naiyo2" style="border: solid 1px black; font-size: 24px; vertical-align: top; text-align: left;" colspan="2">
                    <asp:Label ID="lbl_Kinkyu_Item" runat="server" Text="" style="width: 700px;height: 427px; font-size:18pt; text-align: left;" ></asp:Label>
                    </td>
            </tr>
        </table>
    </div>
        
    </form>
</body>
</html>

<%@ Page Title="お知らせ編集" Language="C#" MasterPageFile="~/WebUI/SC9P19901.Master" AutoEventWireup="true" CodeBehind="SC9P10401.aspx.cs" Inherits="OmotenashiPortalSite.WebUI.SC9P10401"  ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 511px;
            width: 1110px;
            float: left;
            padding-left: 20px;
        }

        .btnRegister {
            width: 160px;
            padding: 0.8em;
            text-align: center;
            text-decoration: none;
        }

        .calendar {
            font-size: 14px;
            margin: 0;
            padding: 0px;
            border: 1px solid #397EAE;
            background-color: #DBE7F2;
            position: absolute
        }

            .calendar ul {
                list-style-type: none;
                margin: 0;
                padding: 0;
                vertical-align: middle;
            }

            .calendar li {
                float: left;
            }

            .calendar b {
                font-weight: bold;
            }

            .calendar .day li {
                height: 20px;
            }

            .calendar .day li, .calendar .date li {
                float: left;
                width: 14.13%;
                height: 20px;
                line-height: 20px;
                text-align: center;
            }

            .calendar .day li {
                font-weight: bold;
            }

            .calendar .date li {
                background-color: #EDF3F9;
            }

            .calendar .month li {
                float: left;
                width: 24.8%;
                height: 30px;
                line-height: 25px;
                text-align: center;
                background-color: #EDF3F9;
            }

            .calendar li a {
                text-decoration: none;
                font-family: Tahoma;
                font-size: 11px;
                color: #333
            }

            .calendar li:hover {
                cursor: pointer;
                color: #f30;
                text-decoration: none;
                background-color: #EDF3F9;
            }

            .calendar .date li:hover, .calendar .month li:hover {
                cursor: pointer;
                color: #f30;
                text-decoration: none;
                background-color: #DBE7F2;
            }

        .calendarlihover {
            color: #f30;
            text-decoration: none;
            background-color: #E8F2FE;
        }

        .calendar li a.hasArticle {
            font-weight: bold;
            color: #f60 !important
        }

        .lastMonthDate, .nextMonthDate {
            color: #bbb;
            font-size: 11px
        }

        .selectThisYear, .selectThisMonth {
            text-decoration: none;
            margin: 0px;
            color: #000;
            font-weight: bold
        }

        .calendar .LastMonth, .calendar .NextMonth {
            text-decoration: none;
            color: #000;
            font-size: 18px;
            font-weight: bold;
            line-height: 16px;
        }

        .calendarTitle {
            background: #EDF3F9;
            text-align: center;
            height: 30px;
            line-height: 30px;
            clear: both;
            width: 100%;
        }

            .calendarTitle .mark {
                text-decoration: none;
                color: #000;
                font-family: Tahoma;
                font-size: 18px;
                font-weight: normal;
            }

        .today {
            background-color: #ffffaa;
            border: 1px solid #f60;
            padding: 0 1px;
        }

            .today a {
                color: #f30;
            }

        .calendarBottom {
            text-align: center;
            height: 20px;
            line-height: 20px;
            clear: both;
            width: 100%;
            border-top: 1px solid #ddd;
        }

            .calendarBottom li {
                float: left;
                height: 20px;
                line-height: 20px;
                font-weight: bold;
                text-align: center;
            }

        .ddl-wrap {
            position: relative;
        }

        .ddl-bunrui {
            width: 120px;
            padding: 10px 15px;
        }

        .ddl-placeholder {
            position: absolute;
            left: 10px;
            top: 50%;
            transform: translateY(-50%);
            pointer-events: none;
            z-index: 1;
        }

        .ddl-wrap.has-value .ddl-placeholder {
            display: none;
        }

        .bunrui-button {
            border: #b3b3b3;
            width: 30px;
            height: 25px;
        }

        .notice-layout {
            display: flex;
            gap: 16px;
            width: 100%;
        }

        .notice-left {
            width: 79%;
            height: 604px;
            overflow-y: auto;
            overflow-x: hidden;
        }

        .notice-right {
            position: relative;
            width: 21%;
            height: 430px;
            border: 2px solid #b3b3b3;
            margin-top: 20px;
        }

        .notice-right-title {
            position: absolute;
            background: white;
            display: inline-block;
            top: -15px;
            left: 10px;
            padding: 0px 5px;
        }

        .notice-right-button {
            text-align: right;
            margin: 12px;
        }

            .notice-right-button button {
                border: 1px solid #000000;
                border-radius: 2px;
            }
            .notice-right-button button:hover , .btnRegister:hover {
                cursor: pointer;
                text-decoration: none;
                background-color: #E5E5E5;
            }

        .Hanbaiten-wrap {
            height: 370px;
            overflow-y: auto;
            overflow-x: hidden;
            border: 1px solid #b3b3b3;
            margin: 10px;
        }

        .Hanbaiten-table {
            width: 100%;
            table-layout: fixed;
        }

            .Hanbaiten-table td {
                padding: 0 6px;
                vertical-align: middle;
            }

                .Hanbaiten-table td > * {
                    display: inline-block;
                    vertical-align: middle;
                }

                .Hanbaiten-table td.name > * {
                    display: block;
                    overflow: hidden;
                    white-space: nowrap;
                    text-overflow: ellipsis;
                }

                .Hanbaiten-table td:nth-child(1) {
                    width: 10px;
                }

                .Hanbaiten-table td:nth-child(2) {
                    width: 35px;

                }

                .Hanbaiten-table td:nth-child(3) {
                    width: auto;
                }

        .hanbaiten-row {
            cursor: pointer;
        }

            .hanbaiten-row:hover {
                background-color: #E5E5E5;
            }

        #btnAddFile {
            margin: 10px;
        }

        .fileInput {
            position: absolute;
            left: -9999px;
            width: 1px;
            height: 1px;
            opacity: 0;
        }

        .field-error {
            display: block;
            color: red;
            font-size: 10pt;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../Jsc/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.10.4.custom.min.js"></script>
    <script type="text/javascript" src="../Jsc/DatePicker.js"></script>
    <script type="text/javascript" src="../Jsc/SC9P10401.js"></script>
    <script type="text/javascript" src="../Jsc/jquery-ui-1.12.1.js"></script>
    <link type="text/css" rel="stylesheet" href="./../Css/Form.css">
    <link type="text/css" rel="stylesheet" href="../Css/jquery-ui-1.10.4.custom.css" />
    <asp:ScriptManager ID="sm1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div class="auto-style1">
        <p style="border-bottom: groove; width: 100%; text-align: left; margin-bottom: 0px; padding-bottom: 0px; padding-left: 10px; margin-top: 20px;">
            <asp:Label ID="lblHeader" runat="server" Font-Size="20px" Text="お知らせ編集"></asp:Label>
        </p>
        <div class="notice-layout" runat="server" id="noticeForm">
            <div class="notice-left">
                <table class="form-table" style="table-layout: fixed;">
                    <tbody>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_Bunrui_title" runat="server" Text="分類"></asp:Label></th>
                            <td>
                                    <div class="ddl-wrap">
                                        <asp:DropDownList ID="ddl_Bunrui" runat="server" CssClass="ddl-bunrui"></asp:DropDownList>
                                        <span class="ddl-placeholder">選択してください▼</span>
                                    </div>
                                <asp:Label ID="lblErr_Bunrui" runat="server" CssClass="field-error" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_Title" runat="server" Text="件名"></asp:Label></th>
                            <td>
                                <asp:TextBox ID="txt_Title" runat="server" Height="25px" Width="610px" TextMode="SingleLine" placeHolder="システム停止のお知らせ"></asp:TextBox>
                                <asp:Label ID="lblErr_Title" runat="server" CssClass="field-error" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_Message" runat="server" Text="内容"></asp:Label></th>
                            <td>
                                <asp:TextBox ID="txt_Message" runat="server" Height="150px" Width="610px" TextMode="MultiLine" placeHolder="xx/xx 22:00〜24:00にシステムを停止致します。"></asp:TextBox>
                                <asp:Label ID="lblErr_Message" runat="server" CssClass="field-error" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_TempFile" runat="server" Text="添付ファイル名" Style="padding-top: 10px;"></asp:Label></th>
                            <td>
                                <div id="fileRows">
                                    <asp:Repeater ID="rptFiles" runat="server">
                                        <ItemTemplate>
                                            <div class="fileRow" style="margin-top: 6px;">
                                                <!-- 既存ファイル名表示 -->
                                                <input type="text" class="fileText" name="file_<%# Container.ItemIndex %>" style="width: 400px"
                                                    value="<%# Eval("MJ_TENPFILE") %>" readonly="readonly" data-existing="1"
                                                    data-existing-name="<%# System.IO.Path.GetFileName(Eval("MJ_TENPFILE").ToString()) %>" />

                                                <asp:HiddenField ID="hidCdLog" runat="server" Value='<%# Eval("CD_LOG") %>' />
                                                <input type="file" class="fileInput" name='TempFile<%# Container.ItemIndex %>' />
                                                <input type="button" class="btnBrowse" value="参照" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>

                                <button type="button" id="btnAddFile">＋</button>
                                <asp:Label ID="lblErr_File" runat="server" CssClass="field-error" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_Del" runat="server" Text="削除"></asp:Label></th>
                            <td>
                                <asp:CheckBox ID="chk_DelFlg" runat="server" Text="削除フラグ" Style="padding: 10px;" /></td>
                        </tr>
                        <tr>
                            <th>
                                <asp:Label ID="lbl_TutiKikan" runat="server" Text="通知期間"></asp:Label></th>
                            <td>
                                <script type="text/javascript">
                                    var txtTutiFromId = '<%= txt_TutiFrom_Hiduke.ClientID %>';
                                    var txtTutiToId = '<%= txt_TutiTo_Hiduke.ClientID %>';
                                </script>
                                <script src="Scripts/your.js" type="text/javascript"></script>
                                <asp:TextBox ID="txt_TutiFrom_Hiduke" Width="100px" runat="server" CssClass="CalendarInput" placeHolder="yyyy/MM/dd"></asp:TextBox>
                                <asp:Label ID="lbl_Hani" runat="server" Text="～"></asp:Label>
                                <asp:TextBox ID="txt_TutiTo_Hiduke" Width="100px" runat="server" CssClass="CalendarInput" placeHolder="yyyy/MM/dd"></asp:TextBox>
                                <asp:Label ID="lblErr_TutiKikan" runat="server" CssClass="field-error" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <div class="notice-right">
                <span class="notice-right-title">対象販売店</span>

                <div class="notice-right-button">
                    <button type="button" class="clear-button">全て解除</button>
                    <button type="button" class="choice-button">全て選択</button>
                </div>
                <div class="Hanbaiten-wrap">
                    <!-- 販売店リスト -->
                    <table class="Hanbaiten-table" style="table-layout: fixed;">
                        <tbody>
                            <asp:Repeater ID="rptHanbaiten" runat="server">
                                <ItemTemplate>
                                    <tr class="hanbaiten-row">
                                        <td>
                                            <asp:CheckBox ID="chkRow" runat="server" Checked='<%# Eval("IsChecked") %>' /></td>
                                        <td>
                                            <asp:Label ID="lblCd" runat="server" Text='<%# Eval("CD_HANBAITEN") %>' /></td>
                                        <td class="name">
                                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("MJ_HANBAITEN") %>' /></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Label ID="lblErr_Hanbaiten" runat="server" CssClass="field-error" style="margin-top:15px;" />
            </div>
        </div>
        <div style="width: 1090px;">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
        <div style="height: auto; width: 1090px; text-align: center; margin-top: 10px;">
            <asp:Button ID="Button1" runat="server" Text="登録" CssClass="btnRegister" OnClick="btnConf_Click" OnClientClick="if (!confirmBeforeSubmit()) return false;" UseSubmitBehavior="false" style="border: 1px solid #000000; border-radius: 2px;" />
        </div>
        <asp:Label ID="ErrMsg" Text="" runat="server" Font-Size="12pt" style="text-align:left;padding-left:5%;padding-top:1%" />
    </div>
</asp:Content>

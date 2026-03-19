using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Data;
using OmotenashiPortalSite.Common;
using System.IO;
using OmotenashiPortalSite.DataAccess;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10401 : BasePage
    {
        #region フィールド 
        /// <summary>
        /// BizLogic
        /// </summary>
        private BL_SC9P10401 bl_SC9P10401;
        /// <summary>
        /// 機能ID
        /// </summary>
        private const String FUNC_ID = "SC9P10401";
        /// <summary>
        /// 更新者ユーザー
        /// </summary>
        private const String FUNC_USER = "helpdesk";
        /// <summary>
        /// 新規時に分類DDL先頭へ入れる空文字
        /// </summary>
        private const String DEFAULT_BUNRUI = "";
        #endregion

        #region プロパティ

        /// <summary>
        /// 新規登録か更新かを保持する
        /// true: 更新 / false: 新規
        /// </summary>
        private bool UpdFlg
        {
            get { return (bool?)ViewState["UpdFlg"] ?? false; }
            set { ViewState["UpdFlg"] = value; }
        }

        /// <summary>
        /// 更新対象の通知IDを保持する
        /// 新規時は空文字
        /// </summary>
        private string cdTuti
        {
            get { return (string)(ViewState["cdTuti"] ?? ""); }
            set { ViewState["cdTuti"] = value; }
        }
        #endregion

        /// <summary>
        /// 初期表示(ページロードイベント)
        /// ・分類設定
        /// ・販売店取得
        /// ・新規/更新の判定
        /// 　・更新時は既存データを画面へ表示
        /// 　・新規時は初期値を設定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            // ファイルアップロード設定
            if (this.Form != null)
            {
                this.Form.Enctype = "multipart/form-data";
            }

            // 初回表示時のみ初期化
            if (!IsPostBack)
            {
                // パラメータ(通知コード)
                string id = Request.QueryString["id"];
                bl_SC9P10401 = new BL_SC9P10401(new Common.BaseBizLogic());

                // id存在チェック
                if (!string.IsNullOrEmpty(id))
                {
                    DataTable oshiraseDt = bl_SC9P10401.GetOshiraseList(id);

                    if (oshiraseDt == null || oshiraseDt.Rows.Count == 0)
                    {
                        this.ErrMsg.Text = "パラメータが設定されていません。おもてなしシステムの管理者へお問い合わせください。";
                        noticeForm.Visible = false;
                        Button1.Visible = false;
                        return;
                    }
                }

                // 分類データ取得
                DataTable tutibunrui = bl_SC9P10401.GetTUTIBUN();
                ddl_Bunrui.Items.Clear();
                ddl_Bunrui.DataSource = tutibunrui;
                ddl_Bunrui.DataTextField = "MJ_TUTIBUN";
                ddl_Bunrui.DataValueField = "KB_TUTIBUN";
                ddl_Bunrui.DataBind();
                // 新規登録時はドロップダウンの先頭に空行を追加
                if (string.IsNullOrEmpty(id))
                {
                    ddl_Bunrui.Items.Insert(0, new ListItem(DEFAULT_BUNRUI, ""));
                    ddl_Bunrui.SelectedIndex = 0;
                }

                bl_SC9P10401 = new BL_SC9P10401(new Common.BaseBizLogic());
                // 販売店一覧取得
                DataTable riyoMasterDt = bl_SC9P10401.GetRiyoMasterList(id);

                // 更新画面
                if (!string.IsNullOrEmpty(id))
                {
                    // 通知情報と添付ファイル情報を取得して設定
                    lblHeader.Text = CommonConstants.GamenHeaderInfo.HOME_HENSYU;
                    DataTable oshiraseDt = bl_SC9P10401.GetOshiraseList(id);
                    DataTable attachedFilesDt = bl_SC9P10401.GetAttachedFilesList(id);

                    initHanbaiten(oshiraseDt, riyoMasterDt);
                    init(oshiraseDt, attachedFilesDt);

                    chk_DelFlg.Style.Add("display", "");
                    UpdFlg = true;
                    cdTuti = id;
                }
                // 新規画面
                else
                {
                    // 初期状態を設定
                    chk_DelFlg.Style.Add("display", "none");
                    lblHeader.Text = CommonConstants.GamenHeaderInfo.HOME_SHINKI;
                    UpdFlg = false;
                    cdTuti = "";

                    initHanbaiten(null, riyoMasterDt);

                    txt_TutiFrom_Hiduke.Text = DateTime.Today.AddDays(1).ToString("yyyy/MM/dd");
                    txt_TutiTo_Hiduke.Text = DateTime.Today.AddDays(91).ToString("yyyy/MM/dd");
                }
            }
        }

        /// <summary>
        /// 更新時の初期表示内容
        /// ・分類
        /// ・件名
        /// ・内容
        /// ・通知期間
        /// ・添付ファイル
        /// ・削除フラグ
        /// </summary>
        private void init(DataTable oshiraseDt, DataTable attachedFilesDt)
        {
            // 分類の選択状態を設定
            var kb = (oshiraseDt.Rows[0]["KB_TUTIBUN"]?.ToString() ?? "").Trim();
            var item = ddl_Bunrui.Items
                .Cast<ListItem>()
                .FirstOrDefault(x => (x.Value ?? "").Trim() == kb);
            if (item != null)
            {
                ddl_Bunrui.ClearSelection();
                item.Selected = true;
            }

            //件名の設定
            String strTitle = oshiraseDt.Rows[0]["MJ_TUTITLE"].ToString();
            this.txt_Title.Text = NormalizeTitle(strTitle);
            // 内容を設定
            String strTsutiMessage = oshiraseDt.Rows[0]["MJ_TUTIMESSAGE"].ToString();
            this.txt_Message.Text = strTsutiMessage;
            //通知期間Fromの設定
            String strTsutiFrom = oshiraseDt.Rows[0]["DD_TUTIFROM"].ToString();
            String[] arr_TsutiFrom = strTsutiFrom.Split(' ');
            this.txt_TutiFrom_Hiduke.Text = arr_TsutiFrom[BL_SC9P10401.TUTIKikanDate.HIDUKE];
            //通知期間Toの設定
            String strTsutiTo = oshiraseDt.Rows[0]["DD_TUTITO"].ToString();
            String[] arr_TsutiTo = strTsutiTo.Split(' ');
            this.txt_TutiTo_Hiduke.Text = arr_TsutiTo[BL_SC9P10401.TUTIKikanDate.HIDUKE];
            //添付ファイル一覧を設定
            rptFiles.DataSource = attachedFilesDt;
            rptFiles.DataBind();
            //削除フラグの設定
            if (oshiraseDt.Rows[0]["MJ_DELFLG"].ToString() == CommonConstants.FLG.OFF)
            {
                this.chk_DelFlg.Checked = false;
            }
            else
            {
                this.chk_DelFlg.Checked = true;
            }
        }

        /// <summary>
        /// 販売店一覧の初期表示処理
        /// ・販売店一覧をバインド
        /// ・更新時は対象販売店をチェック状態にする
        /// </summary>
        private void initHanbaiten(DataTable oshiraseDt, DataTable riyoMasterDt)
        {
            // 新規
            if (riyoMasterDt == null)
            {
                riyoMasterDt = new DataTable();
            }

            var checkedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 更新：対象販売店コードをHashSetへ格納
            if (oshiraseDt != null && oshiraseDt.Rows.Count > 0)
            {
                var taisyoHanbaitenAll = (oshiraseDt.Rows[0]["MJ_TAISHOHANBAITEN"]?.ToString() ?? "");
                foreach (var x in taisyoHanbaitenAll.Split(','))
                {
                    var taisyoHanbaiten = x.Trim();
                    if (taisyoHanbaiten.Length > 0)
                    {
                        checkedSet.Add(taisyoHanbaiten);
                    }
                }
            }
            // 画面表示用のチェック列を追加する
            if (!riyoMasterDt.Columns.Contains("IsChecked"))
            {
                riyoMasterDt.Columns.Add("IsChecked", typeof(bool));
            }
            // 販売店ごとにチェック有無を設定
            foreach (DataRow row in riyoMasterDt.Rows)
            {
                var cd = (row["CD_HANBAITEN"]?.ToString() ?? "").Trim();
                row["IsChecked"] = checkedSet.Contains(cd);
            }
            // 一覧表示
            rptHanbaiten.DataSource = riyoMasterDt;
            rptHanbaiten.DataBind();
        }

        /// <summary>
        /// 登録ボタン押下処理
        /// ・入力内容チェック
        /// ・画面入力値をDTOへ変換
        /// ・新規/更新の保存処理呼び出し
        /// ・保存完了後は最新情報を再取得して再表示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConf_Click(object sender, EventArgs e)
        {
            // メッセージ初期化
            lblMessage.Text = "";
            ApplyInputErrors(null);

            // 入力内容チェック
            var validation = ValidateInputs();
            if (validation.HasError)
            {
                ApplyInputErrors(validation);
                return;
            }

            // 画面入力値を格納
            var input = new NoticeEditInput();
            var bl = new BL_SC9P10401(new Common.BaseBizLogic());
            input.IsUpdate = UpdFlg;
            input.NoticeId = cdTuti;
            input.Bunrui = ddl_Bunrui.SelectedValue;
            input.Title = NormalizeTitle(txt_Title.Text);
            input.Message = txt_Message.Text ?? "";
            input.TutiFrom = txt_TutiFrom_Hiduke.Text;
            input.TutiTo = txt_TutiTo_Hiduke.Text;
            input.DeleteFlag = chk_DelFlg.Checked;
            input.UpdateUser = FUNC_USER;
            input.UpdateApp = FUNC_ID;
            input.TargetHanbaiten = GetSelectedHanbaiten();
            input.Files = CollectUploadedFiles();
            // DBへ登録
            SaveResult result = bl.SaveNotice(input, GetNoticeBaseFolder(Server));

            // 保存失敗時：メッセージ表示して終了
            if (!result.Success)
            {
                lblMessage.Text = result.Message;
                return;
            }

            // 保存成功時：メッセージを表示
            lblMessage.Text = input.IsUpdate
                ? CommonConstants.Message.MSG_004
                : CommonConstants.Message.MSG_003;

            // 保存後の最新状態をDBから再取得して画面へ再反映
            var latestOshirase = bl.GetOshiraseList(result.NoticeId);
            var latestFiles = bl.GetAttachedFilesList(result.NoticeId);
            var riyoMaster = bl.GetRiyoMasterList(result.NoticeId);
            initHanbaiten(latestOshirase, riyoMaster);
            init(latestOshirase, latestFiles);
            UpdFlg = true;
            cdTuti = result.NoticeId;
        }

        /// <summary>
        /// 入力内容チェック
        /// ・分類
        /// ・件名
        /// ・内容
        /// ・通知期間
        /// ・対象販売店
        /// ・添付ファイル名重複
        /// </summary>
        private ValidationResultEx ValidateInputs()
        {
            var result = new ValidationResultEx();

            // 分類(未選択)
            var bunrui = (ddl_Bunrui.SelectedValue ?? "").Trim();
            if (string.IsNullOrEmpty(bunrui))
            {
                result.Bunrui = CommonConstants.InputCheckMessage.MSG001;
            }

            // 件名(必須・桁数)
            var title = (txt_Title.Text ?? "");
            if (string.IsNullOrWhiteSpace(title))
            {
                result.Title = CommonConstants.InputCheckMessage.MSG002;
            }
            else if (ContainsHtmlTag(title))
            {
                result.Title = CommonConstants.InputCheckMessage.MSG016;
            }
            else if (GetSjisByteLen(title.Replace("\r\n", "\n")) > 40)
            {
                result.Title = CommonConstants.InputCheckMessage.MSG003;
            }

            // 内容(必須・桁数)
            var msg = (txt_Message.Text ?? "");
            if (string.IsNullOrWhiteSpace(msg))
            {
                result.Message = CommonConstants.InputCheckMessage.MSG004;
            }
            else if (ContainsHtmlTag(msg))
            {
                result.Message = CommonConstants.InputCheckMessage.MSG016;
            }
            else if (GetSjisByteLen(msg.Replace("\r\n", "\n")) > 2000)
            {
                result.Message = CommonConstants.InputCheckMessage.MSG005;
            }

            // 通知期間(必須・不正・逆転)
            bool fromOk = true;
            bool toOk = true;
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(txt_TutiFrom_Hiduke.Text))
            {
                result.TutiKikan = CommonConstants.InputCheckMessage.MSG006;
                fromOk = false;
            }
            else if (!TryParseYmd(txt_TutiFrom_Hiduke.Text, out fromDt))
            {
                result.TutiKikan = CommonConstants.InputCheckMessage.MSG007;
                fromOk = false;
            }

            if (string.IsNullOrWhiteSpace(txt_TutiTo_Hiduke.Text))
            {
                result.TutiKikan += (string.IsNullOrEmpty(result.TutiKikan) ? "" : "<br />")
                    + CommonConstants.InputCheckMessage.MSG008;
                toOk = false;
            }
            else if (!TryParseYmd(txt_TutiTo_Hiduke.Text, out toDt))
            {
                result.TutiKikan += (string.IsNullOrEmpty(result.TutiKikan) ? "" : "<br />")
                    + CommonConstants.InputCheckMessage.MSG009;
                toOk = false;
            }

            if (fromOk && toOk && fromDt > toDt)
            {
                result.TutiKikan += (string.IsNullOrEmpty(result.TutiKikan) ? "" : "<br />")
                    + CommonConstants.InputCheckMessage.MSG010;
            }

            // 販売店(必須)
            bool hasCheckedHanbaiten = false;
            foreach (RepeaterItem item in rptHanbaiten.Items)
            {
                var chk = item.FindControl("chkRow") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    hasCheckedHanbaiten = true;
                    break;
                }
            }
            if (!hasCheckedHanbaiten)
            {
                result.Hanbaiten = CommonConstants.InputCheckMessage.MSG012;
            }

            // 添付ファイル名(重複)
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (UpdFlg)
            {
                // DBから既存添付を取得（CD_LOG順）
                bl_SC9P10401 = new BL_SC9P10401(new Common.BaseBizLogic());
                var attachedFilesDt = bl_SC9P10401.GetAttachedFilesList(cdTuti);

                for (int i = 0; i < rptFiles.Items.Count; i++)
                {
                    string finalName = "";

                    // 既存行に新規ファイルか参照されているか判定
                    var postedFile = Request.Files["TempFile" + i];
                    if (postedFile != null && !string.IsNullOrEmpty(Path.GetFileName(postedFile.FileName)))
                    {
                        finalName = Path.GetFileName(postedFile.FileName);
                    }
                    else
                    {
                        // 未変更なら既存ファイル名
                        if (i < attachedFilesDt.Rows.Count)
                        {
                            var oldPath = attachedFilesDt.Rows[i]["MJ_TENPFILE"]?.ToString() ?? "";
                            finalName = Path.GetFileName(oldPath);
                        }
                    }

                    if (!string.IsNullOrEmpty(finalName) && !seen.Add(finalName))
                    {
                        result.File = CommonConstants.InputCheckMessage.MSG011;
                        return result;
                    }
                }
            }

            // 新規行（更新時の追加行 / 新規登録時の全行）
            int startIndex = UpdFlg ? rptFiles.Items.Count : 0;

            for (int i = startIndex; ; i++)
            {
                var postedFile = Request.Files["TempFile" + i];
                if (postedFile == null) break;

                var name = Path.GetFileName(postedFile.FileName);
                if (string.IsNullOrEmpty(name)) continue;

                if (!seen.Add(name))
                {
                    result.File = CommonConstants.InputCheckMessage.MSG011;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// 入力チェック結果を一括で画面へ反映する
        /// </summary>
        private void ApplyInputErrors(ValidationResultEx result)
        {
            lblErr_Bunrui.Text = result?.Bunrui ?? "";
            lblErr_Title.Text = result?.Title ?? "";
            lblErr_Message.Text = result?.Message ?? "";
            lblErr_TutiKikan.Text = result?.TutiKikan ?? "";
            lblErr_Hanbaiten.Text = result?.Hanbaiten ?? "";
            lblErr_File.Text = result?.File ?? "";
        }

        /// <summary>
        /// 件名の改行を除去する
        /// </summary>
        private string NormalizeTitle(string title)
        {
            title = title ?? "";
            return title.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace("<br />", "");
        }

        private static bool ContainsHtmlTag(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            return Regex.IsMatch(
                text,
                @"<\s*/?\s*[A-Za-z][A-Za-z0-9]*(\s+[^<>]*?)?\s*/?\s*>",
                RegexOptions.Singleline
            );
        }

        /// <summary>
        /// バイト数計算
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private static int GetSjisByteLen(string s)
        {
            if (s == null) return 0;
            return System.Text.Encoding.GetEncoding("shift_jis").GetByteCount(s);
        }

        /// <summary>
        /// 添付ファイル存在チェック(trueの場合上書き確認アラートをフロントで表示)
        /// </summary>
        /// <param name="strFilePath"></param>
        /// <returns></returns>
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static String ChkFileUpload(String strFilePath)
        {
            var server = System.Web.HttpContext.Current.Server;
            string strFolder = GetNoticeBaseFolder(server);

            String fileName = Path.GetFileName(strFilePath);
            if (!Directory.Exists(strFolder))
            {
                return "false";
            }

            string fullPath = Path.Combine(strFolder, fileName);

            return File.Exists(fullPath) ? "true" : "false";
        }

        /// <summary>
        /// 添付ファイルの保存先物理パスを取得する
        /// </summary>
        private static string GetNoticeBaseFolder(HttpServerUtility server)
        {
            var folder = server.MapPath("./Documents/Notice/");
            //サーバー上の確認フォルダをフロント画面に変更
            if (folder.Contains(CommonConstants.ConvTempFile.MASMEN))
            {
                //格納先ディレクトリパスに「masterMaintenance」が存在した時は「website」に変換する
                folder = folder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
            }
            return folder;
        }

        /// <summary>
        /// 画面上で選択された添付ファイルを収集し返却する
        /// </summary>
        /// <returns></returns>
        private List<NoticeFileInput> CollectUploadedFiles()
        {
            var list = new List<NoticeFileInput>();

            // 既存添付行分ループ
            for (int i = 0; i < rptFiles.Items.Count; i++)
            {
                var postedFile = Request.Files["TempFile" + i];
                if (postedFile == null) continue;

                var fileName = Path.GetFileName(postedFile.FileName);
                if (string.IsNullOrEmpty(fileName)) continue;

                // i行に埋め込んでいるCD_LOGを取得し設定
                var item = rptFiles.Items[i];
                var hidCdLog = item.FindControl("hidCdLog") as HiddenField;

                //リストに追加
                list.Add(new NoticeFileInput
                {
                    // 既存レコードの識別子
                    CdLog = hidCdLog != null ? (hidCdLog.Value ?? "").Trim() : "",
                    FileName = Path.GetFileName(postedFile.FileName),
                    Content = ReadAllBytes(postedFile),
                    IsExistingRow = true
                });
            }

            // 新規添付行分ループ
            for (int i = rptFiles.Items.Count; ; i++)
            {
                // i番目のfile inputに対応するアップロードファイルを取得
                var postedFile = Request.Files["TempFile" + i];
                if (postedFile == null) break;

                var fileName = Path.GetFileName(postedFile.FileName);
                if (string.IsNullOrEmpty(fileName)) continue;

                //リストに追加
                list.Add(new NoticeFileInput
                {
                    // 新規行のCD_LOGは空で設定
                    CdLog = "",
                    FileName = Path.GetFileName(postedFile.FileName),
                    Content = ReadAllBytes(postedFile),
                    IsExistingRow = false
                });
            }
            return list;
        }

        /// <summary>
        /// HttpPostedFileをbyte配列へ読み込む
        /// BL層へ渡すために画面側でファイル内容をメモリへ展開する
        /// </summary>
        private byte[] ReadAllBytes(HttpPostedFile postedFile)
        {
            using (var ms = new MemoryStream())
            {
                postedFile.InputStream.CopyTo(ms);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// 日付チェック
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private static bool TryParseYmd(string s, out DateTime dt)
        {
            return DateTime.TryParseExact(
                s?.Trim(),
                "yyyy/MM/dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out dt
            );
        }

        /// <summary>
        /// チェックした対象販売店コードをカンマ連結
        /// </summary>
        /// <returns>対象販売店</returns>
        private string GetSelectedHanbaiten()
        {
            var list = new List<string>();

            foreach (RepeaterItem item in rptHanbaiten.Items)
            {
                var chk = item.FindControl("chkRow") as CheckBox;
                var lbl = item.FindControl("lblCd") as Label;

                if (chk != null && chk.Checked && lbl != null)
                {
                    var cd = (lbl.Text ?? "").Trim();
                    if (!string.IsNullOrEmpty(cd)) list.Add(cd);
                }
            }

            return string.Join(",", list);
        }
    }
}
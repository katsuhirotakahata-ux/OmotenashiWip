using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Data;
using OmotenashiPortalSite.Common;
using System.IO;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10401 : System.Web.UI.Page
    {
        private class ValidationResultEx
        {
            public string Bunrui { get; set; }
            public string Title { get; set; }
            public string Message { get; set; }
            public string TutiKikan { get; set; }
            public string Hanbaiten { get; set; }
            public string File { get; set; }

            public bool HasError =>
                !string.IsNullOrEmpty(Bunrui) ||
                !string.IsNullOrEmpty(Title) ||
                !string.IsNullOrEmpty(Message) ||
                !string.IsNullOrEmpty(TutiKikan) ||
                !string.IsNullOrEmpty(Hanbaiten) ||
                !string.IsNullOrEmpty(File);
        }

        private String FUNC_ID = "SC9P10401";
        private String FUNC_USER = "helpdesk";
        private static BL_CommonDdl bl_CommonDdl;
        private static BL_SC9P10401 bl_SC9P10401;
        private static Boolean UpdFlg;
        private static String StrId;
        private static DataTable attachedFiles;
        private static String StrFileName;
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");
        private String DEFAULT_BUNRUI = "";

        /// <summary>
        /// 初期表示(ページロードイベント)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Form != null)
            {
                this.Form.Enctype = "multipart/form-data";
            }

            if (IsPostBack)
            {

            }
            else
            {
                String url1 = Request.RawUrl;
                string id = Request.QueryString["id"];
                UpdFlg = new Boolean();


                bl_CommonDdl = new BL_CommonDdl(new Common.BaseBizLogic());

                DataTable tutibunrui = bl_CommonDdl.GetTUTIBUN();

                ddl_Bunrui.Items.Clear();
                ddl_Bunrui.DataSource = tutibunrui;
                ddl_Bunrui.DataTextField = "MJ_TUTIBUN";
                ddl_Bunrui.DataValueField = "KB_TUTIBUN";
                ddl_Bunrui.DataBind();

                // 新規時は先頭に空項目を追加
                if (id == null)
                {
                    ddl_Bunrui.Items.Insert(0, new ListItem(DEFAULT_BUNRUI, ""));
                    ddl_Bunrui.SelectedIndex = 0;
                }

                bl_SC9P10401 = new BL_SC9P10401(new Common.BaseBizLogic());
                DataTable riyoMasterDt = new DataTable();
                riyoMasterDt = bl_SC9P10401.GetRiyoMasterList(id);

                if (id != null)
                {
                    //更新処理
                    DataTable oshiraseDt = new DataTable();
                    DataTable attachedFilesDt = new DataTable();
                    oshiraseDt = bl_SC9P10401.GetOshiraseList(id);
                    attachedFilesDt = bl_SC9P10401.GetAttachedFilesList(id);
                    initHanbaiten(oshiraseDt, riyoMasterDt);
                    init(oshiraseDt, attachedFilesDt);

                    this.chk_DelFlg.Style.Add("display", "");
                    UpdFlg = true;
                    StrId = id;
                }
                else
                {
                    //新規登録
                    this.chk_DelFlg.Style.Add("display", "none");
                    lblHeader.Text = CommonConstants.GamenHeaderInfo.HOME_SHINKI;
                    UpdFlg = false;
                    initHanbaiten(null, riyoMasterDt);
                    //通知期間Fromの設定
                    this.txt_TutiFrom_Hiduke.Text = DateTime.Today.AddDays(1).ToString("yyyy/MM/dd");
                    //通知期間Toの設定
                    this.txt_TutiTo_Hiduke.Text = DateTime.Today.AddDays(91).ToString("yyyy/MM/dd");
                }
            }
        }

        /// <summary>UniqueID
        /// 更新時の画面初期処理
        /// </summary>
        private void init(DataTable oshiraseDt, DataTable attachedFilesDt)
        {
            //分類の設定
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
            this.txt_Title.Text = strTitle.Replace("<br />", "\r\n");
            // 内容
            String strTsutiMessage = oshiraseDt.Rows[0]["MJ_TUTIMESSAGE"].ToString();
            this.txt_Message.Text = strTsutiMessage.Replace("<br />", "\r\n");
            //通知期間Fromの設定
            String strTsutiFrom = oshiraseDt.Rows[0]["DD_TUTIFROM"].ToString();
            String[] arr_TsutiFrom = strTsutiFrom.Split(' ');
            this.txt_TutiFrom_Hiduke.Text = arr_TsutiFrom[BL_SC9P10401.TUTIKikanDate.HIDUKE];
            //通知期間Toの設定
            String strTsutiTo = oshiraseDt.Rows[0]["DD_TUTITO"].ToString();
            String[] arr_TsutiTo = strTsutiTo.Split(' ');
            this.txt_TutiTo_Hiduke.Text = arr_TsutiTo[BL_SC9P10401.TUTIKikanDate.HIDUKE];
            //添付ファイル名
            rptFiles.DataSource = attachedFilesDt;
            attachedFiles = attachedFilesDt;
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
            lblHeader.Text = CommonConstants.GamenHeaderInfo.HOME_HENSYU;
        }

        /// <summary>UniqueID
        /// 販売店リストの画面初期処理
        /// </summary>
        private void initHanbaiten(DataTable oshiraseDt, DataTable riyoMasterDt)
        {
            if (riyoMasterDt == null) riyoMasterDt = new DataTable();

            var checkedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (oshiraseDt != null && oshiraseDt.Rows.Count > 0)
            {
                var s = (oshiraseDt.Rows[0]["MJ_TAISHOHANBAITEN"]?.ToString() ?? "");
                foreach (var x in s.Split(',')) { var c = x.Trim(); if (c.Length > 0) checkedSet.Add(c); }
            }

            if (!riyoMasterDt.Columns.Contains("IsChecked"))
                riyoMasterDt.Columns.Add("IsChecked", typeof(bool));

            foreach (DataRow row in riyoMasterDt.Rows)
            {
                var cd = (row["CD_HANBAITEN"]?.ToString() ?? "").Trim();
                row["IsChecked"] = checkedSet.Contains(cd);
            }

            rptHanbaiten.DataSource = riyoMasterDt;
            rptHanbaiten.DataBind();

        }

        private List<HttpPostedFile> GetPostedTempFiles()
        {
            var list = new List<HttpPostedFile>();

            for (int i = 0; i < Request.Files.Count; i++)
            {
                var key = Request.Files.AllKeys[i] ?? "";
                var f = Request.Files[i];

                if (f == null || f.ContentLength == 0) continue;
                if (!key.StartsWith("TempFile", StringComparison.OrdinalIgnoreCase)) continue;

                list.Add(f);
            }

            return list;
        }

        /// <summary>
        /// 確認ボタンクリックイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConf_Click(object sender, EventArgs e)
        {
            List<(string cdLog,string fileName)>　updateFiles = new List<(string cdLog,string fileName)>();
            var sFile = attachedFiles;
            foreach (RepeaterItem file in rptFiles.Items)
            {
                // HiddenFieldをFindControlで取得
                HiddenField hfUserId = (HiddenField)file.FindControl("hidCdLog");

                // 最新ファイルを取得
                HttpPostedFile uploadedFile = Request.Files["TempFile" + file.ItemIndex];
                if ((uploadedFile != null && uploadedFile.ContentLength > 0) && (hfUserId != null))
                {
                    string fileName = System.IO.Path.GetFileName(uploadedFile.FileName);
                    string userId = hfUserId.Value;
                    string cdLog = sFile.Rows[file.ItemIndex]["MJ_TENPFILE"].ToString();
                    String FileName = Path.GetFileName(cdLog);

                    if (!fileName.Equals(FileName))
                    {
                        updateFiles.Add((userId, fileName));
                    }
                }
            }

            // メッセージ初期化
            lblMessage.Text = "";
            ApplyInputErrors(null);

            // 1：入力内容チェック
            var validation = ValidateInputs();
            if (validation.HasError)
            {
                ApplyInputErrors(validation);
                return;
            }

            // 2： TVWL701をUPDATE/INSERT
            var bl = new BL_SC9P10401(new Common.BaseBizLogic());
            var now = DateTime.Now;

            var p701 = Upsert701(bl, now);
            if (p701 == null)
            {
                lblMessage.Text = CommonConstants.Message.MSG_005;
                return;
            }

            // 3： TVWL706をUPDATE/INSERT
            var ok706 = Upsert706AndSaveFiles(bl, p701.CD_TUTI, now, updateFiles);
            if (!ok706)
            {
                // Upsert706AndSaveFiles内で lblMessage をセットしているなら return だけでもOK
                if (string.IsNullOrEmpty(lblMessage.Text))
                    lblMessage.Text = CommonConstants.Message.MSG_010;
                return;
            }

            lblMessage.Text = UpdFlg ? CommonConstants.Message.MSG_004 : CommonConstants.Message.MSG_003;
        }

        /// <summary>
        /// 1： 入力内容チェック(確認ボタンクリックイベントから呼び出す)
        /// </summary>
        private ValidationResultEx ValidateInputs()
        {
            var result = new ValidationResultEx();

            // 分類
            var bunrui = (ddl_Bunrui.SelectedValue ?? "").Trim();
            if (string.IsNullOrEmpty(bunrui))
            {
                result.Bunrui = CommonConstants.InputCheckMessage.MSG001;
            }

            // 件名
            var title = (txt_Title.Text ?? "");
            if (string.IsNullOrWhiteSpace(title))
            {
                result.Title = CommonConstants.InputCheckMessage.MSG002;
            }
            else if (GetSjisByteLen(title.Replace("\r\n", "\n")) > 40)
            {
                result.Title = CommonConstants.InputCheckMessage.MSG003;
            }

            // 内容
            var msg = (txt_Message.Text ?? "");
            if (string.IsNullOrWhiteSpace(msg))
            {
                result.Message = CommonConstants.InputCheckMessage.MSG004;
            }
            else if (GetSjisByteLen(msg.Replace("\r\n", "\n")) > 2000)
            {
                result.Message = CommonConstants.InputCheckMessage.MSG005;
            }

            // 通知期間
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

            // 販売店
            if (!HasAnyHanbaitenChecked())
            {
                result.Hanbaiten = CommonConstants.InputCheckMessage.MSG012;
            }

            // 添付ファイル名重複
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Request.Files.Count; i++)
            {
                var key = Request.Files.AllKeys[i] ?? "";
                if (!key.StartsWith("TempFile", StringComparison.OrdinalIgnoreCase)) continue;

                var f = Request.Files[i];
                if (f == null || f.ContentLength == 0) continue;

                var name = Path.GetFileName(f.FileName);
                if (string.IsNullOrEmpty(name)) continue;

                if (!seen.Add(name))
                {
                    result.File = CommonConstants.InputCheckMessage.MSG011;
                    break;
                }
            }

            return result;
        }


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
        /// 2： TVWL701をUPDATE/INSERT(確認ボタンクリックイベントから呼び出す)
        /// </summary>
        /// <param name="bl"></param>
        /// <param name="now"></param>
        private TVWL701T Upsert701(BL_SC9P10401 bl, DateTime now)
        {
            var param = new TVWL701T();

            // CD_TUTI採番
            if (!UpdFlg)
            {
                param.CD_TUTI = GetInsertTutiCd();
                param.CD_SKSISYA = FUNC_USER;
                param.CD_SKSIAPP = FUNC_ID;
            }
            else
            {
                param.CD_TUTI = StrId;
            }

            // 値セット
            param.KB_TUTIBUN = ddl_Bunrui.SelectedValue;
            param.MJ_TAISHOHANBAITEN = GetSelectedHanbaitenCsv();
            var title = (txt_Title.Text ?? "");
            title = title.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace("<br />", "");
            param.MJ_TUTITLE = title;
            param.MJ_TUTIMESSAGE = txt_Message.Text;
            param.DD_TUTIFROM = txt_TutiFrom_Hiduke.Text;
            param.DD_TUTITO = txt_TutiTo_Hiduke.Text;
            param.MJ_DELFLG = chk_DelFlg.Checked ? CommonConstants.FLG.ON : CommonConstants.FLG.OFF;
            param.CD_KSNSYA = FUNC_USER;
            param.CD_KSNAPP = FUNC_ID;
            param.DT_KOSIN = now.ToString("yyyy/MM/dd HH:mm:ss");

            // INSERT/UPDATE
            var ok = !UpdFlg ? bl.InsertTVWL701T(param) : bl.UpdateTVWL701T(param);
            return ok ? param : null;
        }

        /// <summary>
        /// 3： TVWL706をUPDATE/INSERT(確認ボタンクリックイベントから呼び出す)
        /// </summary>
        /// <param name="bl"></param>
        /// <param name="now"></param>
        private bool Upsert706AndSaveFiles(BL_SC9P10401 bl, string cdTuti, DateTime now,List<(string,string)> updateFiles)
        {
            //var cdLog = hidCdLog.Txt;
            var postedFiles = GetPostedTempFiles();

            // アップロードがない場合
            if ((updateFiles.Count==0|| updateFiles == null)&& UpdFlg)
            {
                return false;
            }


            // 保存先フォルダ
            var baseFolder = ResolveNoticeBaseFolder();
            var destDir = System.IO.Path.Combine(baseFolder, cdTuti);
            if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir);

            // 既存添付ファイル
            //var attachedDt = bl.GetAttachedFilesList(cdTuti);

            //var existingByLog = attachedDt.AsEnumerable()
            //    .ToDictionary(
            //        r => (r["CD_LOG"]?.ToString() ?? "").Trim(),
            //        r => (r["MJ_TENPFILE"]?.ToString() ?? "").Trim(),
            //        StringComparer.OrdinalIgnoreCase
            //    );

            // MJ_TENPFILEをCD_LOGで昇順にする
            //var sortedLogs = existingByLog.Keys
            //    .Select(x => int.TryParse(x, out var n) ? n : (int?)null)
            //    .Where(n => n.HasValue)
            //    .Select(n => n.Value)
            //    .OrderBy(n => n)
            //    .ToList();

            //var maxLog = sortedLogs.Count > 0 ? sortedLogs.Max() : 0;

            // 1件ずつ保存　→　CD_LOG決定　→　INSERT/UPDATE
            for (int i = 0; i < postedFiles.Count; i++)
            {
                var file = postedFiles[i];
                var cdLog = updateFiles[i].Item1;
                var mjFile = updateFiles[i].Item2;
                var savePath = Path.Combine(destDir, mjFile);

                // 保存/上書き
                try
                {
                    if (File.Exists(savePath)) File.Delete(savePath);
                    file.SaveAs(savePath);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    lblMessage.Text = CommonConstants.Message.MSG_011;
                    return false;
                }

                var param = new TVWL706T();
                param.CD_TUTI = cdTuti;
                param.MJ_TENPFILE = $"./Documents/Notice/{cdTuti}/{mjFile}";
                param.CD_KSNSYA = FUNC_USER;
                param.CD_KSNAPP = FUNC_ID;
                param.DT_KOSIN = now.ToString("yyyy/MM/dd HH:mm:ss");

                bool ok;
                if (UpdFlg)
                {
                    param.CD_LOG = cdLog.ToString();
                    ok = bl.UpdateTVWL706T(param);
                }
                else
                {
                    ok = bl.InsertTVWL706T(param);
                }

                if (!ok)
                {
                    lblMessage.Text = CommonConstants.Message.MSG_010;
                    return false;
                }
            }

            return true;
        }


        private string ResolveNoticeBaseFolder()
        {
            var baseFolder = Server.MapPath("./Documents/Notice/");
            if (baseFolder.Contains(CommonConstants.ConvTempFile.MASMEN))
                baseFolder = baseFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
            return baseFolder;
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
        /// 対象販売店チェック有無チェック
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private bool HasAnyHanbaitenChecked()
        {
            foreach (RepeaterItem item in rptHanbaiten.Items)
            {
                var chk = item.FindControl("chkRow") as CheckBox;
                if (chk != null && chk.Checked) return true;
            }
            return false;
        }


        /// <summary>
        /// ファイルアップロードチェック
        /// </summary>
        /// <param name="strFilePath"></param>
        /// <returns></returns>
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static String ChkFileUpload(String strFilePath)
        {
            string strFolder;

            strFolder = System.Web.HttpContext.Current.Server.MapPath("./Documents/Notice/");
            if (strFolder.Contains(CommonConstants.ConvTempFile.MASMEN) == true)
            {
                strFolder = strFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
            }
            String FileName = Path.GetFileName(strFilePath);
            if (!Directory.Exists(strFolder))
            {
                return "false";
            }

            strFilePath = strFolder + FileName;

            if (File.Exists(strFilePath))
            {
                return "true";
            }
            else
            {
                return "false";
            }
        }

        /// <summary>
        /// 通知コードのMAX値+1を取得する
        /// </summary>
        /// <returns>通知コードMAX値+1</returns>
        private string GetInsertTutiCd()
        {
            if (bl_SC9P10401 == null)
                bl_SC9P10401 = new BL_SC9P10401(new Common.BaseBizLogic());

            DataTable maxDt = bl_SC9P10401.GetMaxTutiCd();
            string strMaxTuti = maxDt.Rows[0].ItemArray[BL_SC9P10401.MaxTutiCdKomoku.TUTI].ToString();
            int intMaxTuti = int.Parse(strMaxTuti) + 1;
            return intMaxTuti.ToString("000000000");
        }

        /// <summary>
        /// チェックした対象販売店コードをカンマ連結
        /// </summary>
        /// <returns>対象販売店</returns>
        private string GetSelectedHanbaitenCsv()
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
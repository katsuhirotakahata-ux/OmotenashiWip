using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Data;
using OmotenashiPortalSite.Common;
using System.IO;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10501 : BasePage
    {
        private static BL_CommonDdl bl_CommonDdl;
        private static BL_SC9P10501 bl_FileUpload;
        private static Boolean UpdFlg;
        private static String StrId;
        private static String StrFileName;
        /// <summary>遷移元情報</summary>
        private static String argTransition_Moto;
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");
        private static String  ERROR_MESSAGE= "この画面は操作できません";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }else
            {
                if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
                {
                    this.ErrMsg.Text = ERROR_MESSAGE;
                    lblHeader.Visible = false;
                    tblForm.Visible = false;
                    btnCheck.Visible = false;
                    return;
                }

                String url1 = Request.RawUrl;
                string id = Request.QueryString["id"];
                UpdFlg = new Boolean();
                bl_CommonDdl = new BL_CommonDdl(new Common.BaseBizLogic());
                //ドロップダウンリストのリスト設定
                SetDdlInfo();
                //セッション情報取得とクリア
                argTransition_Moto=(String)Session["TRANSITION_MOTO"];
                Session["TVWL702T"] = null;
                if (id != null)
                {
                    //更新処理
                    DataTable fileKanriDt = new DataTable();
                    bl_FileUpload = new BL_SC9P10501(new Common.BaseBizLogic());
                    fileKanriDt = bl_FileUpload.GetFileUploadInfo(id);

                    SetKoshinInit(fileKanriDt);
                    //ヘッダー内容設定
                    SetHeaderInfo(true);

                    UpdFlg = true;
                    StrId = id;
                }
                else
                {
                    //ヘッダー内容設定
                    SetHeaderInfo(false);
                    //新規登録処理
                    UpdFlg = false;
                    chk_DelFlg.Style.Add("display", "none");
                }
                SetInitEnabled();



            }
        }

        /// <summary>
        /// ヘッダー情報設定
        /// <param name="UpdFlg"></param>
        /// </summary>
        private void SetHeaderInfo(Boolean UpdInfo)
        {
            if (UpdInfo == true)
            {
                //編集
                if (argTransition_Moto == CommonConstants.GamenInfo.DOWNLOADFILELIST)
                {
                    this.lblHeader.Text = CommonConstants.GamenHeaderInfo.DOWNLOADFILELIST_HENSYU;
                }
                else if (argTransition_Moto == CommonConstants.GamenInfo.DOWNLOADMANUAL)
                {
                    this.lblHeader.Text = CommonConstants.GamenHeaderInfo.DOWNLOADMANUAL_HENSYU;
                }
            }
            else
            {
                //新規
                if (argTransition_Moto == CommonConstants.GamenInfo.DOWNLOADFILELIST)
                {
                    this.lblHeader.Text = CommonConstants.GamenHeaderInfo.DOWNLOADFILELIST_SHINKI;
                    ddl_Kubun.SelectedValue = CommonConstants.KbDonwloadFile.TYOUHYOU;
                }
                else if (argTransition_Moto == CommonConstants.GamenInfo.DOWNLOADMANUAL)
                {
                    this.lblHeader.Text = CommonConstants.GamenHeaderInfo.DOWNLOADMANUAL_SHINKI;
                    ddl_Kubun.SelectedValue = CommonConstants.KbDonwloadFile.MANUAL;
                }
                ddl_Kubun.Enabled = false;
            }
        }

        /// <summary>
        /// ドロップダウンリストのリスト設定
        /// </summary>
        private void SetDdlInfo()
        {
            //送付先区分のドロップダウンリスト作成
            ddl_SofuKbn.Items.Clear();
            ddl_SofuKbn.DataSource = bl_CommonDdl.GetSofusakiList();
            ddl_SofuKbn.DataTextField = "Name";
            ddl_SofuKbn.DataValueField = "Code";
            ddl_SofuKbn.DataBind();

            //ファイル区分のドロップダウンリスト作成
            ddl_Kubun.Items.Clear();
            ddl_Kubun.DataSource = bl_CommonDdl.GetFileKbn();
            ddl_Kubun.DataTextField = "Name";
            ddl_Kubun.DataValueField = "Code";
            ddl_Kubun.DataBind();
        }

        /// <summary>
        /// 更新処理時の画面初期設定
        /// </summary>
        private void SetKoshinInit(DataTable fileKanriDt)
        {
            //区分の設定
            ddl_Kubun.SelectedValue = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.KB_FILE].ToString();
            ddl_Kubun.Enabled = false;
            //送付先区分の設定
            ddl_SofuKbn.SelectedValue = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.KB_SOUHU].ToString();
            //文書名の設定
            txt_Bunsyo.Text = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.MJ_FILETITLE].ToString();
            //文書名の設定
            txt_Bunsyo.Text = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.MJ_FILETITLE].ToString();
            //添付ファイル名の設定
            txt_TempFile.Value = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.MJ_TENPFILE].ToString();
            //用途の設定
            String strTitle = fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.MJ_YOUTO].ToString();
            this.txt_Yoto.Text = strTitle.Replace("<br />", "\r\n");
            //受付端末フラグの設定
            if (fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.UKTK_FLG].ToString() == CommonConstants.FLG.OFF)
            {
                this.chk_UktkFlg.Checked = false;
            }
            else
            {
                this.chk_UktkFlg.Checked = true;
            }
            //iPhone/AppleWatchフラグの設定
            if (fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.WATCH_FLG].ToString() == CommonConstants.FLG.OFF)
            {
                this.chk_WatchFlg.Checked = false;
            }
            else
            {
                this.chk_WatchFlg.Checked = true;
            }
            //洗車端末フラグの設定
            if (fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.SENSYA_FLG].ToString() == CommonConstants.FLG.OFF)
            {
                this.chk_SensyaFlg.Checked = false;
            }
            else
            {
                this.chk_SensyaFlg.Checked = true;
            }
            //削除フラグの設定
            chk_DelFlg.Style.Add("display", "");
            if (fileKanriDt.Rows[0].ItemArray[BL_SC9P10501.FileKanriKomoku.MJ_DELFLG].ToString() == CommonConstants.FLG.OFF)
            {
                this.chk_DelFlg.Checked = false;
            }
            else
            {
                this.chk_DelFlg.Checked = true;
            }
        }


        /// <summary>
        /// ファイルアップロードチェック
        /// </summary>
        /// <param name="strFilePath"></param>
        /// <returns></returns>
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static String ChkFileUpload(String strFilePath, String strKbn)
        {
            string strFolder=null;

            if (strKbn== OmotenashiPortalSite.Common.CommonConstants.KbDonwloadFile.TYOUHYOU)
            {
                strFolder = System.Web.HttpContext.Current.Server.MapPath(OmotenashiPortalSite.Common.CommonConstants.FilePath.REPORT);
            }
            else if (strKbn == OmotenashiPortalSite.Common.CommonConstants.KbDonwloadFile.MANUAL)
            {
                strFolder = System.Web.HttpContext.Current.Server.MapPath(OmotenashiPortalSite.Common.CommonConstants.FilePath.MANUAL);
            } else
            {
                return "false";
            }

            //サーバー上の確認フォルダをフロント画面に変更
            if (strFolder.Contains(CommonConstants.ConvTempFile.MASMEN) == true)
            {
                //格納先ディレクトリパスに「masterMaintenance」が存在した時は「website」に変換する
                strFolder = strFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
            }

            if (!Directory.Exists(strFolder))
            {
                return "false";
            }
            String FileName = Path.GetFileName(strFilePath);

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
        /// 確認ボタンクリックイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConf_Click(object sender, EventArgs e)
        {
            TVWL702T pTVWL702T = new TVWL702T();
            TVWL703T pTVWL703T = new TVWL703T();
            DateTime dt = DateTime.Now;
            String strFolder = null;
            Boolean result = true;

            if (UpdFlg == false)
            {
                //新規登録時
                pTVWL702T.CD_FILE = BL_SC9P10501.DummyFileCD.FileCd;
                pTVWL702T.CD_SKSISYA = CommonConstants.DMLConst.USERID;
                pTVWL702T.CD_SKSIAPP = CommonConstants.DMLConst.FUPAPPID;
            }
            else
            {
                //更新処理
                pTVWL702T.CD_FILE = StrId;
            }

            if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.TYOUHYOU)
            {
                //ファイル区分が申請書類
                pTVWL702T = SetSaveInfo(pTVWL702T);
                pTVWL703T = SetConfInfo();
                strFolder = Server.MapPath(CommonConstants.FilePath.REPORT);
            }
            else if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.MANUAL)
            {
                //ファイル区分がマニュアル
                pTVWL702T = SetSaveInfo(pTVWL702T);
                strFolder = Server.MapPath(CommonConstants.FilePath.MANUAL);
            }

            //サーバー上の確認フォルダをフロント画面に変更
            if (strFolder.Contains(CommonConstants.ConvTempFile.MASMEN) == true)
            {
                //格納先ディレクトリパスに「masterMaintenance」が存在した時は「website」に変換する
                strFolder = strFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
            }

            if (dmyfile.Value != "")
            {
                //添付ファイルをサーバーにアップロード(一時格納先)
                result = FileUploadTemp(strFolder);
            }

            if (result == true)
            {
                Session["TVWL702T"] = pTVWL702T;
                Session["TVWL703T"] = pTVWL703T;
                Session["dmyfile"] = dmyfile;
                Session["UpdFlg"] = UpdFlg;
                Session["strFolder"] = strFolder;
                Session["strTempFile"] = txt_TempFile.Value;

                if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.TYOUHYOU)
                {
                    Response.Redirect("SC9P10502.aspx");
                }
                else if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.MANUAL)
                {
                    Response.Redirect("SC9P10503.aspx");
                }
                
            }
            else
            {
                this.lbl_UploadMes.Text = CommonConstants.Message.MSG_011;
            }


        }

        /// <summary>
        /// 添付ファイルをサーバーにアップロード(一時格納先)
        /// </summary>
        /// <param name="strFolder">サーバー上の格納先情報</param>
        /// <returns></returns>
        public Boolean FileUploadTemp(String strFolder)
        {
            string strFilePath;

            // Retrieve the name of the file that is posted.
            try
            {
                String FileName = Path.GetFileName(txt_TempFile.Value);
                //サーバー上のコピー先フォルダをフロント画面に変更
                if (strFolder.Contains(CommonConstants.ConvTempFile.MASMEN) == true)
                {
                    //コピー先ディレクトリパスに「masterMaintenance」が存在した時は「website」に変換する
                    strFolder = strFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
                }
                //サーバーの格納先情報にTempフォルダを追加
                strFolder = strFolder + "Temp/";
                // Create the folder if it does not exist.
                if (!Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                // Save the uploaded file to the server.
                strFilePath = strFolder + FileName;

                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                    dmyfile.PostedFile.SaveAs(strFilePath);
                    return true;
                    //lblUploadResult.Text = FileName + " already exists on the server!";
                }
                else
                {
                    dmyfile.PostedFile.SaveAs(strFilePath);
                    return true;
                    //lblUploadResult.Text = FileName + " has been successfully uploaded.";
                }
            }
            catch (Exception ex)
            {
                //添付ファイルアップロード失敗
                log.Error(ex);
                return false;
            }

        }

        /// <summary>
        /// 新規登録・更新で共通のファイル管理情報設定
        /// </summary>
        /// <param name="pTVWL702T">更新対象のファイル管理情報</param>
        /// <returns>新規登録・更新対象のファイル管理情報</returns>
        private TVWL702T SetSaveInfo(TVWL702T pTVWL702T)
        {
            String FileName=null;
            DateTime dt = DateTime.Now;
            //ファイル区分設定
            pTVWL702T.KB_FILE= ddl_Kubun.Text;
            //ファイルタイトル設定
            pTVWL702T.MJ_FILETITLE = txt_Bunsyo.Text;
            //添付ファイル名設定
            if (txt_TempFile.Value != "")
            {
                FileName = Path.GetFileName(txt_TempFile.Value);
                if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.TYOUHYOU)
                {
                    pTVWL702T.MJ_TENPFILE = CommonConstants.FilePath.REPORT + FileName;
                }
                else if(ddl_Kubun.Text == CommonConstants.KbDonwloadFile.MANUAL)
                {
                    pTVWL702T.MJ_TENPFILE = CommonConstants.FilePath.MANUAL + FileName;
                } 
                StrFileName = FileName;
            }
            else
            {
                pTVWL702T.MJ_TENPFILE = null;
            }
            //ファイル用途設定
            pTVWL702T.MJ_YOUTO = txt_Yoto.Text.Replace("\r\n", "<br />");
            //送付先区分設定
            if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.MANUAL)
            {
                pTVWL702T.KB_SOUHU = null;
            }
            else
            {
                pTVWL702T.KB_SOUHU = ddl_SofuKbn.Text;
            }
            
            //削除フラグ設定
            if (chk_DelFlg.Checked == true)
            {
                pTVWL702T.MJ_DELFLG = CommonConstants.FLG.ON;
            }
            else
            {
                pTVWL702T.MJ_DELFLG = CommonConstants.FLG.OFF;
            }
            
            if (ddl_Kubun.Text == CommonConstants.KbDonwloadFile.TYOUHYOU) {
                //区分が申請書類の場合、受付端末フラグ・AppleWatchフラグ・洗車端末フラグはオフ
                pTVWL702T.UKTK_FLG = CommonConstants.FLG.OFF;
                pTVWL702T.WATCH_FLG = CommonConstants.FLG.OFF;
                pTVWL702T.SENSYA_FLG = CommonConstants.FLG.OFF;
            }
            else {
                //区分がマニュアルの場合
                //受付端末フラグ設定
                if (chk_UktkFlg.Checked == true)
                {
                    pTVWL702T.UKTK_FLG = CommonConstants.FLG.ON;
                }
                else
                {
                    pTVWL702T.UKTK_FLG = CommonConstants.FLG.OFF;
                }
                //AppleWatchフラグ
                if (chk_WatchFlg.Checked == true)
                {
                    pTVWL702T.WATCH_FLG = CommonConstants.FLG.ON;
                }
                else
                {
                    pTVWL702T.WATCH_FLG = CommonConstants.FLG.OFF;
                }
                //洗車端末フラグ
                if (chk_SensyaFlg.Checked == true)
                {
                    pTVWL702T.SENSYA_FLG = CommonConstants.FLG.ON;
                }
                else
                {
                    pTVWL702T.SENSYA_FLG = CommonConstants.FLG.OFF;
                }
            }
            
            
            
            pTVWL702T.CD_KSNSYA = CommonConstants.DMLConst.USERID;
            pTVWL702T.CD_KSNAPP = CommonConstants.DMLConst.FUPAPPID;
            pTVWL702T.DT_KOSIN = dt.ToString("yyyy/MM/dd");


            return pTVWL702T;
        }

        /// <summary>
        /// 確認画面の表示で使用する送付先管理テーブル情報取得
        /// </summary>
        /// <returns>送付先管理テーブル情報</returns>
        private TVWL703T SetConfInfo()
        {
            DataTable SoufuKanriDt = new DataTable();
            TVWL703T pTVWL703T = new TVWL703T();
            bl_FileUpload = new BL_SC9P10501(new Common.BaseBizLogic());
            SoufuKanriDt = bl_FileUpload.GetSoufuData(ddl_SofuKbn.Text);

            //送付先区分の設定
            pTVWL703T.KB_SOUHU = SoufuKanriDt.Rows[0].ItemArray[BL_SC9P10501.SoufuKanriKomoku.KB_SOUHU].ToString();
            //送付先名の設定
            pTVWL703T.MJ_SOUHUNAME = SoufuKanriDt.Rows[0].ItemArray[BL_SC9P10501.SoufuKanriKomoku.MJ_SOUHUNAME].ToString();
            //送付先メールアドレスの設定
            pTVWL703T.MJ_SOUHUMAIL = SoufuKanriDt.Rows[0].ItemArray[BL_SC9P10501.SoufuKanriKomoku.MJ_SOUHUMAIL].ToString();

            return pTVWL703T;
        }

        /// <summary>
        /// 初期表示時の区分から項目の有効化・無効化設定
        /// </summary>
        private void SetInitEnabled()
        {
            switch (ddl_Kubun.Text)
            {
                case "1":
                    //区分に申請書類を選択した時
                    ddl_SofuKbn.Enabled = true;
                    chk_UktkFlg.Enabled = false;
                    chk_WatchFlg.Enabled = false;
                    chk_SensyaFlg.Enabled = false;
                    break;
                case "2":
                    //区分にマニュアルを選択した時
                    ddl_SofuKbn.Enabled = false;
                    chk_UktkFlg.Enabled = true;
                    chk_WatchFlg.Enabled = true;
                    chk_SensyaFlg.Enabled = true;
                    break;
                default:
                    ddl_SofuKbn.Enabled = true;
                    chk_UktkFlg.Enabled = true;
                    chk_WatchFlg.Enabled = true;
                    chk_SensyaFlg.Enabled = true;
                    break;
            }
        }

        /// <summary>
        /// 区分の選択値を変更した時に発生するイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddl_Kubun_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ddl_Kubun.Text)
            {
                case "1":
                    //区分に申請書類を選択した時
                    ddl_SofuKbn.Enabled = true;
                    chk_UktkFlg.Enabled = false;
                    chk_WatchFlg.Enabled = false;
                    chk_SensyaFlg.Enabled = false;
                    break;
                case "2":
                    //区分にマニュアルを選択した時
                    ddl_SofuKbn.Enabled = false;
                    chk_UktkFlg.Enabled = true;
                    chk_WatchFlg.Enabled = true;
                    chk_SensyaFlg.Enabled = true;
                    break;
                default:
                    ddl_SofuKbn.Enabled = true;
                    chk_UktkFlg.Enabled = true;
                    chk_WatchFlg.Enabled = true;
                    chk_SensyaFlg.Enabled = true;
                    break;
            }
        }
    }
}
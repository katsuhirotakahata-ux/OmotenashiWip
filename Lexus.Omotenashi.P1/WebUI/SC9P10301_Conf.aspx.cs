using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Web.UI.HtmlControls;
using System.Data;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10301_Conf : System.Web.UI.Page
    {

        private BL_DownloadFileList bl_DownloadFileList;
        private static BL_FileUpload bl_FileUpload;

        /// <summary>TVWL702Tクラス</summary>
        private static TVWL702T argpTVWL702T;
        /// <summary>TVWL703Tクラス</summary>
        private static TVWL703T argpTVWL703T;
        /// <summary></summary>
        private static HtmlInputFile argDmyfile;
        /// <summary></summary>
        private static String argTempFile;
        /// <summary>更新フラグ</summary>
        private static Boolean argUpdFlg;
        /// <summary>フォルダパス</summary>
        private static String argStrFolder;

        /// <summary>
        /// ページロード
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            if (IsPostBack)
            {

            }else
            {
                SaveBtn.Style.Add("display", "none");
                MSG.Style.Add("display", "none");

                if (Session["TVWL702T"] != null)
                {
                    //ファイルアップロード画面から確定画面として表示する時の処理
                    GetSession();
                    //セッション情報クリア
                    ClearSession();

                    //ファイルアップロード画面で入力した内容を一覧に出力する為の処理
                    dt = CreateDispDataTable();

                    // 画面描画処理(バインド)
                    DispGridData(dt);
                    SaveBtn.Style.Add("display", "");
                }
            }
        }

        /// <summary>
        /// セッション情報取得
        /// </summary>
        private void GetSession()
        {
            if (Session["TVWL702T"] != null)
            {
                //ファイルアップロード画面から確定画面として表示する時の処理
                argpTVWL702T = (TVWL702T)Session["TVWL702T"];
                argpTVWL703T = (TVWL703T)Session["TVWL703T"];
                argDmyfile = (HtmlInputFile)Session["dmyfile"];
                argUpdFlg = (Boolean)Session["UpdFlg"];
                argStrFolder = (String)Session["strFolder"];
                argTempFile = (String)Session["strTempFile"];
            }
        }

        /// <summary>
        /// セッション情報をクリア
        /// </summary>
        /// <returns></returns>
        private void ClearSession()
        {
            Session["TVWL702T"] = null;
            Session["TVWL703T"] = null;
            Session["dmyfile"] = null;
            Session["UpdFlg"] = null;
            Session["strFolder"] = null;
            Session["strTempFile"] = null;
        }

        /// <summary>
        /// グリッドビューに表示させるデータを表示させる
        /// </summary>
        /// <returns>データテーブル</returns>
        private DataTable CreateDispDataTable()
        {
            DataTable downloadFileListDt = new DataTable();
            bl_DownloadFileList = new BL_DownloadFileList(new Common.BaseBizLogic());
            downloadFileListDt = bl_DownloadFileList.GetDownloadFileList();

            // ファイル管理・送付先管理テーブルから取得したデータに対する反映処理
            // 更新の場合:更新前の該当行をDataTableから削除する
            if (argUpdFlg == true)
            {
                String filter = "CD_FILE = " + argpTVWL702T.CD_FILE;
                DataRow[] rows = downloadFileListDt.Select(filter);
                for (int i = 0; i < rows.Length; i++)
                {
                    if (rows[i].RowState != DataRowState.Deleted)
                    {
                        //更新対象データの更新前情報削除
                        rows[i].Delete();
                    }
                }
            }

            // 入力内容をDataRowへ挿入
            System.Data.DataRow dr = downloadFileListDt.NewRow();
            dr[0] = argpTVWL702T.CD_FILE;
            dr[1] = argpTVWL702T.MJ_FILETITLE;
            dr[2] = argpTVWL702T.MJ_TENPFILE;
            dr[3] = argpTVWL702T.MJ_YOUTO;
            dr[4] = argpTVWL702T.DT_KOSIN;
            dr[5] = argpTVWL703T.MJ_SOUHUNAME;
            dr[6] = argpTVWL703T.MJ_SOUHUMAIL;


            //登録画面で削除フラグがオンの時はデータテーブルに追加しない
            String NowSystemDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            if (argpTVWL702T.MJ_DELFLG == CommonConstants.FLG.OFF)
            {
                downloadFileListDt.Rows.Add(dr);
            }


            //データを追加した後の画面に表示する為にソート処理
            DataView downloadFileListdv;
            DataTable downloadFileListDtNew = new DataTable();
            downloadFileListDtNew = downloadFileListDt.Clone();
            downloadFileListdv = new DataView(downloadFileListDt);
            downloadFileListdv.Sort = "CD_FILE";
            foreach (DataRowView drv in downloadFileListdv)
            {
                downloadFileListDtNew.ImportRow(drv.Row);
            }
            return downloadFileListDtNew;
        }

        /// <summary>
        /// データテーブルをグリッドビューへバインド
        /// </summary>
        /// <param name="downloadFileListDt">申請書類ダウンロードDT</param>
        private void DispGridData(DataTable downloadFileListDt)
        {
            if (downloadFileListDt.Rows.Count > 0)
            {
                dgv_DlList.DataSource = downloadFileListDt;
                dgv_DlList.DataBind();
                Session["data"] = downloadFileListDt;
            }
            else
            {
                lbl_message.Text = CommonConstants.Message.MSG_007;
            }
        }

        /// <summary>
        /// ファイルアップロード画面から遷移した時の確定画面上に存在する保存ボタンを押した時の処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            Boolean result;
            if (bl_FileUpload == null)
            {
                bl_FileUpload = new BL_FileUpload(new Common.BaseBizLogic());
            }
            
            if (argUpdFlg == false)
            {
                //新規登録用のファイルコードの値取得
                argpTVWL702T.CD_FILE = GetInsertFileCd();
                //ファイル管理情報テーブルに対する新規登録処理
                result = bl_FileUpload.InsertTVWL702T(argpTVWL702T);
            }
            else
            {
                //ファイル管理情報テーブルに対する更新処理
                result = bl_FileUpload.UpdateTVWL702T(argpTVWL702T);
            }
            if (result == true) {
                if (argDmyfile.Value != "")
                {
                    //添付ファイルを一時格納先から移動
                    result = bl_FileUpload.FileCopy(argpTVWL702T, argStrFolder);
                }
                if (result==false)
                {
                    MSG.Text = CommonConstants.Message.MSG_010;
                }
            }else
            {
                MSG.Text = CommonConstants.Message.MSG_009;
            }


            //更新処理後の保存ボタン非表示とメッセージ出力
            MSG.Style.Add("display", "");
            SaveBtn.Style.Add("display", "none");
            if (result == true)
            {
                if (argUpdFlg == false)
                {
                    MSG.Text = CommonConstants.Message.MSG_003;
                }
                else
                {
                    MSG.Text = CommonConstants.Message.MSG_004;
                }
            }
            //セッション情報クリア
            argpTVWL702T = new TVWL702T();
            argpTVWL703T = new TVWL703T();
            argDmyfile = new HtmlInputFile();
            argUpdFlg = new Boolean();
            argStrFolder = "";
            argTempFile = "";
        }

        /// <summary>
        /// ファイルコードのMAX値+1を取得する
        /// </summary>
        /// <returns>通知コードMAX値+1</returns>
        private String GetInsertFileCd()
        {
            if (bl_FileUpload == null)
            {
                bl_FileUpload = new BL_FileUpload(new Common.BaseBizLogic());
            }
            
            return bl_FileUpload.GetFileCd();
        }

        /// <summary>
        /// ページングイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void dgv_DlList_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgv_DlList.PageIndex = e.NewPageIndex;
            dgv_DlList.DataSource = Session["data"];
            dgv_DlList.DataBind();
        }

        
    }
}
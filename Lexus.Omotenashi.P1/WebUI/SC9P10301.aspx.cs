using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.Model;

namespace OmotenashiPortalSite.WebUI
{
    /// <summary>
    /// 帳票ダウンロード画面
    /// </summary>
    public partial class SC9P10301 : BasePage
    {

        // 定数
        const string areaMessage = "現在、申請書類はありません。";

        private BL_DownloadFileList bl_DownloadFileList;

        /// <summary>
        /// ページロードイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {                
            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                // 新規ボタンを非表示にする
                btnSignup.Visible = false;

                // 各編集ボタンを非表示にする
                foreach (DataControlField column in dgv_DlList.Columns.OfType<ButtonField>())
                {
                   column.Visible = false;
                }
            }

            DataTable dt = new DataTable();

            if (IsPostBack)
            {

            }
            else
            {
                bl_DownloadFileList = new BL_DownloadFileList(new Common.BaseBizLogic());
                dt = bl_DownloadFileList.GetDownloadFileList();

                if (dt.Rows.Count > 0)
                {
                    dgv_DlList.DataSource = dt;
                    dgv_DlList.DataBind();
                    Session["data"] = bl_DownloadFileList.GetDownloadFileList();
                }
                else
                {
                    lbl_message.Text = areaMessage;
                }

            }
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

        /// <summary>
        /// グリッドビューのボタンがクリックした時に発生するイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void dgv_DlList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Hensyu")
            {
                //ファイルアップロード画面に遷移する為、対象行の通知コードを取得
                int index = Convert.ToInt32(e.CommandArgument);
                GridView gridView = (GridView)e.CommandSource;
                GridViewRow row = gridView.Rows[index];
                Label lblFileCD = row.FindControl("Lbl_CD_FILE") as Label;
                try
                {
                    //遷移元情報設定
                    Session["TRANSITION_MOTO"] = "DownloadFileList";
                    //ファイルアップロード画面に遷移
                    Response.Redirect("./SC9P10501.aspx?id=" + lblFileCD.Text);
                }
                catch
                {

                }
            }
        }

        /// <summary>
        /// 新規登録ボタンをクリックした時に発生するイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSignup_Click(object sender, EventArgs e)
        {
            //遷移元情報設定
            Session["TRANSITION_MOTO"] = CommonConstants.GamenInfo.DOWNLOADFILELIST;
            //ファイルアップロード画面に遷移
            Response.Redirect("./SC9P10501.aspx");
        }
    }
}
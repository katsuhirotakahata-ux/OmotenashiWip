using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using OmotenashiPortalSite.Common;
using System.Data;
using System.Text;

namespace OmotenashiPortalSite.WebUI
{
    /// <summary>
    /// 帳票ダウンロード画面
    /// </summary>
    public partial class DownloadFileList : System.Web.UI.Page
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
    }
}
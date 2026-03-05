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
    /// マニュアルダウンロード画面
    /// </summary>
    public partial class SC9P10201 : BasePage
    {

        private BL_SC9P10201 bl_DownloadManual;
        const string areaMessage = "現在、マニュアルはありません。";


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
                bl_DownloadManual = new BL_SC9P10201(new Common.BaseBizLogic());
                dt = bl_DownloadManual.GetDownloadManualList();

                if (dt.Rows.Count > 0)
                {

                    if(UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
                    {
                        // 販売店利用
                        btnSignup.Visible = false;
                        divSignupArea.Visible = false;
                        tdEditheaderTop.Visible = false;
                        tdEditheader.Visible = false;
                        dgv_DlList.Columns[6].Visible = false;
                        dgv_DlList.Columns[7].Visible = false;
                    } else
                    {
                        // マスタメンテ
                        tdUpdateHeaderTop.Width = "80";
                        tdUpdateHeader.Width = "80";
                        dgv_DlList.Width = Unit.Pixel(1037);
                    }

                    dgv_DlList.DataSource = dt;
                    dgv_DlList.DataBind();
                    Session["data"] = bl_DownloadManual.GetDownloadManualList();
                    this.DlList_Header.Attributes.Add("Style", "width:1090px");
                }
                else
                {
                    this.DlList_Header.Attributes.Add("Style", "display:none;");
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

            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                dgv_DlList.Columns[6].Visible = false;
                dgv_DlList.Columns[7].Visible = false;
            }
            dgv_DlList.DataSource = Session["data"];
            dgv_DlList.DataBind();
        }

        /// <summary>
        /// GridViewの行作成時のイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void dgv_DlList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //受付端末(PC)の対象・非対称設定
                Label lblUKTK = e.Row.FindControl("lbl_UKTK_FLG") as Label;
                if (lblUKTK.Text == CommonConstants.FLG.OFF)
                {
                    lblUKTK.Text = CommonConstants.Taisyo_FLG.OFF;
                } else
                {
                    lblUKTK.Text = CommonConstants.Taisyo_FLG.ON;
                }
                //AppleWatchの対象・非対称設定
                Label lblWATCH = e.Row.FindControl("lbl_WATCH_FLG") as Label;
                if (lblWATCH.Text == CommonConstants.FLG.OFF)
                {
                    lblWATCH.Text = CommonConstants.Taisyo_FLG.OFF;
                }
                else
                {
                    lblWATCH.Text = CommonConstants.Taisyo_FLG.ON;
                }
                //洗車端末(iPad)の対象・非対称設定
                Label lblSENSYA = e.Row.FindControl("lbl_SENSYA_FLG") as Label;
                if (lblSENSYA.Text == CommonConstants.FLG.OFF)
                {
                    lblSENSYA.Text = CommonConstants.Taisyo_FLG.OFF;
                }
                else
                {
                    lblSENSYA.Text = CommonConstants.Taisyo_FLG.ON;
                }

                if (UserInfo.FlgHanbaiten == CommonConstants.FLG.OFF)
                {
                    // マスタメンテ利用
                    var lblFileTitle = (Label)e.Row.FindControl("lbl_fileTitle");
                    var lblFileYouto = (Label)e.Row.FindControl("lbl_fileYouto");
                    var lblKoshinDate = (Label)e.Row.FindControl("lbl_koshinDate");

                    lblFileTitle.Style["width"] = "255px";
                    lblFileYouto.Style["width"] = "427px";
                    lblKoshinDate.Style["width"] = "85px";
                }
            }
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
                    Session["TRANSITION_MOTO"] = CommonConstants.GamenInfo.DOWNLOADMANUAL;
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
            Session["TRANSITION_MOTO"] = CommonConstants.GamenInfo.DOWNLOADMANUAL;
            //ファイルアップロード画面に遷移
            Response.Redirect("./SC9P10501.aspx");
        }
    }
}
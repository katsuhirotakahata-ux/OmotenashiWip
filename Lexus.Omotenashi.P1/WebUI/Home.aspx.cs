using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Web.UI.HtmlControls;
using System.Data;

namespace OmotenashiPortalSite.WebUI
{
    public partial class Home : System.Web.UI.Page
    {
        private BL_Home bl_Home;

        /// <summary>
        /// ページロードイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }
            else
            {

                DataTable oshiraseDt = new DataTable();
                bl_Home = new BL_Home(new Common.BaseBizLogic());
                oshiraseDt = bl_Home.GetOshiraseList();
                String Mess = "現在、お知らせはありません。";

                // TODO テーブルからタイトルを取得、3日以内であればNewアイコンを後ろにつける
                if (oshiraseDt.Rows.Count > 0)
                {

                    dgv_OshiraseArea.DataSource = oshiraseDt;
                    dgv_OshiraseArea.DataBind();
                    Session["data"] = bl_Home.GetOshiraseList();
                    // ヘッダーを非表示
                    dgv_OshiraseArea.HeaderRow.Style.Add("display", "none");

                } else
                {
                    this.ErrMsg.Text = Mess;
                }


            }
        }

        

        protected void dgv_OshiraseArea_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow )
            {
                //クリップの表示・非表示設定
                Label lbl_Image = e.Row.FindControl("Lbl_IMAGE_VISIBLE") as Label;
                if (lbl_Image.Text == "false")
                {
                    Image Img_Image = e.Row.FindControl("Image1") as Image;
                    Img_Image.Visible = false;
                }
                //通知区分設定
                Label lblBunrui = e.Row.FindControl("Lbl_Bunrui") as Label;
                if (lblBunrui.Text == "緊急")
                {
                    lblBunrui.Text = "重要" + "<img src=\"images/icon_exclamation.png\" width=\"20px\" height=\"18px\" >";
                } else
                {
                    lblBunrui.Text = "";
                }
                //Newアイコン付与処理
                // 2020/05/26 STA STEP1.5対応
                Label lblDate = e.Row.FindControl("Lbl_TUTIFROM_VISIBLE") as Label;
                // 2020/05/26 END STEP1.5対応
                Label lblTitle = e.Row.FindControl("Lbl_Title") as Label;
                DateTime kosinDt = DateTime.Parse(lblDate.Text);
                if (DateTime.Now.AddDays(-3) <= kosinDt)
                {
                    lblTitle.Text = lblTitle.Text + "<img src=\"images/icon_new.gif\" width=\"25px\" height=\"10px\" >";
                }
            }
        }

        protected void dgv_OshiraseArea_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header) {
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
            };
                
        }

        protected void dgv_OshiraseArea_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgv_OshiraseArea.PageIndex = e.NewPageIndex;
            dgv_OshiraseArea.DataSource = Session["data"];
            dgv_OshiraseArea.DataBind();
            // ヘッダーを非表示
            dgv_OshiraseArea.HeaderRow.Style.Add("display", "none");
        }
    }
}
using OmotenashiPortalSite.BizLogic;
using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.Model;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10101 : BasePage
    {
        private BL_SC9P10101 bl_Home;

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

                //引数で引き渡される通知コードの値を設定
                string cdHanbaiten = Request.QueryString["CdHanbaiten"];
                string cdKaisya = Request.QueryString["CdKaisya"];
                string cdSyain = Request.QueryString["CdSyain"];
                string cdDealer = Request.QueryString["CdDealer"];

                if (string.IsNullOrEmpty(cdHanbaiten) || string.IsNullOrEmpty(cdKaisya) || string.IsNullOrEmpty(cdSyain) || string.IsNullOrEmpty(cdDealer))
                {
                    this.ErrMsg.Text = "パラメータが設定されていません。おもてなしシステムの管理者へお問い合わせください。";
                    chkSelectMidoku.Visible = false;
                    btnSignup.Visible = false;
                    return;
                }

                string tcCdDealer = ConfigurationManager.AppSettings["tc_cdDealer"];

                string flgHanbaiten;

                // ユーザーが販売店利用かマスタメンテ利用か判定
                if (tcCdDealer == cdDealer)
                {
                    // マスタメンテ利用
                    flgHanbaiten = CommonConstants.FLG.OFF;
                }
                else
                {
                    // 販売店利用
                    flgHanbaiten = CommonConstants.FLG.ON;
                }

                var userInfo = new UserInfo()
                {
                    CdHanbaiten = cdHanbaiten,
                    CdKaisya = cdKaisya,
                    CdSyain = cdSyain,
                    FlgHanbaiten = flgHanbaiten,
                    CdDealer = cdDealer,
                };

                 // セッション作成
                Session[UserInfoSessionName] = userInfo;

                DataTable oshiraseDt = new DataTable();
                DataTable oshiraseDtCount = new DataTable();
                DataTable hanbaitenDt = new DataTable();
                
                bl_Home = new BL_SC9P10101(new Common.BaseBizLogic());

                TVWL704T pTVWL704T = new TVWL704T()
                {
                    CD_HANBAITEN = UserInfo.CdHanbaiten,
                    CD_KAISYA = UserInfo.CdKaisya,
                    CD_SYAIN = UserInfo.CdSyain,
                    FL_KIDOKU = "0",
                    CD_SKSISYA = "helpdesk",
                    CD_KSNSYA = "helpdesk",
                    CD_SKSIAPP = "Notice",
                    CD_KSNAPP = "Notice"
                };

                // アカウント表示情報テーブルに対し、データを登録
                bl_Home.InsertAccountInfo(pTVWL704T);

                // お知らせ一覧を取得
                oshiraseDt = bl_Home.GetOshiraseList(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, CommonConstants.FLG.ON);
                String Mess = "現在、お知らせはありません。";

                if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
                {
                    // 販売店利用
                    chkSelectMidoku.Visible = true;
                    btnSignup.Visible = false;
                    dgv_OshiraseArea.Columns[5].Visible = false;

                    // チェックボックス初期化：未読のみ ON
                    chkSelectMidoku.Checked = true;
                }
                else
                {
                    // マスタメンテ利用
                    chkSelectMidoku.Visible = false;
                    btnSignup.Visible = true;

                }

                // TODO テーブルからタイトルを取得
                if (oshiraseDt.Rows.Count > 0)
                {
                    dgv_OshiraseArea.DataSource = oshiraseDt;
                    dgv_OshiraseArea.DataBind();
                    Session["data"] = bl_Home.GetOshiraseList(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, CommonConstants.FLG.ON);

                } else
                {
                    this.ErrMsg.Text = Mess;
                }


            }
        }

        

        protected void dgv_OshiraseArea_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // ===== メッセージ表示制御 =====
                Label lblMessage = e.Row.FindControl("Label2") as Label;

                if (lblMessage != null)
                {
                    string msg = DataBinder.Eval(e.Row.DataItem, "MJ_TUTIMESSAGE")?.ToString() ?? "";

                    var lines = msg.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                    string line1 = lines.Length > 0 ? lines[0] : "";
                    string line2 = lines.Length > 1 ? lines[1] : "";
                    string line3 = lines.Length > 2 ? lines[2] : "";

                    if (lines.Length == 1)
                    {
                        lblMessage.Text =
                            $"<div style='white-space:normal;'>{line1}</div>";
                    } else if (lines.Length == 2)
                    {
                        lblMessage.Text =
                            $"<div'>{line1}</div>" +
                            $"<div style='white-space:normal;'>{line2}</div>";
                    }
                    else
                    {
                        // 4行目がある場合は強制的に ... を付ける
                        if (lines.Length > 3)
                        {
                            line3 += "...";
                        }

                        lblMessage.Text =
                                $"<div style='white-space:nowrap; overflow:hidden;'>{line1}</div>" +
                                $"<div style='white-space:nowrap; overflow:hidden;'>{line2}</div>" +
                                $"<div style='white-space:nowrap; overflow:hidden; text-overflow:ellipsis;'>{line3}</div>";
                    }
                }

                // ===== クリップの表示・非表示設定 =====
                object value = DataBinder.Eval(e.Row.DataItem, "MJ_TENPFILE");
                Image Img_Image = e.Row.FindControl("Image1") as Image;
                int fileCount = 0;

                if (value != null && int.TryParse(value.ToString(), out fileCount))
                {
                    Img_Image.Visible = fileCount >= 1;
                }
                else
                {
                    Img_Image.Visible = false;
                }

                // =====新着アイコンの表示・非表示設定 =====
                Label lblDate = e.Row.FindControl("Lbl_Date") as Label;
                Image Img_Image_New = e.Row.FindControl("Image2") as Image;
                DateTime noticeDate;
                if (DateTime.TryParse(lblDate.Text, out noticeDate))
                {
                    if (DateTime.Now.AddDays(-7) <= noticeDate)
                    {
                        Img_Image_New.Visible = true;
                    }
                    else
                    {
                        Img_Image_New.Visible = false;
                    }
                }

                // 販売店の場合
                if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
                {
                    // ===== 既読フラグ制御 =====
                    string flKidoku = DataBinder.Eval(e.Row.DataItem, "FL_KIDOKU").ToString();

                    CheckBox chk = e.Row.FindControl("chkKidoku") as CheckBox;

                    // FL_KIDOKU が "1" の場合はチェックON、"0" はOFF
                    if (chk != null)
                    {
                        chk.Checked = flKidoku == CommonConstants.FLG.ON;
                    }
                }

                // HyperLink を取得
                HyperLink linkSyosai = e.Row.FindControl("Link_SyOSAI") as HyperLink;
                if (linkSyosai != null)
                {
                    // DataItem から ID を取得
                    string id = DataBinder.Eval(e.Row.DataItem, "CD_TUTI").ToString();

                    // URL設定
                    linkSyosai.NavigateUrl = "SC9P10102.aspx?ID=" + id;
                }

                // 既読チェックボックスと編集ボタン切り替え
                CheckBox chkKidoku = e.Row.FindControl("chkKidoku") as CheckBox;
                Button btnEdit = e.Row.FindControl("btnEdit") as Button;
                var lblContent = e.Row.FindControl("Label2") as Label;

                // 未読ユーザーかどうかで切り替え
                if (UserInfo.FlgHanbaiten == OmotenashiPortalSite.Common.CommonConstants.FLG.ON)
                {
                    chkKidoku.Visible = true;
                    btnEdit.Visible = false;
                    if (lblContent != null)
                    {
                        lblContent.CssClass = "contentLabel wide"; // 幅を広げる
                    }
                }
                else
                {
                    chkKidoku.Visible = false;
                    btnEdit.Visible = true;
                }
            }
        }

        protected void dgv_OshiraseArea_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgv_OshiraseArea.PageIndex = e.NewPageIndex;
            dgv_OshiraseArea.DataSource = Session["data"];
            dgv_OshiraseArea.DataBind();
        }

        protected void ChkSelectMidoku_CheckedChanged(object sender, EventArgs e)
        {

            if (chkSelectMidoku.Checked)
            {
                // 未読のみ
                GetOshiraseList(CommonConstants.FLG.ON);
            }
            else
            {
                // 既読のみ
                GetOshiraseList(CommonConstants.FLG.OFF);
            }
        }

        protected void ChkSelectKidoku_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            GridViewRow row = (GridViewRow)chk.NamingContainer;
            bl_Home = new BL_SC9P10101(new Common.BaseBizLogic());
            // 通知コード取得
            string cdTuti = dgv_OshiraseArea.DataKeys[row.RowIndex].Value.ToString();

            if (chk.Checked)
            {
                // 既読に更新
                bl_Home.UpDateKidokuFlg(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, cdTuti, CommonConstants.FLG.ON);
            }
            else
            {
                // 未読の場合
                bl_Home.UpDateKidokuFlg(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, cdTuti, CommonConstants.FLG.OFF);
            }

            if (chkSelectMidoku.Checked)
            {
                // 未読のみ行を非表示
                GetOshiraseList(CommonConstants.FLG.ON);
            }
        }

        /// <summary>
        /// 新規登録ボタンをクリックした時に発生するイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSignup_Click(object sender, EventArgs e)
        {
            //お知らせ登録画面に遷移
            Response.Redirect("./SC9P10401.aspx");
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
                //お知らせ一覧登録画面に遷移する為、対象行の通知コードを取得
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

                // 行インデックス取得
                int index = row.RowIndex;

                // DataKeysからCD_TUTI取得
                string cdTuti = dgv_OshiraseArea.DataKeys[index].Value.ToString();
                try
                {
                    //お知らせ一覧登録画面に遷移
                    Response.Redirect("./SC9P10401.aspx?id=" + cdTuti);
                }
                catch
                {

                }
            }
        }

        private void GetOshiraseList(string midoku)
        {
            DataTable oshiraseDt = new DataTable();

            bl_Home = new BL_SC9P10101(new Common.BaseBizLogic());

            // お知らせ一覧を取得
            oshiraseDt = bl_Home.GetOshiraseList(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, midoku);
            String Mess = "現在、お知らせはありません。";

            // TODO テーブルからタイトルを取得
            if (oshiraseDt.Rows.Count > 0)
            {
                this.ErrMsg.Text = "";
                dgv_OshiraseArea.DataSource = oshiraseDt;
                dgv_OshiraseArea.DataBind();
                Session["data"] = bl_Home.GetOshiraseList(UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain, midoku);
            }
            else
            {
                dgv_OshiraseArea.DataSource = null;
                dgv_OshiraseArea.DataBind();
                this.ErrMsg.Text = Mess;
            }
        }
    }
}
using OmotenashiPortalSite.BizLogic;
using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P10109 : BasePage
    {
        private BL_SC9P10102 bl_SC9P10102;

        private string MESS = "現在、お知らせはありません。";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
               
            }
            else
            {
                // 通知コード
                string id = Request.QueryString["id"];

                if (string.IsNullOrEmpty(id))
                {
                    this.ErrMsg.Text = "パラメータが設定されていません。おもてなしシステムの管理者へお問い合わせください。";
                    return;
                }

                bl_SC9P10102 = new BL_SC9P10102(new Common.BaseBizLogic());
                DataTable oshiraseDt = new DataTable();
                DataTable tenpFileDt = new DataTable();

                // 詳細画面を開いた人の既読フラグを既読に更新
                bl_SC9P10102.UpdateKidoku(id, UserInfo.CdHanbaiten, UserInfo.CdKaisya, UserInfo.CdSyain);

                // お知らせ詳細を取得
                oshiraseDt = bl_SC9P10102.GetShosai(id);
                // 添付ファイル情報を取得
                tenpFileDt = bl_SC9P10102.GetTenpFileData(id);

                if (oshiraseDt.Rows.Count > 0)
                {
                    ErrMsg.Visible = false;
                    Label1.Text = oshiraseDt.Rows[0]["MJ_TUTITLE"].ToString();
                    Label2.Text = oshiraseDt.Rows[0]["MJ_TUTIMESSAGE"].ToString();

                    if (tenpFileDt.Rows.Count > 0)
                    {
                        Label3.Visible = true;
                        rptTenpu.DataSource = tenpFileDt;
                        rptTenpu.DataBind();
                    }

                } else
                {
                    this.ErrMsg.Text = MESS;
                }
            }
        }
    }
}
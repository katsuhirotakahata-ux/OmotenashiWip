using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OmotenashiPortalSite.BizLogic;
using System.Data;
using System.Text;


namespace OmotenashiPortalSite.WebUI
{
    public partial class Syosai : System.Web.UI.Page
    {
        private BL_Syosai bl_Syosai;

        private static String downloadFile;

        private String GetdownloadFile()
        {
            return downloadFile;
        }

        private void SetdownloadFile(String fileName)
        {
            downloadFile = fileName;
        }

        /// <summary>
        /// ページロードイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            String url1 = Request.RawUrl;
            DataTable dt = new DataTable();
            String Honbun;

            //引数で引き渡される通知コードの値を設定
            string id = Request.QueryString["id"];
            //String url2 = Request.Url.PathAndQuery;

            if (IsPostBack)
            {

            }
            else
            {
                //表示用データ取得
                bl_Syosai = new BL_Syosai(new Common.BaseBizLogic());
                dt = bl_Syosai.GetTsuchiList(id);

                //画面設定
                switch(dt.Rows[0]["KB_TUTIBUN"].ToString())
                {
                    case "1":
                        chkSyogai.Checked = true;
                        break;
                    case "2":
                        chkKinkyu.Checked = true;
                        break;
                    case "3":
                        chkSystem.Checked = true;
                        break;
                    case "4":
                        chkFAQ.Checked = true;
                        break;
                    case "5":
                        chkInfo.Checked = true;
                        break;
                }
                chkSyogai.Enabled = false;
                chkKinkyu.Enabled = false;
                chkSystem.Enabled = false;
                chkFAQ.Enabled = false;
                chkInfo.Enabled = false;
                lbl_ErrInfo_Item.Text = dt.Rows[0]["MJ_TUTITLE"].ToString();
                lbl_Kinkyu_Item.Text = dt.Rows[0]["MJ_TUNAIYO"].ToString();
                Honbun = lbl_Kinkyu_Item.Text.Replace(System.Environment.NewLine, "<br>");
                lbl_Kinkyu_Item.Text = Honbun;
                if (dt.Rows[0]["MJ_TENPFILE"].ToString()!="") {
                    SetdownloadFile(dt.Rows[0]["MJ_TENPFILE"].ToString());
                }
                else
                {
                    btnTempu.Enabled = false;
                }
            }

        }

        protected void btnTempu_Click(object sender, EventArgs e)
        {
            HttpResponse response = HttpContext.Current.Response;
            
            String FileName = System.IO.Path.GetFileName(GetdownloadFile());
            response.Clear();
            response.ClearContent();
            response.ClearHeaders();
            response.AppendHeader("Content-disposition", string.Format("attachment;filename={0}", FileName));
            Response.HeaderEncoding = Encoding.GetEncoding("shift_jis");
            response.ContentEncoding = Encoding.UTF8;

            response.WriteFile(GetdownloadFile());
            response.Flush();
            response.End();
        }


    }
}
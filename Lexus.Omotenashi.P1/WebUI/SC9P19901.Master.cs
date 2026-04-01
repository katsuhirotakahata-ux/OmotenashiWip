using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OmotenashiPortalSite.WebUI
{
    public partial class SC9P19901 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String StrAddress = ConfigurationManager.AppSettings["mail_address"];
            int IntPosition = 0;
            IntPosition = StrAddress.IndexOf("@");
            if (IntPosition!=0)
            {
                StrAddress = StrAddress.Insert(IntPosition, "<br>");
            }

            var basePage = this.Page as BasePage;

            if (basePage != null)
            {
                var userInfo = basePage.UserInfo;
                
                if (userInfo == null)
                {
                    titleBarLabel.Text = "おもてなしシステムポータルサイト";
                }else
                {
                    if (userInfo.FlgHanbaiten == CommonConstants.FLG.OFF)
                    {
                        // マスタメンテ利用の場合
                        titleBarLabel.Text = "おもてなしシステムサイトマスタメンテナンス";
                    }

                    // URL生成
                    string url = $"~/WebUI/SC9P10101.aspx?CdHanbaiten={userInfo.CdHanbaiten}&CdKaisya={userInfo.CdKaisya}&CdSyain={userInfo.CdSyain}&CdDealer={userInfo.CdDealer}";
                    Lbl_FAQ.NavigateUrl = ResolveUrl(url);
                }

            }
            lbladdress.Text = StrAddress;
            lblTelNo.Text = ConfigurationManager.AppSettings["tell_No"];
            lblRecepTime.Text = ConfigurationManager.AppSettings["RecepTime"];
        }
    }
}
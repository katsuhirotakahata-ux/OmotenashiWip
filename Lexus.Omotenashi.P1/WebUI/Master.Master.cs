using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace OmotenashiPortalSite.WebUI
{
    public partial class Master : System.Web.UI.MasterPage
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
            lbladdress.Text = StrAddress;
            lblTelNo.Text = ConfigurationManager.AppSettings["tell_No"];
            lblRecepTime.Text = ConfigurationManager.AppSettings["RecepTime"];
        }
    }
}
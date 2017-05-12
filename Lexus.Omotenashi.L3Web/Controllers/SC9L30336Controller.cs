using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30336Controller : BaseController<SC9L30336Model>
    {
        private const string FUNC_ID = "SC9L30336";

        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                StackFrame stackFrame = new StackFrame(1);
                return new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            }
        }

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30336Controller()
            : base(new SC9L30336Model())
        {
        }
        #endregion

        [HttpPost]
        public Task<PartialViewResult> GetTab(string selectTab)
        {
            return Task.Run(() =>
            {
                var model = Context.SC9L30336.GetTabMaster(CommonParam);
                foreach (var t in model.Tabs)
                {
                    if (t.Id == selectTab)
                    {
                        t.IsActive = true;
                    }
                }

                return PartialView("Tab", model);
            });
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30333Controller : BaseController<SC9L30333Model>
    {

        private const string FUNC_ID = "SC9L30333";

        private CommonKey _ck = null;
        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CommonKey
        {
            get
            {
                if (_ck == null)
                {
                    _ck = new CommonKey();
                    _ck.KaisyaCd = UserInfo.CdKaisya;
                    _ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                }
                return _ck;
            }
        }

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Controller()
            : base(new SC9L30333Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30333/

        public ActionResult Index()
        {
            var model = new SC9L30333Model();

            Context.SC9L30333.GetTabMaster(CommonKey);
            //model.Tab.Tabs.AddNew("00", "統合管理", string.Empty, "/SC9L30332");
            //model.Tab.Tabs.AddNew("01", "1F", "1F", "/SC9L30333?Tab=01");
            //model.Tab.Tabs.AddNew("02", "2F", "2F", "/SC9L30333?Tab=02");
            //model.Tab.Tabs.AddNew("03", "3F", "3F", "/SC9L30333?Tab=03");
            //model.Tab.Tabs.AddNew("03", "退店客リスト", string.Empty, "/SC9L30334");

            // 選択中タブ判定
            var id = Request.Params["Tab"];
            if (id == null)
            {
                id = "01";
            }
            foreach (var t in model.Tab.Tabs)
            {
                if (id == t.Id)
                {
                    t.IsActive = true;
                    break;
                }
            }

            return View(model);
        }

    }
}

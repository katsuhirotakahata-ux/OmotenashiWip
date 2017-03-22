using System.Linq;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30333Controller : BaseController<SC9L30333Model>
    {

        private const string FUNC_ID = "SC9L30333";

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

            model.Tab.Tabs.Add(new TabItem("統合管理", string.Empty, "/SC9L30332"));
            model.Tab.Tabs.Add(new TabItem("1F", "1F", "/SC9L30333?Floor=01"));
            model.Tab.Tabs.Add(new TabItem("2F", "2F", "/SC9L30333?Floor=02"));
            model.Tab.Tabs.Add(new TabItem("退店客リスト", string.Empty, "/SC9L30334"));

            model.Tab.ActiveTab = model.Tab.Tabs.SingleOrDefault(row => Request.RawUrl.Contains(row.Address));

            return View(model);
        }

    }
}

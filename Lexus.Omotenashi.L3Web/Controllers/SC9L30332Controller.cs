using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30332Controller : BaseController<SC9L30332Model>
    {
        
        private const string FUNC_ID = "SC9L30332";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Controller()
            : base(new SC9L30332Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30332/

        public ActionResult Index()
        {
            return View();
        }

    }
}

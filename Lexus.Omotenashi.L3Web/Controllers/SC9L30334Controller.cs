using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30334Controller : BaseController<SC9L30334Model>
    {

        private const string FUNC_ID = "SC9L30334";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30334Controller()
            : base(new SC9L30334Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30334/

        public ActionResult Index()
        {
            return View();
        }

    }
}

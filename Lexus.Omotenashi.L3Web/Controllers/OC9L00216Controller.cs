using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00216Controller : BaseController<OC9L00216Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00216Controller()
            : base(new OC9L00216Model())
        {
        }

        //
        // GET: /OC9L00216/

        public ActionResult Index()
        {
            return View();
        }

        ///
        [HttpPost]
        public object Load(string kaisyaCd, string tenpoCd, int rttCd, int rchipNo)
        {
            return PartialView("_OC9L00216");
        }
    }
}

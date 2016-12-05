using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00217Controller : BaseController<OC9L00217Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00217Controller()
            : base(new OC9L00217Model())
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
            return PartialView("_OC9L00217");
        }
    }
}

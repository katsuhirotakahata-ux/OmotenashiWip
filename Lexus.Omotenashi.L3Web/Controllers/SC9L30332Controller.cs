using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;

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

        #region ローカル変数
        private CommonParameter param = null;
        private void SetCommonParam(string func)
        {
            param = new CommonParameter(func, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
        }

        #endregion

        //
        // GET: /SC9L30332/

        public ActionResult Index()
        {
            
            // 共通パラメータ
            SetCommonParam("Index");
            param.TraceStart();

            // 初期パラメータ取得
            this.Model = this.Context.SC9L30332.GetInitParameter(this.param);

            // タブ情報設定
            ViewBag.SC9L30336Model = Model.Tab;

            param.TraceEnd();
            return View(this.Model);
        }

    }
}

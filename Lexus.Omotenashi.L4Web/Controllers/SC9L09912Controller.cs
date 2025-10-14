using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L4Web.Controllers
{
    /// <summary>
    /// ai21稼働時間外エラー画面
    /// </summary>
    public class SC9L09912Controller : BaseController<SC9L09912Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09912Controller()
            : base(new SC9L09912Model())
        {

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns>アクション結果</returns>
        public ActionResult Index()
        {
            return View();
        }

        #endregion
    }
}

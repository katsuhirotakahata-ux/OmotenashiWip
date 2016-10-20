using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30313Controller : BaseController<SC9L30313Model>
    {
        public SC9L30313Controller()
            : base(new SC9L30313Model())
        {
        }

        private CommonKey CreateCommonKey(string cdKaisya,
                                          string cdTenpo)
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey() { KaisyaCd = cdKaisya, 
                                                 TenpoCd = cdTenpo };
            return cmnkey;
        }
        //
        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <param name="seiriNo">登録No整理番号</param>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            // 表示項目を取得する
            Model.DrinkData = this.Context.SC9L30313.GetTeicyaMasterDisp(CreateCommonKey(cdKaisya, cdTenpo));

            Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            return View(Model);
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public JsonResult RegistMasterTable(string cdKaisya, string cdTenpo, string aData)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            int ret = this.Context.SC9L30313.RegistDrinkMaster(CreateCommonKey(cdKaisya, cdTenpo), aData);
            
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));
            return Json(ret);
        }
    }

}
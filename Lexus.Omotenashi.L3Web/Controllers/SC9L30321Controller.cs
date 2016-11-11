using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using System.Runtime.Serialization;
using System.Web.Mvc;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30321Controller : BaseController<SC9L30321Model>
    {
        public SC9L30321Controller()
            : base(new SC9L30321Model())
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

            Model.WorkCategoryList = new List<SC9L30321Model.WorkCategory>();
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory() { Display = "出勤", Code = L3Constant.DB.KB_SCHEDULE.OFFICE_IN });
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory() { Display = "外出", Code = L3Constant.DB.KB_SCHEDULE.GOING_OUT });
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory() { Display = "退勤", Code = L3Constant.DB.KB_SCHEDULE.OFFICE_OUT });
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory() { Display = "休暇", Code = L3Constant.DB.KB_SCHEDULE.HOLIDAY });
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory() { Display = "応対", Code = L3Constant.DB.KB_SCHEDULE.SERVING });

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

            // TODO:
            var ret = 0;
            
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));
            return Json(ret);
        }
    }

}
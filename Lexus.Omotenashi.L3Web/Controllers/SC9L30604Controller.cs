using System;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30604Controller : BaseController<SC9L30604Model>
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30604";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30604Controller()
            : base(new SC9L30604Model())
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 共通キークラスの生成
        /// </summary>
        /// <returns></returns>
        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };
            return cmnkey;
        }

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        [HttpGet]
        public ActionResult Index(string NoNoseiri)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            try
            {
                Model.vclName = "RC";
                Model.vclColor  = "黒";
                Model.noPlate = "名古屋 335 ほ 0650";
                Model.cstmrName  = "度會 直也";
                Model.orgParkAreaName = "２Ｆ";
                Model.dstParkAreaName  = "洗車場";
                Model.dtHikiwatashi  = "10/15";
                Model.tmHikiwatashi = "11：30";
                Model.dtInstraction = "10/12 11：30";
                Model.ansSyainName = "倉橋";
                Model.flgAnsSyain = "0";
                if (!string.IsNullOrEmpty(Model.ansSyainName))
                {
                    Model.flgAnsSyain = "1";
                }
                ViewBag.ErrMsg0 = Message[Msg.MSG30602001]; // 回送キャンセル時のエラー処理
            }
            catch (ArgumentException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (ApplicationException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return View(Model);
        }


        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Commit(string kaisyaCd, string TenpoCd, string vclId, string orgAreaCd, string dstAreaCd, string syainCd)
        {
            string ret = "OK";
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg("user:" + this.Context.UserId, "kaisya:" + ck.KaisyaCd, "tenpo:" + ck.TenpoCd, "vclId:" + vclId));

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret);
        }

        #endregion

    }
}

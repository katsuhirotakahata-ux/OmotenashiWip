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
        public ActionResult Index(string cdKaisya, string cdTenpo, decimal vclId)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            try
            {
                ViewBag.cdKaisya = cdKaisya;
                ViewBag.cdTenpo= cdTenpo;
                ViewBag.idVehicle = vclId;
                ViewBag.ErrMsg0 = Message[Msg.MSG30602001]; // 回送キャンセル時のエラー処理

                Model = this.Context.SC9L30604.GetKaisoVehicleInfo(cdKaisya, cdTenpo, vclId);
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
        public ActionResult KaisoCancel(string kaisyaCd, string TenpoCd, string vclId, string orgAreaCd, string dstAreaCd, string syainCd)
        {
            string ret = "OK";
            Log.Trace(LogUtil.CreateCommonStartMsg("Commit (user:" + this.Context.UserId, 
                                                          " kaisya:" + kaisyaCd, " Tenpo:" + TenpoCd, 
                                                          " vclId:" + vclId, " orgArea:" + orgAreaCd, " dstArea:" + dstAreaCd, " syain:" + syainCd));

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, kaisyaCd, vclId));
            return Json(ret);
        }

        #endregion

    }
}

using System;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    /// <summary>
    /// 回送車両情報画面コントローラー
    /// </summary>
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
            Log.Trace(ck.StopWatchStart(System.Reflection.MethodBase.GetCurrentMethod().Name), string.Format("vclCd:{0}", vclId));

            try
            {
                ViewBag.cdKaisya = cdKaisya;
                ViewBag.cdTenpo= cdTenpo;
                ViewBag.idVehicle = vclId;
                ViewBag.ErrMsg0 = Message[Msg.MSG30602001]; // 回送キャンセル時のエラー処理

                Model = this.Context.SC9L30604.GetKaisoVehicleInfo(ck, vclId);
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                        , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(ck.StopWatchEnd());
            return View(Model);
        }

        /// <summary>
        /// 回送指示キャンセル実行
        /// </summary>
        /// <returns>View</returns>
        public ActionResult KaisoCancel(string kaisyaCd, string TenpoCd, string vclId, string orgAreaCd, string dstAreaCd, string syainCd)
        {
            string ret = "OK";
            var ck = CreateCommonKey();
            Log.Trace(ck.StopWatchStart(System.Reflection.MethodBase.GetCurrentMethod().Name), "Commit (user:" + this.Context.UserId,
                                                          " kaisya:" + kaisyaCd, " Tenpo:" + TenpoCd,
                                                          " vclId:" + vclId, " orgArea:" + orgAreaCd, " dstArea:" + dstAreaCd, " syain:" + syainCd);


            try
            {
                Context.Start();

                Log.Trace(ck.StopWatchProgress("SetKaisoSiji"), string.Format("kaiso Cancel vcl:{0}", vclId.ToString()));
                Context.kaiso.SetKaisoSiji(ck, new KaisoSijiInfo()
                {
                    vclId = decimal.Parse(vclId),
                    operationKb = KaisoService.OperationKb.SIJI_CANCEL
                });

                // 回送指示通知
                Context.L3PushNotify.SendNotifyKaisoOrderCancel(FUNC_ID, ck, decimal.Parse(vclId));

                Context.Success();
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_ARG);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_SEQUENCE);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_SEQUENCE);
            }

            Log.Trace(ck.StopWatchEnd());
            return Json(ret);
        }

        #endregion

    }
}

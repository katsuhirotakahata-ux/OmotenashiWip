using System;
using System.Web.Mvc;
using System.Reflection;
using Lexus.Omotenashi.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Service;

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
        private CommonParameter cp = null;
        private void SetCommonParam(string func)
        {
            cp = new CommonParameter(func, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
        }

        #endregion
        /// <summary>
        /// 初期描画
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            // 初期パラメータ取得
            this.Model = this.Context.SC9L30332.GetInitParameter(this.cp);

            // タブ情報設定
            ViewBag.SC9L30336Model = Model.Tab;

            cp.TraceEnd();
            return View(this.Model);
        }

        #region フロア情報取得
        /// <summary>
        /// エリア情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetFloorInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            cp.TraceEnd();
            return null;
        }
        #endregion

        #region お客様移動処理
        /// <summary>
        /// フロア移動
        /// </summary>
        [HttpPost]
        public ActionResult SetMoveVisitor(string rttid, string chipNo, string org, string dst, string tableNo, string tsiji)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            try
            {
                decimal rtt = Int32.Parse(rttid);
                decimal chipno = Int32.Parse(chipNo);

                var va = new VisitorAreaInfo();
                va.RttCd = Int32.Parse(rttid);
                va.ChipNo = Int32.Parse(chipNo);
                va.TAreaCd = dst;
                va.TSijiFlag = Boolean.Parse(tsiji);
                var ret = Context.SC9L30332.MoveVisitor(this.cp, va, org);

                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    Context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, this.cp, rtt, chipno, org, dst);
                    Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, String.Format("Visitor Move prevTArea[{0}] -> nextTArea[{1}]", org, dst)));

                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, decimal.Parse(rttid), decimal.Parse(chipNo), org, tableNo);
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            cp.TraceEnd();
            return null;
        }

        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="rttid"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetTaitenVisitor(string rttid, string chipNo, string cstmrId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            int ret = -ReturnCode.ERR_MODULE;

            try
            {
                // 退店処理
                var outsideInfo = new RegistOutside();
                outsideInfo.RttCd = Decimal.Parse(rttid);
                outsideInfo.ChipNo = Decimal.Parse(chipNo);
                outsideInfo.CstmrCd = Decimal.Parse(cstmrId);
                outsideInfo.ExistKbn = "1";
                ret = Context.SC9L30332.RegistOutside(this.cp, outsideInfo);

                if (ret == ReturnCode.SUCCESS)
                {
                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(this.cp.cdKaisya, this.cp.cdTenpo, outsideInfo.RttCd);
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            cp.TraceEnd();
            return Json(ret);
        }
        #endregion

        #region スタッフ情報
        /// <summary>
        /// SC情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetScInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            try
            {
                // スタッフ情報取得
                var ret = Context.SC9L30332.GetStaffData(this.cp);

                cp.TraceEnd();
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                cp.TraceEnd();
                return Json(ReturnCode.ERR_SEQUENCE);
            }
        }

        /// <summary>
        /// スタッフ紐づけ
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult BindStaff(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            // SC紐づけ
            int ret = SetScBind(rttId, scId, true);

            cp.TraceEnd();
            return Json(ret);
        }

        /// <summary>
        /// スタッフ紐づけ解除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UnbindStaff(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            cp.TraceStart();

            // SC紐づけ
            int ret = SetScBind(rttId, scId, false);

            cp.TraceEnd();
            return Json(ret);
        }

        /// <summary>
        /// SC紐づけ処理
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <param name="Set"></param>
        /// <returns></returns>
        private int SetScBind(string rttId, string scId, bool SetSc) 
        {
            int ret = -ReturnCode.ERR_MODULE;
            try
            {
                var rttCd = Decimal.Parse(rttId);
                ret = Context.SC9L30332.SetStaffBindInfo(this.cp, rttCd, scId, SetSc);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return ret;
        }
        #endregion

    }
}

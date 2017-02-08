using System;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30305Controller : BaseController<SC9L30305Model>
    {

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30305";

        #endregion


        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30305Controller()
            : base(new SC9L30305Model())
        {
        }

        #endregion
        //
        // GET: /SC9L30305/


        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey()
        {
            var ck = new CommonKey();
            ck.KaisyaCd = UserInfo.CdKaisya;
            ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
            return ck;
        }

        #region ActionResult
        
        /// <summary>
        /// Index()
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // 会社コード、店舗コード取得
            ViewBag.CdKaisya = ck.KaisyaCd;
            ViewBag.CdTenpo = ck.TenpoCd;

            // エラーメッセージ
            ViewBag.ErrMsg = Message[Msg.MSG30305001];

            var l0Context = new L0ServiceContext(FUNC_ID, Context);
            ck.SettingMaster = l0Context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03);
            ViewBag.DelayAlertTime = ck.SettingMaster.Single(row => row.SettingCode == L3Constant.CD_SETTING.DELAY_ALERT_TIME).SettingValue;

            try
            {
                ViewBag.FaceCameraImagePathBase =
                    ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ViewBag.FaceCameraImagePathBase = "~/";
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return View();
        }


        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            var ret = new SC9L30305Model();

            try
            {
                ret = this.Context.SC9L30305.GetViewInfo(ck.KaisyaCd, ck.TenpoCd);
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistInside(string id, string chipNo, string cstmrId, decimal? vehicleId, bool nousyaCancel)
        {
            var ck = CreateCommonKey();

            string param = string.Format("kaisya:{0}, tenpo{1}, user:{2}, rtt:{3}, chipNo:{4}, cstmrId:{5}, idVehicle:{6}, nousyaCancel:{7}"
                                         , ck.KaisyaCd, ck.TenpoCd, this.Context.UserId, id, chipNo, cstmrId, vehicleId, nousyaCancel);

            var watch = Stopwatch.StartNew();
            Log.Trace("Set Begin. " + param);

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Decimal.Parse(id);
            outsideInfo.ExistKbn = VisitorTenpoOutService.KB_TAITEN.CANCEL;
            outsideInfo.ChipNo = Decimal.Parse(chipNo);
            outsideInfo.CstmrCd = Decimal.Parse(cstmrId);

            var ret = ReturnCode.SUCCESS;
            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                // 退店取消
                ret = this.Context.SC9L30305.RegistOutside(ck, outsideInfo);

                // 納車登録
                if (nousyaCancel == true && vehicleId != 0)
                {

                    // 納車
                    RegistDeliveredCar veDelivery = new RegistDeliveredCar();
                    veDelivery.VclCd = (decimal)vehicleId;
                    veDelivery.ZaitenKbn = L3Constant.DB.KB_VCZAITEN.TENPO_IN;

                    ret = Context.vehicleDelivery.Set(ck, veDelivery);
                    if (ret != ReturnCode.SUCCESS)
                        throw new ApplicationException(string.Format("Set Vehicle Delivery Err " + param));

                }

                // 顧客情報更新通知
                var l0context = new L0ServiceContext(FUNC_ID, Context);
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(ck.KaisyaCd, ck.TenpoCd, decimal.Parse(id), decimal.Parse(cstmrId));

                // コミット
                this.Context.Success();
                
                if (nousyaCancel == true && vehicleId != 0)
                {
                    Context.L3PushNotify.SendNotifyVehicleDelivery(FUNC_ID, ck, (decimal)vehicleId);
                }
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}, {4}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace, param));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}, {4}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace, param));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}, {4}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace, param));
                this.Context.Abort();
            }

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return Json(ret);
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNofityNo()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, FUNC_ID));
            var ret = this.Context.SC9L30305.GetPushNofityNo();
            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, FUNC_ID));

            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVehicleNousyaStatus(decimal rtt, decimal? vcl)
        {
            var ck = CreateCommonKey();
            var ret = Context.SC9L30305.GetVehicleNousyaStatus(ck, rtt, vcl);
            if (ret == 1)             // ポップアップ表示
            {
                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        #endregion
    }
}

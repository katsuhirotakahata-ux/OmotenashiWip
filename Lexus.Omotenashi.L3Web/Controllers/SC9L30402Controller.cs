using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30402Controller : BaseController<SC9L30402Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private string FUNC_ID { get { return "SC9L30402"; } }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30402Controller()
            : base(new SC9L30402Model())
        {
        }

        //
        // GET: /SC9L30402/
        public ActionResult Index()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' ')));
            var ck = CreateCommonKey();
            ViewBag.CdKaisya = ck.KaisyaCd;
            ViewBag.CdTenpo = ck.TenpoCd;
            var l0context = new L0ServiceContext(FUNC_ID, Context);
            ViewBag.FixedAreaCode =
                l0context.SettingMaster.GetSettingMaster(
                ck.KaisyaCd,
                ck.TenpoCd,
                PgConst.L03, L3Constant.CD_SETTING.FIXED_PARKING_AREA_CODE).SettingValue;   // 固定エリアの表示対象駐車場エリアコード取得
            Model.OutSideAreaCd = Context.SC9L30402.GetOutsideAreaCode(ck);   // 「外出」の店内エリアコード

            // クエリパラメータ
            if (Request.Params.HasKeys() && Request.Params.AllKeys.Contains("Detail"))
            {
                // 詳細表示
                ViewBag.Detail = "inherit";
                ViewBag.RttId = Request.Params["RttId"];
                ViewBag.ChipNo = Request.Params["ChipNo"];
                ViewBag.VclId = Request.Params["VclId"];
            }
            else
            {
                ViewBag.Detail = "none";
            }

            return View(Model);
        }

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

        [HttpPost]
        public ActionResult GetAreaInfo()
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            return Json(Context.SC9L30402.GetAreaInfo(ck));
        }

        [HttpPost]
        public ActionResult GetAreaData(string[] areaCds)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            return Json(Context.SC9L30402.GetAreaData(ck, areaCds));
        }

        [HttpPost]
        public ActionResult GetDeliveredData()
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            return Json(Context.SC9L30402.GetDeliveredData(ck));
        }

        [HttpPost]
        public ActionResult GetKaisoList()
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            return Json(Context.SC9L30402.GetKaisoList(ck));
        }

        [HttpPost]
        public ActionResult SearchVehicle(string noSeiri)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            var res = Context.SC9L30402.SearchVehicle(ck, noSeiri);

            return Json(res);
        }

        /// <summary>
        /// 納車登録
        /// </summary>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Delivery(string vclId)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Wrapper(() =>
            {
                var res = Context.SC9L30402.Delivery(ck, decimal.Parse(vclId));

                return Json(res);
            });
        }

        /// <summary>
        /// 納車キャンセル
        /// </summary>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelDelivery(string vclId, string parea)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Wrapper(() =>
            {
                var res = Context.SC9L30402.CancelDelivery(ck, decimal.Parse(vclId), parea);

                return Json(res);
            });
        }

        /// <summary>
        /// 入店
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Enter(string rttId, string vclId, string parea)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Wrapper(() =>
            {
                var res = Context.SC9L30402.CancelDelivery(ck, decimal.Parse(vclId), parea);
                if (res == 0)
                    return Json(Context.SC9L30402.EnterExit(ck, decimal.Parse(rttId), "0"));
                else
                    return Json(res);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Exit(string rttId, string vclId)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Wrapper(() =>
            {
                var res = Context.SC9L30402.Delivery(ck, decimal.Parse(vclId));
                if (res == 0)
                    return Json(Context.SC9L30402.EnterExit(ck, decimal.Parse(rttId), "1"));
                else
                    return Json(res);
            });
        }

        /// <summary>
        /// お客様の在店状態を取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVisitorPosition(string rttId)
        {
            var ck = CreateCommonKey();
            var rtt = decimal.Parse(rttId);
            var result = Context.SC9L30402.GetVisitorPosition(ck, rtt); 
            return Json(result);
        }

        /// <summary>
        /// PUSH通知情報取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> GetPushNotificationInfo()
        {
            return await Task.Run(() =>
            {
                var ck = CreateCommonKey();
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

                var idDict = new Dictionary<string, int>();
                var propDict = new Dictionary<string, string>();

                var addId = new Action<PushNotify.ID>(aId =>
                {
                    idDict[aId.ToString()] = (int)aId;
                });
                // 通知ID:2030 来店受付通知
                addId(PushNotify.ID.VISITOR_RECEPTION);
                // 通知ID:3010 車両エリア更新
                addId(PushNotify.ID.VEHICLE_AREA_UPDATE);
                // 通知ID:3050 回送指示/指示キャンセル
                addId(PushNotify.ID.VEHICLE_KAISO_ORDER);
                // 通知ID:3140 駐車不可台数設定
                addId(PushNotify.ID.VEHICLE_DISABLE_AMOUNT_SET);
                // 通知ID:4030 店内エリア移動
                addId(PushNotify.ID.VISITOR_TENPO_POSITION);
                // 通知ID:4040 作業状況
                addId(PushNotify.ID.VEHICLE_WORK_STATUS);
                // 通知ID:4090 納車
                addId(PushNotify.ID.VEHICLE_DELIVERY);
                // 通知ID:4210 使用者変更
                addId(PushNotify.ID.VISITOR_MODIFY_USER);
                // 通知ID:4230 非通知取り消し
                addId(PushNotify.ID.VISITOR_CANCEL_NOT_NOTIFY);

                var addProp = new Action<string>(name =>
                {
                    propDict[name] = name;
                });
                addProp(PushNotify.KAISYA_CD);
                addProp(PushNotify.TENPO_CD);
                addProp(PushNotify.RTT_CD);
                addProp(PushNotify.SYAIN_CD);
                addProp(PushNotify.PAREA_CD);
                addProp(PushNotify.INSTRUCT_KBN);
                addProp(PushNotify.WORK_STATUS);
                addProp(PushNotify.WORK_DELAY_STATUS);

                Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
                return Json(new { ids = idDict, props = propDict }, JsonRequestBehavior.AllowGet);
            });
        }

        private ActionResult Wrapper(Func<ActionResult> action)
        {
            return Wrapper(action, null);
        }
        
        /// <summary>
        /// トランザクション処理ラッパー
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        private ActionResult Wrapper(Func<ActionResult> action, Action notify)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd, action.Method.Name));

            try
            {
                Context.Start();

                var ret = action();

                Context.Success();

                Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd, action.Method.Name));

                if (notify != null)
                    notify();

                return ret;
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
        }
    }
}

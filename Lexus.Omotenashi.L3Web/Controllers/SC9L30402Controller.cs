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

        private CommonKey _ck = null;
        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CommonKey
        {
            get
            {
                if (_ck == null)
                {
                    _ck = new CommonKey();
                    _ck.KaisyaCd = UserInfo.CdKaisya;
                    _ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                }
                return _ck;
            }
        }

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
            Log.Trace(CommonKey.StopWatchStart("Index"));
            Model.CdKaisya = CommonKey.KaisyaCd;
            Model.CdTenpo = CommonKey.TenpoCd;
            var l0context = new L0ServiceContext(FUNC_ID, Context);
            Model.FixedAreaCode =
                l0context.SettingMaster.GetSettingMaster(
                CommonKey.KaisyaCd,
                CommonKey.TenpoCd,
                PgConst.L03, L3Constant.CD_SETTING.FIXED_PARKING_AREA_CODE).SettingValue;   // 固定エリアの表示対象駐車場エリアコード取得
            Model.OutSideAreaCd = Context.SC9L30402.GetOutsideAreaCode(CommonKey);   // 「外出」の店内エリアコード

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

            Log.Trace(CommonKey.StopWatchEnd());
            return View(Model);
        }

        /// <summary>
        /// 駐車エリア一覧取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAreaInfo()
        {
            Log.Trace(CommonKey.StopWatchStart("GetAreaInfo"));

            var ret = Context.SC9L30402.GetAreaInfo(CommonKey);

            Log.Trace(CommonKey.StopWatchEnd());
            return Json(ret);
        }

        /// <summary>
        /// 駐車エリアデータ取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAreaData(string[] areaCds)
        {
            Log.Trace(CommonKey.StopWatchStart("GetAreaData"));

            var ret = Context.SC9L30402.GetAreaData(CommonKey, areaCds);

            Log.Trace(CommonKey.StopWatchEnd());
            return Json(ret);
        }

        /// <summary>
        /// 納車済リスト取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetDeliveredData()
        {
            Log.Trace(CommonKey.StopWatchStart("GetDeliveredData"));

            var ret = Context.SC9L30402.GetDeliveredData(CommonKey);

            Log.Trace(CommonKey.StopWatchEnd());
            return Json(ret);
        }

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetKaisoList()
        {
            Log.Trace(CommonKey.StopWatchStart("GetKaisoList"));

            var ret = Context.SC9L30402.GetKaisoList(CommonKey);

            Log.Trace(CommonKey.StopWatchEnd());
            return Json(ret);
        }

        /// <summary>
        /// 車両検索
        /// </summary>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SearchVehicle(string noSeiri)
        {
            Log.Trace(CommonKey.StopWatchStart("SearchVehicle"));

            var res = Context.SC9L30402.SearchVehicle(CommonKey, noSeiri);

            Log.Trace(CommonKey.StopWatchEnd());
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
            Log.Trace(CommonKey.StopWatchStart("Delivery"));
            var ret = Wrapper(() =>
            {
                var res = Context.SC9L30402.Delivery(CommonKey, decimal.Parse(vclId));

                return Json(res);
            });
            Log.Trace(CommonKey.StopWatchEnd());
            return ret;
        }

        /// <summary>
        /// 納車キャンセル
        /// </summary>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelDelivery(string vclId, string parea)
        {
            Log.Trace(CommonKey.StopWatchStart("CancelDelivery"));
            var ret = Wrapper(() =>
            {
                var res = Context.SC9L30402.CancelDelivery(CommonKey, decimal.Parse(vclId), parea);

                return Json(res);
            });
            Log.Trace(CommonKey.StopWatchEnd());
            return ret;
        }

        /// <summary>
        /// 入店
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Enter(string rttId, string vclId, string parea)
        {
            Log.Trace(CommonKey.StopWatchStart("Enter"));
            var ret = Wrapper(() =>
            {
                var res = Context.SC9L30402.CancelDelivery(CommonKey, decimal.Parse(vclId), parea);
                if (res == 0)
                    return Json(Context.SC9L30402.EnterExit(CommonKey, decimal.Parse(rttId), "0"));
                else
                    return Json(res);
            });
            Log.Trace(CommonKey.StopWatchEnd());
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Exit(string rttId, string vclId)
        {
            Log.Trace(CommonKey.StopWatchStart("Exit"));
            var ret = Wrapper(() =>
            {
                var res = Context.SC9L30402.Delivery(CommonKey, decimal.Parse(vclId));
                if (res == 0)
                    return Json(Context.SC9L30402.EnterExit(CommonKey, decimal.Parse(rttId), "1"));
                else
                    return Json(res);
            });
            Log.Trace(CommonKey.StopWatchEnd());
            return ret;
        }

        /// <summary>
        /// お客様の在店状態を取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVisitorPosition(string rttId)
        {
            Log.Trace(CommonKey.StopWatchStart("Exit"));

            var rtt = decimal.Parse(rttId);
            var result = Context.SC9L30402.GetVisitorPosition(CommonKey, rtt); 

            Log.Trace(CommonKey.StopWatchEnd());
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
                Log.Trace(CommonKey.StopWatchStart("GetPushNotificationInfo"));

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

                Log.Trace(CommonKey.StopWatchEnd());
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
            Log.Trace(CommonKey.StopWatchProgress("Wrapper"));

            try
            {
                Context.Start();

                var ret = action();

                Context.Success();

                Log.Trace(CommonKey.StopWatchProgress());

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

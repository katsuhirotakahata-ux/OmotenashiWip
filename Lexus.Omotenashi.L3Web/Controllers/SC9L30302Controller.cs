using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30302Controller : BaseController<SC9L30302Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30302";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30302Controller()
            : base(new SC9L30302Model())
        {
            _serviceContext = new L3ServiceContext(FUNC_ID);
            _serviceContext.SetUserIdFunc(new Func<string>(() =>
            {
                // TODO: ユーザーID取得
                var userId = Request.Cookies["L3Omotenashi.UserId"];
                if (userId != null)
                    return userId.Value;
                else
                    return "unknown";
            }));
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

        private IEnumerable<Area> GetAllDataRaw()
        {
            var ck = CreateCommonKey();
            var ret = _serviceContext.SC9L30302.GetAllAreas(ck);
            var available = _serviceContext.tenpoAreaInfo.Get(ck);
            if (available.Result == 0)
            {
                foreach (var r in ret)
                {
                    var seat = Array.Find(available.SeatsInfo, (s) => s.Cd == r.areaCd.Trim());
                    if (seat != null)
                    {
                        r.count = seat.Count;
                        r.max = seat.MaxCount;
                    }
                }
            }
            return ret;
        }

        //
        // GET: /SC9L30302/

        public ActionResult Index()
        {
            // 定数引き渡し
            ViewBag.KbTennaiArea = SC9L30302Service.KB_TAREA_TENNAI;
            ViewBag.KbTennaiRecept = SC9L30302Service.KB_TAREA_RECEPT;
            ViewBag.KbTennaiOutside = SC9L30302Service.KB_TAREA_OUTSIDE;

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            this.Model = new SC9L30302Model();
            var areas = GetAllDataRaw();
            this.Model.Areas = new Dictionary<string, Area>();
            foreach (var area in areas)
            {
                this.Model.Areas[area.areaCd] = area;
            }

            ViewBag.CdKaisya = UserInfo.CdKaisya;
            ViewBag.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
            
            return View(this.Model);
        }

        /// <summary>
        /// 全データ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAllData()
        {
            var ret = GetAllDataRaw();

            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// エリア単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAreaData(string areaCd)
        {
            var ck = CreateCommonKey();
            var ret = _serviceContext.SC9L30302.GetAreaData(ck, areaCd);
            var available = _serviceContext.tenpoAreaInfo.Get(ck);
            if (available.Result == 0)
            {
                var seat = Array.Find(available.SeatsInfo, (s) => s.Cd == ret.areaCd.Trim());
                if (seat != null)
                {
                    ret.count = seat.Count;
                    ret.max = seat.MaxCount;
                }
            }

            return Json(ret);
        }

        /// <summary>
        /// 店内空き情報取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAvailablesSeats()
        {
            var ck = CreateCommonKey();
            var ret = _serviceContext.tenpoAreaInfo.Get(ck);
            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 来店情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVisitorInfo(string rttCd, string chipNo)
        {
            var ck = CreateCommonKey();
            var cd = 0;
            var no = Int32.Parse(chipNo);
            Int32.TryParse(rttCd, out cd);
            var ret = _serviceContext.SC9L30302.GetVisitorInfo(ck, cd, no);

            return Json(ret);
        }

        /// <summary>
        /// お客様エリア移動
        /// </summary>
        /// <param name="id"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveVisitor(string id, string chipNo, string prev, string next)
        {
            var ck = CreateCommonKey();

            // 店内お客様位置登録API呼び出し
            var va = new VisitorAreaInfo();
            va.RttCd = Int32.Parse(id);
            va.ChipNo = Int32.Parse(chipNo);
            va.TAreaCd = next;
            var ret = _serviceContext.SC9L30302.MoveVisitor(ck, va, prev);

            return Json(ret);
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistOutside(string id)
        {
            var ck = CreateCommonKey();

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Int32.Parse(id);
            outsideInfo.ExistKbn = "0";
            var ret = _serviceContext.SC9L30302.RegistOutside(ck, outsideInfo);

            return Json(ret);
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
            var ck = CreateCommonKey();
            var cs = new CombineSCInfo();
            cs.rttCd = Int32.Parse(rttId);
            cs.syainCd = scId;
            cs.operationKbn = "0";
            var ret = _serviceContext.SC9L30302.SetStaffBindInfo(ck, cs);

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
            var ck = CreateCommonKey();
            var cs = new CombineSCInfo();
            cs.rttCd = Int32.Parse(rttId);
            cs.syainCd = scId;
            cs.operationKbn = "1";
            var ret = _serviceContext.SC9L30302.SetStaffBindInfo(ck, cs);

            return Json(ret);
        }

        /// <summary>
        /// 簡易スケジュール取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetSchedule()
        {
            //TBV0214M@ai21j
            var ck = CreateCommonKey();
            var ret = _serviceContext.SC9L30302.GetStaffData(ck);
            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="areaCd"></param>
        /// <param name="flag"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetMansekiFlag(string areaCd, string flag)
        {
            var ck = CreateCommonKey();
            var ret = _serviceContext.SC9L30302.SetMansekiFlag(ck, areaCd, flag);

            return Json(ret);
        }

        /// <summary>
        /// テーブルNo設定
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetTableNo(string rttId, string areaCd, string tableNo)
        {
            var ck = CreateCommonKey();
            var ret = _serviceContext.SC9L30302.SetTableNo(ck, Int32.Parse(rttId), areaCd, Int32.Parse(tableNo));

            return Json(ret);
        }

        /// <summary>
        /// PUSH通知情報取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNotificationInfo()
        {
            var idDict = new Dictionary<string, int>();
            var propDict = new Dictionary<string, string>();

            var addId = new Action<PushNotify.ID>((aId) =>
            {
                idDict[aId.ToString()] = (int)aId;
            });
            // 人エリア移動
            addId(PushNotify.ID.VISITOR_TENPO_POSITION);
            //// 来店通知
            //addId(PushNotify.ID.VISIT_PURPOSE_WIN_CUSTOMER);
            //addId(PushNotify.ID.VISIT_PURPOSE_IPAD_CUSTOMER);
            //// 担当者通知
            //addId(PushNotify.ID.SC_REGISTER);
            //addId(PushNotify.ID.SC_DEL);
            //// 呈茶
            //addId(PushNotify.ID.TEICYA_SIJI_REGISTER);
            //addId(PushNotify.ID.TEICYA_SIJI_CANCEL);
            //addId(PushNotify.ID.TEICYA_JISEKI_REGISTER);
            //addId(PushNotify.ID.FACE_READ);
            //addId(PushNotify.ID.VISITOR_RFID_READ_CUSTOMER);
            //// 作業状況
            //addId(PushNotify.ID.SAGYO_UPDATE_CUSTOMER);
            //addId(PushNotify.ID.NOSYA_REGISTER_CUSTOMER);
            //// 納車
            //addId(PushNotify.ID.NOSYA_REGISTER_CUSTOMER);
            //addId(PushNotify.ID.NOSYA_CANCEL_CUSTOMER);
            //// 退店
            //addId(PushNotify.ID.VISITOR_TENPO_OUT_VISITOR);
            //addId(PushNotify.ID.TENPO_OUT_CANCEL_CUSTOMER);
            // SCスケジュール変更
            addId(PushNotify.ID.SC_SCHEDULE_SET_VISITOR);
            // SMB
            //procID(PushNotify.ID.SMB_START_CUSTOMER_WIN);
            //procID(PushNotify.ID.SMB_COMP_CUSTOMER_WIN);
            //procID(PushNotify.ID.SMB_CHANGE_CUSTOMER_WIN);
            //procID(PushNotify.ID.SMB_DEL_CUSTOMER_WIN);
            // TODO管理
            //procID(PushNotify.ID.TODO_DELAY_DETECT);
            //procID(PushNotify.ID.TODO_CHECK_REGISTER);
            //procID(PushNotify.ID.SAGYO_COMP_DETECT);
            //addId(PushNotify.ID.FULL_SEAT);
            // 満席
            addId(PushNotify.ID.TENPO_AREA_FULL_VISITOR);

            var addProp = new Action<string>((name) =>
            {
                propDict[name] = name;
            });
            addProp(PushNotify.KAISYA_CD);
            addProp(PushNotify.TENPO_CD);
            addProp(PushNotify.RTT_CD);
            //addProp(PushNotify.NO_RCHIP);
            addProp(PushNotify.SYAIN_CD);
            addProp(PushNotify.SC_OPERATION_KBN);
            addProp(PushNotify.TAREA_CD);
            addProp(PushNotify.INSTRUCT_KBN);
            addProp(PushNotify.MOVE_PREV_PARKING_AREA);
            addProp(PushNotify.MOVE_NEXT_PARKING_AREA);
            addProp(PushNotify.WORK_STATUS);
            addProp(PushNotify.WORK_DELAY_STATUS);
            addProp(PushNotify.VISITOR_ZAITEN_KB);
            addProp(PushNotify.TENPO_OUT_AREA);

            return Json(new { ids = idDict, props = propDict }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// チップ削除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteChip(string rttId, string chipNo)
        {
            int id = 0;
            int no = 1;
            if (Int32.TryParse(rttId, out id) && Int32.TryParse(chipNo, out no))
            {
                var ck = CreateCommonKey();
                var ret = Context.SC9L30302.DeleteChip(ck, id, no);
                return Json(ret);
            }
            else
            {
                return new EmptyResult();
            }
        }
    }
}

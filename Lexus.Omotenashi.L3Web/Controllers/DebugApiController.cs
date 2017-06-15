using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class DebugApiController : BaseController<UserInfo>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "DummyTest";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DebugApiController()
            : base(new UserInfo())
        {
        }

        //
        // GET: /DummyLoginTest/

        public ActionResult Index()
        {
            this.Model = this.UserInfo;
            return View(this.Model);
        }

        private string IsString(string para, bool flag = true) {
            string ret = null;
            if (flag) {
                ret = string.Empty;
            }
            if (!string.IsNullOrEmpty(para)) {
                ret = para;
            }
            return ret;
        }

        #region 回送
        /// <summary>
        /// 回送指示
        /// </summary>
        /// <returns></returns>
        public ActionResult AC9L30601_1(string valueType, string aKaisya, string aTenpo, decimal vcl, decimal? aRtt, string aSiji, string aOrg, string aDst)
        {
            this.Model = this.UserInfo;
            try
            {
                this.Context.Start();

                bool stringType = false;
                if (valueType == "1")
                    stringType = true;

                string kaisya = IsString(aKaisya, stringType);
                string tenpo = IsString(aTenpo, stringType);
                decimal? rtt = aRtt;
                string siji = IsString(aSiji, stringType);
                string org = IsString(aOrg, stringType);
                string dst = IsString(aDst, stringType);

                //L0ServiceContext L0 = new L0ServiceContext(this.Context.ProgramId, this.Context);
                CommonKey cmnkey = new CommonKey();
                cmnkey.KaisyaCd = kaisya;
                cmnkey.TenpoCd = tenpo;
                cmnkey.TanmatuID = "Test";
                
                //KaisoSijiInfo kSiji = new KaisoSijiInfo();
                //kSiji.vclId = vcl;
                //kSiji.rttId = rtt;
                //kSiji.operationKb = siji;
                //kSiji.prevParkingArea = org;
                //kSiji.nextParkingArea = dst;
                //this.Context.kaiso.SetKaisoSiji(cmnkey, kSiji);
                this.Context.Success();
                return Json("OK", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        ///// <summary>
        ///// 回送指示
        ///// </summary>
        ///// <returns></returns>
        //public ActionResult AC9L30601_2(string valueType, string aKaisya, string aTenpo, decimal vcl, decimal? aRtt, string aSiji, string aSyain)
        //{
        //    this.Model = this.UserInfo;
        //    try
        //    {
        //        this.Context.Start();

        //        bool stringType = false;
        //        if (valueType == "1")
        //            stringType = true;

        //        string kaisya = IsString(aKaisya, stringType);
        //        string tenpo = IsString(aTenpo, stringType);
        //        decimal? rtt = aRtt;
        //        string siji = IsString(aSiji, stringType);
        //        string syain = IsString(aSyain, stringType);

        //        //L0ServiceContext L0 = new L0ServiceContext(this.Context.ProgramId, this.Context);
        //        CommonKey cmnkey = new CommonKey();
        //        cmnkey.KaisyaCd = kaisya;
        //        cmnkey.TenpoCd = tenpo;
        //        cmnkey.TanmatuID = "Test";

        //        KaisoAnswerInfo kSiji = new KaisoAnswerInfo();
        //        kSiji.vclId = vcl;
        //        kSiji.rttCd = rtt;
        //        kSiji.operationKb = siji;
        //        kSiji.syainCd = syain;

        //        int ret = this.Context.kaiso.SetKaisoAnswer(cmnkey, kSiji);
        //        this.Context.Success();

        //        string strret = ret.ToString();
        //        switch (ret) 
        //        {
        //            case 0:
        //                strret += ":OK";
        //                break;
        //            case 1:
        //                strret += ":回送指示無し";
        //                break;
        //            case 2:
        //                strret += ":回送応対済";
        //                break;
        //            case 3:
        //                strret += ":回送応対無し";
        //                break;
        //            case 4:
        //                strret += ":回送応対社員不一致";
        //                break;

        //        }

        //        return Json(strret, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        this.Context.Abort();
        //        return Json(ex.Message, JsonRequestBehavior.AllowGet);
        //    }
        //}
        #endregion

        #region ステータス初期登録
        /// <summary>
        /// ステータス初期登録
        /// </summary>
        public ActionResult AC9L30312(string kaisya, string tenpo, decimal? vcl, decimal rtt, decimal cstmr, string parea)
        {
            //this.Model = this.UserInfo;
            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, kaisya, tenpo));

            L0ServiceContext l0Service = new L0ServiceContext("AC9L30312", this.Context);

            try
            {
                this.Context.Start();

                // ステータス初期登録
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr, vcl, parea);
                var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr, vcl);
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr);

                this.Context.Success();

                Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, kaisya, tenpo));
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region SMB洗車予約
        /// <summary>
        /// SMB洗車予約
        /// </summary>
        public ActionResult SetReservWashSMB(string kaisya, string tenpo)
        {
            //this.Model = this.UserInfo;
            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, kaisya, tenpo));

            L0ServiceContext l0Service = new L0ServiceContext("AC9L30312", this.Context);

            try
            {
                this.Context.Start();

                // ステータス初期登録
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr, vcl, parea);
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr, vcl);
                DateTime dt = new DateTime(2017, 2, 12);
                //var ret = l0Service.VehicleWash.SetReservWashSMB(kaisya, "77 ", 13031213, 13031213, dt);
                var ret = l0Service.VehicleWash.SetFreeReservWash(kaisya, "77 ", 13031213, 13031213);

                //public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, DateTime WashCompTime)

                this.Context.Success();

                Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, kaisya, tenpo));
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region エリア空き情報取得
        ///// <summary>
        ///// エリア空き情報取得API
        ///// </summary>
        //public ActionResult AC9L30408(string kaisya, string tenpo)
        //{
        //    var ck = new CommonKey()
        //    {
        //        KaisyaCd = kaisya,
        //        TenpoCd = tenpo
        //    };
        //    Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));

        //    var l0Service = new L0ServiceContext("TEST");

        //    var ret = new List<ParkingAreaModel.ParkingInfo>();
        //    try
        //    {
        //        // 更新処理
        //        ret = l0Service.ParkingAreaService.Get(ck.KaisyaCd, ck.TenpoCd);
        //        //ret = Context.parkingArea.Get(ck);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }

        //    Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));
        //    return Json(ret, JsonRequestBehavior.AllowGet);
        //}
        #endregion

        #region 駐車場エリア登録API
        //public ActionResult AC9L30401(string kaisya, string tenpo, decimal vcl, string nextPArea)
        //{
        //    var ck = new CommonKey()
        //    {
        //        KaisyaCd = kaisya,
        //        TenpoCd = tenpo
        //    };
        //    var arg = new ParkingAreaInfo()
        //    {
        //        VclCd = vcl,
        //        NextParkingArea = nextPArea
        //    };

        //    var ret = ReturnCode.SUCCESS;

        //    try
        //    {

        //        // トランザクション処理の開始
        //        Context.Start();

        //        // 更新処理
        //        ret = Context.parkingArea.SetParkingArea(ck, arg);

        //        // コミット
        //        Context.Success();
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        Context.Abort();
        //        ret = ReturnCode.ERR_ARG;
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        Context.Abort();
        //        ret = ReturnCode.ERR_DB_UPDATE;
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (Exception ex)
        //    {
        //        Context.Abort();
        //        ret = ReturnCode.ERR_SEQUENCE;
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }

        //    Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));
        //    return Json(ret, JsonRequestBehavior.AllowGet);
        //}
        #endregion

        #region 洗車待ち時間取得API(洗車待ち時間取得)

        //public ActionResult AC9L30503_1(string kaisya, string tenpo)
        //{
        //    Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, kaisya, tenpo));

        //    var l0Service = new L0ServiceContext("TEST");

        //    var ret = new VehicleWashWaitTimeModel.VehicleWashWaitTimeInfo();
        //    try
        //    {
        //        // 取得処理
        //        ret = l0Service.VehicleWashWaitTimeService.GetVehicleWashWaitTime(kaisya, tenpo);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }

        //    Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, kaisya, tenpo));
        //    return Json(ret, JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region 洗車待ち時間取得API(外出中リスト取得)

        //public ActionResult AC9L30503_2(string kaisya, string tenpo)
        //{
        //    Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, kaisya, tenpo));

        //    var l0Service = new L0ServiceContext("TEST");

        //    var ret = new List<VehicleWashWaitTimeModel.OutTenpoList>();
        //    try
        //    {
        //        // 取得処理
        //        ret = l0Service.VehicleWashWaitTimeService.GetOutTenpoList(kaisya, tenpo);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }

        //    Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, kaisya, tenpo));
        //    return Json(ret, JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region 車両位置情報 [AC9L30409]
        //public ActionResult AC9L30409(string kaisya, string tenpo, decimal vcl1, decimal vcl2, decimal vcl3)
        //{
        //    var ck = new CommonKey()
        //    {
        //        KaisyaCd = kaisya,
        //        TenpoCd = tenpo
        //    };
        //    decimal[] vehicleId = new decimal[3];
        //    vehicleId[0] = vcl1;
        //    vehicleId[1] = vcl2;
        //    vehicleId[2] = vcl3;

        //    var ret = new List<VehiclePosiInfo>();

        //    var l0Context = new L0ServiceContext("TEST", Context);

        //    try
        //    {
        //        // データ抽出
        //        ret = l0Context.VehiclePosiInfoService.GetVehiclePosiInfo(kaisya, tenpo, vehicleId);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
        //            , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
        //    }

        //    Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));
        //    return Json(ret, JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region 受付洗車予約登録(AC9L30902)
        [HttpGet]
        public ActionResult AC9L30902()
        {
            var l0Context = new L0ServiceContext("AC9L30902", Context);

            var ret = 100;
            try
            {
                // データ抽出
                var time = DateTime.Now;
                ret = l0Context.VehicleWashReservationService.SetTodayReservation("01", "77 ", 13090201, time);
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
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region 前日洗車予約登録(AC9L30903)
        [HttpGet]
        public ActionResult AC9L30903()
        {
            var l0Context = new L0ServiceContext("AC9L30903", Context);

            var ret = 100;
            try
            {
                // データ抽出
                var time = DateTime.Now;
                ret = l0Context.VehicleWashReservationService.SetYesterdayReservation("01", "77 ", 13090301, time);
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
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion
        
        #region 作業完了予定日時取得[洗車＆待ち](AC9L30905)
        [HttpGet]
        public ActionResult AC9L30905()
        {
            var l0Context = new L0ServiceContext("AC9L30905", Context);

            var ret = DateTime.Now;
            try
            {
                // データ抽出
                ret = l0Context.VehicleWashScheduleService.GetCarWashWaitSchedule("01", "77 ", 13090501);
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
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region 作業完了予定日時取得[洗車＆外出](AC9L30906)
        [HttpGet]
        public ActionResult AC9L30906()
        {
            var l0Context = new L0ServiceContext("AC9L30906", Context);

            var ret = DateTime.Now;
            try
            {
                // データ抽出
                ret = l0Context.VehicleWashScheduleService.GetCarWashOutSchedule("01", "77 ", 13090601);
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
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region 洗車待ちリスト取得テストメソッド
        /// <summary>
        /// 洗車待ちリスト取得テストメソッド
        /// </summary>
        public ActionResult AC9L30XXX()
        {
            L0ServiceContext l0Service = new L0ServiceContext("AC9L30XXX", this.Context);

            try
            {
                var ret = l0Service.VehicleWash.GetWashWaitTime("01", "77 ");

                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion


        /// <summary>
        /// 退店登録
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult TaitenService()
        {

            this.Model = this.UserInfo;
            this.Context.Start();

            L3ServiceContext a = new L3ServiceContext("AC9L30319");

            try
            {
                Lexus.Omotenashi.L3Biz.Service.Interface.CommonKey ck = new CommonKey();
                ck.KaisyaCd = "L3";
                ck.TenpoCd = "319";
                Lexus.Omotenashi.L3Biz.Service.RegistOutside reg = new RegistOutside();
                reg.RttCd = 2;
                reg.ExistKbn = "0";  //0:取消 1:登録
                reg.ChipNo = 3;

                var ret = a.visitorTenpoOut.Set(ck, reg);
                if (ret == ReturnCode.SUCCESS)
                {
                    this.Context.Success();
                }
                else
                {
                    this.Context.Abort();
                }
                return Json(ret, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                this.Context.Abort();
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult SetInitStatusAcceptCompEntrance(string kaisya, string tenpo, decimal? vcl, decimal rtt, decimal cstmr,  string floorCd, string tAreaCd
                                         , string pAreaCd = null, string WorkCompDate = null, int? WorkNo = null)
        {
            //this.Model = this.UserInfo;
            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, kaisya, tenpo));

            L0ServiceContext l0Service = new L0ServiceContext("AC9L30312", this.Context);

            try
            {
                this.Context.Start();

                // ステータス初期登録
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr, vcl, parea);
                var ret = l0Service.VisitorService.SetInitStatusAcceptComp(kaisya, tenpo, rtt, cstmr, vcl, floorCd, tAreaCd, pAreaCd, WorkCompDate, WorkNo);
                //var ret = l0Service.VisitorService.SetInitStatus(kaisya, tenpo, rtt, cstmr);

                this.Context.Success();

                Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, kaisya, tenpo));
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// コピーチップ作成API
        /// </summary>
        public ActionResult SetVisitorChipCopy(string cdKaisya, string cdTenpo, string cdRtt, decimal? NoChip, string cdCstmr, string cdOpa, string stringType)
        {
            this.Model = this.UserInfo;

            try
            {
                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

                int rtt, cstmr;
                decimal? chip = NoChip;
                int.TryParse(cdRtt, out rtt);
                int.TryParse(cdCstmr, out cstmr);

                switch (stringType) { 
                    case "1":
                        cdKaisya = IsString(cdKaisya, false);
                        cdTenpo = IsString(cdTenpo, false);
                        cdOpa = IsString(cdOpa, false);
                        break;
                    case "2":
                        cdKaisya = IsString(cdKaisya);
                        cdTenpo = IsString(cdTenpo);
                        cdOpa = IsString(cdOpa);
                        break;
                }

                // コピーチップ作成
                a.VisitorChipService.SetCopyChip(cdKaisya, cdTenpo, rtt, cstmr, chip, cdOpa);
                this.Context.Success();
            }
            catch (Exception ex) 
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return View(this.Model);
        }

        /// <summary>
        /// お客様チップ作成
        /// </summary>
        public ActionResult test()
        {
            this.Model = this.UserInfo;

            try
            {

                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

                a.VehicleWash.SetFreeReservWash("01", "77 ", 10, 10);

                this.Context.Success();
            }
            catch (Exception e) 
            {
                var msg = e.Message;
                this.Context.Abort();
            }

            return View(this.Model);
        }

        /// <summary>
        /// お客様チップ作成
        /// </summary>
        public ActionResult test2()
        {
            this.Model = this.UserInfo;

            try
            {

                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

                //a.VehicleWash.SetReservWashSMB("02", "108", 10, 10, 10, new DateTime(2017, 2, 13, 20, 0, 0, 0), "20170214", "0214");
                //a.VehicleWash.SetReservWashSMB("01", "77 ", 11, 11, 11, new DateTime(2017, 2, 13, 20, 0, 0, 0), "20170214", "0214");
                //a.VehicleWash.SetReservWash("01", "77 ", "2", 10, 10, 10, new DateTime(2017, 2, 13, 20, 0, 0, 0));
                //var ss = a.VehicleWash.GetVehicleWashList("01", "77 ", "031214");

                this.Context.Success();
            }
            catch (Exception e)
            {
                var msg = e.Message;
                this.Context.Abort();
            }

            return View(this.Model);
        }

        /// <summary>
        /// SC紐づけ
        /// </summary>
        public ActionResult AC9L30339Cacel()
        {

            try
            {
                this.Context.Start();

                CommonParameter cp = new CommonParameter("AC9L30339" , "02", null);

                this.Context.scStaff.SetScOutaiCancel(cp, 1751);

                // コピーチップ作成
                //a.VisitorChipService.SetVisitorChip("01", "77 ", "0", 246, 270);
                this.Context.Success();
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return Json("1", JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// SC紐づけ
        /// </summary>
        public ActionResult AC9L30339Set()
        {

            try
            {
                this.Context.Start();

                CommonParameter cp = new CommonParameter("AC9L30339", "02", "108");

                List<SetScInfo> li = new List<SetScInfo>() 
                {
                   //new SetScInfo("150380"),
                   //new SetScInfo("150771")
                };

                this.Context.scStaff.SetScOutai(cp, 1751, null);

                // コピーチップ作成
                //a.VisitorChipService.SetVisitorChip("01", "77 ", "0", 246, 270);
                this.Context.Success();

            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return Json("1", JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// お客様チップ作成
        /// </summary>
        public ActionResult SetVisitorChipCreate()
        {
            this.Model = this.UserInfo;

            try
            {
                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);


                // コピーチップ作成
                a.VisitorChipService.SetVisitorChip("01", "77 ", "0", 246, 270);
                this.Context.Success();
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return View(this.Model);
        }

        /// <summary>
        /// 呈茶指示
        /// </summary>
        public ActionResult AC9L30310()
        {
            this.Model = this.UserInfo;

            try
            {
                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

                Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[] sevInfo = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[1];

                for (int i = 0; i < sevInfo.Count<Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo>(); i++)
                {
                    var sev = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo();
                    sev.rttCd = 21;
                    sev.chipNo = 1;
                    sev.instructKbn = "2";
                    sevInfo[i] = sev;
                }

                var ret = a.TeicyaService.SetSiji("02", "108", sevInfo);
                
                
                this.Context.Success();



            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return View(this.Model);
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult VehicleDeliveryService(int pattern = 0)
        {
            /* 引数(pattern)の値でテストケースを分岐(適当) */

            var ret = ReturnCode.SUCCESS;

            var ck = new CommonKey()
            {
                KaisyaCd =  UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };

            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            //var rd = new RegistDeliveredCar();

            //switch (pattern)
            //{
            //    case 1: // 納車登録
            //        rd.VclCd = 13070501;
            //        rd.ZaitenKbn = "0";
            //        break;
            //    case 2: // 納車取消
            //        rd.VclCd = 13070502;
            //        rd.ZaitenKbn = "1";
            //        break;
            //    case 3: // DB更新エラー
            //        rd.VclCd = 13070503; // DB上に存在しない
            //        rd.ZaitenKbn = "0";
            //        break;
            //    default: // nullチェックの一つ
            //        rd = null;
            //        break;
            //}

            try
            {
                // トランザクション処理の開始
                Context.Start();

                // 更新処理
                //ret = Context.vehicleDelivery.Set(ck, rd);

                // コミット
                Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE_L306M;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);

        }
        
        [HttpPost]
        public ActionResult AC9L30338(string cdKaisya, string cdTenpo, decimal cdRtt, decimal NoChip, int getCnt)
        {
            try
            {
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);


                var ret = a.TeicyaService.GetTeicyaActual(cdKaisya, cdTenpo, cdRtt, NoChip, getCnt);
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
            
        
        
        }


        #region 店内フロア一覧取得
        /// <summary>
        /// 店内フロア一覧取得API
        /// </summary>
        public ActionResult AC9L30335(string kaisya, string tenpo)
        {

            var ck = new CommonParameter("AC9L30335", kaisya, tenpo);

            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, ck.cdKaisya, ck.cdTenpo));

            var l0Service = new L0ServiceContext("TEST");

            var ret = new List<TenpoFloorModel>();
            try
            {
                // 取得処理
                ret = l0Service.TenpoFloorService.GetTFloorInfo(ck);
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

            Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.cdKaisya, ck.cdTenpo));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }



}

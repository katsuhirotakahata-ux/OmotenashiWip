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
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class DebugWebServiceController : BaseController<UserInfo>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "DummyTest";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DebugWebServiceController()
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

        /// <summary>
        /// ステータス初期登録
        /// </summary>
        public ActionResult SendPush(string tutiId, string kaisya, string tenpo, string rtt, string scset, string befArea ,string aftrArea , string chip)
        {
            string ret = "OK";
            try 
            { 
                if ((tutiId == null) || ( string.IsNullOrEmpty(tutiId)))
                    throw new Exception("");
                if ((kaisya == null) || ( string.IsNullOrEmpty(kaisya)))
                    throw new Exception("");
                if ((tenpo == null) || ( string.IsNullOrEmpty(tenpo)))
                    throw new Exception("");

                var param = new Dictionary<string, string>();
                param[PushNotify.KAISYA_CD] = kaisya;
                param[PushNotify.TENPO_CD] = tenpo;
                if (rtt != null)
                    param[PushNotify.RTT_CD] = rtt;
                if (scset != null)
                    param[PushNotify.SC_OPERATION_KBN] = scset;
                if (befArea != null)
                    param[PushNotify.MOVE_PREV_TENPO_AREA] = befArea;
                if (aftrArea != null)
                    param[PushNotify.MOVE_NEXT_TENPO_AREA] = aftrArea;
                if (chip != null)
                    param[PushNotify.CHIP_NO] = chip;

                var context = new L0ServiceContext("Debug", this.Context);
                context.GeneralPurposeNotification.Notify(kaisya, tenpo, tutiId, param);
            }
            catch(Exception ex){
                var a = ex;
                ret = "ERR";
            }

            return Json(ret);
        }




























        /// <summary>
        /// 呈茶指示登録
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult TeicyaSijiService()
        {

            this.Model = this.UserInfo;
            this.Context.Start();

            L0ServiceContext a = new L0ServiceContext("AC9L30310", this.Context);

            try
            {

                Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[] sevInfo = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[1];

                for (int i = 0; i < sevInfo.Count<Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo>(); i++)
                {
                    var sev = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo();
                    sev.rttCd = 20 + i;
                    sev.chipNo = 20 + i;
                    sev.instructKbn = "1";
                    sevInfo[i] = sev;
                }

                var ret = a.TeicyaService.SetSiji("01", "001", sevInfo);

                this.Context.Success();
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
        public ActionResult SetVisitorChipCreate(string cdKaisya, string cdTenpo, string cdRtt, decimal NoChip, string cdCstmr, string cdOpa, string stringType)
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

                switch (stringType)
                {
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
                a.VisitorChipService.SetVisitorChip(cdKaisya, cdTenpo, cdOpa, rtt, cstmr);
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
        /// ステータス初期登録
        /// </summary>
        public ActionResult SetInitStatus()
        {
            this.Model = this.UserInfo;

            try
            {
                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext("AC9L30312", this.Context);

                CommonKey ck = new CommonKey();
                ck.KaisyaCd = "L3";
                ck.TenpoCd = "301";

                var rttCd = 13031201;
                var cstmrCd = 13031201;

                // ステータス初期登録
                var ret = a.VisitorService.SetInitStatus(ck.KaisyaCd, ck.TenpoCd, rttCd, cstmrCd);
                this.Context.Success();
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

            var rd = new RegistDeliveredCar();

            switch (pattern)
            {
                case 1: // 納車登録
                    rd.VclCd = 13070501;
                    rd.ZaitenKbn = "0";
                    break;
                case 2: // 納車取消
                    rd.VclCd = 13070502;
                    rd.ZaitenKbn = "1";
                    break;
                case 3: // DB更新エラー
                    rd.VclCd = 13070503; // DB上に存在しない
                    rd.ZaitenKbn = "0";
                    break;
                default: // nullチェックの一つ
                    rd = null;
                    break;
            }

            try
            {
                // トランザクション処理の開始
                Context.Start();

                // 更新処理
                ret = Context.vehicleDelivery.Set(ck, rd);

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

        /// <summary>
        /// エリア空き情報取得API
        /// </summary>
        [HttpGet]
        public ActionResult TenpoAreaService()
        {
            var ck = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };
            Log.Trace(LogUtil.CreateCommonStartMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            var ret = new List<ParkingInfo>();
            try
            {
                // 更新処理
                ret = Context.parkingArea.Get(ck);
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

            Log.Trace(LogUtil.CreateCommonEndMsg(Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
    }



}

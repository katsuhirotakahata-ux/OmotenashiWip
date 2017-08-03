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
using Lexus.Omotenashi.L3Biz.Service.Interface;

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
        public ActionResult SendPush(string tutiId, string kaisya, string tenpo, 
                                     string rtt, string scset, 
                                     string befArea, string aftrArea, string chip, string floor,string area,
                                     string kbchip, string acptCounter, string reportkb, string scName, string scdiv,
            string bfloor, string afloor, string table)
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
                if (floor != null)
                    param[PushNotify.TFLOOR_CD] = floor;
                if (area != null)
                    param[PushNotify.TAREA_CD] = area;
                if (kbchip != null)
                    param[PushNotify.CHIP_KB] = kbchip;
                if (acptCounter != null)
                    param[PushNotify.ACPT_COUNTER] = acptCounter;
                if (reportkb != null)
                    param[PushNotify.REPORT_KB] = reportkb;
                if (scName != null)
                    param[PushNotify.MJ_SCNAME] = scName;
                if (scdiv != null)
                    param[PushNotify.KB_SETSC] = scdiv;
                if (bfloor != null)
                    param[PushNotify.MOVE_PREV_TENPO_FLOOR] = bfloor;
                if (afloor != null)
                    param[PushNotify.MOVE_NEXT_TENPO_FLOOR] = afloor;
                if (table != null)
                    param[PushNotify.TABLE_NO] = table;
                
                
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
                    sev.instructKbn = "2";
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
                CommonParameter commonParam = new CommonParameter("", "L3", "319");

                ck.KaisyaCd = "L3";
                ck.TenpoCd = "319";
                Lexus.Omotenashi.L3Biz.Service.RegistOutside reg = new RegistOutside();
                reg.RttCd = 2;
                reg.ExistKbn = "0";  //0:取消 1:登録
                reg.ChipNo = 3;

                //var ret = a.visitorTenpoOut.Set(ck, reg);
                var ret = a.visitorTenpoOut.Set(commonParam, reg);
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
                ck.KaisyaCd = "01";
                ck.TenpoCd = "77 ";

                //var rttCd = 750;
                //var cstmrCd = 5081;

                // ステータス初期登録
                // TODO:車両ID、駐車エリアコード追加未対応なのでコメントアウト
                //var ret = a.VisitorService.SetInitStatus(ck.KaisyaCd, ck.TenpoCd, rttCd, cstmrCd);
                this.Context.Success();
                //return Json(ret, JsonRequestBehavior.AllowGet);
                return Json(0, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

    }



}

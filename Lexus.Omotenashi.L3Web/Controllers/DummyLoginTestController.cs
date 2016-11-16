using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class DummyLoginTestController : BaseController<UserInfo>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "DummyTest";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DummyLoginTestController()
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

                var ret = a.TeicyaSijiService.Set("001", "001", sevInfo);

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
        /// コピーチップ作成API
        /// </summary>
        public ActionResult SetVisitorChipCopy(string cdKaisya, string cdTenpo, string cdRtt, string NoChip, string cdCstmr, string cdOpa, string stringType)
        {
            this.Model = this.UserInfo;

            try
            {
                this.Context.Start();
                L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

                int rtt, cstmr, chip;
                int.TryParse(cdRtt, out rtt);
                int.TryParse(NoChip, out chip);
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
            }
            return View(this.Model);
        }

    }



}

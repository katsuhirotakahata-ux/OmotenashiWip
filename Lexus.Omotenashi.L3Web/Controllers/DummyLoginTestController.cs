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
        private readonly string FUNC_ID = "DummyLoginTest";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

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


        /// <summary>
        /// 呈茶指示登録
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult TeicyaSijiService()
        {

            this.Model = this.UserInfo;

            this.Context.Start();


            L0ServiceContext a = new L0ServiceContext("AC9L30320", this.Context);

            try
            {

                Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[] sevInfo = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[3];

                for (int i = 0; i < sevInfo.Count<Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo>(); i++)
                {
                    var sev = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo();
                    sev.rttCd = (20 + i);
                    sev.chipNo = 20 + i;
                    sev.instructKbn = "1";
                    sevInfo[i] = sev;
                }

                //Lexus.Omotenashi.L0Biz.Service.L0ServiceContext _L0ServiceContext = new Lexus.Omotenashi.L0Biz.Service.L0ServiceContext("AC9L30320", this.Context);

                var ret = a.TeicyaSijiService.Set("01", "001", sevInfo);



                this.Context.Success();
                return Json(ret, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                return Json("", JsonRequestBehavior.AllowGet);
            }

            
            //Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[] sevInfo = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo[3];
            
            //for (int i = 0; i < sevInfo.Count<Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo>(); i++)
            //{
            //    var sev = new Lexus.Omotenashi.L0Biz.Service.ServingInstructInfo();
            //    sev.rttCd = (20 + i);
            //    sev.chipNo = 20 + i;
            //    sev.instructKbn = "1";
            //    sevInfo[i] = sev;
            //}

            

            ////_serviceContext.SetUserIdFunc(new Func<string>(() =>
            ////{
            ////    return "TEST_FUNC_ID";
            ////}));


            //this.Context.Start();

            //Lexus.Omotenashi.L0Biz.Service.L0ServiceContext _L0ServiceContext = new Lexus.Omotenashi.L0Biz.Service.L0ServiceContext("AC9L30320", this.Context);

            //var ret = _L0ServiceContext.TeicyaSijiService.Set("01", "001", sevInfo);

            //this.Context.Success();
            //return Json(ret, JsonRequestBehavior.AllowGet);
        }



                /// <summary>
        /// コピーチップ作成API
        /// </summary>
        public ActionResult SetVisitorChipCopy(string cdKaisya, string cdTenpo, string cdRtt, string NoChip, string cdCstmr, string cdOpa)
        {
            this.Model = this.UserInfo;

            _serviceContext.Start();


            L0ServiceContext a = new L0ServiceContext(FUNC_ID, this.Context);

            try
            {

                int rtt, cstmr, chip;
                int.TryParse(cdRtt, out rtt);
                int.TryParse(NoChip, out chip);
                int.TryParse(cdCstmr, out cstmr);

                // コピーチップ作成
                a.VisitorChipService.SetCopyChip(cdKaisya, cdTenpo, rtt, cstmr, chip, cdOpa);

                _serviceContext.Success();
            }
            catch (Exception ex) 
            {
                _serviceContext.Abort();
            }

            return View(this.Model);
        }

    }



}

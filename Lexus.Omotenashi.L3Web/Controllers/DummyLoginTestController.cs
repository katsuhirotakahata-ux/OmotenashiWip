using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class DummyLoginTestController : BaseController<UserInfo>
    {

        //private Lexus.Omotenashi.L3Biz.Service.L3ServiceContext _serviceContext = new L3Biz.Service.L3ServiceContext("AC9L30320");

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

    }


}

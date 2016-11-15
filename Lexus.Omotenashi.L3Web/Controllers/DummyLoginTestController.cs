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
        /// コピーチップ作成API
        /// </summary>
        public ActionResult SetVisitorChipCopy(string cdKaisya, string cdTenpo, string cdRtt, string NoChip, string cdCstmr, string cdOpa)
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

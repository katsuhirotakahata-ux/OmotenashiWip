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

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30328Controller : BaseController<SC9L30328Model>
    {
        private const string FUNC_ID = "SC9L30328";

        public SC9L30328Controller()
            : base(new SC9L30328Model())
        {
        }

        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen
            };
            return cmnkey;
        }

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <param name="seiriNo">登録No整理番号</param>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            CommonKey ck = new CommonKey();
            ck.KaisyaCd = cdKaisya;
            ck.TenpoCd = cdTenpo;

            Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            return View(Model);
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
            var ret = Context.SC9L30302.GetAreaData(ck, areaCd);
            var l0context = new L0ServiceContext(FUNC_ID, Context);
            var available = l0context.TenpoAreaService.GetAreaCapacity(ck.KaisyaCd, ck.TenpoCd, new[] { areaCd });
            if (available.Result == ReturnCode.SUCCESS)
            {
                var seat = Array.Find(available.FreeAreaData, (s) => s.Cd == ret.areaCd.Trim());
                if (seat != null)
                {
                    ret.count = seat.EmptyTable;
                }
            }
            var tableInfo = l0context.TenpoAreaService.GetTableCapacity(ck.KaisyaCd, ck.TenpoCd, new[] { areaCd });
            if (tableInfo.Result == ReturnCode.SUCCESS)
            {
                var seat = Array.Find(tableInfo.AreaData, a => a.Cd == ret.areaCd.Trim());
                if (seat != null)
                {
                    foreach (var ti in seat.TableData)
                    {
                        ret.tableSeatInfo[ti.Steat.ToString()] = ti.EmptyTable;
                    }
                }
            }
            return Json(ret);
        }
    }

}

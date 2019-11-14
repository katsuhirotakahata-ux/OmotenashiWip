using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Reflection;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09813Controller : BaseController<SC9L09813Model>
    {
        private const string FUNC_ID = "SC9L09813";

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09813Controller()
            : base(new SC9L09813Model())
        {
        }
        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "9998";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
        }

        #endregion

        /// <summary>
        /// Index
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            // 共通パラメータ
            CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            Log.Trace(cp.TraceStart());

            Model.cdKaisya = cp.cdKaisya;
            Model.cdTenpo = cp.cdTenpo;

            Log.Trace(cp.TraceEnd());
            return View(Model);
        }

        /// <summary>
        /// Load
        /// </summary>
        [HttpPost]
        public ActionResult Load()
        {
            ActionResult ret;
            // 共通パラメータ
            CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            Log.Trace(cp.TraceStart());

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);
                Model.Areas = l0ServiceContext.SC9L09813.GetAreas(cp.cdKaisya, cp.cdTenpo);

                if (100 < Model.Areas.Count)
                {
                    throw new Exception("店内エリアマスタが 100 件より多いため処理を継続出来ません。");
                }
                else
                {
                    Model.LastUpdate = l0ServiceContext.SC9L09813.GetAreaLastUpdated(cp.cdKaisya, cp.cdTenpo);
                    Model.Floors = l0ServiceContext.SC9L09813.GetFloors(cp.cdKaisya, cp.cdTenpo);
                    Model.ResultCode = ResultCode.Success;
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                Model.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(Model), "application/json");
            
            Log.Trace(cp.TraceEnd());
            return ret;
        }

        /// <summary>
        /// Commit
        /// </summary>
        /// <param name="areas"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Commit(string lastUpdate, List<SC9L09813ModelArea> areas)
        {
            ActionResult ret;
            // 共通パラメータ
            CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            Log.Trace(cp.TraceStart());

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                bool isExclusive = l0ServiceContext.SC9L09813.IsExclusiveAreas(cp.cdKaisya, cp.cdTenpo, lastUpdate);
                if (isExclusive == false)
                {
                    Model.ResultCode = ResultCode.ExclusiveError;
                }
                else
                {
                    l0ServiceContext.SC9L09813.SetAreas(cp.cdKaisya, cp.cdTenpo, areas);
                    Model.ResultCode = ResultCode.Success;
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                Model.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(Model), "application/json");

            Log.Trace(cp.TraceEnd());
            return ret;
        }
    }
}

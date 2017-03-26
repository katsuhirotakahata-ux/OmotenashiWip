using System;
using System.Web.Mvc;
using System.Reflection;
using Lexus.Omotenashi.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30332Controller : BaseController<SC9L30332Model>
    {
        
        private const string FUNC_ID = "SC9L30332";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Controller()
            : base(new SC9L30332Model())
        {
        }
        #endregion

        #region ローカル変数
        private CommonParameter param = null;
        private void SetCommonParam(string func)
        {
            param = new CommonParameter(func, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
        }

        #endregion
        /// <summary>
        /// 初期描画
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            // 初期パラメータ取得
            this.Model = this.Context.SC9L30332.GetInitParameter(this.param);

            // タブ情報設定
            ViewBag.SC9L30336Model = Model.Tab;

            param.TraceEnd();
            return View(this.Model);
        }

        /// <summary>
        /// エリア情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetFloorInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            param.TraceEnd();
            return null;
        }

        /// <summary>
        /// SC情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetScInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            param.TraceEnd();
            return null;
        }

        /// <summary>
        /// フロア移動
        /// </summary>
        [HttpPost]
        public ActionResult SetMoveVisitor(decimal rttId, decimal chipNo, 
                                           string destFloor, string destArea ,
                                           string orgFloor, string orgArea)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            param.TraceEnd();
            return null;
        }

        /// <summary>
        /// 退店処理
        /// </summary>
        [HttpPost]
        public ActionResult SetTaitenVisitor(decimal rttId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            param.TraceEnd();
            return null;
        }

        /// <summary>
        /// スタッフ紐づけ
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult BindStaff(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            // SC紐づけ
            int ret = SetScBind(rttId, scId, true);

            param.TraceEnd();
            return Json(ret);
        }

        /// <summary>
        /// スタッフ紐づけ解除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UnbindStaff(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            param.TraceStart();

            // SC紐づけ
            int ret = SetScBind(rttId, scId, false);

            param.TraceEnd();
            return Json(ret);
        }

        /// <summary>
        /// SC紐づけ処理
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <param name="Set"></param>
        /// <returns></returns>
        private int SetScBind(string rttId, string scId, bool SetSc) 
        {
            int ret = -ReturnCode.ERR_MODULE;
            try
            {
                var rttCd = Decimal.Parse(rttId);
                ret = Context.SC9L30332.SetStaffBindInfo(this.param, rttCd, scId, SetSc);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return ret;

        }

    }
}

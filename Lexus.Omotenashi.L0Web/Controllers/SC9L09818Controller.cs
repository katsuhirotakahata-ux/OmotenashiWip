using System;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09818Controller : BaseController<SC9L09818Model>
    {
        private const string FUNC_ID = "SC9L09818";

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09818Controller()
            : base(new SC9L09818Model())
        {
        }
        #endregion


        #region 定数

        /// <summary>
        /// 正常終了
        /// </summary>
        private const int SUCCESS = 0;

        /// <summary>
        /// システムエラー
        /// </summary>
        private const int SYSTEMERROR = 9999;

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

            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 表示項目を取得する
                Model.MokutekiDate = this.Context.SC9L09818.GetMokutekiMasterDisp(cp.cdKaisya, cp.cdTenpo);

                Model.inputErr = Message[Msg.MSG09818001];
                Model.maxData = Message[Msg.MSG09818002];
                Model.empty = Message[Msg.MSG09818003];
                Model.err = Message[Msg.MSG09818004];
                // エラーメッセージを表示
                SetErrMsg();

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

                //画面に渡す
                return View(Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="mokutekiList">登録データ</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegistMasterTable(List<SC9L09818ModelMokuteki> mokutekiList)
        {
            // 共通パラメータ
            CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            Log.Trace(cp.TraceStart());
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09818.SetMokuteki(cp.cdKaisya, cp.cdTenpo, mokutekiList);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Trace(cp.TraceEnd());
            return Json(new { ResultCode = result });
        }



        #region 共通メッセージ取得

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG09818001];    // 入力エラー：未入力
            ViewBag.errMsg2 = Message[Msg.MSG09818002];    // 入力エラー：登録限界
            ViewBag.errMsg3 = Message[Msg.MSG09818003];    // 登録エラー：空白
            ViewBag.errMsg4 = Message[Msg.MSG09818004];    // 登録エラー：登録失敗

        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09803Controller : BaseController<SC9L09803Model>
    {
        #region 定数

        /// <summary>
        /// 正常終了
        /// </summary>
        public const int SUCCESS = 0;

        /// <summary>
        /// XMLエラー
        /// </summary>
        public const int ERR_XML = -1;

        /// <summary>
        /// 項目必須エラー 
        /// </summary>
        public const int ERR_ARG = 1000;

        /// <summary>
        /// 設定値未設定エラー
        /// </summary>
        public const int ERR_SETTING = 1001;

        /// <summary>
        /// 項目型エラー 
        /// </summary>
        public const int ERR_TYPE = 2000;

        /// <summary>
        /// 項目サイズエラー
        /// </summary>
        public const int ERR_SIZE = 3000;

        /// <summary>
        /// 値チェックエラー
        /// </summary>
        public const int ERR_VALUE = 4000;

        /// <summary>
        /// モジュール固有エラー
        /// </summary>
        public const int ERR_MODULE = 5000;

        /// <summary>
        /// データ存在エラー 
        /// </summary>
        public const int ERR_NOT_EXISTS = 1100;

        /// <summary>
        /// データ更新エラー
        /// </summary>
        public const int ERR_DB_UPDATE = 9000;

        /// <summary>
        /// データ重複エラー
        /// </summary>
        public const int ERR_DB_DUPLICATE = 9100;

        /// <summary>
        /// シーケンスチェックエラー
        /// </summary>
        public const int ERR_SEQUENCE = 9300;

        #endregion

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L09803";
        #endregion
        
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09803Controller()
            : base(new SC9L09803Model())
        {
        }
        #endregion

        //
        // GET: /SC9L09803/

        public ActionResult Index()
        {

            CommonParameter cp = new CommonParameter(FUNC_ID, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));


            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 表示項目を取得する
                this.Model.ActionData = this.Context.SC9L09803Service.GetActionMaserDisp(cp);

                // エラーメッセージを表示
                SetErrMsg();

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

                return View(this.Model);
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
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public JsonResult RegistMasterTable(string aData, string aDelData)
        {

            CommonParameter cp = new CommonParameter(FUNC_ID, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            int result = SUCCESS;

            try
            {
                // トランザクション開始
                this.Context.Start();

                // 削除された行動を行っているスタッフの行動を全て「出勤」に変更
                result = this.Context.SC9L09803Service.CancelScStaffAction(cp, aDelData);

                // スタッフ行動マスタを登録
                result = this.Context.SC9L09803Service.RegistActionMaster(cp, aData);

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // 統合管理画面 - 再描画指示通知
                l0Context.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo, "4180");

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                result = ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                result = ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                result = ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(result);
        }



        /// <summary>
        /// 活動名称チェック
        /// </summary>
        /// <param name="data">スタッフ行動</param>
        /// <returns></returns>
        public ActionResult CheckInputAction(string data)
        {

            CommonParameter cmnKey = new CommonParameter(FUNC_ID, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            int result = ERR_VALUE;

            try
            {
                //スタッフ行動名称のチェック
                result = this.Context.SC9L09803Service.CheckinputActionName(data);
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(result);
        }


        #region 共通メッセージ取得

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG09803001];    // 登録エラー
            ViewBag.errMsg2 = Message[Msg.MSG09803002];    // 入力エラー：登録限界
            ViewBag.errMsg3 = Message[Msg.MSG09803003];    // 入力エラー：行動名重複
            ViewBag.errMsg4 = Message[Msg.MSG09803004];    // 入力エラー：入力エラー

        }
        #endregion
    }
}

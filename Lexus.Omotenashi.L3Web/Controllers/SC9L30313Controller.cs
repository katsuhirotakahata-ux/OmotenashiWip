using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30313Controller : BaseController<SC9L30313Model>
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30313";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30313Controller()
            : base(new SC9L30313Model())
        {
        }
        #endregion

        //
        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey()
        {
            var ck = new CommonKey();
            ck.KaisyaCd = UserInfo.CdKaisya;
            ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
            return ck;
        }
        #region ActionResult

        /// <summary>
        /// Index()
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string CdKaisya, string CdTenpo)
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId));

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');

            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = CdKaisya,
                TenpoCd = CdTenpo
            };

            try
            {
                // 表示項目を取得する
                Model.DrinkData = this.Context.SC9L30313.GetTeicyaMasterDisp(cmnKey);

                // エラーメッセージを表示
                SetErrMsg();
            }
            catch (Exception ex) 
            {
                // エラーコードを登録
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId));
            return View(Model);
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public JsonResult RegistMasterTable(string cdKaisya, string cdTenpo, string aData)
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, cdKaisya, cdTenpo, aData));
            int result = ReturnCode.SUCCESS;

            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = cdKaisya,
                TenpoCd = cdTenpo
            };

            try
            {
                // トランザクション開始
                this.Context.Start();

                // ドリンクマスタを登録
                result = this.Context.SC9L30313.RegistDrinkMaster(cmnKey, aData);

                // コミット
                this.Context.Success();
            }
            catch (Exception ex)
            {
                result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, cdKaisya, cdTenpo, aData));
            return Json(result);
        }

        #endregion

        #region 共通メッセージ取得

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG30313001];    // 登録エラー
            ViewBag.errMsg2 = Message[Msg.MSG30313002];    // 入力エラー：登録限界
            ViewBag.errMsg3 = Message[Msg.MSG30313003];    // 入力エラー：ドリンク名重複
        }
        #endregion

    }
}
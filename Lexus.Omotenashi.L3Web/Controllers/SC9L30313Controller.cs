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
using Lexus.Omotenashi.L0Biz.Service;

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
        public ActionResult Index()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId));

            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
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
        public JsonResult RegistMasterTable(string aData)
        {



            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };

            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, cmnKey.KaisyaCd, cmnKey.TenpoCd, aData));
            int result = ReturnCode.SUCCESS;

            try
            {
                // トランザクション開始
                this.Context.Start();

                // ドリンクマスタを登録
                result = this.Context.SC9L30313.RegistDrinkMaster(cmnKey, aData);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                result = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                result = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, cmnKey.KaisyaCd, cmnKey.TenpoCd, aData));
            return Json(result);
        }


        /// <summary>
        /// ドリンク名称チェック
        /// </summary>
        /// <param name="pcData">飲物</param>
        /// <param name="watchData">短縮名</param>
        /// <returns></returns>
        public ActionResult CheckInputDrink(string pcData, string watchData)
        {

            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };

            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, cmnKey.KaisyaCd, cmnKey.TenpoCd, pcData + watchData));
            int result = ReturnCode.ERR_VALUE;

            try
            {
                //ドリンク名称のチェック
                result = this.Context.SC9L30313.CheckinputDrinkName(pcData, watchData);
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, cmnKey.KaisyaCd, cmnKey.TenpoCd, pcData + " " + watchData));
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
            ViewBag.errMsg4 = Message[Msg.MSG30313004];    // 入力エラー：入力エラー

        }
        #endregion

    }
}
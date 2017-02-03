using System;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30406Controller : BaseController<SC9L30406Model>
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30406";

        /// <summary>
        /// 回送指示登録APIの回送指示区分：回送指示
        /// </summary>
        private const string KAISO_SIJI = "0";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30406Controller()
            : base(new SC9L30406Model())
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 共通キークラスの生成
        /// </summary>
        /// <returns></returns>
        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };
            return cmnkey;
        }

        //
        // GET: /SC9L30406/

        #region 画面描画
        /// <summary>
        /// 動作選択表示
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="prevPArea"></param>
        /// <param name="nextPArea"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Index(decimal vclCd, string prevPArea, string nextPArea)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(ck.StopWatchStart(System.Reflection.MethodBase.GetCurrentMethod().Name)
                                      , string.Format("vclCd:{0}, prevPArea:{1}, prevPArea:{2}", vclCd, prevPArea, nextPArea));

            try
            {
                // 初期描画データ取得
                Model = this.Context.SC9L30406.GetViewInfo(ck, vclCd, prevPArea, nextPArea);

                // エラーメッセージを表示
                SetErrMsg();
            }
            catch (ArgumentException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (ApplicationException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(ck.StopWatchEnd());
            return View(Model);
        }
        #endregion

        #region 車両移動登録
        /// <summary>
        /// 車両移動登録
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="nextPareaCd">移動先駐車エリアコード</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegisterMovingParea(decimal vclCd, string nextPareaCd)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(ck.StopWatchStart(System.Reflection.MethodBase.GetCurrentMethod().Name)
                                      , string.Format("vclCd:{0}, nextPareaCd:{1}", vclCd, nextPareaCd));

            var ret = 0;
            try
            {
                // TODO: 駐車場エリア登録API未実装
                // トランザクション処理の開始
                Context.Start();

                var pAreaInfo = new ParkingAreaInfo
                {
                    VclCd = vclCd,
                    NextParkingArea = nextPareaCd
                };

                // 駐車場エリア登録APIの実行
                ret = Context.SC9L30406.RegisterPArea(ck, pAreaInfo);

                // トランザクション処理の完了
                Context.Success();
            }
            catch (ArgumentException ex)
            {
                Context.Abort();
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (ApplicationException ex)
            {
                Context.Abort();
                ret = ReturnCode.ERR_DB_UPDATE_L306T;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                Context.Abort();
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(ck.StopWatchEnd());
            return Json(ret);
        }
        #endregion

        #region 回送指示登録
        /// <summary>
        /// 回送指示登録
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="prevPareaCd">移動元駐車エリアコード</param>
        /// <param name="nextPareaCd">移動先駐車エリアコード</param>
        /// <returns>処理結果</returns>
        [HttpPost]
        public ActionResult RegisterKaisoSiji(decimal vclCd, decimal rttCd, string prevPareaCd, string nextPareaCd)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(ck.StopWatchStart(System.Reflection.MethodBase.GetCurrentMethod().Name)
                                      , string.Format("vclCd:{0}, prevPareaCd:{1}, nextPareaCd:{2}", vclCd, prevPareaCd, nextPareaCd));

            var ret = 0;
            try
            {
                // トランザクション処理の開始
                Context.Start();

                var siji = new KaisoSijiInfo
                {
                    vclId = vclCd,
                    rttId = rttCd,
                    operationKb = KAISO_SIJI,
                    prevParkingArea = prevPareaCd,
                    nextParkingArea = nextPareaCd
                };
                // 回送指示登録APIの実行
                ret = Context.SC9L30406.RegisterKaisoSiji(ck, siji);

                // 回送指示通知送信
                Context.L3PushNotify.SendNotifyKaisoOrder(FUNC_ID, ck, vclCd);
                
                // トランザクション処理の完了
                Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE_L306T;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                Context.Abort();
            }

            Log.Trace(ck.StopWatchEnd());
            return Json(ret);
        }
        #endregion

        #region 共通メッセージ取得

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG30406001];    // 車両移動失敗
            ViewBag.errMsg2 = Message[Msg.MSG30406002];    // 回送指示失敗
        }
        #endregion

        #endregion
    }
}

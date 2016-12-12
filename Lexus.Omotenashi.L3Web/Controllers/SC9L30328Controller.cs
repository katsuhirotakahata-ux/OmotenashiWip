using System;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30328Controller : BaseController<SC9L30328Model>
    {
        #region 定数
        /// <summary>
        /// 
        /// </summary>
        private const string FUNC_ID = "SC9L30328";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30328Controller()
            : base(new SC9L30328Model())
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

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>View</returns>
        [HttpGet]
        public ActionResult Index(string tareaCd)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // 会社コード、店舗コード取得
            ViewBag.CdKaisya = ck.KaisyaCd;
            ViewBag.CdTenpo = ck.TenpoCd;

            // エラーメッセージ
            ViewBag.ErrMsg = Message[Msg.MSG30328001];

            SC9L30328Model model = new SC9L30328Model();
            try
            {
                model = this.Context.SC9L30328.GetUsingAreaInfo(ck.KaisyaCd, ck.TenpoCd, tareaCd);
            }
            catch (ArgumentException ex)
            {
                model.Result = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return View(model);
        }

        /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="tareaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        [HttpPost]
        public ActionResult UpdateMansekiFlag(string tareaCd, string mansekiKb)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            int ret = ReturnCode.SUCCESS;
            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                // 店内エリアマスタの満席フラグの更新
                ret = this.Context.SC9L30328.UpdateKbManseki(ck.KaisyaCd, ck.TenpoCd, tareaCd, mansekiKb);

                // コミット
                this.Context.Success();

                // 満席登録/取消通知
                this.Context.L3PushNotify.SendNotifyTenpoAreaFull(FUNC_ID, ck, tareaCd);
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret);
        }
        #endregion
    }
}

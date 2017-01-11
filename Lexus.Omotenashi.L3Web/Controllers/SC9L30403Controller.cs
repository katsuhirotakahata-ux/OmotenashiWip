using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30403Controller : BaseController<SC9L30403Model>
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30403";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30403Controller()
            : base(new SC9L30403Model())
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
        // GET: /SC9L30403/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        [HttpGet]
        public ActionResult Index()
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            // エラーメッセージ
            ViewBag.ErrMsg = Message[Msg.MSG30403001];

            try
            {
                Model = Context.SC9L30403.GetPareaInfo(ck);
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

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return View(Model);
        }

        /// <summary>
        /// 駐車不可台数の更新
        /// </summary>
        /// <param name="aData">更新する駐車エリアマスタのリスト</param>
        /// <returns>更新結果</returns>
        [HttpPost]
        public ActionResult RegisterMasterTable(L30403_PareaM[] aData)
        {
            CommonKey ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            var ret = ReturnCode.SUCCESS;

            try
            {
                // トランザクション処理の開始
                Context.Start();

                // 更新処理
                Context.SC9L30403.UpdatePareaM(ck, aData);

                // コミット
                Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE_L306M;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                // ロールバック
                Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret);
        }

        #endregion
    }
}

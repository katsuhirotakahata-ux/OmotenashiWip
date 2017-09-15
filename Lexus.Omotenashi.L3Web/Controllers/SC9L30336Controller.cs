using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30336Controller : BaseController<SC9L30336Model>
    {
        private const string FUNC_ID = "SC9L30336";

        CommonParameter _cp = null;
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30336Controller()
            : base(new SC9L30336Model())
        {
        }
        #endregion

        /// <summary>
        /// タブバーView取得
        /// </summary>
        /// <param name="selectTab">選択中タブID</param>
        /// <returns></returns>
        [HttpPost]
        public Task<PartialViewResult> GetTab(string selectTab)
        {
            return Task.Run(() =>
            {
                var model = Context.SC9L30336.GetTabMaster(CommonParam);
                // 選択中タブ設定
                foreach (var t in model.Tabs)
                {
                    //if (Request.UrlReferrer.ToString().Contains(t.Address))
                    if (t.Id == selectTab)
                    {
                        t.IsActive = true;
                        break;
                    }
                }

                return PartialView("Tab", model);
            });
        }

        #region メモ削除

        /// <summary>
        /// メモ削除
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteMemo(decimal rttId, decimal cstmrId, decimal vclId)
        {
            if (Request.IsAjaxRequest())
            {
                Log.Trace(CommonParam.TraceStart());

                // メモ削除API呼び出し
                var l0context = new L0ServiceContext(FUNC_ID, Context);
                l0context.MemoService.Remove(CommonParam.cdKaisya, CommonParam.cdTenpo, vclId, cstmrId);

                Context.L3PushNotify.SendNotifyMemoModified(FUNC_ID, CommonParam, rttId);

                // ReservationBoard_Push
                l0context.SendNotifyUpdateReservationInfo.Update(CommonParam.cdKaisya, CommonParam.cdTenpo);

                return Json(0);
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        #endregion
    }
}

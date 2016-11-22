using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 非通知追加確認画面 コントローラ
    /// </summary>
    public class SC9L20124Controller : BaseController<SC9L20124Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20124Controller()
            : base(new SC9L20124Model())
        {

        }
		 
	    #endregion

        #region プロパティ

        /// <summary>
        /// 重複チェックエラー
        /// </summary>
        private int overlapNonNotificationInfo = -2;

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20124";

        /// <summary>
        /// 日時フォーマット
        /// </summary>
        private const string FMT_DT = "yyyy/MM/dd HH:mm:ss";

        #endregion

        #region 公開関数

        /// <summary>
        /// 非通知追加確認画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                // パラメータ受信
                decimal notifyVisitId = decimal.Parse(Request["NotifyVisitId"]);

                string param = string.Format("(param:NotifyVisitId=[{0}])", notifyVisitId);
                Log.Info(" 非通知追加確認画面表示 開始" + param);

                // 表示用データ取得
                this.Model = this.Context.SC9L20124Service.GetViewModel(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId);

                Log.Info(" 非通知追加確認画面表示 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 非通知車両情報の登録処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Resister(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType, string nonNotifyMemo, decimal rttCd, string cameraCode, decimal CstmrCd)
        {
            string ret = "0";
            try
            {
                // Ajax以外の場合、何もしない
                if (!Request.IsAjaxRequest())
                {
                    Log.Info(" 非通知車両情報の削除処理 開始");
                    return new EmptyResult();
                }

                string logParam = string.Format("param:regNoRikusi=[{0}], regNoSyasyu=[{1}], regNoGyotai=[{2}], regNoSeiri=[{3}], nonNotifyType=[{4}], nonNotifyMemo=[{5}], rttCd=[{6}], cameraCode=[{7}]"
                                               , regNoRikusi, regNoSyasyu, regNoGyotai, regNoSeiri, nonNotifyType, nonNotifyMemo, rttCd, cameraCode);

                Log.Info(" 非通知車両情報の登録処理 開始" + logParam);

                // 非通知車両情報を登録
                int result = this.Context.SC9L20124Service.CreateNonNotificationInfo(regNoRikusi, regNoSyasyu, regNoGyotai,  regNoSeiri,  nonNotifyType,  nonNotifyMemo,  rttCd
                                            , UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.KjSyainMei);
                //重複チェックで登録済みだった場合
                if (result == overlapNonNotificationInfo)
                {
                    ret = "非通知登録済みの車両です。";
                    Log.Error(" 非通知車両情報 重複チェックエラー");
                    return Content(ret);
                }

                //「AC9L30323_お客様チップ」APIを呼び出す
                L0ServiceContext l0ServiceContent = new L0ServiceContext("SC9L20124");
                l0ServiceContent.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "1", rttCd, CstmrCd);

                // Push通知
                this.Context.SC9L20124Service.SendPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraCode.TrimEnd());

                Log.Info(" 非通知車両情報の登録処理 終了");
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                ret = "非通知車両情報登録処理に失敗しました。再度操作して下さい。";
            }
            return Content(ret);
        }


        #endregion
    }
}

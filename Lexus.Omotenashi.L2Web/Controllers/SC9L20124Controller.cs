using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;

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
            var watch = Stopwatch.StartNew();
            try
            {
                // パラメータ受信
                decimal notifyVisitId = decimal.Parse(Request["NotifyVisitId"]);

                string param = string.Format("(param:NotifyVisitId=[{0}])", notifyVisitId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 表示用データ取得
                this.Model = this.Context.SC9L20124Service.GetViewModel(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId);

                // なせかIndex関数でメッセージの取得処理をやっておかないとメッセージが表示できない。。。
                string msg = Message[Msg.MSG20124001];
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return View(this.Model);
        }

        /// <summary>
        /// 非通知車両情報の登録処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Resister(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType, string nonNotifyMemo, decimal rttCd, string cameraCode, decimal CstmrCd)
        {
            string ret = "0";
            var watch = Stopwatch.StartNew();
            try
            {
                // Ajax以外の場合、何もしない
                if (!Request.IsAjaxRequest())
                {
                    Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                    return new EmptyResult();
                }

                string param = string.Format("param:regNoRikusi=[{0}], regNoSyasyu=[{1}], regNoGyotai=[{2}], regNoSeiri=[{3}], nonNotifyType=[{4}], nonNotifyMemo=[{5}], rttCd=[{6}], cameraCode=[{7}]"
                                               , regNoRikusi, regNoSyasyu, regNoGyotai, regNoSeiri, nonNotifyType, nonNotifyMemo, rttCd, cameraCode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));


                L0ServiceContext l0ServiceContent = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 非通知対象の来店チップに紐づく顔写真の解除処理
                // この処理は不要になった為戻す。ただし、今後必要になる可能性もあるためコメントアウトにしておく。
                //l0ServiceContent.FaceAuthenticationService.AllUnLinkFacePicFromVisitChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd);

                // 受付情報のクリア処理
                l0ServiceContent.ReceptionService.VisitChipDelOrHttClearReceptionInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd);

                // 無料洗車予約の解除処理
                l0ServiceContent.ReceptionService.CarWashReservationCancel(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);

                // 非通知車両情報を登録
                int result = this.Context.SC9L20124Service.CreateNonNotificationInfo(regNoRikusi, regNoSyasyu, regNoGyotai,  regNoSeiri,  nonNotifyType,  nonNotifyMemo,  rttCd
                                            , UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.KjSyainMei);

                //重複チェックで登録済みだった場合
                if (result == overlapNonNotificationInfo)
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();
                    
                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                    
                    ret = Message[Msg.MSG20124001];
                    return Content(ret);
                }

                var rnt = 0;
                try
                {
                    //「AC9L30323_お客様チップ」APIを呼び出す
                    rnt = l0ServiceContent.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "1", rttCd, CstmrCd);
                }
                catch (Exception e)
                {
                    Log.Info(string.Format("{0} VisitorChipService.SetVisitorChip Error", MethodBase.GetCurrentMethod().Name));
                    Log.Error(e.Message);
                    Log.Error(e.StackTrace);
                }

                // トランザクション終了[コミット]
                this.Context.Success();

                if (rnt == 0)
                {
                    //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                    l0ServiceContent.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd, false);
                }

                // Push通知
                this.Context.SC9L20124Service.SendPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraCode.TrimEnd(), rttCd);
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);

                ret = Message[Msg.MSG20124002];
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Content(ret);
        }

        #endregion
    }
}

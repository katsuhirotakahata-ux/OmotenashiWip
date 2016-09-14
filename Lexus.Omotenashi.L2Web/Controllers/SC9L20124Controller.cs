using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.L2DbAccess.Entity;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20124Controller : BaseController<SC9L20124ViewModel>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20124Controller()
            : base(new SC9L20124ViewModel())
        {

        }
		 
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
        public ActionResult SC9L20124()
        {
            try
            {
                // パラメータ受信
                decimal notifyVisitId = decimal.Parse(Request["NotifyVisitId"]);

                string param = string.Format("(param:NotifyVisitId=[{0}])", notifyVisitId);
                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "][" + FUNC_ID + "] 非通知追加確認画面表示 開始" + param);

                // 表示用データ取得
                this.Model.RttCd = notifyVisitId;
                this.Model.NotifyVisitInfo = this.Context.SC9L20124Service.GetNotifyVisitInfo(notifyVisitId);
                this.Model.NonNotificationTypeList = this.Context.SC9L20124Service.GetNonNotificationTypeInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "][" + FUNC_ID + "] 非通知追加確認画面表示 終了");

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
        public ActionResult Resister(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType, string nonNotifyMemo, decimal rttCd) 
        { 
            try
            {
                DateTime nowDate = DateTime.Now;

                TVWL208TEntity entity = new TVWL208TEntity() {
                    CdKaisya = UserInfo.CdKaisya,
                    CdTenpo = UserInfo.CdSyozoTen,
                    KjRikusim = regNoRikusi,
                    KbNosyasyu = regNoSyasyu,
                    CdNogyotai = regNoGyotai,
                    NoNoseiri = regNoSeiri,
                    CdHtsyubetu = nonNotifyType,
                    MjHtmemo = nonNotifyMemo,
                    DtHttr = nowDate,
                    KjHttrmei = UserInfo.KjSyainMei,
                    DtSakusei = nowDate,
                    DtKosin = nowDate,
                    CdSksisya = UserInfo.CdSyain,
                    CdKsnsya = UserInfo.CdSyain,
                    CdSksikino = FUNC_ID,
                    CdKsnkino = FUNC_ID
                };

                // 非通知車両情報を登録
                this.Context.SC9L20124Service.CreateNonNotificationInfo(entity, rttCd);

                // Push通知
                this.Context.SC9L20124Service.SendPush();

                return new EmptyResult();
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }


        #endregion
    }
}

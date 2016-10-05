using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20124_非通知追加確認サービス
    /// </summary>
    public class SC9L20124Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20124Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20124Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 画面表示用ViewModelを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>ViewModel</returns>
        public SC9L20124Model GetViewModel(string kaisyaCd, string tenpoCd, decimal notifyVisitId) 
        {
            SC9L20124Model model = new SC9L20124Model();

            // 来店通知情報を取得
            TVWL201TDTO dto = GetNotifyVisitInfo(notifyVisitId);
            model.KjRikusim = dto.KjRikusim;
            model.KbNosyasyu = dto.KbNosyasyu;
            model.CdNogyotai = dto.CdNogyotai;
            model.NoNoseiri = dto.NoNoseiri;

            // 非通知種別を取得
            model.NonNotificationTypeList = GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            return model;
        }

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType
                                    , string nonNotifyMemo, decimal rttCd, string kaisyaCd, string tenpoCd, string syainCd, string syainNm
                                    , string appId)
        {
            
            DateTime nowDate = DateTime.Now;

            TVWL208TDTO dto = new TVWL208TDTO() {
                CdKaisya = kaisyaCd,
                CdTenpo = tenpoCd,
                KjRikusim = regNoRikusi,
                KbNosyasyu = regNoSyasyu,
                CdNogyotai = regNoGyotai,
                NoNoseiri = regNoSeiri,
                CdHtsyubetu = nonNotifyType,
                MjHtmemo = nonNotifyMemo,
                DtHttr = nowDate,
                KjHttrmei = syainNm,
                DtSakusei = nowDate,
                DtKosin = nowDate,
                CdSksisya = syainCd,
                CdKsnsya = syainCd,
                CdSksikino = appId,
                CdKsnkino = appId
            };

            // 非通知車両IDを取得
            dto.CdHtsyaryo = this.DbContext.SC9L20124Repository.GetHtsyaryoCd();

            // 非通知車両情報の登録
            return this.DbContext.SC9L20124Repository.CreateNonNotificationInfo(dto, rttCd);
        }

        /// <summary>
        /// Push通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public void SendPush(string kaisyaCd, string tenpoCd)
        {
            L0ServiceContext l0ServiceContent = new L0ServiceContext("SC9L20124");

            // SC9L20115 管理ﾓﾆﾀｰへPush通知
            Dictionary<string, string> pushParams = new Dictionary<string, string>();
            pushParams.Add("GateCameraCode", "ALL");
            pushParams.Add("UpdateType", "01");

            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2010", pushParams);
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知DTO</returns>
        private TVWL201TDTO GetNotifyVisitInfo(decimal notifyVisitId)
        {
            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20124Repository.GetNotifyVisitInfo(notifyVisitId);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            TVWL201TDTO dto = new TVWL201TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        private Dictionary<string, string> GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.SC9L20124Repository.GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<TVWL202MDTO> list = new List<TVWL202MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            Dictionary<string, string> retList = new Dictionary<string, string>();
            foreach (var item in list)
            {
                retList.Add(item.CdHtsyubetu, item.MjHtnm);
            }

            return retList;
        }

        #endregion
    }
}

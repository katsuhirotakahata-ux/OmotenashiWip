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

        #region プロパティ

        /// <summary>
        /// 重複チェックエラー
        /// </summary>
        private int overlapNonNotificationInfo = -2;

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
            DataTable dt = this.DbContext.SC9L20124Repository.GetNotifyVisitInfo(notifyVisitId);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            // 来店通知情報を取得
            CommonUtil.SetDTOValueFromDataTable(model, dt);

            // 非通知種別を取得
            model.NonNotificationTypeList = GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            return model;
        }

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="regNoRikusi">登録No陸支名称</param>
        /// <param name="regNoSyasyu">登録No車種コード</param>
        /// <param name="regNoGyotai">登録No業態コード</param>
        /// <param name="regNoSeiri">登録No整理番号</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="nonNotifyMemo">非通知メモ</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainNm">社員名</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType
                                    , string nonNotifyMemo, decimal rttCd, string kaisyaCd, string tenpoCd, string syainNm)
        {
            
            DateTime nowDate = DateTime.Now;

            TVWL228TDTO dto = new TVWL228TDTO() {
                CdKaisya = kaisyaCd,
                CdTenpo = tenpoCd,
                KjRikusim = regNoRikusi,
                KbNosyasyu = regNoSyasyu,
                CdNogyotai = regNoGyotai,
                NoNoseiri = regNoSeiri,
                CdHtsyubetu = nonNotifyType,
                MjHtmemo = nonNotifyMemo,
                DtHttr = nowDate,
                KjHttrmei = syainNm
            };

            //非通知車両情報の重複チェック
            bool result = this.DbContext.SC9L20124Repository.GetNonNotificationInfo(kaisyaCd, tenpoCd, regNoRikusi, regNoSyasyu, regNoGyotai, regNoSeiri);
            //重複する非通知車両情報が存在した場合
            if(!result)
            {
                return overlapNonNotificationInfo;
            }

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
        /// <param name="tenpoCd">カメラコード</param>
        /// <param name="rttCd">来店通知ID</param>
        public void SendPush(string kaisyaCd, string tenpoCd, string cameraCode, decimal rttCd)
        {
            L0ServiceContext l0ServiceContent = new L0ServiceContext("SC9L20124", this.ServiceContext.HanbaitenCd);

            // SC9L20115 管理ﾓﾆﾀｰへPush通知
            Dictionary<string, string> SC9L20115Params = new Dictionary<string, string>();
            SC9L20115Params.Add("CAMERACODE", cameraCode);
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2190", SC9L20115Params);

            // SC9L20125 非通知設定管理へPush通知
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2300", null);

            // SC9L30302 お客様行先管理へPush通知
            Dictionary<string, string> SC9L30302Params = new Dictionary<string, string>();
            SC9L30302Params.Add("kaisyaCd", kaisyaCd);
            SC9L30302Params.Add("tenpoCd", tenpoCd);
            SC9L30302Params.Add("rttCd", rttCd.ToString());
            SC9L30302Params.Add("deleteKb", "1");
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "4220", SC9L30302Params);
            //Watchへの通知：4260を送信します
            l0ServiceContent.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(kaisyaCd, tenpoCd, rttCd);

            // SC9L30402 駐車エリア管理へPush通知
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "4230", null);

            // AppleWatchへの通知処理
            Dictionary<string, string> AppleWatchParams = new Dictionary<string, string>();
            AppleWatchParams.Add("TUTI", rttCd.ToString());
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2120", AppleWatchParams);
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        private List<NonNotifyTypeData> GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.SC9L20124Repository.GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<NonNotifyTypeData> list = new List<NonNotifyTypeData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        #endregion
    }
}

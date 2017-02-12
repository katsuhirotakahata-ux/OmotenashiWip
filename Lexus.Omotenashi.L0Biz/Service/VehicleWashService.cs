using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashService
    {
        #region 変数
        private const string FUNC_ID = "AC9L30914";
        #endregion

        #region 定数
        private const string CANCEL_PLAN = "1";          // 計画から削除
        private const string CANCEL_RAITEN = "2";        // 来店から削除
        private const string CANCEL_RECEPT = "3";        // 受付から削除

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #region  待ち時間取得
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        public int GetWashWaitTime(string cdKaisya, string cdTenpo)
        {
            return 0;
        }
        #endregion

        #region 予約登録
        /// <summary>
        /// 無料洗車予約 + 待ち時間取得
        /// </summary>
        public WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo)
        {
            return new WashWaitInfo();
        }

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, DateTime WashCompTime) 
        {
            return 0;
        }

        /// <summary>
        /// サービス洗車予約(おもてなし用)
        /// </summary>
        public WashWaitInfo SetReservWash(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime WashCompTime) 
        {
            return new WashWaitInfo();
        }
        #endregion

        #region 予約キャンセル
        /// <summary>
        /// 予約キャンセル(洗車予約データより)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            if (String.IsNullOrEmpty(washPlan))
                throw new ArgumentException("Argment Err (washPlan)");

            return SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_PLAN, cdVcl, washPlan, washNo, null, null);
        }

        /// <summary>
        /// 予約キャンセル(予約ID or 来店通知ID)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argment Err (div)");

            int cnt = 0;
            switch (div)
            {
                case CANCEL_RECEPT:

                    // 必須チェック
                    if (cdYoyaku != null)
                        throw new ArgumentException("Argment Err (cdYoyaku)");

                    cnt = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RECEPT, cdVcl, null, null, cdYoyaku, null);
                    break;
                case CANCEL_RAITEN:

                    // 必須チェック
                    if (rttId != null)
                        throw new ArgumentException("Argment Err (rttId)");

                    cnt = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, null, null, null, rttId);
                    break;
            }

            return cnt;
        }

        /// <summary>
        /// 予約キャンセルをする
        /// </summary>
        private int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, string washPlan, int? washNo, decimal? cdYoyaku, decimal? rttId)
        {
            int cnt = 0;

            VehicleWashRepository.ResevCancelDiv rCancelDiv = VehicleWashRepository.ResevCancelDiv.rttId;
            switch (div)
            {
                case CANCEL_PLAN:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.WashNo;
                    break;
                case CANCEL_RECEPT:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.cdYoyaku;
                    break;
                case CANCEL_RAITEN:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.rttId;
                    break;
            }

            // 予約をキャンセルする
            cnt = this.DbContext.VehicleWash.UpdateReservCancel(cdKaisya, cdTenpo, rCancelDiv, washPlan, washNo, cdYoyaku, rttId);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (AC9L30914 UpdateReservCancel " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " rCancelDiv:" + rCancelDiv +
                                                               " washPlan:" + ( washPlan != null ? washPlan : "null") +
                                                               " washNo:" + ( washNo != null ? washNo.ToString() : "null") +
                                                               " cdYoyaku:" + ( cdYoyaku != null ? cdYoyaku.ToString() : "null") +
                                                               " rttId:" +  ( rttId != null ? rttId.ToString() : "null"));
            }
            return cnt;
        }
        #endregion

        #region データリスト取得
        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain) 
        { 
            return new List<WashWaitVehicleInfo>();
        }

　　　　/// <summary>
        /// 拭き上げ待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain) 
        { 
            return new List<WashWaitVehicleInfo>();
        }

        #endregion

        #region 洗車計画


        #endregion


        #endregion
    }
}

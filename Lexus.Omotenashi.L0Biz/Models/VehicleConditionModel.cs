using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.VehicleCondition
{

    /// <summary>
    /// 作業進捗予実情報
    /// </summary>
    public class WorkSequence
    {
        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 作業順序情報
        /// </summary>
        public List<workSequenceInfo> workSequenceInfoList { get; set; }
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WorkSequence() 
        {
            workSequenceInfoList = new List<workSequenceInfo>();
        }

    }

    /// <summary>
    /// 作業順序情報
    /// </summary>
    public class workSequenceInfo
    {
        /// <summary>
        /// 作業順序名
        /// </summary>
        public string workSeqName { get; set; }

        /// <summary>
        /// 予定時間
        /// </summary>
        public DateTime? planTime { get; set; }

        /// <summary>
        /// 実績時間
        /// </summary>
        public DateTime? resultTime { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 表示フラグ
        /// </summary>
        public bool fromFlg { get; set; }
    }

    public class VehicleConditionInfo 
    {
        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string cdMokuteki { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttId { get; set; }

        /// <summary>
        /// 洗車開始
        /// </summary>
        public WorkTime WashStart { get; set; }

        /// <summary>
        /// 拭上開始
        /// </summary>
        public WorkTime WipeStart { get; set; }

        /// <summary>
        /// 作業完了
        /// </summary>
        public WorkTime WorkComp { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        public string CdWashStatus { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        public string CdWipeStatus { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        public string CdMaintStatus { get; set; }

        /// <summary>
        /// DB取得情報
        /// </summary>
        public WorkSequence_DTO DbData { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleConditionInfo() 
        {
            WashStart = new WorkTime();
            WipeStart = new WorkTime();
            WorkComp = new WorkTime();
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dto"></param>
        public VehicleConditionInfo(decimal rttId, string cdMokuteki, WorkSequence_DTO dto, string kbWashMng)
        {
            this.WashStart = new WorkTime();
            this.WipeStart = new WorkTime();
            this.WorkComp = new WorkTime();

            this.rttId = rttId;                           // 来店通知ID
            this.cdMokuteki = cdMokuteki;                 // 来店目的コード

            this.DbData = dto;                            // DBの情報を保持

            this.WashStart.ResultTime = dto.DtWashStart;  // 洗車開始時間
            this.WipeStart.ResultTime = dto.DtWipeStart;  // 拭上開始時間

            // 洗車管理区分によって、作業完了時間を分ける
            if (kbWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.ON)
            {
                if (cdMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
                {
                // 来店目的：　サービスの時
                    if ((dto.DtWipeEnd != null && dto.DtMaintEnd != null))
                    {
                        // 整備・拭上ともに完了している場合、整備・拭上完了時間どちらか大きい値を完了時間とする
                        this.WorkComp.ResultTime = (dto.DtWipeEnd > dto.DtMaintEnd) ? dto.DtWipeEnd : dto.DtMaintEnd;   // 作業完了時間
                    }
                    else
                    {
                        // 整備・拭上どちらかが未完了の場合は作業完了時間をnullとする
                        this.WorkComp.ResultTime = null;        // 作業完了時間
                    }
                }
                else if (cdMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
                {
                // 来店目的： 洗車の時
                    // 拭上完了時間を格納する（拭上未完了の場合、Nullとなる）
                    this.WorkComp.ResultTime = dto.DtWipeEnd;   // 作業完了時間
                }
            }
            else
            {
                this.WorkComp.ResultTime = dto.DtMaintEnd;     // 作業完了時間
            }

            this.CdWashStatus = dto.CdWashStatus;         // 洗車ステータス
            this.CdWipeStatus = dto.CdWipeStatus;         // 拭上ステータス
            this.CdMaintStatus = dto.CdMaintStatus;       // 整備ステータス
        }
    }

    /// <summary>
    /// 計画情報 
    /// </summary>
    public class WorkTime 
    {
        /// <summary>
        /// 予定時間
        /// </summary>
        public DateTime? PlanTime { get; set; }

        /// <summary>
        /// 実績時間
        /// </summary>
        public DateTime? ResultTime { get; set; }
    }

}

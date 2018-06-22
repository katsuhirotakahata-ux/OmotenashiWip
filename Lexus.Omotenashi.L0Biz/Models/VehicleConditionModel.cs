using System;
using System.Collections.Generic;
using System.Linq;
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
        public VehicleConditionInfo(decimal rttId, string cdMokuteki, WorkSequence_DTO dto)
        {
            this.WashStart = new WorkTime();
            this.WipeStart = new WorkTime();
            this.WorkComp = new WorkTime();

            this.rttId = rttId;                           // 来店通知ID
            this.cdMokuteki = cdMokuteki;                 // 来店目的コード

            this.DbData = dto;                            // DBの情報を保持

            this.WashStart.ResultTime = dto.DtWashStart;  // 洗車開始時間
            this.WipeStart.ResultTime = dto.DtWipeStart;  // 拭上開始時間
            this.WorkComp.ResultTime = dto.DtWipeEnd;     // 作業完了時間

            this.CdWashStatus = dto.CdWashStatus;         // 洗車ステータス
            this.CdWipeStatus = dto.CdWipeStatus;         // 拭上ステータス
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

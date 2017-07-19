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


}

using System.Collections.Generic;
namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 洗車待ち時間取得モデル
    /// </summary>
    public class VehicleWashWaitTimeModel
    {
        #region 洗車待ち時間取得
        /// <summary>
        /// 洗車待ち時間情報クラス
        /// </summary>
        public class VehicleWashWaitTimeInfo
        {
            /// <summary>
            /// 洗車待ち時間
            /// </summary>
            public int WaitTime;

            /// <summary>
            /// 作業状況配列
            /// </summary>
            public List<WorkStatusList> WorkStatusList;
        }

        /// <summary>
        /// 作業状況リスト
        /// </summary>
        public class WorkStatusList
        {
            /// <summary>
            /// 作業状況
            /// </summary>
            public string WorkStatus;

            /// <summary>
            /// 車両台数
            /// </summary>
            public int VehicleCount;
        }
        #endregion

        #region 外出中リスト取得
        /// <summary>
        /// 外出中リスト
        /// </summary>
        public class OutTenpoList
        {
            /// <summary>
            /// 戻り予定時間
            /// </summary>
            public string UModoriDate;

            /// <summary>
            /// 車両台数
            /// </summary>
            public int VehicleCount;
        }
        #endregion
    }
}

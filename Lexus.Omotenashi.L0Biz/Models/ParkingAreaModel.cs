using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// エリア空き情報取得クラス
    /// </summary>
    public class ParkingAreaModel
    {
        /// <summary>
        /// 駐車場空き情報クラス
        /// </summary>
        public class ParkingInfo
        {
            /// <summary>
            /// 駐車エリアコード
            /// </summary>
            public string CdArea;

            /// <summary>
            /// 駐車場区分
            /// </summary>
            public string KbArea;

            /// <summary>
            /// 駐車場名称(PC表示名称)
            /// </summary>
            public string PcName;

            /// <summary>
            /// 駐車場名称(AppleWatch表示名称)
            /// </summary>
            public string AppName;

            /// <summary>
            /// 駐車可能台数表示区分
            /// </summary>
            public string DispKb;

            /// <summary>
            /// 駐車可能台数
            /// </summary>
            public int MaxCount;

            /// <summary>
            /// 駐車台数
            /// </summary>
            public int Count;

            /// <summary>
            /// 駐車空き台数
            /// </summary>
            public int EmptyCount;

            /// <summary>
            /// 駐車場空き区分
            /// </summary>
            public string VacantKb;

        }


    }
}

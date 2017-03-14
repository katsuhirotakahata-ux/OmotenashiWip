using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class VehicleWashWaitTimeDTO
    {

        public class VehicleWashWaitTimeInfoDTO
        {
            /// <summary>
            /// 未着手の件数
            /// </summary>
            [Column("NOT_YET")]
            public int notYet { get; set; }

            /// <summary>
            /// 洗車待ちの件数
            /// </summary>
            [Column("WAITING")]
            public int waiting { get; set; }

            /// <summary>
            /// 洗車中の件数
            /// </summary>
            [Column("WASHING")]
            public int washing { get; set; }

            /// <summary>
            /// 拭上中の件数
            /// </summary>
            [Column("WIPING")]
            public int wiping { get; set; }
        }

        /// <summary>
        /// 外出中リストDTO
        /// </summary>
        public class OutTenpoDTO
        {
            /// <summary>
            /// 受付時戻り予定時間
            /// </summary>
            [Column("TM_UMODORI")]
            public string tmUmodori { get; set; }

            /// <summary>
            /// 車両台数
            /// </summary>
            [Column("CNT")]
            public int cnt { get; set; }
        }
    }
}

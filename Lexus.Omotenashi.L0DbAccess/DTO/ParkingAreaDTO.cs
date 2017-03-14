using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// エリア空き情報取得APIのDTO
    /// </summary>
    public class ParkingArea_DTO
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdPArea { get; set; }

        /// <summary>
        /// 駐車場区分
        /// </summary>
        [Column("KB_PAREA")]
        public string KbPArea { get; set; }

        /// <summary>
        /// 駐車場名称(PC表示名称)
        /// </summary>
        [Column("MJ_PANAMEP")]
        public string MjPanamep { get; set; }

        /// <summary>
        /// 駐車場名称(AppkeWatch表示名称)
        /// </summary>
        [Column("MJ_PANAMEA")]
        public string MjPanamea { get; set; }

        /// <summary>
        /// 駐車可能台数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string KbDispcapa { get; set; }

        /// <summary>
        /// 駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 駐車台数
        /// </summary>
        [Column("CNT")]
        public int Count { get; set; }

        /// <summary>
        /// 駐車空き台数
        /// </summary>
        [Column("NU_EMPTY")]
        public int NuEmpty { get; set; }

        /// <summary>
        /// 駐車場空き区分
        /// </summary>
        [Column("KB_EMPTY")]
        public string VacantKb { get; set; }
    }
}

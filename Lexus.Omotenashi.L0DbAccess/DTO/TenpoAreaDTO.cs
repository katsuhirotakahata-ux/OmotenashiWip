using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 店内空き情報DTO
    /// </summary>
    public class TenpoAreaDTO
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTaname { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column("KB_MANSEKI")]
        public int KbManseki { get; set; }

        /// <summary>
        /// 人掛数
        /// </summary>
        [Column("NO_PEOPLE")]
        public int NoPeople { get; set; }

        /// <summary>
        /// 使用中テーブル数
        /// </summary>
        [Column("USING_TABLE")]
        public int UsingTable { get; set; }

        /// <summary>
        /// 空きテーブル数
        /// </summary>
        [Column("EMPTY_TABLE")]
        public int EmptyTable { get; set; }

    }


    /// <summary>
    /// 受付表示用店内空きDTO
    /// </summary>
    public class TenpoEmptyAreaDTO
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名(短縮名)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTanameA { get; set; }

        /// <summary>
        /// 人掛数
        /// </summary>
        [Column("NO_PEOPLE")]
        public int NoPeople { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_RANDON")]
        public int NoRandon { get; set; }

        /// <summary>
        /// 最大収容組数区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string KbDispcapa { get; set; }

        /// <summary>
        /// 空きテーブル数
        /// </summary>
        [Column("EMPTY_TABLE")]
        public int EmptyTable { get; set; }

    }
}

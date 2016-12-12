using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 最大収容組数表示区分DTO
    /// </summary>
    public class SC9L30328_DISPCAPA_DTO
    {
        /// <summary>
        /// 最大収容組数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string KbDispcapa { get; set; }
    }

    /// <summary>
    /// テーブル人数DTO
    /// </summary>
    public class SC9L30328_NOPEOPLE_DTO
    {
        /// <summary>
        /// テーブル人数
        /// </summary>
        [Column("NO_PEOPLE")]
        public int NoPeople { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 来店目的(SMB)表示設定DTO
    /// </summary>
    public class VisitPurposeInfoDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// サービスカテゴリコード
        /// </summary>
        [Column("CD_SVKATEGR")]
        public string CdSvkategr { get; set; }

        /// <summary>
        /// カテゴリ名称
        /// </summary>
        [Column("MJ_KATEGRME")]
        public string MjKategrme { get; set; }

        /// <summary>
        /// SMB商品番号
        /// </summary>
        [Column("NO_SYOHIN")]
        public string NoSyohin { get; set; }

        /// <summary>
        /// SMB商品名
        /// </summary>
        [Column("KJ_SYOHINM")]
        public string KjSyohinm { get; set; }

        /// <summary>
        /// 整備名称
        /// </summary>
        [Column("KJ_SEIBIMEI")]
        public string KjSeibimei { get; set; }

        /// <summary>
        /// 定点整備コード
        /// </summary>
        [Column("CD_TEITENSB")]
        public string CdTeitensb { get; set; }

        /// <summary>
        /// DUO区分
        /// </summary>
        [Column("KB_DUO")]
        public string KbDuo { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokuP { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch)
        /// </summary>
        [Column("MJ_MOKUA")]
        public string MJMokuA { get; set; }

    }
}

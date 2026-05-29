using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IncomeWelcomeCustomerInfoDTO
    {
        /// <summary>
        /// お客様カナ性
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("MJ_WTANTO")]
        public string MjWtanto { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録NO車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録NO業態コード（表示）
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string MjRyuui { get; set; }

        /// <summary>
        /// 受付時来店目的コード全部
        /// </summary>
        [Column("CD_UMOKUTEKI_ALL")]
        public string CdUmokutekiAll { get; set; }

        /// <summary>
        /// 未来来店予定目的
        /// </summary>
        [Column("MJ_MIRAIYOTEI")]
        public string MjMiraiyotei { get; set; }
    }
}

using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IncomeNotWelcomeCustomerInfoDTO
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
        /// 完了予定日付
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSgyoed { get; set; }

        /// <summary>
        /// 完了予定時刻
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSgyoed { get; set; }

        /// <summary>
        /// 引渡予定日付
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡予定時刻
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmGkyotei { get; set; }

        /// <summary>
        /// エリア名
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTaname { get; set; }

        /// <summary>
        /// テーブル名
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }

        /// <summary>
        /// 呈茶お好み
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtmemo { get; set; }

        /// <summary>
        /// 呈茶実績日時
        /// </summary>
        [Column("DT_TEICYA")]
        public DateTime? DtTeicya { get; set; }

        /// <summary>
        /// 受付時来店目的コード全部
        /// </summary>
        [Column("CD_UMOKUTEKI_ALL")]
        public string CdUmokutekiAll { get; set; }
    }
}

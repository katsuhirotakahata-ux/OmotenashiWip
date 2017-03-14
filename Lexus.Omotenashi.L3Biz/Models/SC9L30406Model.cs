using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 動作選択モデル
    /// </summary>
    public class SC9L30406Model
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string KbKaisost { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// お客様名同一フラグ
        /// </summary>
        [Column("KB_ONAJI")]
        public string KbOnaji { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// 使用者名カナ姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 使用者名カナ名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 移動元駐車エリア名称
        /// </summary>
        public string PrevPAName { get; set; }

        /// <summary>
        /// 移動先駐車エリア名称
        /// </summary>
        public string NextPAName { get; set; }

        /// <summary>
        /// 回送ステータス区分：指示無し
        /// </summary>
        public string KbKaisostNone { get; set; }

        /// <summary>
        /// お客様名同一フラグ：違う
        /// </summary>
        public string KbOnajiNotSame { get; set; }
    }
}

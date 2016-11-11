using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class SC9L10101DTO
    {
        /// <summary>
        /// 来店予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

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
        /// お客さま名漢字１
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// お客さま名漢字２
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KjOkyakum2 { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MjSiyosya { get; set; }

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
        /// 登録NO業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー
        /// </summary>
        [Column("KJ_COLOR")]
        public string KjColor { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("KJ_MOKUTEKI")]
        public string KjMokuteki { get; set; }

        /// <summary>
        /// 活動コード
        /// </summary>
        [Column("CD_KATUDO")]
        public string CdKatudo { get; set; }

        /// <summary>
        /// 活動名称
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車登録NO陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車登録NO車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車登録NO業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// 代車登録NO整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("KJ_HANTENPO")]
        public string KjHantenpo { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TANTO")]
        public string KjTanto { get; set; }

        /// <summary>
        /// 当日メカ（サービス）
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// 重要メモ
        /// </summary>
        [Column("MJ_ZYUYOMEM")]
        public string MjZyuyomem { get; set; }

        /// <summary>
        /// ロイヤリティ（繋がり度）
        /// </summary>
        [Column("KB_ROYAL")]
        public string KbRoyal { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("eケア")]
        public string eケア { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        [Column("CD_TODO")]
        public string CdTodo { get; set; }

        /// <summary>
        /// 誕生日
        /// </summary>
        [Column("誕生日")]
        public string 誕生日 { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public string DdSyknmanr { get; set; }

        /// <summary>
        /// 初度登録日
        /// </summary>
        [Column("DD_SYODOTOR")]
        public string DdSyodotor { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }
    }
}

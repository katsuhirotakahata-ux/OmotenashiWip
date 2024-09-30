using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 鍵タグ情報
    /// </summary>
    public class KeyTagDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

        /// <summary>
        /// 通知区分
        /// </summary>
        [Column("KB_RTT")]
        public string KbRtt { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的コード全部
        /// </summary>
        [Column("CD_UMOKUTEKI_ALL")]
        public string CdUmokutekiAll { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// お客様名字ｶﾅ
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }
      
        [Column("KN_OKYAKUME")]
        public string KnOKyakume { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyom { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoSeiri { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string KbUMatiGaisyutu { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string MjRyuui { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGCamera { get; set; }
    }
}

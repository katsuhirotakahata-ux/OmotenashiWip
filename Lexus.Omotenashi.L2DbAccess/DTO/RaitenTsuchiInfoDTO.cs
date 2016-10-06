using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 来店通知情報DTO
    /// </summary> 
    public class RaitenTsuchiInfoDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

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
        /// 徒歩来店フラグ
        /// </summary>
        [Column("FG_TOHO")]
        public string FgToho { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public string DtKenti { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GKAMERANM")]
        public string MjGkameranm { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public string DtUketsike { get; set; }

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
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string CdColor { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjCplor { get; set; }

        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GKAMERA")]
        public string CdGkamera { get; set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        [Column("KB_SYASYU")]
        public string KbSyasyu { get; set; }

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
        /// 受付ユーザーID
        /// </summary>
        [Column("CD_UKESYA")]
        public string CdUkesya { get; set; }

        /// <summary>
        /// 顔写真
        /// </summary>
        [Column("MJ_SHASIN")]
        public string MjShasin { get; set; }

        /// <summary>
        /// お客様名カナ
        /// </summary>
        [Column("KN_MEIGIME")]
        public string KnMeigime { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("KJ_MEIGIME")]
        public string KjMeigime { get; set; }

        /// <summary>
        /// 来店有無
        /// </summary>
        [Column("FLG_YYK")]
        public string FlgYyk { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        ///// <summary>
        ///// 来店予定日時
        ///// </summary>
        //[Column("DT_RTYOTEI")]
        //public string DtRtyotei { get; set; }

        /// <summary>
        /// 活動
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 代車
        /// </summary>
        [Column("MJ_DAISHA")]
        public string MjDaisha { get; set; }

        /// <summary>
        /// 駐車場位置
        /// </summary>
        [Column("MJ_ITI")]
        public string MjIti { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TNTSC")]
        public string KjTntsc { get; set; }

        /// <summary>
        /// 担当サービス名
        /// </summary>
        [Column("KJ_TNTSV")]
        public string KjTntsv { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("MJ_KONYUTENPO")]
        public string MjKonyutenpo { get; set; }

        /// <summary>
        /// eケアウォーニングあり
        /// </summary>
        [Column("FLG_ECA")]
        public string FlgEca { get; set; }

        /// <summary>
        /// VIP客
        /// </summary>
        [Column("FLG_VIP")]
        public string FlgVip { get; set; }

        /// <summary>
        /// 重要事項有無
        /// </summary>
        [Column("FLG_IMP")]
        public string FlgImp { get; set; }

        /// <summary>
        /// 受付者					
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainmei { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }
    }
}


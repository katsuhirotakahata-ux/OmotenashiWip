using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115の来店通知チップ情報を保持するクラス
    /// </summary>
    public class SC9L20115VisitChipData
    {
        #region 公開プロパティ
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 非通知車両ID
        /// </summary>
        [Column("CD_HTSYARYO")]
        public decimal CdHtsyaryo { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGCamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GCAMERANM")]
        public string MjGCameranm { get; set; }

        /// <summary>
        /// 徒歩来店フラグ
        /// </summary>
        [Column("FG_TOHO")]
        public string FgToho { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }

        /// <summary>
        /// 顔画像リスト
        /// </summary>
        public List<SC9L20115VisitChipFaceData> FaceImgList { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }

        /// <summary>
        /// お出迎えスタッフ名称
        /// </summary>
        [Column("MJ_WELST")]
        public string MjWelst { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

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
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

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
        /// 使用者名漢字
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyom { get; set; }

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
        /// 来店予定有フラグ
        /// </summary>
        [Column("FG_YOTEI")]
        public string FgYotei { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("KJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }
        
        /// <summary>
        /// 活動
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisha { get; set; }

        /// <summary>
        /// 代車登録ＮＯ整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("MJ_KONYUTENPO")]
        public string MjKonyutenpo { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 担当SCペア名
        /// </summary>
        [Column("KJ_TANSCPMEI")]
        public string KjTanscpmei { get; set; }

        /// <summary>
        /// 担当サービス名
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjTntsv { get; set; }

        /// <summary>
        /// 引渡予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 受付ユーザーID
        /// </summary>
        [Column("CD_UKESYA")]
        public string CdUkesya { get; set; }

        /// <summary>
        /// 受付ユーザー名称
        /// </summary>
        [Column("KJ_UKESYA")]
        public string kjUkesya { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("RYUUI_FLG")]
        public string FlgRyuui { get; set; }

        /// <summary>
        /// VIPフラグ
        /// </summary>
        [Column("VIP_FLG")]
        public string FlgVip { get; set; }

        /// <summary>
        /// eケア有無フラグ
        /// </summary>
        [Column("ECARE_FLG")]
        public string FlgEcare { get; set; }

        /// <summary>
        /// TODO有無フラグ
        /// </summary>
        [Column("TODO_FLG")]
        public string FlgTodo { get; set; }

        /// <summary>
        /// 記念日有無フラグ
        /// </summary>
        [Column("BDAY_FLG")]
        public string FlgBday { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string KbUmatigaisyutu { get; set; }

        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 再来店フラグ
        /// </summary>
        [Column("FG_SRAITEN")]
        public string FgSraiten { get; set; }

        /// <summary>
        /// 前回来店日時
        /// </summary>
        [Column("DT_ZRAITEN")]
        public DateTime DtZraiten { get; set; }

        /// <summary>
        /// 非通知種別名称
        /// </summary>
        [Column("MJ_HTNM")]
        public string MjHtnm { get; set; }

        /// <summary>
        /// 非通知メモ
        /// </summary>
        [Column("MJ_HTMEMO")]
        public string MjHtmemo { get; set; }

        /// <summary>
        /// 非通知登録日時
        /// </summary>
        [Column("DT_HTTR")]
        public DateTime DtHttr { get; set; }

        /// <summary>
        /// 非通知登録社員名
        /// </summary>
        [Column("KJ_HTTRMEI")]
        public string KjHttrmei { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public string NoWash { get; set; }

        /// <summary>
        /// 類似予約有無フラグ
        /// </summary>
        [Column("FG_RUIJIYOYAKU")]
        public string FgRuijiyoyaku { get; set; }

        /// <summary>
        /// 類似予約リスト
        /// </summary>
        public List<ReservationModel> ReservationList { get; set; }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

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
        /// 名義人同一フラグ
        /// </summary>
        [Column("KB_ONAJI")]
        public string KbOnaji { get; set; }

        /// <summary>
        /// 名義人名カナ姓
        /// </summary>
        [Column("KN_MEIGISEI")]
        public string KnMeigisei { get; set; }

        /// <summary>
        /// 名義人名カナ名
        /// </summary>
        [Column("KN_MEIGIMEI")]
        public string KnMeigimei { get; set; }

        /// <summary>
        /// 名義人名漢字姓
        /// </summary>
        [Column("KJ_MEIGISEI")]
        public string KjMeigisei { get; set; }

        /// <summary>
        /// 名義人名漢字名
        /// </summary>
        [Column("KJ_MEIGIMEI")]
        public string KjMeigimei { get; set; }

        /// <summary>
        /// 使用者カナ姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 使用者カナ名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 使用者漢字姓
        /// </summary>
        [Column("KJ_SIYOSEI")]
        public string KjSiyosei { get; set; }

        /// <summary>
        /// 使用者漢字名
        /// </summary>
        [Column("KJ_SIYOMEI")]
        public string KjSiyomei { get; set; }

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
        /// 待ち預かり区分
        /// </summary>
        [Column("KB_MATIAZUKARI")]
        public string KbMatiazukari { get; set; }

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
        /// 引渡希望日
        /// </summary>
        [Column("DD_MODORI")]
        public string DdModori { get; set; }

        /// <summary>
        /// 引渡希望時間
        /// </summary>
        [Column("TM_MODORI")]
        public string TmModori { get; set; }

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
        public string CdUMokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MJUMokuteki { get; set; }

        /// <summary>
        /// 受付時待ち預かり区分
        /// </summary>
        [Column("KB_UMATIAZUKARI")]
        public string KbUMatiazukari { get; set; }
        #endregion
    }
}

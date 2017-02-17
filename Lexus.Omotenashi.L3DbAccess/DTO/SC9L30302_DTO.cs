using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class SC9L30302_DTO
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
        /// 来店目的コード
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal NoRchip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRchip { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime? DtUketsuke { get; set; }

        /// <summary>
        /// 呈茶指示
        /// </summary>
        [Column("KB_TSIJI")]
        public string KbTsiji { get; set; }

        /// <summary>
        /// 次回呈茶時間
        /// </summary>
        [Column("DT_NTEICYA")]
        public DateTime? DtNextTeicya { get; set; }

        /// <summary>
        /// 同一区分
        /// </summary>
        [Column("KB_ONAJI")]
        public string KbOnaji { get; set; }

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }
        
        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }
        
        /// <summary>
        /// 使用者姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyoSei { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyoMei { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 色
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("UKETUKE_ST")]
        public string UketukeSt { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtMokuteki { get; set; }

        /// <summary>
        /// 顔画像パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoImg { get; set; }

        /// <summary>
        /// 特記事項フラグ
        /// </summary>
        [Column("FG_TOKUBETU")]
        public string FgTokubetu { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル1
        /// </summary>
        [Column("KJ_KYYOBIT1")]
        public string KjKyYobit1 { get; set; }

        /// <summary>
        /// 顧客予備区分値1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyaYobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル2
        /// </summary>
        [Column("KJ_KYYOBIT2")]
        public string KjKyYobit2 { get; set; }

        /// <summary>
        /// 顧客予備区分値2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyaYobi2 { get; set; }

        /// <summary>
        /// 来店メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtMemo { get; set; }

        /// <summary>
        /// 応対SCコード
        /// </summary>
        [Column("CD_OUTAISC")]
        public string CdOutaiSc { get; set; }

        /// <summary>
        /// 応対社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainMei { get; set; }

        /// <summary>
        /// TODO ID
        /// </summary>
        [Column("CD_TODOID")]
        public decimal? CdTodoId { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("FG_TANJYOBI")]
        public string FgTanjyobi { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

        /// <summary>
        /// 留意事項フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string FgRyui { get; set; }

        /// <summary>
        /// 予定区分
        /// </summary>
        [Column("KB_YOTEI")]
        public string KbYotei { get; set; }

        /// <summary>
        /// 完了区分
        /// </summary>
        [Column("KB_KANRYO")]
        public string KbKanryo { get; set; }

        /// <summary>
        /// 待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string KbUmatiGaisyutu { get; set; }

        /// <summary>
        /// 作業完了予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 引渡予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkYotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkYotei { get; set; }

        /// <summary>
        /// 作業状況
        /// </summary>
        [Column("CD_STTSWORK")]
        public string CdStatusWork { get; set; }
    }

    /// <summary>
    /// お客様詳細画面用のDTO
    /// </summary>
    public class SC9L30302_vehicleDeliveryInfo_DTO
    {
        /// <summary>
        /// 車両の納車日
        /// </summary>
        [Column("CD_VCL")]
        public decimal? cdVcl { get; set; }
        
        /// <summary>
        /// 徒歩フラグ
        /// </summary>
        [Column("FG_TOHO")]
        public string fgToho { get; set; }

        /// <summary>
        /// 車両の納車日
        /// </summary>
        [Column("DT_DELIVERY")]
        public DateTime? dtDelivery { get; set; }
        
        /// <summary>
        /// 来店受付時の戻り日付
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUModori { get; set; }

        /// <summary>
        /// 来店受付時の戻り時間   
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUModori { get; set; }
        
    }

    /// <summary>
    /// 車両情報を取得するためのパラメータ
    /// </summary>
    public class SC9L30302_VehicleInfo_DTO
    {
        /// <summary>
        /// 来店通知ＩＤ
        /// </summary>
        [Column("CD_RTT")]
        public decimal rttid { get; set; }

        /// <summary>
        /// 車両ＩＤ
        /// </summary>
        [Column("CD_VCL")]
        public decimal idVehicle { get; set; }
    }

    /// <summary>
    /// 車両ステータスを判断するパラメータ
    /// </summary>
    public class SC9L30302_VehicleStatus_DTO
    {
        /// <summary>
        /// 来店通知ＩＤ
        /// </summary>
        [Column("CD_RTT")]
        public decimal rttid { get; set; }

        /// <summary>
        /// 車両ＩＤ
        /// </summary>
        [Column("CD_VCL")]
        public decimal idVehicle { get; set; }

        /// <summary>
        /// 車両の作業ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string stVehicle { get; set; }
    }
}

using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 退店客情報DTO
    /// </summary>
    public class SC9L30305_Visitor_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVehicle { get; set; }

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
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// お客様名同一フラグ(0:別/1:同一)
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
        /// 使用者カナ姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

        /// <summary>
        /// 使用者カナ名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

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
        /// 車両ID
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("UKETUKE_ST")]
        public string UketukeStatus { get; set; }
        
        /// <summary>
        /// 車両ステータス
        /// </summary>
        [Column("VEHICLE_ST")]
        public string VehicleStatus { get; set; }

        /// <summary>
        /// 来店通知来店目的
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 来店目的/入庫区分
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// 応対SC社員名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 特記事項有無フラグ
        /// </summary>
        [Column("FG_TOKUBETU")]
        public string FgTokubetu { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string FgRyuui { get; set; }

        /// <summary>
        /// TODO ID (NULL:TODOなし/その他:TODO ID)
        /// </summary>
        [Column("CD_TODOID")]
        public string CdTodoId { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("FG_TANJYOBI")]
        public string FgTanjyobi { get; set; }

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

        /// <summary>
        /// 作業状況
        /// </summary>
        [Column("CD_STTSWORK")]
        public string CdStatusWork { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("DD_TAITEN")]
        public DateTime? DdTaiten { get; set; }
    }

    /// <summary>
    /// 退店客画像情報DTO
    /// </summary>
    public class SC9L30305_VisitorImg_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顔通知ID
        /// </summary>
        //[Column("CD_KAOTUTI")]
        //public decimal CdKaotuti { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 続柄区分
        /// </summary>
        //[Column("KB_ZOKUGARA")]
        //public string KbZokugara { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }
    }

    /// <summary>
    /// お客様詳細画面用のDTO
    /// </summary>
    public class SC9L30305_vehicleDeliveryInfo_DTO
    {
        /// <summary>
        /// 車両の納車日
        /// </summary>
        [Column("CD_VCL")]
        public decimal? cdVcl { get; set; }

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

}

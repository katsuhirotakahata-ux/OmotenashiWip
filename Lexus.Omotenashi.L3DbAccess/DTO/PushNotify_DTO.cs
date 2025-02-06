using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{

    /// <summary>
    /// お見送り表示用情報
    /// </summary>
    public class SendOffInfo_DTO
    {
        /// <summary>
        /// お客様名カナ
        /// </summary>
        public string oyakuMeiKana { get; set; }
        /// <summary>
        /// お客様名漢字
        /// </summary>
        public string oyakuMeiKanji { get; set; }
        /// <summary>
        /// 新規フラグ
        /// </summary>
        public string newFlag { get; set; }
        /// <summary>
        /// 目的
        /// </summary>
        public string Purpose { get; set; }
        /// <summary>
        /// 車色
        /// </summary>
        public string Color { get; set; }
        /// <summary>
        /// 車名
        /// </summary>
        public string CarName { get; set; }
        /// <summary>
        /// 整理番号
        /// </summary>
        public string Number { get; set; }
        /// <summary>
        /// 写真URL
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 留意事項
        /// </summary>
        public string Note { get; set; }
        /// <summary>
        /// 特記事項
        /// </summary>
        public string Tokki { get; set; }
        /// <summary>
        /// メモ(申し送り事項)
        /// </summary>
        public string Mousiokuri { get; set; }
        /// <summary>
        /// 担当SC
        /// </summary>
        public string Tanto { get; set; }
        /// <summary>
        /// 担当TS
        /// </summary>
        public string TantoTS { get; set; }
        /// <summary>
        /// 来店日時
        /// </summary>
        public DateTime Raiten { get; set; }
        /// <summary>
        /// 作業完了予定年月日
        /// </summary>
        public string DdSagyo { get; set; }
        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        public string TmSagyo { get; set; }
        /// <summary>
        /// テーブル名称
        /// </summary>
        public string MjTable { get; set; }
        /// <summary>
        /// スタッフコード
        /// </summary>
        public string CdStaff { get; set; }
        /// <summary>
        /// スタッフ店舗コード
        /// </summary>
        public string CdStaffTenpo { get; set; }
        /// <summary>
        /// 担当SC
        /// </summary>
        public string MjWTanto { get; set; }
        /// <summary>
        /// 車両URL
        /// </summary>
        public string VclImageUrl { get; set; }
        /// <summary>
        /// 最終座席
        /// </summary>
        public string LastSeat { get; set; }
    }

    /// <summary>
    /// チップ情報
    /// </summary>
    public class CHIP_INFO_DTO
    {
        /// <summary>
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal NoRaitenChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCustomer { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbChip { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TAREA")]
        public string NoTable { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column("KB_TSIJI")]
        public string KbTeicyaSiji { get; set; }

        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        [Column("DT_NTEICYA")]
        public DateTime? DtNextTeicya { get; set; }

    }

    /// <summary>
    /// 応対スタッフ情報
    /// </summary>
    public class PUSH_STAFF_DTO
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string cdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string kbSyainmei { get; set; }

    }

}

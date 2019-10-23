using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class MC9L30340Model
    {
        #region プロパティ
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
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal NoRChip { get; set; }

        /// <summary>
        /// 使用者姓（ｶﾅ）
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyoSei { get; set; }

        /// <summary>
        /// 使用者姓（ﾒｲ）
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyoMei { get; set; }

        /// <summary>
        /// 使用者名（漢字）
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyoM { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FlgNew { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoSeiri { get; set; }

        /// <summary>
        /// 担当スタッフコード
        /// </summary>
        [Column("CD_STAFF")]
        public string CdStaff { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        [Column("CD_STAFFTEN")]
        public string CdStaffTen { get; set; }

        /// <summary>
        /// ウォッチ用担当者/社
        /// </summary>
        [Column("MJ_WTANTO")]
        public string MjWTanto { get; set; }

        /// <summary>
        /// 担当TS名
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjTStanto { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUMokuteki { get; set; }

        /// <summary>
        /// 作業開始予定年月日
        /// </summary>
        [Column("DD_SGYOST")]
        public string DdSagyoStart { get; set; }

        /// <summary>
        /// 作業開始予定時分
        /// </summary>
        [Column("TM_SGYOST")]
        public string TmSagyoStart { get; set; }

        /// <summary>
        /// 作業完了予定年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSagyoEnd { get; set; }

        /// <summary>
        /// 作業完了予定時分
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSagyoEnd { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHYotei { get; set; }

        /// <summary>
        /// 引渡予定日時
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHYotei { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string KbTArea { get; set; }

        /// <summary>
        /// 店内エリア名称（AppleWatch）
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTANameWatch { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMntStts { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStts { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string CdWipeStts { get; set; }

        /// <summary>
        /// 次回呈茶日時
        /// </summary>
        [Column("FL_TSIJI")]
        public string FlgTSiji { get; set; }

        /// <summary>
        /// 次回呈茶日時
        /// </summary>
        [Column("DT_NTEICYA")]
        public DateTime? DtNTeicya { get; set; }

        /// <summary>
        /// 呈茶要否
        /// </summary>
        [Column("TEICYA_HUYO")]
        public string KbTeicyaHuyo { get; set; }

        /// <summary>
        /// 作業遅延報告
        /// </summary>
        [Column("TIEN_HOKOKU")]
        public string KbTienHokoku { get; set; }

        /// <summary>
        /// 作業遅延報告通知フラグ
        /// </summary>
        [Column("FL_WDELAYPH")]
        public string FlgWDelayph { get; set; }

        /// <summary>
        /// 作業完了報告
        /// </summary>
        [Column("KANRYO_HOKOKU")]
        public string KbKanryoHokoku { get; set; }

        /// <summary>
        /// 作業完了報告報告通知フラグ
        /// </summary>
        [Column("FL_WCOMPPH")]
        public string FlgWCompph { get; set; }

        /// <summary>
        /// 作業完了前報告通知フラグ
        /// </summary>
        [Column("FL_WCOMPBFRPH")]
        public string FlgWCompbfrph { get; set; }

        ///// <summary>
        ///// お客様顔写真
        ///// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSKaoImg { get; set; }

        ///// <summary>
        ///// テーブル名称
        ///// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }

        ///// <summary>
        ///// 先回呈茶日時
        ///// </summary>
        [Column("DT_TJISSEKI")]
        public DateTime? DtTJisseki { get; set; }

        ///// <summary>
        ///// 先回呈茶内容
        ///// </summary>
        [Column("MJ_DNAMEA")]
        public string MjDName { get; set; }

        ///// <summary>
        ///// 先回呈茶内容２
        ///// </summary>
        [Column("MJ_DNAMEA2")]
        public string MjDName2 { get; set; }

        ///// <summary>
        ///// お好み
        ///// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtMemo { get; set; }


        /// <summary>
        /// 受付時来店目的コード全部
        /// </summary>
        [Column("CD_UMOKUTEKI_ALL")]
        public string CdMokutekiAll { get; set; }
        

        /// <summary>
        /// 通知禁止フラグ
        /// </summary>
        [Column("FG_TUTIKINSI")]
        public int IS_NOTICE { get; set; }

        /// <summary>
        /// サービス表示区分
        /// </summary>
        public string KbServiceDisp { get; set; }

        /// <summary>
        /// 呈茶/再呈茶アラート表示フラグ
        /// </summary>
        [Column("FL_NTEICYA")]
        public string FlNTeicha { get; set; }

        /// <summary>
        /// 初回呈茶指示フラグ
        /// </summary>
        [Column("FL_FTEICYA")]
        public string FlFTeicha { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }
        #endregion

        #region メソッド
        #endregion
    }

}

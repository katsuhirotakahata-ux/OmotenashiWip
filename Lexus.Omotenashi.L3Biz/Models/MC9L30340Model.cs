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
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal NoRChip { get; set; }

        /// <summary>
        /// 使用者姓（ｶﾅ）
        /// </summary>
        public string KnSiyoSei { get; set; }

        /// <summary>
        /// 使用者姓（ﾒｲ）
        /// </summary>
        public string KnSiyoMei { get; set; }

        /// <summary>
        /// 使用者名（漢字）
        /// </summary>
        public string KjSiyoM { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        public string FlgNew { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        public string MjColor { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        public string NoNoSeiri { get; set; }

        /// <summary>
        /// 担当スタッフコード
        /// </summary>
        public string CdStaff { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        public string CdStaffTen { get; set; }

        /// <summary>
        /// ウォッチ用担当者/社
        /// </summary>
        public string MjWTanto { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        public string KjTanSCMei { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string CdUMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        public string MjUMokuteki { get; set; }

        /// <summary>
        /// 作業完了予定年月日
        /// </summary>
        public string DdSagyoEnd { get; set; }

        /// <summary>
        /// 作業完了予定時分
        /// </summary>
        public string TmSagyoEnd { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        public string DdHYotei { get; set; }

        /// <summary>
        /// 引渡予定日時
        /// </summary>
        public string TmHYotei { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTArea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string KbTArea { get; set; }

        /// <summary>
        /// 店内エリア名称（AppleWatch）
        /// </summary>
        public string MjTANameWatch { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        public string CdTableNo { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        public string CdSttsWork { get; set; }

        /// <summary>
        /// 次回呈茶日時
        /// </summary>
        public DateTime? DtNTeicya { get; set; }

        /// <summary>
        /// 呈茶要否
        /// </summary>
        public string KbTeicyaHuyo { get; set; }

        /// <summary>
        /// 作業遅延報告
        /// </summary>
        public string KbTienHokoku { get; set; }

        /// <summary>
        /// 作業完了報告
        /// </summary>
        public string KbKanryoHokoku { get; set; }

        ///// <summary>
        ///// お客様顔写真
        ///// </summary>
        public string MjSKaoImg { get; set; }

        ///// <summary>
        ///// テーブル名称
        ///// </summary>
        public string MjTableNo { get; set; }

        ///// <summary>
        ///// 先回呈茶日時
        ///// </summary>
        public DateTime? DtTJisseki { get; set; }

        ///// <summary>
        ///// 先回呈茶内容
        ///// </summary>
        public string MjDName { get; set; }

        ///// <summary>
        ///// 先回呈茶内容2
        ///// </summary>
        public string MjDName2 { get; set; }

        ///// <summary>
        ///// お好み
        ///// </summary>
        public string MjRtMemo { get; set; }

        #endregion

        #region メソッド
        #endregion
    }

}

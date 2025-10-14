using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332
{
    /// <summary>
    /// 統合管理画面
    /// </summary>
    public class SC9L30332_DTO
    {
    }

    #region 共通情報
    /// <summary>
    /// レイアウトDTO
    /// </summary>
    public class LAYOUT_DTO
    {
        /// <summary>
        /// 設定No
        /// </summary>
        [Column("SETNO")]
        public int setNo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string kbTFloor { get; set; }

    }

    /// <summary>
    /// フロア情報DTO
    /// </summary>
    public class TFLOOR_DTO
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア名称
        /// </summary>
        [Column("MJ_TFLOORP")]
        public string mjTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string kbTFloor { get; set; }

        /// <summary>
        /// フロア管理区分
        /// </summary>
        [Column("KB_MGRTFLR")]
        public string kbMgrTFloor { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

    }

    /// <summary>
    /// エリア情報DTO
    /// </summary>
    public class TAREA_DTO
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

    }
    #endregion


    #region スタッフ情報
    public class STAFF_DTO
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
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainMei { get; set; }

        /// <summary>
        /// 社員グループ
        /// </summary>
        [Column("SYAIN_GROUP")]
        public string SyainGroupId { get; set; }

        /// <summary>
        /// 予定日
        /// </summary>
        [Column("DT_SCHEDULE")]
        public DateTime DtSchedule { get; set; }

        /// <summary>
        /// 予定開始日時
        /// </summary>
        [Column("DT_SCHESTAT")]
        public DateTime? DtScheStart { get; set; }

        /// <summary>
        /// 予定終了日時
        /// </summary>
        [Column("DT_SCHEEND")]
        public DateTime? DtScheEnd { get; set; }

        /// <summary>
        /// スケジュール区分
        /// </summary>
        [Column("KB_SCHEDULE")]
        public string KbSchedule { get; set; }

        /// <summary>
        /// スケジュール名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 背景色
        /// </summary>
        [Column("KB_COLOR")]
        public string kbColor { get; set; }

        /// <summary>
        /// スケジュール詳細(行先)
        /// </summary>
        [Column("MJ_SCHEDULE")]
        public string MjSchedule { get; set; }
    }
    #endregion

    #region 最終移動情報
    /// <summary>
    /// 最終移動情報DTO
    /// </summary>
    public class LAST_MOVE_DTO
    {
        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string KbTfloor { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string CdTfloor { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }
    }
    #endregion

}

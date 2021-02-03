using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 店内エリアマスタ
    /// </summary>
    public class TenpoAreaM_DTO
    {
        #region カラム名定義
        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：店内エリア名</summary>
        public const string MJ_TANAME = "MJ_TANAME";

        /// <summary>カラム名：最大収容組数表示区分</summary>
        public const string KB_DISPCAPA = "KB_DISPCAPA";

        #endregion

        #region 列プロパティ定義
        /// <summary>
        /// 店内エリアID
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column(MJ_TANAME)]
        public string MjTaname { get; set; }

        /// <summary>
        /// 最大収容組数有無区分
        /// </summary>
        [Column(KB_DISPCAPA)]
        public string KbDispCapacity { get; set; }

        #endregion
    }
    /// <summary>
    /// 店内エリアテーブルマスタ
    /// </summary>
    public class TenpoAreaTableM_DTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNO</summary>
        public const string CD_TABLE_NO = "CD_TABLENO";

        /// <summary>カラム名：テーブル名称</summary>
        public const string MJ_TABLE_NO = "MJ_TABLENO";

        /// <summary>カラム名：テーブル人数</summary>
        public const string NO_PEOPLE = "NO_PEOPLE";

        /// <summary>カラム名：表示順</summary>
        public const string NO_LDISPORDR = "NO_LDISPORDR";

        #endregion

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 店内エリアID
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column(CD_TABLE_NO)]
        public string NoTable { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        [Column(MJ_TABLE_NO)]
        public string TableDispName { get; set; }

        /// <summary>
        /// テーブル人数
        /// </summary>
        [Column(NO_PEOPLE)]
        public int NoPeople { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(NO_LDISPORDR)]
        public int DispOrder { get; set; }

        #endregion
    }

    /// <summary>
    /// お客様タブマスタDTO
    /// </summary>
    public class TabM_DTO
    {
        public const string TABLE_ID = "TVWL315M";

        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        [Column("CD_Tenpo")]
        public string CdTenpo { get; set; }

        [Column("CD_VTAB")]
        public string CdVtab { get; set; }

        [Column("MJ_VTAB")]
        public string MjVtab { get; set; }

        [Column("NO_DISPORDR")]
        public int NoDispOrdr { get; set; }

        [Column("MJ_VTABURL")]
        public string MjVtabUrl { get; set; }
    }

    /// <summary>
    /// フロアレイアウトマスタテーブル
    /// </summary>
    public class FloorLayoutM_DTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：フロアコード</summary>
        public const string CD_TFLOOR = "CD_TFLOOR";

        /// <summary>カラム名：レイアウト設定ID</summary>
        public const string CD_VLAYOUT = "CD_VLAYOUT";

        /// <summary>カラム名：表示区画番号</summary>
        public const string NO_DISPAREA = "NO_DISPAREA";

        /// <summary>カラム名：店内エリアコード</summary>
        public const string CD_TAREA = "CD_TAREA";
        #endregion

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column(CD_TFLOOR)]
        public string CdFloor { get; set; }

        /// <summary>
        /// レイアウト設定ID
        /// </summary>
        [Column(CD_VLAYOUT)]
        public string CdLayout { get; set; }

        /// <summary>
        /// 表示区画番号
        /// </summary>
        [Column(NO_DISPAREA)]
        public int CdClass { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        #endregion
    }
}

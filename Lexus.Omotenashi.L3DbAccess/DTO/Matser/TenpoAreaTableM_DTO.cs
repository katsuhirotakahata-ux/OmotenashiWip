using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 店内エリアテーブルマスタ
    /// </summary>
    public class TenpoAreaTableM_DTO : BaseDTO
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

        public TenpoAreaTableM_DTO()
            : base("TVWL302M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TenpoAreaTableM_DTO(string funcId, string user)
            : base("TVWL302M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 店内エリアID
        /// </summary>
        [PrimaryKey]
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [PrimaryKey]
        [Column(CD_TABLE_NO)]
        public string NoTable { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        [PrimaryKey]
        [Column(MJ_TABLE_NO)]
        public string TableDispName { get; set; }

        /// <summary>
        /// テーブル人数
        /// </summary>
        [Column(NO_PEOPLE)]
        public decimal? NoPeople { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(NO_LDISPORDR)]
        public decimal DispOrder { get; set; }
        #endregion
    }
}

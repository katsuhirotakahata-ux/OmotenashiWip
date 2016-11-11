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
    /// お客様管理RFIDリーダマスタ
    /// </summary>
    public class TVWL305M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：店内RFIDリーダID</summary>
        public const string CD_TARFID = "CD_TARFID";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：店内RFIDリーダー名称</summary>
        public const string MJ_RFIDNM = "MJ_RFIDNM";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL305M_DTO(string funcId, string user)
            : base("TVWL305M", funcId, user)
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
        /// 店内RFIDリーダID
        /// </summary>
        [PrimaryKey]
        [Column(CD_TARFID)]
        public string CdTaRfid { get; set; }

        /// <summary>
        /// 店内エリアID
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// RFIDリーダー名称
        /// </summary>
        [Column(MJ_RFIDNM)]
        public string MjTaRname { get; set; }
        #endregion
    }
}

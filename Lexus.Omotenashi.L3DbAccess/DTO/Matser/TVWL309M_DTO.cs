using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 駐車場管理RFIDリーダマスタ
    /// </summary>
    public class TVWL309M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：駐車場RFIDリーダID</summary>
        public const string CD_PARFID = "CD_PARFID";

        /// <summary>カラム名：駐車場エリアCD</summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>カラム名：駐車場RFIDリーダ名称</summary>
        public const string MJ_PARFIDNM = "MJ_PARFIDNM";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL309M_DTO(string funcId, string user)
            : base("TVWL309M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 駐車場RFIDリーダID
        /// </summary>
        [Column(CD_PARFID)]
        public string CdPaRfid { get; set; }

        /// <summary>
        /// 駐車場エリアCD
        /// </summary>
        [Column(CD_PAREA)]
        public string CdParea { get; set; }

        /// <summary>
        /// 駐車場RFIDリーダ名称
        /// </summary>
        [Column(MJ_PARFIDNM)]
        public string MjPaRname { get; set; }
        #endregion
    }
}

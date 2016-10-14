using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 車両ステータスマスタ
    /// </summary>
    public class TVWL307M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：ステータスID</summary>
        public const string CD_STATUS = "CD_STATUS";

        /// <summary>カラム名：ステータス名称</summary>
        public const string MJ_SNAME = "MJ_SNAME";

        /// <summary>カラム名：表示順</summary>
        public const string KB_DISP_ORDER = "KB_DISP_ORDER";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL307M_DTO(string funcId, string user)
            : base("TVWL307M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// ステータスID
        /// </summary>
        [Column(CD_STATUS)]
        public string CdStatus { get; set; }

        /// <summary>
        /// ステータス名称
        /// </summary>
        [Column(MJ_SNAME)]
        public string MjSname { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(KB_DISP_ORDER)]
        public string KbDispOrder { get; set; }
        #endregion
    }
}

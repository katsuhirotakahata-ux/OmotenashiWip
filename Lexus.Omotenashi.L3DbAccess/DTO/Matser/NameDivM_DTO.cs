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
    /// 名称区分マスタ
    /// </summary>
    public class NameDivM_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：使用分類コード</summary>
        public const string CD_CLASS = "CD_CLASS";

        /// <summary>カラム名：区分値</summary>
        public const string KB_VALUE = "KB_VALUE";

        /// <summary>カラム名：区分名称</summary>
        public const string MJ_KUBUN = "MJ_KUBUN";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public NameDivM_DTO(string funcId, string user)
            : base("TVWL314M", funcId, user)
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
        /// 使用分類コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_CLASS)]
        public string CdClass { get; set; }

        /// <summary>
        /// 区分値
        /// </summary>
        [PrimaryKey]
        [Column(KB_VALUE)]
        public string KbValue { get; set; }

        /// <summary>
        /// 区分名称
        /// </summary>
        [Column(MJ_KUBUN)]
        public string MjKubun { get; set; }

        #endregion
    }
}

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
    /// 呈茶ドリンクマスタ
    /// </summary>
    public class DrinkM_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：ドリンクID</summary>
        public const string CD_DRINK = "CD_DRINK";

        /// <summary>カラム名：ドリンク名</summary>
        public const string MJ_DNAME = "MJ_DNAME";

        /// <summary>カラム名：ドリンク名</summary>
        public const string MJ_DNAMEA = "MJ_DNAMEA";

        /// <summary>カラム名：表示順</summary>
        public const string NU_DISPORDR = "NU_DISPORDR";

        /// <summary>カラム名：表示有無区分</summary>
        public const string KB_DISP = "KB_DISP";

        /// <summary>カラム名：削除フラグ</summary>
        public const string KB_DELETE = "KB_DELETE";

        /// <summary>カラム名：販売店コード</summary>
        public const string CD_HANBAITEN = "CD_HANBAITEN";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DrinkM_DTO(string funcId, string user)
            : base("TVWL303M", funcId, user)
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
        /// ドリンクID
        /// </summary>
        [PrimaryKey]
        [Column(CD_DRINK)]
        public string CdDrink { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
        [Column(MJ_DNAME)]
        public string MjDname { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
        [Column(MJ_DNAMEA)]
        public string MjDnameAW { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(NU_DISPORDR)]
        public string KbOrder { get; set; }

        /// <summary>
        /// 表示有無区分
        /// </summary>
        [Column(KB_DISP)]
        public string KbDisp { get; set; }
        
        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column(KB_DELETE)]
        public string KbDelete { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [Column(CD_HANBAITEN)]
        public string CdHanbaiten { get; set; }

        #endregion
    }
}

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
    /// 呈茶要注意テーブル
    /// </summary>
    public class TVWL305T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：お客様ID</summary>
        public const string ID_CSTMR = "ID_CSTMR";

        /// <summary>カラム名：要注意フラグ</summary>
        public const string KB_YOCYUI = "KB_YOCYUI";

        /// <summary>カラム名：要注意事項</summary>
        public const string MJ_YOCYUI = "MJ_YOCYUI";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL305T_DTO(string funcId, string user)
            : base("TVWL305T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// お客様ID
        /// </summary>
        [Column(ID_CSTMR)]
        public string IdCstmr { get; set; }

        /// <summary>
        /// 要注意フラグ
        /// </summary>
        [Column(KB_YOCYUI)]
        public string KbYocyui { get; set; }

        /// <summary>
        /// 要注意事項
        /// </summary>
        [Column(MJ_YOCYUI)]
        public string MjYocyui { get; set; }
        #endregion
    }
}

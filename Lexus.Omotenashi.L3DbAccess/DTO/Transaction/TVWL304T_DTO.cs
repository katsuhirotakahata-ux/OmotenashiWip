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
    /// 呈茶メモテーブル
    /// </summary>
    public class TVWL304T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：お客様ID</summary>
        public const string ID_CSTMR = "ID_CSTMR";

        /// <summary>カラム名：呈茶メモ</summary>
        public const string MJ_MEMO = "MJ_MEMO";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL304T_DTO(string funcId, string user)
            : base("TVWL304T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// お客様ID
        /// </summary>
        [Column(ID_CSTMR)]
        public string IdCstmr { get; set; }

        /// <summary>
        /// 呈茶メモ
        /// </summary>
        [Column(MJ_MEMO)]
        public string MjMemo { get; set; }
        #endregion
    }
}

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
    /// プリンタマスタ
    /// </summary>
    public class TVWL310M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：プリンターID</summary>
        public const string CD_PRINTER = "CD_PRINTER";

        /// <summary>カラム名：IPアドレス</summary>
        public const string MJ_IP = "MJ_IP";

        /// <summary>カラム名：ポート番号</summary>
        public const string MJ_PORT = "MJ_PORT";

        /// <summary>カラム名：有効フラグ</summary>
        public const string KB_ENABLE = "KB_ENABLE"; // TODO: 削除される予定
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310M_DTO(string funcId, string user)
            : base("TVWL310M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// プリンターID
        /// </summary>
        [Column(CD_PRINTER)]
        public string CdPrinter { get; set; }

        /// <summary>
        /// IPアドレス：ポート
        /// </summary>
        [Column(MJ_IP)]
        public string MjIpAddress { get; set; }

        /// <summary>
        /// ポート番号
        /// </summary>
        [Column(MJ_PORT)]
        public string MjPort { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        [Column(KB_ENABLE)]
        public string KbEnable { get; set; }
        #endregion
    }
}

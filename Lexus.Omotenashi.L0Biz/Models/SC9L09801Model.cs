using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09801_マスタメンテメニュー画面モデル
    /// </summary>
    public class SC9L09801Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// ログインユーザの会社コード
        /// </summary>
        public string KaisyaCd { get; set; }

        /// <summary>
        /// ログインユーザの店舗コード
        /// </summary>
        public string TenpoCd { get; set; }

        /// <summary>
        /// ログインユーザの社員ID
        /// </summary>
        public string SyainCd { get; set; }

        /// <summary>
        /// マスタメンテメニューリスト
        /// </summary>
        public List<SC9L09801MasterMaintMenu> MasterMaintMenu { get; set; }
    }

    /// <summary>
    /// マスタメンテメニューモデル
    /// </summary>
    public class SC9L09801MasterMaintMenu
    {
        /// <summary>
        /// メニュー項目名称
        /// </summary>
        [Column("KJ_MNITEM")]
        public string KjMnitem { get; set; }

        /// <summary>
        /// 遷移先URL
        /// </summary>
        [Column("MJ_URL")]
        public string MjUrl { get; set; }
    }
}

using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 呈茶履歴を保持するデータクラス
    /// </summary>
    public class DrinkInfoDataDTO
    {
        /// <summary>
        /// 呈茶日時
        /// </summary>
        [Column("DT_TEICYA")]
        public DateTime TeicyaDate { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
        [Column("MJ_DNAMEA")]
        public string DrinkName { get; set; }

        /// <summary>
        /// ドリンク名2(呈茶2個目)
        /// </summary>
        [Column("MJ_DNAMEA2")]
        public string DrinkName2 { get; set; }

    }
}

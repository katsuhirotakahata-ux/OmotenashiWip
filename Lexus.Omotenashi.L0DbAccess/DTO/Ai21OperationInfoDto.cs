using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// ai21運用情報-DTO
    /// </summary>
    public class Ai21OperationInfoDto
    {
        /// <summary>
        /// ai21接続結果
        /// </summary>
        [Column("FL_ONLN_FAIL")]
        public string ConnectionStatus { get; set; }

        /// <summary>
        /// 結果更新時間
        /// </summary>
        [Column("DT_KEKKA_KOSIN")]
        public DateTime UpdateDateTime { get; set; }
    }
}

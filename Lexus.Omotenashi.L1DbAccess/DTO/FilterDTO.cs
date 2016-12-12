using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class FilterDTO
    {
        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// ステータス名称
        /// </summary>
        [Column("MJ_STATUS")]
        public string MjStatus { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 入出庫区分コード
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string MjNyusyukko { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TANTO")]
        public string KjTanto { get; set; }

        /// <summary>
        /// サービス
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }
    }
}

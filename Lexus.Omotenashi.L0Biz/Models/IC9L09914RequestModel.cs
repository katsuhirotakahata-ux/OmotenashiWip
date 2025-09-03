using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// ふりわけくんデータ取得API
    /// </summary>
    public class IC9L09914RequestModel
    {
        /// <summary>
        /// SQL
        /// </summary>
        public string Sql { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; set; }
    }
}

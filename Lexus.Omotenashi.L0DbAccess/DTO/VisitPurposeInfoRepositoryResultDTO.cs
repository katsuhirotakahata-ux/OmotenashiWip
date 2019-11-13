using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// おもてなし_顧客基本DTO
    /// </summary> 
    public class VisitPurposeInfoRepositoryResultDTO
    {        
        /// <summary>
        /// 更新件数
        /// </summary>
        public int UpdateCount { get; set; }

        /// <summary>
        /// 処理終了コード
        /// </summary>
        public int ResultCode { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.Visitor
{
    /// <summary>
    /// 
    /// </summary>
    public class SetinitStatusAcceptCompResult
    {
        /// <summary>
        /// 結果コード
        /// 0:OK、1:NG
        /// </summary>
        public int Result { get; set; }

        #region 初期ステータス結果詳細クラス
        /// <summary>
        /// 初期ステータス結果詳細クラス
        /// </summary>
        public ResultDetailData resultDetailData { get; set; }
        #endregion
    }

    #region
    /// <summary>
    /// 
    /// </summary>
    public class ResultDetailData
    {
        /// <summary>
        /// 行先フロアエリアコード
        /// </summary>
        public string FloorCd { get; set; }
    }

    #endregion



}

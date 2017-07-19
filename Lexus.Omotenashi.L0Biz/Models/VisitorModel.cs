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

    /// <summary>
    /// 
    /// </summary>
    public class SetInitStatusResult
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
        public ResultInitData resultInitData { get; set; }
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

    public class ResultInitData
    {
        /// <summary>
        /// 行先フロアエリアコード
        /// </summary>
        public string FloorCd { get; set; }

        /// <summary>
        /// 行先エリアコード
        /// </summary>
        public string AreaCd { get; set; }
    }

    #endregion

    #region 外出エリア移動
    /// <summary>
    /// 外出エリア情報クラス
    /// </summary>
    public class OutAreaModel
    {
        /// <summary>
        /// 実行結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 移動元店内フロアコード
        /// </summary>
        public string prevTFloorCd { get; set; }

        /// <summary>
        /// 移動元店内エリアコード
        /// </summary>
        public string prevTAreaCd { get; set; }

        /// <summary>
        /// 移動先店内フロアコード
        /// </summary>
        public string nextTFloorCd { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        public string nextTAreaCd { get; set; }
    }
    #endregion

}

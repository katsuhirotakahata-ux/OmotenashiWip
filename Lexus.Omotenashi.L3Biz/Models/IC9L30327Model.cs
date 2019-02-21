using System;
using System.Collections.Generic;
using System.Globalization;
//using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{

    /// <summary>
    /// 店内エリア内顧客情報一覧リストモデル
    /// </summary>
    public class IC9L30327Model
    {
        #region プロパティ
        /// <summary>
        /// 受信日時
        /// </summary>
        public string ReceivedDate { get; set; }

        /// <summary>
        /// 送信日時
        /// </summary>
        public string TransmissionDate { get; set; }

        /// <summary>
        /// 終了コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// メッセージ
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<L30327_AreaListData> Data { get; set; }

        ///// <summary>
        ///// レコード総数
        ///// </summary>
        //public string Count { get; set; }

        ///// <summary>
        ///// リスト開始位置
        ///// </summary>
        //public string Index { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public List<L30327_CustomerInfoData> Data { get; set; }
        #endregion

        #region メソッド
        
        // 2016/12/12 del 
        /// <summary>
        /// パラメータを設定
        /// </summary>
        /// <param name="dtReceivedDate">受信日時</param>
        /// <param name="strResultCode">結果コード</param>
        /// <param name="strMSG">メッセージ</param>
        /// <param name="visitorDTO">データ保持クラスIC9L30327_DTO)(</param>
        //public void setParameter(string strReceivedDate, string strResultCode, string strMSG, List<IC9L30327_DTO> visitorDTO)
        //{

        //    List<L30327_CustomerInfoData> tList = new List<L30327_CustomerInfoData>();
        //    if (visitorDTO != null && visitorDTO.Count > 0)
        //    {
        //        foreach (var visitor in visitorDTO)
        //        {
        //            L30327_CustomerInfoData data = new L30327_CustomerInfoData();
        //            data.CdRtt = visitor.CdRtt.ToString();
        //            data.CdCstmr = visitor.CdCstmr.ToString();
        //            data.KnOkyakuse = visitor.KnOkyakuse;
        //            data.KnOkyakume = visitor.KnOkyakume;
        //            data.ImageUrl = visitor.ImageUrl;
        //            data.RyuuiFlag = visitor.RyuuiFlag;
        //            tList.Add(data);
        //        }
        //        //this.Data = tList.ToArray();
        //        this.ReceivedDate = strReceivedDate;
        //        this.TransmissionDate = DateTime.Now.ToString();
        //        this.ResultCode = strResultCode;
        //        this.Message = string.Empty;
        //        this.Count = tList.Count.ToString();
        //        this.Data = (tList.Count != 0) ? tList : null;

        //    }
        //}
        #endregion
    }


    /// <summary>
    /// 
    /// </summary>
    public class L30327_AreaListData
    {
        #region プロパティ
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// 店内エリア名(AW)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTANameA { get; set; }

        /// <summary>
        /// テーブルリスト
        /// </summary>
        public List<L30327_TableListData> Table { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public L30327_AreaListData()
        {
            Table = new List<L30327_TableListData>();
        }
        #endregion

    }

    /// <summary>
    /// 
    /// </summary>
    public class L30327_TableListData
    {
        #region プロパティ
        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }

        /// <summary>
        /// 顧客情報
        /// </summary>
        public List<L30327_CustomerInfoData> Customer { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public L30327_TableListData()
        {
            Customer = new List<L30327_CustomerInfoData>();
        }
        #endregion

    }

    /// <summary>
    /// 
    /// </summary>
    public class L30327_CustomerInfoData
    {
        #region プロパティ
        /// <summary>
        /// 来店通知コード
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CdCstmr { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public string NoRChip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRChip { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("SEI")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("MEI")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("SEIMEI")]
        public string KjOkyaku { get; set; }

        /// <summary>
        /// 顔画像URL
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string ImageUrl { get; set; }

        /// <summary>
        /// 留意事項フラグ (0:留意事項が存在しない 1:留意事項が存在する)
        /// </summary>
        [Column("FG_RYUUI")]
        public string RyuuiFlag { get; set; }

        /// <summary>
        /// 申し送りフラグ (0:申し送りが存在しない 1:申し送りが存在する)
        /// </summary>
        [Column("FG_MOUSI")]
        public string MousiFlag { get; set; }

        /// <summary>
        /// インフォメーションマーク表示フラグ（0:インフォメーションマークを表示しない、1:インフォメーションマークを表示する）
        /// </summary>
        public string InformationMarkFlag { get; set; }

        #endregion
    
    }
}

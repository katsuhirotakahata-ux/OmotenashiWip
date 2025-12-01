using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// お客様情報編集モデル
    /// </summary>
    public class SC9L09812Model : BaseModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09812Model()
        {
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予定時間
        /// </summary>
        public string TmYotei { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// お客様情報編集画面呼び出しフラグ
        /// </summary>
        public string FgCallResave { get; set; }

        /// <summary>
        /// 詳細画面共通ヘッダモデル
        /// </summary>
        public OC9L00229Model DetailCommonHeader { get; set; }

        /// <summary>
        /// 来店目的情報リスト
        /// </summary>
        public List<PurposeModel> PurposeList { get; set; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public int WashWaitTime { get; set; }

        /// <summary>
        /// ご用命リスト
        /// </summary>
        public GoyomeiListModel GoyomeiList { get; set; }

        /// <summary>
        /// 申し送りリスト
        /// </summary>
        public TransferOfListModel TransferOfList { get; set; }

        /// <summary>
        /// 留意事項リスト
        /// </summary>
        public CautionListModel CautionList { get; set; }

        /// <summary>
        /// 重要メモリスト
        /// </summary>
        public ZyuyoMemoListModel ZyuyoMemoModelList { get; set; }

        /// <summary>
        /// お好み
        /// </summary>
        public string Okonomi;

        /// <summary>
        /// 次期J連携区分
        /// </summary>
        public string JikiJRenkeiKbn;

        /// <summary>
        /// 重要メモのレコードIDを含んだ次期J画面のURL
        /// </summary>
        public string ZyuyoMemoRecordJikiJUrl;

        /// <summary>
        /// 次期Jアクセス失敗時のメッセージ
        /// </summary>
        public string JikiJErrorMessage;

        /// <summary>
        /// 優先表示項目上限のエラーメッセージ
        /// </summary>
        public string LimitMessage;
    }
}

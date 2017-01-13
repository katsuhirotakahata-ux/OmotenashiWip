using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の来店者メモを扱うクラス
    /// </summary>
    public class OC9L00215Model
    {
        /// <summary>
        /// チップ情報クラス
        /// </summary>
        public OC9L00215ChipInfo chipInfo { get; set; }

        /// <summary>
        /// 来店者情報クラス
        /// </summary>
        public OC9L00215VisitorInfo visitorInfo { get; set; }

        /// <summary>
        /// テーブル情報
        /// </summary>
        public List<OC9L00215TableInfo> tableInfo { get; set; }

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public string[] errMsg { get; set; }
    }

    /// <summary>
    /// 店内エリア情報
    /// </summary>
    public class OC9L00215TableInfo
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string kbTArea { get; set; }

        /// <summary>
        /// 店内エリア名称
        /// </summary>
        public string mjTAreaName { get; set; }

        /// <summary>
        /// テーブルNo区分
        /// </summary>
        public List<string> cdTableNo { get; set; }
    }

    /// <summary>
    /// チップ情報クラス
    /// </summary>
    public class OC9L00215ChipInfo
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        public decimal KaotutiId { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal? ChipNo { get; set; }

        /// <summary>
        /// チップの店内エリアコード
        /// </summary>
        public string CdTArea { get; set; }

        /// <summary>
        /// チップのテーブルNo区分
        /// </summary>
        public string CdTableNo { get; set; }

    }

    /// <summary>
    /// 来店者情報クラス
    /// </summary>
    public class OC9L00215VisitorInfo
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal cstmrId { get; set; }

        /// <summary>
        /// 顔通知ID
        /// </summary>
        public decimal KaotutiId { get; set; }

        /// <summary>
        /// 来店者の前回呈茶実績
        /// </summary>
        public string BeforTeicya { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        public string MjRtMemo { get; set; }
    }

    /// <summary>
    /// DB登録情報用モデル
    /// </summary>
    public class OC9L00215SetModel
    {

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttId { get; set; }

        /// <summary>
        /// チップ番号ID
        /// </summary>
        public decimal chipNo { get; set; }

        /// <summary>
        /// 店内エリア更新フラグ
        /// </summary>
        public bool IsAreaChange { get; set; }

        /// <summary>
        /// 変更後の店内エリアコード
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// 変更後のテーブルNo
        /// </summary>
        public string cdTableNo { get; set; }

        /// <summary>
        /// 変更前の店内エリアコード
        /// </summary>
        public string prevCdTArea { get; set; }

        /// <summary>
        /// 変更前のテーブルNo
        /// </summary>
        public string prevCdTableNo { get; set; }
        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        public string kbTeicya { get; set; }

        /// <summary>
        /// コピーチップ統合フラグ
        /// </summary>
        public bool chipMerge { get; set; }
    }

}
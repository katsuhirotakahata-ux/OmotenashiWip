using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のToDo担当者を扱うクラス
    /// </summary>
    public class CustomerDetailsVisitorMemoModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsVisitorMemoModel()
        {
        }


        /// <summary>
        /// チップの店内エリアコード
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// チップのテーブルNo区分
        /// </summary>
        public string cdTableNo { get; set; }

        /// <summary>
        /// 来店者/同伴者ステータスのレコード件数
        /// </summary>
        public int cnt { get; set; }

        /// <summary>
        /// 来店者の前回呈茶名称
        /// </summary>
        public string mjDrink { get; set; }

        /// <summary>
        /// 来店者の前回呈茶実績
        /// </summary>
        public string dtTJisseki { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        public string mjRtMemo { get; set; }

        /// <summary>
        /// テーブル情報
        /// </summary>
        public List<CustomerDetailsVisitorMemoTableInfo> TableInfo { get; set; }
    }

    /// <summary>
    /// 顧客詳細のToDo担当者を扱うクラス
    /// </summary>
    public class CustomerDetailsVisitorMemoTableInfo
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsVisitorMemoTableInfo()
        {
        }
    }


}
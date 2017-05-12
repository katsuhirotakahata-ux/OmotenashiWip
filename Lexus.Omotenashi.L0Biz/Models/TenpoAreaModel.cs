using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 店内空き情報取得
    /// </summary>
    public class TenpoAreaModel
    {
        #region 戻り値クラス

        #region 店内空き情報取得（エリア単位）
        /// <summary>
        /// 店内エリア空き情報配列
        /// </summary>
        public class FreeAreaData
        {
            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string Cd;

            /// <summary>
            /// エリア名称
            /// </summary>
            public string Name;

            /// <summary>
            /// 満席フラグ（0：使用可能、1：満席）
            /// </summary>
            public int FullFlg;

            /// <summary>
            /// 使用中テーブル数
            /// </summary>
            public int UsingTable;

            /// <summary>
            /// 空きテーブル数
            /// </summary>
            public int EmptyTable;
        }

        /// <summary>
        /// 店内空きエリアクラス
        /// </summary>
        public class AreaCapacity
        {
            /// <summary>
            /// 処理結果
            /// </summary>
            public int Result;

            /// <summary>
            /// 店内エリア空き情報配列
            /// </summary>
            public FreeAreaData[] FreeAreaData;
        }
        #endregion

        #region 店内空き情報取得（テーブル単位）
        /// <summary>
        /// テーブル情報クラス
        /// </summary>
        public class TableData
        {
            /// <summary>
            /// 人掛数
            /// </summary>
            public int Steat;

            /// <summary>
            /// 使用中テーブル数
            /// </summary>
            public int UsingTable;

            /// <summary>
            /// 空きテーブル数
            /// </summary>
            public int EmptyTable;
        }

        /// <summary>
        /// 店内エリア情報クラス
        /// </summary>
        public class AreaData
        {
            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string Cd;

            /// <summary>
            /// エリア名称
            /// </summary>
            public string Name;

            /// <summary>
            /// 満席フラグ（0：使用可能、1：満席）
            /// </summary>
            public int FullFlg;

            /// <summary>
            /// テーブル情報クラス
            /// </summary>
            public TableData[] TableData;
        }

        /// <summary>
        /// 店内空きテーブルクラス
        /// </summary>
        public class TableCapacity
        {
            /// <summary>
            /// 処理結果
            /// </summary>
            public int Result;

            /// <summary>
            /// 店内エリア空き情報配列
            /// </summary>
            public AreaData[] AreaData;
        }
        #endregion

        #region 店内空き情報取得（設定対象テーブル単位）
        /// <summary>
        /// 空テーブル情報クラス
        /// </summary>
        public class TableEmptyData
        {
            /// <summary>
            /// 空きテーブル数
            /// </summary>
            public int? EmptyTable;
        }

        /// <summary>
        /// 店内エリア情報クラス
        /// </summary>
        public class AreaEmptyData
        {
            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string Cd;

            /// <summary>
            /// エリア名称
            /// </summary>
            public string Name;

            /// <summary>
            /// テーブル情報クラス
            /// </summary>
            public TableEmptyData[] TableEmptyData;
        }

        /// <summary>
        /// 表示順番情報クラス
        /// </summary>
        public class SortData
        {
            /// <summary>
            /// 人掛数
            /// </summary>
            public int Seats;
        }

        /// <summary>
        /// 店内空きテーブルクラス
        /// </summary>
        public class AreaEmpty
        {
            /// <summary>
            /// 処理結果
            /// </summary>
            public int Result;

            /// <summary>
            /// 表示順番情報配列
            /// </summary>
            public SortData[] SortData;

            /// <summary>
            /// 店内エリア空き情報配列
            /// </summary>
            public AreaEmptyData[] AreaEmptyData;
        }
        #endregion

        #endregion
    }
}

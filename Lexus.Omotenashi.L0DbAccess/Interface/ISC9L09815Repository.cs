using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09815_その他目的データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09815Repository
    {
        /// <summary>
        /// その他目的入力補助マスタよりその他目的情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的情報リスト</returns>
        DataTable GetSonoteMokutekiInfoList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// その他目的入力補助マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteSonotaMokutekiMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        /// その他目的コードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的コード</returns>
        string GetCdSMokuteki(string cdKaisya, string cdTenpo);

        /// <summary>
        /// その他目的入力補助マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSMokuteki">その他目的コード</param>
        /// <param name="mjText">ボタン名称</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int CreateSonotaMokutekiMaster(string cdKaisya, string cdTenpo, string cdSMokuteki, string mjText, string mjValue, string cdSort);
    }
}

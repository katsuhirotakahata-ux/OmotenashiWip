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
    /// SC9L09805_ご用命設定データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09805Repository
    {
        /// <summary>
        /// ご用命入力補助マスタよりご用命情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命情報リスト</returns>
        DataTable GetGoyoumeiInfoList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命入力補助マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei);

        /// <summary>
        /// ご用命リストを更新(固定選択項目をフリー項目へ変更)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>処理結果件数</returns>
        int ChangeFreeItemGoyoumeiList(string cdKaisya, string cdTenpo, string cdGoyomei);

        /// <summary>
        /// ご用命入力補助マスタよりご用命情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>ご用命情報</returns>
        DataTable GetGoyoumeiInfo(string cdKaisya, string cdTenpo, string cdGoyomei);

        /// <summary>
        /// ご用命コードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命コード</returns>
        string GetGoyoumeiCode(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命入力補助マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int UpdateGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei, string mjValue, string cdSort);

        /// <summary>
        /// ご用命入力補助マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int CreateGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei, string mjValue, string cdSort);
    }
}

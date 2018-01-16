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
    /// SC9L09806_メモ設定データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09806Repository
    {
        /// <summary>
        /// 申し送り入力マスタよりメモ情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メモ情報リスト</returns>
        DataTable GetMemoInfoList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 申し送り入力マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteMemoMaster(string cdKaisya, string cdTenpo, string cdMousi);

        /// <summary>
        /// 申し送りリストを更新(固定選択項目をフリー項目へ変更)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>処理結果件数</returns>
        int ChangeFreeItemMemoList(string cdKaisya, string cdTenpo, string cdMousi);

        /// <summary>
        /// 申し送り入力マスタよりメモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>ご用命情報</returns>
        DataTable GetMemoInfo(string cdKaisya, string cdTenpo, string cdMousi);

        /// <summary>
        /// 申し送りコードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命コード</returns>
        string GetMemoCode(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 申し送り入力マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int UpdateMemoMaster(string cdKaisya, string cdTenpo, string cdMousi, string mjValue, string cdSort);

        /// <summary>
        /// 申し送り入力マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int CreateMemoMaster(string cdKaisya, string cdTenpo, string cdMousi, string mjValue, string cdSort);
    }
}

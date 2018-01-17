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
    /// SC9L09807_留意事項設定データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09807Repository
    {
        /// <summary>
        /// 留意事項入力マスタより留意事項情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項情報リスト</returns>
        DataTable GetRyuuiInfoList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 留意事項入力マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteRyuuiMaster(string cdKaisya, string cdTenpo, string cdRyuui);

        /// <summary>
        /// おもてなし_留意事項を更新(固定選択項目をフリー項目へ変更)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <returns>処理結果件数</returns>
        int ChangeFreeItemOmotenashiRyuui(string cdKaisya, string cdTenpo, string cdRyuui);

        /// <summary>
        /// 留意事項入力マスタより留意事項情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <returns>留意事項情報</returns>
        DataTable GetRyuuiInfo(string cdKaisya, string cdTenpo, string cdRyuui);

        /// <summary>
        /// 留意事項コードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項コード</returns>
        string GetRyuuiCode(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 留意事項入力マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int UpdateRyuuiMaster(string cdKaisya, string cdTenpo, string cdRyuui, string mjValue, string cdSort);

        /// <summary>
        /// 留意事項入力マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        int CreateRyuuiMaster(string cdKaisya, string cdTenpo, string cdRyuui, string mjValue, string cdSort);
    }
}

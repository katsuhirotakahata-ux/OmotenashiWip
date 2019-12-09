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
    /// SC9L09814_フロアレイアウト設定マスメンデータアクセスのインターフェース
    /// </summary>
    public interface ISC9L09814Repository
    {

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<TabM_DTO> GetTabMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        IEnumerable<TenpoAreaM_DTO> GetAreaMaster(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);

        /// <summary>
        /// フロアマスタの退店フラグ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        bool GetFloorTaiten(string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// エリアテーブルマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        IEnumerable<TenpoAreaTableM_DTO> GetAreaTableMaster(string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// エリアテーブルマスタの最終更新日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        string GetAreaTableMasterKosin(string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        IEnumerable<FloorLayoutM_DTO> GetLayoutMaster(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);

        /// <summary>
        /// レイアウトマスタ最終更新日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        string GetLayoutMasterKosin(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);

        /// <summary>
        /// エリアテーブルマスタの新規追加
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="dto">エリアテーブル</param>
        int InsertAreaTableMaster(DbTransaction tran, TenpoAreaTableM_DTO dto);

        /// <summary>
        /// エリアテーブルマスタ削除
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        int DeleteAreaTableMaster(DbTransaction tran, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);

        /// <summary>
        /// レイアウトマスタの新規追加
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="dto">レイアウトマスタ</param>
        int InsertLayoutMaster(DbTransaction tran, FloorLayoutM_DTO dto);

        /// <summary>
        /// レイアウトマスタ削除
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        int DeleteLayoutMaster(DbTransaction tran, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);
    }
}

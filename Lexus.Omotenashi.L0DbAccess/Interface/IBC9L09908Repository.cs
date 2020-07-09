using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// スタッフデータ削除リポジトリインターフェース
    /// </summary>
    public interface IBC9L09908Repository
    {

        /// <summary>
        /// 重複したスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>重複したスタッフのリスト</returns>
        List<DeleteStaffDTO> GetDuplicatedStaff(string cdKaisya, string cdTenpo);

        /// <summary>
        /// スタッフを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>削除件数</returns>
        int DeleteStaff(string cdKaisya, string cdSyain);

        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、ダミーログインマスタDBに存在するスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取得スタッフのリスト</returns>
        List<BC9L09908DTO> GetDeleteDummyLogin(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、スタッフ付加DBに存在するスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取得スタッフのリスト</returns>
        List<BC9L09908DTO> GetDeleteStaffAdd(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ダミーログインマスタスタッフ削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>削除件数</returns>
        int DeleteDummyLogin(string cdKaisya, string cdSyain, string cdTenpo);

        /// <summary>
        /// スタッフ付加情報削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>削除件数</returns>
        int DeleteStaffAdd(string cdKaisya, string cdSyain, string cdTenpo);

    }
}

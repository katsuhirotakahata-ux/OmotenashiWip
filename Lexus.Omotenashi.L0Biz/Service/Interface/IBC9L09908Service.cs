using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// スタッフデータ削除サービスインターフェース
    /// </summary>
    public interface IBC9L09908Service
    {
        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBに同一のスタッフが存在する場合、スタッフマスタDBから該当のスタッフを削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        void DeleteDuplicatedStaff(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、ダミーログインマスタDBかスタッフ付加DBに存在するスタッフを削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        void DeleteNotExistStaff(string cdKaisya, string cdTenpo);


    }
}

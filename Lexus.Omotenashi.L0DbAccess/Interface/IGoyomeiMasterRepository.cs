using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ご用命入力補助マスタリポジトリインターフェース
    /// </summary>
    public interface IGoyomeiMasterRepository
    {
        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命入力補助マスタリスト</returns>
        List<GoyomeiMasterDTO> GetGoyomeiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyoumei">ご用命コード</param>
        /// <returns>ご用命入力補助マスタ情報</returns>
        GoyomeiMasterDTO GetGoyomeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei);
    }
}

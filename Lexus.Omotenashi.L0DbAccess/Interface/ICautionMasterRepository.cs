using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 留意事項入力マスタリポジトリインターフェース
    /// </summary>
    public interface ICautionMasterRepository
    {
        /// <summary>
        /// 留意事項入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項入力マスタリスト</returns>
        List<CautionMasterDTO> GetCautionMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 留意事項入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRyuui">留意事項コード</param>
        /// <returns>留意事項入力マスタ</returns>
        CautionMasterDTO GetCautionMaster(string cdKaisya, string cdTenpo, string cdRyuui);
    }
}

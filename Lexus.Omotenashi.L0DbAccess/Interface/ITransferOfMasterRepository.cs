using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 申し送り入力マスタリポジトリインターフェース
    /// </summary>
    public interface ITransferOfMasterRepository
    {
        /// <summary>
        /// 申し送り入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>申し送り入力マスタリスト</returns>
        List<TransferOfMasterDTO> GetTransferOfMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 申し送り入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送りコード</param>
        /// <returns>申し送り入力マスタ</returns>
        TransferOfMasterDTO GetTransferOfMaster(string cdKaisya, string cdTenpo, string cdMousi);
    }
}

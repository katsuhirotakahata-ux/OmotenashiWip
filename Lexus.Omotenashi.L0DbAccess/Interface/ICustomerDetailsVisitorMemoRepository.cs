using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICustomerDetailsVisitorMemoRepository
    {

        /// <summary>
        /// 店内テーブル情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<CustomerDetailsVisitorMemoTableInfoDTO> GetTableInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        CustomerDetailsVisitorMemoVisitorInfoDTO GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId);

        /// <summary>
        /// チップ情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        CustomerDetailsVisitorMemoChipInfoDTO GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者情報を登録
        /// </summary>
        /// <param name="cstmrId"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        int SetVisitorMemo(decimal cstmrId, string memo);

    }
}

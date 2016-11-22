using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICustomerDetailsVisitorMemoService
    {

        /// <summary>
        /// チップ/来店者/情報を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        CustomerDetailsVisitorMemoModel GetVisitorChipInfo(string CdKaisya, string CdTenpo, decimal CstmrId, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <returns></returns>
        CustomerDetailsVisitorMemoVisitorInfo GetVisitorInfo(string CdKaisya, string CdTenpo, decimal CstmrId);

        /// <summary>
        /// 来店者メモ情報を登録
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="visitorMemo"></param>
        /// <returns></returns>
        int SetVisitorMemoInfo(string cdKaisya, string cdTenpo, List<CustomerDetailsVisitorMemoVisitorInfo> visitorMemo);

    }
}

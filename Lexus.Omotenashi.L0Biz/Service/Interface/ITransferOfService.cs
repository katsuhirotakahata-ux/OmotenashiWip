using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITransferOfService
    {
        TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode);
        string CommitTransferOfList(TransferOfListModel modelList);
        string GetCdUkest(decimal cdRtt);

        /// <summary>
        /// 申し送り入力マスタ（メモマスタ）を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>申し送り入力マスタリスト</returns>
        List<TransferOfMasterDTO> GetMasterList(string cdKaisya, string cdTenpo);

    }
}

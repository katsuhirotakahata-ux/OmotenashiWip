using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICautionService
    {
        CautionListModel LoadCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, int editMode);
        string CommitCautionList(CautionListModel modelList);

        /// <summary>
        /// 留意事項入力マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項入力マスタリスト</returns>
        List<CautionMasterDTO> GetMasterList(string cdKaisya, string cdTenpo);
    }
}

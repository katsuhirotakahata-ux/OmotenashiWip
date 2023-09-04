using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetCopyBatchTargetTenpoRepository
    {
        /// <summary>
        /// 複製バッチ処理対象店舗取得
        /// </summary>
        List<CopyBatchTargetTenpoDTO> GetCopyBatchTargetTenpo();

        /// <summary>
        /// SYSDATE取得
        /// </summary>
        /// <returns>バッチ起動時刻</returns>
        List<CopyBatchStartDatetime> GetSysDate();
    }
}

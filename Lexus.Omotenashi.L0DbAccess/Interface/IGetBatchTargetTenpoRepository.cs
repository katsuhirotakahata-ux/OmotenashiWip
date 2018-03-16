using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetBatchTargetTenpoRepository
    {
        /// <summary>
        /// バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        List<BatchTargetTenpoDTO> GetBatchTargetTenpo(string cdProgram);
    }
}

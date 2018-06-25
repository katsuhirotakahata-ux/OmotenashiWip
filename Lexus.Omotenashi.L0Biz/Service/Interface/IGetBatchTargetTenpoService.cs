using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGetBatchTargetTenpoService
    {
        /// <summary>
        /// バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        /// <param name="kbEnable">有効フラグ</param>
        List<BatchTargetTenpoModel> GetBatchTargetTenpo(string cdProgram);

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGetCopyBatchTargetTenpoService
    {
        /// <summary>
        /// SYSDATE取得
        /// </summary>
        /// <returns>バッチ起動時刻</returns>
        DateTime GetSysDate();

        /// <summary>
        /// 複製バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        List<CopyBatchTargetTenpoModel> GetCopyBatchTargetTenpo(string cdProgram);

    }
}

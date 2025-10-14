using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09801_マスタメンテメニューデータアクセスのインターフェース
    /// </summary>
    public interface ISC9L09801Repository
    {
        /// <summary>
        /// マスタメンテメニューを取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        DataTable GetMasterMaintMenu(string cdKaisya, string cdTenpo);
    }
}

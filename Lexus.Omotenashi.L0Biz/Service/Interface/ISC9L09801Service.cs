using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09801_マスタメンテメニュー画面サービス
    /// </summary>
    public interface ISC9L09801Service
    {
        /// <summary>
        /// マスタメンテメニューを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>マスタメンテメニュー</returns>
        List<SC9L09801MasterMaintMenu> GetMasterMaintMenu(string cdKaisya, string cdTenpo);
    }
}

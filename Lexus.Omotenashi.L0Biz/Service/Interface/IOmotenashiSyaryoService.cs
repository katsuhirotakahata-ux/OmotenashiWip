using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 車両基本操作APIインターフェース
    /// </summary>
    public interface IOmotenashiSyaryoService
    {
        /// <summary>
        /// おもてなし_車両基本の作成及び更新.
        /// </summary>
        /// <param name="Syaryo">おもてなし_車両基本Model</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CreateUpdate(OmotenashiSyaryoModel Syaryo);
    }
}

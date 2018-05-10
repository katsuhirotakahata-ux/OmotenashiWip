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

        /// <summary>
        /// リコール・キャンペーン有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>TRUE/FALSE</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        bool HasRecallSC(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// リコール有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>TRUE/FALSE</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        bool HasRecall(decimal CdVcl, decimal CdCstmr);
    }
}

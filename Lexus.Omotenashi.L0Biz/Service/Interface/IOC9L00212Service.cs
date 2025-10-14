using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// OC9L00212_受付情報部品 ビジネスロジックのインターフェース
    /// </summary>
    public interface IOC9L00212Service
    {
        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <returns></returns>
        OC9L00212Model Load(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd,
            string mokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime);

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        void Commit(OC9L00212Model model);
    }
}

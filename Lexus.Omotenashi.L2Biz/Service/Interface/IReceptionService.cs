using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// 受付共通処理サービスのインターフェース
    /// </summary>
    public interface IReceptionService
    {
        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="raihoId">来訪リストID</param>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="useKokyakuId">顧客ID(使用者)</param>
        /// <param name="raitenMokutekiCd">来店目的コード</param>
        /// <param name="matiazukariKbn">待ち預り区分</param>
        /// <param name="modoriDate">引渡し希望日時</param>
        /// <param name="uketukeId">受付ユーザーID</param>
        void ReceptionCompletion(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal raihoId, decimal syaryoId, decimal useKokyakuId, string raitenMokutekiCd, string matiazukariKbn, DateTime modori, string uketukeId);
    }
}

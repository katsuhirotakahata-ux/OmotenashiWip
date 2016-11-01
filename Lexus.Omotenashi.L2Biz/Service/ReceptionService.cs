using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz
{
    /// <summary>
    /// 受付共通処理サービス
    /// </summary>
    public class ReceptionService : BaseService<L2ServiceContext, L2DbAccessContext>, IReceptionService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public ReceptionService(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region MyRegion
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
        /// <param name="raitenMokutekiName">来店目的名称</param>
        /// <param name="matiazukariKbn">待ち預り区分</param>
        /// <param name="modoriDate">引渡し希望日</param>
        /// <param name="modoriTime">引渡し希望時</param>
        /// <param name="uketukeId">受付ユーザーID</param>
        public void ReceptionCompletion(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal syaryoId, decimal useKokyakuId
            , string raitenMokutekiCd, string raitenMokutekiName, string matiazukariKbn, string modoriDate, string modoriTime, string uketukeId)
        {
            ReceptionCompletionDTO dto = new ReceptionCompletionDTO()
            {
                KaisyaCd = kaisyaCd,
                TenpoCd = tenpoCd,
                RaitenTutiId = raitenTutiId,
                SyaryoId = syaryoId,
                UseKokyakuId = useKokyakuId,
                RaitenMokutekiCd = raitenMokutekiCd,
                RaitenMokutekiName = raitenMokutekiName,
                MatiazukariKbn = matiazukariKbn,
                ModoriDate = modoriDate,
                ModoriTime = modoriTime,
                UketukeId = uketukeId
            };

            this.DbContext.ReceptionRepository.ReceptionCompletion(dto);
        }
        #endregion
    }
}

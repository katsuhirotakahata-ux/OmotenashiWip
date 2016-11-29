using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVisitorChipService
    {
        /// <summary>
        /// お客様チップを複製、統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="gmblockCd"></param>
        /// <param name="oparationKb"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        void SetCopyChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal CstmrCd, decimal? ChipNo, string oparationKb);

        /// <summary>
        /// お客様チップを作成、削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        int SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, decimal RttCd, decimal CstmrCd);
    }
}

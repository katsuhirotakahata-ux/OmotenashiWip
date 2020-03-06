using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VisitorChip;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVisitorChipService
    {
        /// <summary>
        /// お客様チップを複製、統合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="operationKb">操作区分(0:コピー/1:統合)</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="areaCd">店内エリアコード</param>
        /// <returns></returns>
        CopyChipResult SetCopyChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? chipNo, string operationKb, string areaCd = null);

        /// <summary>
        /// お客様チップを作成、削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// お客様のコピーチップを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int DelVisitorCopyChip(CommonParameter cp, decimal rttCd, decimal chipno);

        /// <summary>
        /// お客様チップを作成、削除する(作成時の行先指定)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="floorCd"></param>
        /// <param name="tAreaCd"></param>
        /// <returns></returns>
        int SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, decimal rttCd, decimal cstmrCd, string tAreaCd);


        // おもてなし-1278 add start
        /// <summary>
        /// 戻り時間変更判定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="returnDate"></param>
        /// <param name="returnTime"></param>
        /// <returns>判定結果(true:変更なし false:変更あり)</returns>
        bool JudgeChangeReturnDate(string cdKaisya, string cdTenpo, decimal? RttCd, string returnDate, string returnTime);
        // おもてなし-1278 add end
    }
}

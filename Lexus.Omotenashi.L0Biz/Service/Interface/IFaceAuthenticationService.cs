using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IFaceAuthenticationService
    {
        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        string LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        string UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 顔画像情報の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        bool KaoHimodukeExclusiveCheck(decimal KaoTutiId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IOC9L00213Service
    {
        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        OC9L00213Model Load(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        OC9L00213Model Load(decimal vclCd, decimal cstmrCd);

        /// <summary>
        /// 未紐づけ顔画像情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="JogaiKaoTutiId">取得除外顔通知IDリスト</param>
        /// <returns></returns>
        OC9L00213Model GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, string[] JogaiKaoTutiId, string[] cameraCdList, string groupCd = null);

        /// <summary>
        /// 来店客リスト作成
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RelationVal">続柄コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        int InsertFaceDragRelationChip(string FaceNotifyId, string RelationVal, decimal RaitenTutiId);

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        int DelFaceChip(string FaceNotifyId, decimal RaitenTutiId);

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        List<decimal> GetRaitenKyakuList(decimal rttCd);
        
        /// <summary>
        /// 親画面への返却用情報を取得を取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        List<object> GetRetrunValue(decimal rttCd);
    }
}

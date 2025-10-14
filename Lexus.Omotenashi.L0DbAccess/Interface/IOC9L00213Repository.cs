using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00213Repository
    {
        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        List<OC9L00213DTO> GetOC9L00213(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 関係者情報を取得
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        List<OC9L00213DTO> GetOC9L00213_Kanren(decimal vclCd, decimal cstmrCd);

        /// <summary>
        /// 未紐づけ顔情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="JogaiKaoTutiId">取得除外顔通知IDリスト</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        List<OC9L00213DTO> GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, string[] JogaiKaoTutiId, string[] cameraCdList);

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
        /// 使用者の情報を取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        TVWL010TDTO GetSiyosyaInfo(decimal rttCd);

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        DataTable GetRaitenKyakuList(decimal rttCd);
    }
}

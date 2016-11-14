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
        List<OC9L00213DTO> GetOC9L00213(string kaisyaCd, string tenpoCd, decimal rttCd);

        int UpdateOC9L00213(List<OC9L00213DTO> list);

        List<OC9L00213DTO> GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd);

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
    }
}

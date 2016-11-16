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
        OC9L00213Model Load(string kaisyaCd, string tenpoCd, decimal rttCd);

        void Commit(OC9L00213Model model);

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

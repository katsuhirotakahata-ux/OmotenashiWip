using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Common
{

    #region シーケンス情報取得
    public interface IL3PushNotifyRepository
    {
        /// <summary>
        /// チップの情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        CHIP_INFO_DTO GetChipInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);

        /// <summary>
        /// ゲートカメラコードを取得する
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        string GetGateCameraCode(decimal rttID);
        
        /// <summary>
        /// お見送り顧客情報取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        SendOffInfo_DTO GetSendOffCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal noChip, decimal cstmrId);
        
        /// <summary>
        /// チップの区分を取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        string GetChipType(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId);

        /// <summary>
        /// 来店単位の在店客数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        decimal CountCustomer(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// SC名称を取得する
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        PUSH_STAFF_DTO GetSCName(decimal rttId);
    }
    #endregion
}

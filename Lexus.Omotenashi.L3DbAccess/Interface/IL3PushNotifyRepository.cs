using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Common
{
    #region シーケンス情報取得
    public interface IL3PushNotifyRepository
    {

        /// <summary>
        /// ゲートカメラコードを取得する
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        string GetGateCameraCode(decimal rttID);
    }
    #endregion
}

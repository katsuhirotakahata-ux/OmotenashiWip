using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IReservationService
    {
        /// <summary>
        /// 予約を元に来店通知を作成します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        void CreateNotifyVisit(decimal yoyakuCd);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L1Biz;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1Biz.Models;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    public interface IReservationRefreshBatchService
    {
        void ReservationRefresh(string strKaisya, string strTenpo, string strNow = null);
    }
}
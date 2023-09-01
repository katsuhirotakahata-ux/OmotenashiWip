using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICreateCopyReservationService
    {
        /// <summary>
        /// 予約複製
        /// </summary>
        /// <param name="CdFromKaisya">複製元会社コード</param>
        /// <param name="CdToKaisya">複製先会社コード</param>
        /// <param name="CdFromTenpo">複製元店舗コード</param>
        /// <param name="CdToTenpo">複製先店舗コード</param>
        /// <param name="MjMokuPrefix">来店目的プレフィックス</param>
        /// <param name="DtLastUpdate">前回起動日時</param>
        bool CreateCopyReservation(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, string mjMokuPrefix, DateTime dtLastUpdate, DateTime newDtLastUpdate);

    }
}

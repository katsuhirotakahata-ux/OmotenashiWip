using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IBC9L09909Service
    {
        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        bool CheckOnOmtnsSchedule(string cdKaisya);
    }
}

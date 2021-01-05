using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909Biz.Models;

namespace Lexus.Omotenashi.BC9L09909Biz.Interface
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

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
        /// バッチのパラメータチェック
        /// </summary>
        /// <param name="args"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        BC9L09909Model ChkParameter(string[] args, BC9L09909Model model);

        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        bool ChkOnOmtnsSchedule();
    }
}

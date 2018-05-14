using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// RFID紐づけ
    /// </summary>
    public interface ISC9L30918Service
    {

        /// <summary>
        /// 未使用RFIDタグ情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        SC9L30918Model GetRFIDList(string cdKaisya, string cdTenpo);
        
    }
}

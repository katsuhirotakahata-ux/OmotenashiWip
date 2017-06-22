using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public interface ISC9L00252Service
    {
        /// <summary>
        /// 洗車マスタの情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        SC9L00252Model GetVehicleMaster(CommonParameter cp);
    }
}

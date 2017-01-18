using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface
{
    public interface IL3VehicleService
    {
        /// <summary>
        /// 車両検索
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        IEnumerable<SC9L30402Model.CarInfo> SearchVehicle(CommonKey ck, string noSeiri);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Interface;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IL3VehicleService _L3VehicleService = null;
        public IL3VehicleService L3VehicleService
        {
            get { return _L3VehicleService ?? (_L3VehicleService = new L3VehicleService(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class L3VehicleService : BaseService<L3ServiceContext, L3DbAccessContext>, IL3VehicleService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public L3VehicleService(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 車両検索
        /// </summary>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.CarInfo> SearchVehicle(CommonKey ck, string noSeiri)
        {
            foreach (var row in DbContext.L3VehicleRepository.SearchVehicle(ck.KaisyaCd, ck.TenpoCd, noSeiri))
            {
                var ci = new SC9L30402Model.CarInfo();
                ci.carId = row.VehicleId;
                ci.parea = row.PAreaCd;
                ci.carNo = row.CarNumber;
                ci.carModel = row.CarModel;
                ci.carColor = row.CarColor;
                ci.rttId = row.CdRtt;
                ci.firstName = row.CustomerMei;
                ci.lastName = row.CustomerSei;
                yield return ci;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Lexus.Omotenashi.L0DbAccess.Interface;


namespace Lexus.Omotenashi.L0DbAccess
{
    public partial class L0DbAccessContext : BaseDbAccessContext
    {
        /* 来店者/同伴者ステータス  */
        private IVehicleWashMasterRepository _VehicleWashMaster;
        public IVehicleWashMasterRepository VehicleWashMaster
        {
            get { return _VehicleWashMaster ?? (_VehicleWashMaster = new VehicleWashMasterRepository(this)); }
        }
    }
}
namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashMasterRepository
    {
    }
}

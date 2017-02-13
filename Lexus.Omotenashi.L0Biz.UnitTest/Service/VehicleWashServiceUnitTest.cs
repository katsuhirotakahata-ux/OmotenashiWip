using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class VehicleWashServiceUnitTest
    {
        public class VehicleWashTestRepository : BaseRepository //,  IVehicleWashRepository
        {
            public VehicleWashTestRepository()
                : base(null)
            {
            }

            public int GetMaxWashNoAssign(string kaisyaCd, string tenpoCd, string ddWashPlan)
            {
                throw new NotImplementedException();
            }

            public int SetReserv(L0DbAccess.DTO.TVWL315T_DTO data)
            {
                throw new NotImplementedException();
            }

            public int UpdateReservCancel(string kaisyaCd, string tenpoCd, L0DbAccess.VehicleWashRepository.ResevCancelDiv div, string washPlan, int? no_wash, decimal? cdYoyaku, decimal? rttId)
            {
                throw new NotImplementedException();
            }

            public int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain, string statusFlg)
            {
                throw new NotImplementedException();
            }

            public IEnumerable<TVWL313T_DTO> GetVehicleWash(string cdKaisya, string cdTenpo, string cdSyain)
            {
                throw new NotImplementedException();
            }

            public List<WashHourMasterDTO> GetOneHourParameter(string kaisyaCd, string tenpoCd, string targetDate)
            {
                var result = Enumerable.Range(0, 23).Select(i =>
                {
                    return new WashHourMasterDTO()
                    {
                        DD_WASHPLAN = DateTime.Now.ToString("yyyyMMdd"),
                        NO_HOURSPEC = 4,
                        TM_WASHHOUR = i
                    };
                }).ToList();

                return result;
            }

            public List<L0DbAccess.DTO.WashInfoDTO> GetWashVehicleList(string kaisyaCd, string tenpoCd, string targetDate)
            {
                throw new NotImplementedException();
            }

            public List<L0DbAccess.DTO.SystemSettingDTO> GetSettingMaster(string kaisyaCd, string tenpoCd)
            {
                throw new NotImplementedException();
            }

            public int UpdateReservCancelVehicleStatus(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, string washPlan, int? no_wash)
            {
                throw new NotImplementedException();
            }

            public int UpdateReservCancelWorkActual(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, int workAct, string washPlan, int? no_wash)
            {
                throw new NotImplementedException();
            }
        }

        public class MockDbContext : BaseDbAccessContext
        {
            IVehicleWashRepository _vehicleWash = null;
            IVehicleWashRepository VehicleWash
            {
                get { return _vehicleWash; }// ?? (_vehicleWash = new VehicleWashTestRepository()); }
            }

            public MockDbContext()
                : base("MOCK")
            {
            }
        }

        [TestMethod]
        public void CreateTimeScheduleTest()
        {
            var l0context = new L0ServiceContext("MOCK");
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);
            var cdKaisya = "01";
            string cdTenpo = "77 ";
            string targetDate = DateTime.Now.ToString("yyyyMMdd");

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());
            
            var ret = accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;

            Assert.AreEqual(24, ret.Count);
        }

        [TestMethod]
        public void CreateWashPlanTest()
        {
            var l0context = new L0ServiceContext("MOCK");
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            // 引数
            var cdKaisya = "01";
            string cdTenpo = "77 ";
            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTimeAndGetFreeFrame;
            List<WashInfoDTO> targetList = new List<WashInfoDTO>();

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            // 予定無し
            var ret = accessor.Invoke("CreateWashPlan", cdKaisya, cdTenpo, targetDate, mode, targetList, null) as WashWaitList;

            Assert.AreEqual(null, ret.data);
        }
    }
}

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

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            // 予定無し
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTimeAndGetFreeFrame;
            List<WashInfoDTO> targetList = new List<WashInfoDTO>();
            targetList.Add(new WashInfoDTO()
            {
                CD_RTT = 0,
                CD_VCL = 0,
                CD_YOYAKU = 0,
                DD_WASHPLAN = targetDate,
                delete = false,
                DT_WORKCOMP = DateTime.Now,
                DT_WORKSTART = DateTime.Now.AddMinutes(-10),
                KB_RESERV = "01",
                NO_WASH = 1
            });
            VehicleWashReservationInfo reserv = new VehicleWashReservationInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 0,
                    rttId = 0,
                    WashCompleteTime = DateTime.Now,
                    yoyakuId = 0
                };
            var ret = accessor.Invoke("CreateWashPlan", cdKaisya, cdTenpo, targetDate, mode, targetList, reserv) as WashWaitList;

            Assert.AreEqual(null, ret.data);
        }

        [TestMethod]
        public void GetFreeWashFrameTest()
        {
            var l0context = new L0ServiceContext("MOCK");
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var cdKaisya = "01";
            string cdTenpo = "77 ";
            string targetDate = DateTime.Now.ToString("yyyyMMdd");

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            // 引数
            List<TimeTable> timeSchedule =
                accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTimeAndGetFreeFrame;
            VehicleWashReservationInfo reservData = new VehicleWashReservationInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 0,
                    rttId = 0,
                    WashCompleteTime = DateTime.Now,
                    yoyakuId = 0
                };

            WashWaitInfo ret = accessor.Invoke("GetFreeWashFrame", timeSchedule, mode, reservData) as WashWaitInfo;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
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
            DateTime baseDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0);
            foreach (var i in Enumerable.Range(0, 10))
            {
                targetList.Add(new WashInfoDTO()
                {
                    CD_RTT = 0,
                    CD_VCL = 0,
                    CD_YOYAKU = 0,
                    DD_WASHPLAN = targetDate,
                    delete = false,
                    DT_WORKSTART = baseDate.AddMinutes(-20 - 20 * i),
                    DT_WORKCOMP = baseDate.AddMinutes(-20 * i).AddSeconds(-1),
                    KB_RESERV = "01",
                    NO_WASH = 1
                });
            }
            foreach (var i in Enumerable.Range(11, 10))
            {
                targetList.Add(new WashInfoDTO()
                {
                    CD_RTT = 0,
                    CD_VCL = 0,
                    CD_YOYAKU = 0,
                    DD_WASHPLAN = targetDate,
                    delete = false,
                    DT_WORKSTART = baseDate.AddMinutes(-20 - 20 * i),
                    DT_WORKCOMP = baseDate.AddMinutes(-20 * i).AddSeconds(-1),
                    KB_RESERV = "02",
                    NO_WASH = 1
                });
            }
            VehicleWashReservInfo reserv = new VehicleWashReservInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 0,
                    rttId = 0,
                    WashCompleteTime = DateTime.Now,
                    yoyakuId = 0
                };
            var ret = accessor.Invoke("CreateWashPlan", cdKaisya, cdTenpo, targetDate, mode, targetList) as WashWaitList;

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
            VehicleWashReservInfo reservData = new VehicleWashReservInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 1,
                    rttId = 0,
                    WashCompleteTime = DateTime.Now,
                    yoyakuId = 0
                };

            WashWaitInfo ret = accessor.Invoke("GetFreeWashFrame", mode, timeSchedule, reservData) as WashWaitInfo;
        }

        [TestMethod]
        public void GetFixedWashFrameTest()
        {
            var l0context = new L0ServiceContext("MOCK");
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var cdKaisya = "01";
            string cdTenpo = "77 ";
            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            
            // 引数
            List<TimeTable> timeSchedule =
                accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTimeAndGetFreeFrame;
            string div = "0";
            VehicleWashReservInfo reservData = new VehicleWashReservInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 1m,
                    kbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                    rttId = null,
                    WashCompleteTime = DateTime.Now,
                    yoyakuId = 0
                };

            WashWaitInfo ret =
                accessor.Invoke("GetFixedWashFrame", timeSchedule, mode, div, reservData) as WashWaitInfo;            
        }

        [TestMethod]
        public void SetFixedReservWashTest()
        {
            var l0context = new L0ServiceContext("MOCK");
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            // 引数
            string cdKaisya = "01";
            string cdTenpo = "77 ";
            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            int washNo = (int)accessor.Invoke("GetNextWashNo", cdKaisya, cdTenpo, targetDate);
            SetReservWashInfo setData = new SetReservWashInfo()
                {
                    cdKaisya = "01",
                    cdTenpo = "77 ",
                    cdVcl = 1,
                    kbLink = "0",
                    kbScSuport = "0",
                    Result = 0,
                    rttId = null,
                    WaitTime = 90,
                    WashDate = DateTime.Now.ToString("yyyyMMdd"),
                    WashEndTime = DateTime.Now,
                    WashNo = washNo,
                    WashStartTime = DateTime.Now.AddMinutes(-20),
                    yoyakuId = null
                };
            string div = "0";

            int ret =
                (int)accessor.Invoke("SetFixedReservWash", setData, div);

            accessor.Invoke("SetReservWashCancel", cdKaisya, cdTenpo, "0", 1, null, null);
        }
    }
}

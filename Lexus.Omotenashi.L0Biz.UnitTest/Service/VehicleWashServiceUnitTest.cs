using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service {
    [TestClass]
    public class VehicleWashServiceUnitTest
    {
        // 引数
        private string cdKaisya = "02";
        private string cdTenpo = "108";

        private L0ServiceContext l0context = new L0ServiceContext("MOCK");

        [TestMethod]
        public void CreateTimeScheduleTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);
            string targetDate = DateTime.Now.ToString("yyyyMMdd");

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            var ret = accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;

            Assert.AreEqual(24, ret.Count);
        }

        [TestMethod]
        public void CreateWashPlanTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            // 引数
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
                    DT_WORKCOMP = baseDate.AddMinutes(-20 * i),
                    KB_RESERV = L3Constant.DB.KB_RESERV.FREE,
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
                    DT_WORKCOMP = baseDate.AddMinutes(-20 * i),
                    KB_RESERV = L3Constant.DB.KB_RESERV.RESERV,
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
            var ret = accessor.Invoke("CreateWashPlan", cdKaisya, cdTenpo, DateTime.Now, mode, targetList) as WashWaitList;

            Assert.AreNotEqual(null, ret.data);
        }

        [TestMethod]
        public void GetFreeWashFrameTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            string targetDate = DateTime.Now.ToString("yyyyMMdd");

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            // 引数
            List<TimeTable> timeSchedule =
                accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;
            //timeSchedule[10].schedule.Last().data.Add(new WashInfoDTO());
            //timeSchedule[11].schedule.First().data.Add(new WashInfoDTO());
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTime;
            VehicleWashReservInfo reservData = new VehicleWashReservInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = 6,
                    rttId = 0,
                    WashCompleteTime = new DateTime(2017, 2, 16, 12, 00, 00),
                    yoyakuId = 0
                };

            WashWaitInfo ret = accessor.Invoke("GetFreeWashFrame", mode, timeSchedule, reservData) as WashWaitInfo;
        }

        [TestMethod]
        public void GetFixedWashFrameTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            
            // 引数
            List<TimeTable> timeSchedule =
                accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashReserv;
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
                accessor.Invoke("GetFixedWashFrame", mode, timeSchedule, div, reservData) as WashWaitInfo;            
        }

        [TestMethod]
        public void SetFixedReservWashTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            decimal cdVcl = 1;

            // 引数
            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            int washNo = (int)accessor.Invoke("GetNextWashNo", cdKaisya, cdTenpo, targetDate);
            SetReservWashInfo setData = new SetReservWashInfo()
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo,
                    cdVcl = cdVcl,
                    kbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                    kbScSuport = L3Constant.DB.KB_SCSUPPORT.NONE,
                    Result = 0,
                    rttId = null,
                    WaitTime = 90,
                    WashDate = DateTime.Now.ToString("yyyyMMdd"),
                    WashEndTime = DateTime.Now,
                    WashNo = washNo,
                    WashStartTime = DateTime.Now.AddMinutes(-20),
                    yoyakuId = null
                };
            string div = "1";

            int ret =
                (int)accessor.Invoke("SetFixedReservWash", setData, div);

            ret = (int)accessor.Invoke("SetReservWashCancel", cdKaisya, cdTenpo, cdVcl, targetDate, washNo);
        }

        [TestMethod]
        public void GetWashWaitTimeTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            int ret =
                (int)accessor.Invoke("GetWashWaitTime", cdKaisya, cdTenpo);
            Assert.AreNotEqual(0, ret);
        }

        [TestMethod]
        public void SetWorkStartTimeTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            string targetDate = DateTime.Now.ToString("yyyyMMdd");
            var tt = accessor.Invoke("CreateTimeSchedule", cdKaisya, cdTenpo, targetDate) as List<TimeTable>;

            var dto = new WashInfoDTO()
                {
                    CD_RTT = 1,
                    CD_VCL = 1,
                    CD_YOYAKU = 1,
                    cstmrInfo = new WashCustomerInfo(),
                    DD_WASHPLAN = targetDate,
                    delete = false,
                    DT_WORKCOMP = DateTime.Now,
                    KB_RESERV = L3Constant.DB.KB_RESERV.FREE
                };
            var ret = (WashInfoDTO)accessor.Invoke("SetWorkStartTime", tt, dto);
        }

        [TestMethod]
        public void SetReservDetailTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            decimal cdVcl = 1;
            decimal cdYoyaku = 1;
            DateTime target = new DateTime(2017, 2, 15, 17, 57, 0);

            var ret = accessor.Invoke("SetReservDetail", cdKaisya, cdTenpo, cdVcl, cdYoyaku, target) as WashWaitInfo;
            var ret2 = accessor.Invoke("SetReservDetail", cdKaisya, cdTenpo, cdVcl, cdYoyaku, target) as WashWaitInfo;
        }

        [TestMethod]
        public void  SetReservWashTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);
            string div = "1";
            decimal cdVcl = 30;
            decimal? cdYoyaku = 1;
            decimal? rttId = 137;

            var ret = (WashWaitInfo)accessor.Invoke("SetReservWash", cdKaisya, cdTenpo, div, cdVcl, cdYoyaku, rttId, DateTime.Now);
        }

        /// <summary>
        /// 
        /// </summary>
        [TestMethod]
        public void SetReservWashKeepTest()
        {
            l0context.Start();

            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);
            string div = "1";
            decimal cdVcl = 30;
            decimal? cdYoyaku = 1;
            decimal? rttId = 137;
            var target = new DateTime(2017, 2, 21, 12, 12, 0);
            var target2 = new DateTime(2017, 2, 21, 11, 59, 0);

            var ret1 = accessor.Invoke("SetReservWash", cdKaisya, cdTenpo, div, cdVcl, cdYoyaku, rttId, target) as WashWaitInfo;

            var ret2 = accessor.Invoke("SetReservWashKeep", cdKaisya, cdTenpo, div, cdVcl, cdYoyaku, rttId, target) as WashWaitInfo;
            var ret3 = accessor.Invoke("SetReservWashKeep", cdKaisya, cdTenpo, div, cdVcl+1, cdYoyaku+1, rttId+1, target2) as WashWaitInfo;
            var ret4 = accessor.Invoke("SetReservWashKeep", cdKaisya, cdTenpo, div, cdVcl+2, cdYoyaku+2, rttId+2, target) as WashWaitInfo;
            var ret5 = accessor.Invoke("SetReservWashKeep", cdKaisya, cdTenpo, div, cdVcl+3, cdYoyaku+3, rttId+3, target) as WashWaitInfo;

            l0context.Abort();
        }

        [TestMethod]
        public void GetVehicleWipeListTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var ret = (List<WashWaitVehicleInfo>)accessor.Invoke("GetVehicleWipeList", cdKaisya, cdTenpo, "234567");
        }

        [TestMethod]
        public void GetVehicleWashListTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var ret = (List<WashWaitVehicleInfo>)accessor.Invoke("GetVehicleWashList", cdKaisya, cdTenpo, "1");
        }
    }
}

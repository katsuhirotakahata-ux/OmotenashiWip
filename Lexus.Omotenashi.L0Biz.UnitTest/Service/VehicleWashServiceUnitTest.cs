using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models.Table;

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

        #region データ生成
        /// <summary>
        /// テストデータ
        /// 無料枠が連続している
        /// </summary>
        /// <returns></returns>
        private List<WashInfoDTO> CreateCase2()
        {
            string targetDate = "20170401";
            var case2 = new List<WashInfoDTO>();
            case2.Add(new WashInfoDTO()
            {
                NoWash = 2,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 0, 0),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            case2.Add(new WashInfoDTO()
            {
                NoWash = 1,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            return case2;
        }

        /// <summary>
        /// テストデータ
        /// 予約分のみ
        /// </summary>
        /// <returns></returns>
        private List<WashInfoDTO> CreateCase3()
        {
            string targetDate = "20170401";
            var case3 = new List<WashInfoDTO>();
            case3.Add(new WashInfoDTO()
            {
                NoWash = 1,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 0, 0),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            case3.Add(new WashInfoDTO()
            {
                NoWash = 2,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            return case3;
        }

        /// <summary>
        /// テストデータ
        /// 無料・予約混在
        /// </summary>
        /// <returns></returns>
        private List<WashInfoDTO> CreateCase4()
        {
            string targetDate = "20170401";
            var case4 = new List<WashInfoDTO>();
            case4.Add(new WashInfoDTO()
            {
                NoWash = 1,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 0, 0),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            case4.Add(new WashInfoDTO()
            {
                NoWash = 2,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            case4.Add(new WashInfoDTO()
            {
                NoWash = 3,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 11, 15, 0),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            case4.Add(new WashInfoDTO()
            {
                NoWash = 4,
                CdRtt = 0,
                CdVcl = 0,
                CdYoyaku = 0,
                DdWashplan = targetDate,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            return case4;
        }

        /// <summary>
        /// 予約が連続しているケース
        /// </summary>
        /// <returns></returns>
        private List<WashInfoDTO> CreateCase5()
        {
            var list = new List<WashInfoDTO>();
            list.Add(new WashInfoDTO()
            {
                NoWash = 1,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 0, 0),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 2,
                DtWorkComp = new DateTime(2017, 4, 1, 10, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.FREE,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 3,
                DtWorkComp = new DateTime(2017, 4, 1, 11, 15, 0),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 4,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 5,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 7, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 6,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 37, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 7,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 45, 0),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            list.Add(new WashInfoDTO()
            {
                NoWash = 8,
                DtWorkComp = new DateTime(2017, 4, 1, 15, 52, 30),
                KbReserv = L3Constant.DB.KB_RESERV.RESERV,
            });
            return list;
        }
        #endregion

        [TestMethod]
        public void CreateWashPlanTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            // 引数
            string targetDate = "20170401";

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            List<WashHourMasterDTO> tt = new List<WashHourMasterDTO>();
            foreach (var i in Enumerable.Range(0, 24))
            {
                tt.Add(new WashHourMasterDTO() { TmWashHour = i, DdWashplan = targetDate, NoHourSpec = 8 });
            }

            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTimeAndGetFreeFrame;

            // ケース1:予約0件
            List<TimeTable> timeSchedule1 =
                accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
            var case1 = new List<WashInfoDTO>();
            var ret1 = accessor.Invoke("CreateWashPlan", timeSchedule1, new DateTime(2017, 4, 1, 11, 0, 0), mode, case1) as WashWaitList;
            Assert.AreEqual(0, ret1.Data.Count);
            
            // ケース2:無料枠は現在時以降の空き枠に入れる & 受付順(洗車No)を維持する
            List<TimeTable> timeSchedule2 =
                accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
            var case2 = CreateCase2();
            var ret2 = accessor.Invoke("CreateWashPlan", timeSchedule2, new DateTime(2017, 4, 1, 11, 0, 0), mode, case2) as WashWaitList;
            Assert.AreEqual(1, ret2.TimeTable[11].Schedule[1].Data[0].NoWash);
            Assert.AreEqual(2, ret2.TimeTable[11].Schedule[2].Data[0].NoWash);

            // ケース3:遅れた予約枠は現在時以降の空き枠に入れる
            List<TimeTable> timeSchedule3 =
                accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
            var case3 = CreateCase3();
            var ret3 = accessor.Invoke("CreateWashPlan", timeSchedule3, new DateTime(2017, 4, 1, 11, 0, 0), mode, case3) as WashWaitList;
            Assert.AreEqual(1, ret3.TimeTable[11].Schedule[1].Data[0].NoWash);
            Assert.AreEqual(2, ret3.TimeTable[11].Schedule[2].Data[0].NoWash);

            // ケース4:予約枠は固定
            List<TimeTable> timeSchedule4 =
                accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
            var case4 = CreateCase4();
            var ret4 = accessor.Invoke("CreateWashPlan", timeSchedule4, new DateTime(2017, 4, 1, 11, 0, 0), mode, case4) as WashWaitList;
            Assert.AreEqual(3, ret4.TimeTable[11].Schedule[1].Data[0].NoWash);
            Assert.AreEqual(1, ret4.TimeTable[11].Schedule[2].Data[0].NoWash);
            Assert.AreEqual(2, ret4.TimeTable[11].Schedule[3].Data[0].NoWash);

            // ケース5:遅れた予約枠は無料よりも先に空き枠に埋める
            List<TimeTable> timeSchedule5 =
                accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
            var case5 = CreateCase5();
            var ret5 = accessor.Invoke("CreateWashPlan", timeSchedule5, new DateTime(2017, 4, 1, 14, 55, 0), mode, case5) as WashWaitList;
            Assert.AreEqual(4, ret5.TimeTable[15].Schedule[0].Data[0].NoWash);
            Assert.AreEqual(5, ret5.TimeTable[15].Schedule[0].Data[1].NoWash);
            Assert.AreEqual(3, ret5.TimeTable[15].Schedule[1].Data[0].NoWash);
            Assert.AreEqual(1, ret5.TimeTable[15].Schedule[2].Data[0].NoWash);
            Assert.AreEqual(2, ret5.TimeTable[15].Schedule[3].Data[0].NoWash);
            Assert.AreEqual(6, ret5.TimeTable[15].Schedule[4].Data[0].NoWash);
            Assert.AreEqual(7, ret5.TimeTable[15].Schedule[5].Data[0].NoWash);
            Assert.AreEqual(8, ret5.TimeTable[15].Schedule[6].Data[0].NoWash);
        }

        /// <summary>
        /// 待ち時間計算処理テスト
        /// </summary>
        [TestMethod]
        public void GetFreeWashFrameTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            string targetDate = "20170401";

            // L0DbContextクラスでないと駄目
            //baseAccessor.SetField("_dbContext", new MockDbContext());

            // 引数
            List<WashHourMasterDTO> tt = new List<WashHourMasterDTO>();
            foreach (var i in Enumerable.Range(0, 24))
            {
                tt.Add(new WashHourMasterDTO() { TmWashHour = i, DdWashplan = targetDate, NoHourSpec = 8 });
            }
            VehicleWashService.WashListType mode = VehicleWashService.WashListType.WashWaitTime;
            var case4 = CreateCase4();

            // ケース1
            {
                var date1 = new DateTime(2017, 4, 1, 11, 0, 0);
                List<TimeTable> timeSchedule =
                    accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
                var plan = accessor.Invoke("CreateWashPlan", timeSchedule, date1, mode, case4) as WashWaitList;
                VehicleWashReservInfo reservData = new VehicleWashReservInfo()
                    {
                        CdKaisya = cdKaisya,
                        CdTenpo = cdTenpo,
                        CdVcl = 6,
                        RttId = 0,
                        WashCompleteTime = date1,
                        YoyakuId = 0
                    };
                WashWaitInfo ret1 = accessor.Invoke("GetFreeWashFrame", mode, plan.TimeTable, reservData) as WashWaitInfo;
                Assert.AreEqual(40, ret1.WaitTime);
            }

            // ケース2
            {
                var date2 = new DateTime(2017, 4, 1, 14, 55, 0);
                List<TimeTable> timeSchedule2 =
                    accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
                var plan2 = accessor.Invoke("CreateWashPlan", timeSchedule2, date2, mode, case4) as WashWaitList;
                VehicleWashReservInfo reservData2 = new VehicleWashReservInfo()
                {
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    CdVcl = 6,
                    RttId = 0,
                    WashCompleteTime = date2,
                    YoyakuId = 0
                };
                WashWaitInfo ret2 = accessor.Invoke("GetFreeWashFrame", mode, plan2.TimeTable, reservData2) as WashWaitInfo;
                Assert.AreEqual(48, ret2.WaitTime);
            }

            // ケース3
            {
                var date3 = new DateTime(2017, 4, 1, 14, 55, 0);
                List<TimeTable> timeSchedule3 =
                    accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
                var plan3 = accessor.Invoke("CreateWashPlan", timeSchedule3, date3, mode, CreateCase5()) as WashWaitList;
                VehicleWashReservInfo reservData3 = new VehicleWashReservInfo()
                {
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    WashCompleteTime = date3,
                };
                WashWaitInfo ret3 = accessor.Invoke("GetFreeWashFrame", mode, plan3.TimeTable, reservData3) as WashWaitInfo;
                Assert.AreEqual(72, ret3.WaitTime);
            }

            // ケース4
            {
                var date3 = new DateTime(2017, 4, 1, 23, 45, 0);
                List<TimeTable> timeSchedule3 =
                    accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
                var plan3 = accessor.Invoke("CreateWashPlan", timeSchedule3, date3, mode, CreateCase5()) as WashWaitList;
                VehicleWashReservInfo reservData3 = new VehicleWashReservInfo()
                {
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    WashCompleteTime = date3,
                };
                WashWaitInfo ret3 = accessor.Invoke("GetFreeWashFrame", mode, plan3.TimeTable, reservData3) as WashWaitInfo;
                Assert.AreEqual(16, ret3.WaitTime);
            }

            // ケース5
            {
                var date3 = new DateTime(2017, 4, 1, 23, 53, 0);
                List<TimeTable> timeSchedule3 =
                    accessor.Invoke("CreateTimeSchedule", tt, targetDate) as List<TimeTable>;
                var plan3 = accessor.Invoke("CreateWashPlan", timeSchedule3, date3, mode, CreateCase5()) as WashWaitList;
                VehicleWashReservInfo reservData3 = new VehicleWashReservInfo()
                {
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    WashCompleteTime = date3,
                };
                WashWaitInfo ret3 = accessor.Invoke("GetFreeWashFrame", mode, plan3.TimeTable, reservData3) as WashWaitInfo;
                Assert.AreEqual(8, ret3.WaitTime);
            }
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
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    CdVcl = 1m,
                    KbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                    RttId = null,
                    WashCompleteTime = DateTime.Now,
                    YoyakuId = 0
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
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    CdVcl = cdVcl,
                    KbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                    KbScSuport = L3Constant.DB.KB_SCSUPPORT.NONE,
                    Result = 0,
                    RttId = null,
                    WaitTime = 90,
                    WashDate = DateTime.Now.ToString("yyyyMMdd"),
                    WashEndTime = DateTime.Now,
                    WashNo = washNo,
                    WashStartTime = DateTime.Now.AddMinutes(-20),
                    YoyakuId = null
                };
            string div = "1";

            int ret =
                (int)accessor.Invoke("SetFixedReservWash", setData, div);

            ret = (int)accessor.Invoke("SetReservWashCancel", cdKaisya, cdTenpo, cdVcl, targetDate, washNo);
        }

        /// <summary>
        /// 洗車待ち時間取得テスト
        /// </summary>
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
                    CdRtt = 1,
                    CdVcl = 1,
                    CdYoyaku = 1,
                    CstmrInfo = new WashCustomerInfo(),
                    DdWashplan = targetDate,
                    Delete = false,
                    DtWorkComp = DateTime.Now,
                    KbReserv = L3Constant.DB.KB_RESERV.FREE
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

            Assert.AreNotEqual(ret.WashEndTime, ret2.WashEndTime);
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
            var target = new DateTime(2017, 2, 21, 12, 24, 0);
            var target2 = new DateTime(2017, 2, 21, 11, 12, 0);

            var ret1 = accessor.Invoke("SetReservDetail", cdKaisya, cdTenpo, cdVcl * 10, cdYoyaku * 10, target2) as WashWaitInfo;
            var ret2 = accessor.Invoke("SetReservDetail", cdKaisya, cdTenpo, cdVcl, cdYoyaku, target) as WashWaitInfo;

            var ret3 = accessor.Invoke("SetReservWashKeep", cdKaisya, cdTenpo, div, cdVcl, cdYoyaku, null, target) as WashWaitInfo;
            
            l0context.Abort();
        }

        [TestMethod]
        public void GetVehicleWipeListTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var ret = (List<WashWaitVehicleInfo>)accessor.Invoke("GetVehicleWipeList", cdKaisya, cdTenpo, "234567","0");
        }

        [TestMethod]
        public void GetVehicleWashListTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var ret = (List<WashWaitVehicleInfo>)accessor.Invoke("GetVehicleWashList", cdKaisya, cdTenpo, "123456");
        }
        [TestMethod]
        public void GetVehicleWashAllListTest()
        {
            var baseAccessor = new PrivateObject(l0context.VehicleWash, new PrivateType(typeof(BaseService<L0ServiceContext, L0DbAccessContext>)));
            var accessor = new PrivateObject(l0context.VehicleWash);

            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                var ret1 = l0Context.VehicleWash.GetVehicleWashAllList(cdKaisya, cdTenpo);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
            }
        }

        /// <summary>
        /// 外出時洗車枠取り直しAPI
        /// </summary>
        [TestMethod]
        public void SetReservWashRetakeTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            var rttId = 1736;
            var time = new DateTime(2017, 5, 10, 21, 15, 0);

            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                l0context.Start();
                var ret = l0Context.VehicleWash.SetReservWashRetake(cp, rttId, time);
                l0context.Success();
            }
            catch (Exception e)
            {
                l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }

        /// <summary>
        /// 洗車予約無効化API
        /// </summary>
        [TestMethod]
        public void SetReservWashDisableTest()
        {
            var l0context = new L0ServiceContext("TEST");
            var dbService = new TVWL315TService(l0context);

            string cdKaisya = "02";
            string cdTenpo = "108";
            string ddWashplan = DateTime.Today.ToString("yyyyMMdd");
            var washNo = 4;

            try
            {
                l0context.Start();
                TVWL315TModel model = dbService.Select(cdKaisya, cdTenpo, ddWashplan, washNo);
                Assert.AreEqual(null, model.DtDisabled);

                var allList = l0context.VehicleWash.GetVehicleWashAllList(cdKaisya, cdTenpo);

                var washList = l0context.VehicleWash.GetVehicleWashList(cdKaisya, cdTenpo, "");

                var wipeList = l0context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, "");
                
                l0context.VehicleWash.SetReservWashDisable(cdKaisya, cdTenpo, ddWashplan, washNo, true);
                
                model = dbService.Select(cdKaisya, cdTenpo, ddWashplan, washNo);
                Assert.AreNotEqual(null, model.DtDisabled);

                var wipeList2 = l0context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, "");
            }
            catch (Exception ex)
            {
                return;
            }
            finally
            {
                l0context.Abort();
            }
        }

        [TestMethod]
        public void GetNowWashPlanInfoTest()
        {
            var l0context = new L0ServiceContext("TEST");

            string cdKaisya = "02";
            string cdTenpo = "108";
            string ddWashplan = DateTime.Today.ToString("yyyyMMdd");

            try
            {
                l0context.Start();

                var cp = new CommonParameter("", cdKaisya, cdTenpo);
                var ret = l0context.VehicleWash.GetNowWashPlanInfo(cp, 3970);
            }
            catch (Exception ex)
            {
                return;
            }
            finally
            {
                l0context.Abort();
            }
        }

        [TestMethod]
        public void SetVehicleWashDisableTest()
        {
            string cdKaisya = "02";
            string cdTenpo = "108";
            int noWash = 5;
            string ddWashplan = "20170825";
           
            var l0context = new L0ServiceContext("TEST");
            var dbservice = new TVWL315TService(l0context);

            l0context.Start();

            l0context.VehicleWash.SetReservWashDisable(cdKaisya, cdTenpo, ddWashplan, noWash, true);
            l0context.VehicleWash.SetReservWashDisable(cdKaisya, cdTenpo, ddWashplan, noWash, false);

            var dto = dbservice.Select(cdKaisya, cdTenpo, ddWashplan, noWash);
            Assert.AreEqual(L3Constant.DB.FL_RESTORE.RESTORE, dto.FlRestore);

            l0context.Abort();
        }
    }
}

using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class VehicleWashMasterServiceTest
    {
        //CommonParameter cp = new CommonParameter("TESTCP")
        //{
        //    cdKaisya = "02",
        //    cdTenpo = "108"
        //};

        private L0ServiceContext l0context = new L0ServiceContext("MOCK");


        private void AddNumberofWashWorkInfo(List<NumberofWashWorkInfo> data, int noSetting, string flWDefault, string dtWSpecSt, string dtWSpecEd, int noWPeople)
        {
            var washWorkInfo = new NumberofWashWorkInfo();
            washWorkInfo.noSetting = noSetting;
            washWorkInfo.flWDefault = flWDefault;
            washWorkInfo.dtWSpecSt = dtWSpecSt;
            washWorkInfo.dtWSpecEd = dtWSpecEd;
            washWorkInfo.noWPeople = noWPeople;
            data.Add(washWorkInfo);
        }

        private void AddWashWorkerNumInfo(List<WashWorkerNumInfo> list, decimal noWPeople, decimal noHourSpec, string flWDefault, DateTime dtKosin)
        {
            var washWorkerNumInfo = new WashWorkerNumInfo();
            washWorkerNumInfo.noWPeople = noWPeople;
            washWorkerNumInfo.noHourSpec = noHourSpec;
            washWorkerNumInfo.flWDefault = flWDefault;
            washWorkerNumInfo.dtkoshin = dtKosin;
            list.Add(washWorkerNumInfo);
        }


        /// <summary>
        /// 洗車作業人数マスタ情報取得API
        /// </summary>
        [TestMethod]
        public void isChangedWashTimeMasterTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                //l0context.Start();
                List<WashWorkerNumInfo> washWorkerNumInfoList = new List<WashWorkerNumInfo>();

                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 1, 2, "1", new DateTime(2017, 06, 15, 16, 18, 45));
                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 2, 3, "0", new DateTime(2017, 06, 15, 16, 18, 45));
                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 3, 4, "0", new DateTime(2017, 06, 15, 16, 18, 45));
                //this.AddWashWorkerNumInfo(washWorkerNumInfoList, 4, 6, "0", new DateTime(2017, 06, 15, 16, 18, 45));
                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 5, 8, "0", new DateTime(2017, 06, 15, 16, 18, 50));
                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 6, 10, "0", new DateTime(2017, 06, 15, 16, 18, 50));

                var ret = l0Context.VehicleWashMaster.isChangedWashTimeMaster(cp, washWorkerNumInfoList);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }

        /// <summary>
        /// 作業進捗予実取得API
        /// </summary>
        [TestMethod]
        public void GetVehicleWashWorkerCountTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            DateTime dt = new DateTime(2017, 06, 14, 1, 0, 0);
            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                //l0context.Start();
                var ret = l0Context.VehicleWashMaster.GetVehicleWashWorkerCount(cp, dt);
                //l0context.Success();
                        }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }

        /// <summary>
        /// 作業進捗予実取得API
        /// </summary>
        [TestMethod]
        public void GetNumberofWashWorkListTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "03",
                cdTenpo = "108"
            };
            string dt = "*";
            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                //l0context.Start();
                var ret = l0Context.VehicleWashMaster.GetNumberofWashWorkList(cp);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }


        /// <summary>
        /// 洗車作業人数マスタ情報取得API
        /// </summary>
        [TestMethod]
        public void GetWashWorkerNumListTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                //l0context.Start();
                var ret = l0Context.VehicleWashMaster.GetWashWorkerNumList(cp);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }

        /// <summary>
        /// 作業進捗予実取得API
        /// </summary>
        [TestMethod]
        public void SetNumberofWashWorkTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            DateTime dt = new DateTime(2017, 06, 12, 14, 0, 0);
            var l0Context = new L0ServiceContext("TEST01");
            
            List<NumberofWashWorkInfo> washWorkInfoList = new List<NumberofWashWorkInfo>();
            var washWorkInfo1 = new NumberofWashWorkInfo();
            washWorkInfo1.noSetting = 0;
            washWorkInfo1.flWDefault = "1";
            washWorkInfo1.dtWSpecSt = "0800";
            washWorkInfo1.dtWSpecEd = "2000";
            washWorkInfo1.noWPeople = 3;
            washWorkInfoList.Add(washWorkInfo1);
            var washWorkInfo2 = new NumberofWashWorkInfo();
            washWorkInfo2.noSetting = 1;
            washWorkInfo2.flWDefault = "0";
            washWorkInfo2.dtWSpecSt = "1300";
            washWorkInfo2.dtWSpecEd = "1700";
            washWorkInfo2.noWPeople = 5;
            washWorkInfoList.Add(washWorkInfo2);
            var washWorkInfo3 = new NumberofWashWorkInfo();
            washWorkInfo3.noSetting = 2;
            washWorkInfo3.flWDefault = "0";
            washWorkInfo3.dtWSpecSt = "0200";
            washWorkInfo3.dtWSpecEd = "0400";
            washWorkInfo3.noWPeople = 1;
            washWorkInfoList.Add(washWorkInfo3);
            var washWorkInfo4 = new NumberofWashWorkInfo();
            washWorkInfo4.noSetting = 3;
            washWorkInfo4.flWDefault = "0";
            washWorkInfo4.dtWSpecSt = "0400";
            washWorkInfo4.dtWSpecEd = "0900";
            washWorkInfo4.noWPeople = 2;
            washWorkInfoList.Add(washWorkInfo4);
            var washWorkInfo5 = new NumberofWashWorkInfo();
            washWorkInfo5.noSetting = 4;
            washWorkInfo5.flWDefault = "0";
            washWorkInfo5.dtWSpecSt = "1900";
            washWorkInfo5.dtWSpecEd = "2100";
            washWorkInfo5.noWPeople = 2;
            washWorkInfoList.Add(washWorkInfo5);
            var washWorkInfo6 = new NumberofWashWorkInfo();
            washWorkInfo6.noSetting = 5;
            washWorkInfo6.flWDefault = "0";
            washWorkInfo6.dtWSpecSt = "2100";
            washWorkInfo6.dtWSpecEd = "2300";
            washWorkInfo6.noWPeople = 1;
            washWorkInfoList.Add(washWorkInfo6);
            try
            {
                //l0context.Start();
                var ret = l0Context.VehicleWashMaster.SetNumberofWashWork(cp, washWorkInfoList);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }


        /// <summary>
        /// 洗車枠/作業人数登録API
        /// </summary>
        [TestMethod]
        public void SetWashWasterInfoTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            DateTime dt = new DateTime(2017, 06, 12, 15, 0, 0);
            var l0Context = new L0ServiceContext("TEST01");

            List<NumberofWashWorkInfo> washWorkInfoList = new List<NumberofWashWorkInfo>();
            List<WashWorkerNumInfo> washWorkerNumInfoList = new List<WashWorkerNumInfo>();

            this.AddNumberofWashWorkInfo(washWorkInfoList, 0, "1", "0800", "2000", 3);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 1, "0", "1300", "1700", 5);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 2, "0", "0200", "0400", 1);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 3, "0", "0400", "0900", 2);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 4, "0", "1900", "2100", 2);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 5, "0", "2100", "2300", 1);

            this.AddWashWorkerNumInfo(washWorkerNumInfoList, 1, 2, "1", new DateTime(2017, 06, 15, 16, 18, 45));
            this.AddWashWorkerNumInfo(washWorkerNumInfoList, 2, 3, "0", new DateTime(2017, 06, 15, 16, 18, 45));
            this.AddWashWorkerNumInfo(washWorkerNumInfoList, 3, 4, "0", new DateTime(2017, 06, 15, 16, 18, 45));
            this.AddWashWorkerNumInfo(washWorkerNumInfoList, 4, 6, "0", new DateTime(2017, 06, 15, 16, 18, 45));

            try
            {
                l0context.Start();
                var ret = l0Context.VehicleWashMaster.SetWashWasterInfo(cp, washWorkInfoList, washWorkerNumInfoList);
                l0context.Success();
            }
            catch (Exception e)
            {
                l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }

    }
}

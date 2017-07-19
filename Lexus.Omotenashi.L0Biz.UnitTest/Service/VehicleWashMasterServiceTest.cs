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


        private void AddNumberofWashWorkInfo(List<WashTimeMasterInfo> data, int noSetting, string flWDefault, string dtWSpecSt, string dtWSpecEd, int noWPeople)
        {
            var washWorkInfo = new WashTimeMasterInfo();
            washWorkInfo.noSetting = noSetting;
            washWorkInfo.flWDefault = flWDefault;
            washWorkInfo.tmWSpecSt = dtWSpecSt;
            washWorkInfo.tmWSpecEd = dtWSpecEd;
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
        /// êÙé‘çÏã∆éûä‘É}ÉXÉ^ îrëºämîF
        /// </summary>
        [TestMethod]
        public void IsChangedWashTimeMasterTest()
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

                //var ret = l0Context.VehicleWashMaster.IsChangedWashTimeMaster(cp, washWorkerNumInfoList);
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
        /// êÙé‘çÏã∆êlêîÉ}ÉXÉ^ îrëºämîF
        /// </summary>
        [TestMethod]
        public void IsChangedWashWorkerNumMasterTest()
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
                this.AddWashWorkerNumInfo(washWorkerNumInfoList, 4, 6, "0", new DateTime(2017, 06, 15, 16, 18, 45));
                //this.AddWashWorkerNumInfo(washWorkerNumInfoList, 5, 8, "0", new DateTime(2017, 06, 15, 16, 18, 50));
                //this.AddWashWorkerNumInfo(washWorkerNumInfoList, 6, 10, "0", new DateTime(2017, 06, 15, 16, 18, 50));

                var ret = l0Context.VehicleWashMaster.IsChangedWashWorkerNumMaster(cp, washWorkerNumInfoList);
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
        /// çÏã∆êlêîéÊìæAPI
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
            }
        }

        /// <summary>
        /// êÙé‘ògèÓïÒéÊìæAPI
        /// </summary>
        [TestMethod]
        public void GetWashTimeMasterListTest()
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
                var ret = l0Context.VehicleWashMaster.GetWashTimeMasterList(cp);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
            }
        }


        /// <summary>
        /// êÙé‘çÏã∆êlêîÉ}ÉXÉ^èÓïÒéÊìæAPI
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
            }
        }

        /// <summary>
        /// êÙé‘ògèÓïÒìoò^API
        /// </summary>
        [TestMethod]
        public void SetWashTimeMasterTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            DateTime dt = new DateTime(2017, 06, 12, 14, 0, 0);
            var l0Context = new L0ServiceContext("TEST01");
            
            List<WashTimeMasterInfo> washWorkInfoList = new List<WashTimeMasterInfo>();
            var washWorkInfo1 = new WashTimeMasterInfo();
            washWorkInfo1.noSetting = 0;
            washWorkInfo1.flWDefault = "1";
            washWorkInfo1.tmWSpecSt = "0800";
            washWorkInfo1.tmWSpecEd = "2000";
            washWorkInfo1.noWPeople = 3;
            washWorkInfoList.Add(washWorkInfo1);
            var washWorkInfo2 = new WashTimeMasterInfo();
            washWorkInfo2.noSetting = 1;
            washWorkInfo2.flWDefault = "0";
            washWorkInfo2.tmWSpecSt = "1300";
            washWorkInfo2.tmWSpecEd = "1700";
            washWorkInfo2.noWPeople = 4;
            washWorkInfoList.Add(washWorkInfo2);
            var washWorkInfo3 = new WashTimeMasterInfo();
            washWorkInfo3.noSetting = 2;
            washWorkInfo3.flWDefault = "0";
            washWorkInfo3.tmWSpecSt = "0200";
            washWorkInfo3.tmWSpecEd = "0300";
            washWorkInfo3.noWPeople = 1;
            washWorkInfoList.Add(washWorkInfo3);
            var washWorkInfo4 = new WashTimeMasterInfo();
            washWorkInfo4.noSetting = 3;
            washWorkInfo4.flWDefault = "0";
            washWorkInfo4.tmWSpecSt = "0400";
            washWorkInfo4.tmWSpecEd = "0900";
            washWorkInfo4.noWPeople = 2;
            washWorkInfoList.Add(washWorkInfo4);
            var washWorkInfo5 = new WashTimeMasterInfo();
            washWorkInfo5.noSetting = 4;
            washWorkInfo5.flWDefault = "0";
            washWorkInfo5.tmWSpecSt = "1900";
            washWorkInfo5.tmWSpecEd = "2100";
            washWorkInfo5.noWPeople = 2;
            washWorkInfoList.Add(washWorkInfo5);
            var washWorkInfo6 = new WashTimeMasterInfo();
            washWorkInfo6.noSetting = 5;
            washWorkInfo6.flWDefault = "0";
            washWorkInfo6.tmWSpecSt = "2100";
            washWorkInfo6.tmWSpecEd = "2300";
            washWorkInfo6.noWPeople = 1;
            washWorkInfoList.Add(washWorkInfo6);
            try
            {
                l0context.Start();
                var ret = l0Context.VehicleWashMaster.SetWashTimeMaster(cp, washWorkInfoList);
                l0context.Success();
            }
            catch (Exception e)
            {
                l0context.Abort();
                Log.Error(e.Message);
            }
        }


        /// <summary>
        /// êÙé‘òg/çÏã∆êlêîìoò^API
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

            List<WashTimeMasterInfo> washWorkInfoList = new List<WashTimeMasterInfo>();
            List<WashWorkerNumInfo> washWorkerNumInfoList = new List<WashWorkerNumInfo>();

            this.AddNumberofWashWorkInfo(washWorkInfoList, 0, "1", "0800", "2000", 3);
            this.AddNumberofWashWorkInfo(washWorkInfoList, 1, "0", "1300", "1700", 4);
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

                //if (l0Context.VehicleWashMaster.IsChangedWashWorkerNumMaster(cp, washWorkerNumInfoList) == false &&
                //    l0Context.VehicleWashMaster.IsChangedWashTimeMaster(cp, washWorkInfoList) == false)
                //{
                    var ret = l0Context.VehicleWashMaster.SetWashWasterInfo(cp, washWorkInfoList, washWorkerNumInfoList);
                //}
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

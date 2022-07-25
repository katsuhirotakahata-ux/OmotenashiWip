using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository;
using Lexus.Omotenashi.L3DbAccess;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3Biz.UnitTest.Service
{
    [TestClass]
    public class VehicleWorkStatusServiceUnitTest
    {

        #region GetInStoreVehicleメソッドの単体テストケース

        [TestMethod]
        public void GetInStoreVehicleUnitTest001_016()
        {

            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);
            CommonKey ck = new CommonKey() { 
                KaisyaCd = "UT",
                TenpoCd = "U01"
            };
            targetClass.SetFromDate("20220407");
            targetClass.GetInStoreVehicle(ck);

            Assert.IsTrue(true);

        }

        [TestMethod]
        public void GetWorkEndDateTime017_060()
        {
            L3DbAccessContext L3DbContext = new L3DbAccessContext("TEST01");
            VehicleWorkStatusRepository targetRepository = new VehicleWorkStatusRepository(L3DbContext);
            List<string> yoyakuIdList = new List<string>();
            yoyakuIdList.Add("2207081017");
            yoyakuIdList.Add("2207081018");
            yoyakuIdList.Add("2207081019");
            yoyakuIdList.Add("2207081020");
            yoyakuIdList.Add("2207081022");
            yoyakuIdList.Add("2207081024");
            yoyakuIdList.Add("2207081027");
            yoyakuIdList.Add("2207081030");
            yoyakuIdList.Add("2207081032");
            yoyakuIdList.Add("2207081034");
            yoyakuIdList.Add("2207081036");
            yoyakuIdList.Add("2207081038");
            yoyakuIdList.Add("2207081040");
            yoyakuIdList.Add("2207081042");
            yoyakuIdList.Add("2207081044");
            yoyakuIdList.Add("2207081046");
            yoyakuIdList.Add("2207081047");
            yoyakuIdList.Add("2207081049");
            yoyakuIdList.Add("2207081051");
            yoyakuIdList.Add("2207081052");
            yoyakuIdList.Add("2207081054");
            yoyakuIdList.Add("2207081056");
            yoyakuIdList.Add("2207081057");
            yoyakuIdList.Add("2207081059");

            List<ChangedWorkEndDateDTO> result = L3DbContext.VehicleWorkStatus.GetWorkEndDateTime("UT", "U02", yoyakuIdList);

            //Assert.AreEqual(22, result.Count);
            Assert.AreEqual(39, result.Count);
        }

        [TestMethod]
        public void GetInStoreVehicleUnitTest_0Cnt()
        {

            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);
            CommonKey ck = new CommonKey()
            {
                KaisyaCd = "UT",
                TenpoCd = "U99"
            };
            targetClass.SetFromDate("20990707");
            targetClass.GetInStoreVehicle(ck);

            Assert.IsTrue(true);

        }
        #endregion

        #region GetChangedWorkEndメソッドの単体テストケース

        [TestMethod]
        public void GetChangedWorkEnd_061_090()
        {

            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);
            CommonKey ck = new CommonKey()
            {
                KaisyaCd = "UT",
                TenpoCd = "U03"
            };
            targetClass.SetFromDate("20220407");
            targetClass.GetInStoreVehicle(ck);
            targetClass.SetLastUpdateDate(DateTime.Parse("2022-07-07 08:00:00"));
            List<WorkEndDateModel> result = targetClass.GetChangedWorkEnd(ck);

            Assert.AreEqual(4, result.Count);

        }
        #endregion

        #region GetChangedWorkStatusメソッドの単体テストケース

        [TestMethod]
        public void GetChangedWorkStatusUnitTest152_156()
        {

            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);
            CommonKey ck = new CommonKey()
            {
                KaisyaCd = "UT",
                TenpoCd = "U05"
            };
            targetClass.SetFromDate("20220407");
            targetClass.GetInStoreVehicle(ck);
            targetClass.SetLastUpdateDate(DateTime.Parse("2022-07-07 08:00:00"));
            List<WorkStatusModel> result = targetClass.GetChangedWorkStatus(ck);

            Assert.AreEqual( 4,result.Count);

        }
        #endregion

        #region convertJudgedWorkStatusListメソッドの単体テストケース

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest001()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO() {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022,2,1),
                NoJiseki = null,
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            }); 

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel(){
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "10",
                CdMaintStat = "01",
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest002()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "10",
                CdMaintStat = "01",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest003()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "10",
                CdMaintStat = "01",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
        }


        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest004()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = null,
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = null,
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest005()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest006()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest007()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = null,
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = null,
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220201",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "10",
                CdMaintStat = "01",
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220201",
                CdSttsWork = "12",
                CdMaintStat = "30",
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            for (int i = 0; i < checkData.Count; i++ )
            {
                Assert.AreEqual(checkData[i].noYoyakuID, result[i].noYoyakuID);
                Assert.AreEqual(checkData[i].DtRaitenYotei, result[i].DtRaitenYotei);
                Assert.AreEqual(checkData[i].CdSttsWork, result[i].CdSttsWork);
                Assert.AreEqual(checkData[i].CdMaintStat, result[i].CdMaintStat);
                Assert.AreEqual(checkData[i].DtJisekiSt, result[i].DtJisekiSt);
                Assert.AreEqual(checkData[i].DtJisekiEnd, result[i].DtJisekiEnd);
                Assert.AreEqual(checkData[i].DtKosin, result[i].DtKosin);
            }
        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest008()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "10",
                CdMaintStat = "01",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220201",
                CdSttsWork = "12",
                CdMaintStat = "30",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            for (int i = 0; i < checkData.Count; i++)
            {
                Assert.AreEqual(checkData[i].noYoyakuID, result[i].noYoyakuID);
                Assert.AreEqual(checkData[i].DtRaitenYotei, result[i].DtRaitenYotei);
                Assert.AreEqual(checkData[i].CdSttsWork, result[i].CdSttsWork);
                Assert.AreEqual(checkData[i].CdMaintStat, result[i].CdMaintStat);
                Assert.AreEqual(checkData[i].DtJisekiSt, result[i].DtJisekiSt);
                Assert.AreEqual(checkData[i].DtJisekiEnd, result[i].DtJisekiEnd);
                Assert.AreEqual(checkData[i].DtKosin, result[i].DtKosin);
            }
        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest009()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 3,
                CdJissekiStatus = "07",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220201",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            for (int i = 0; i < checkData.Count; i++)
            {
                Assert.AreEqual(checkData[i].noYoyakuID, result[i].noYoyakuID);
                Assert.AreEqual(checkData[i].DtRaitenYotei, result[i].DtRaitenYotei);
                Assert.AreEqual(checkData[i].CdSttsWork, result[i].CdSttsWork);
                Assert.AreEqual(checkData[i].CdMaintStat, result[i].CdMaintStat);
                Assert.AreEqual(checkData[i].DtJisekiSt, result[i].DtJisekiSt);
                Assert.AreEqual(checkData[i].DtJisekiEnd, result[i].DtJisekiEnd);
                Assert.AreEqual(checkData[i].DtKosin, result[i].DtKosin);
            }
        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest010()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "08",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 2, 1),
                DtJisekiEnd = new DateTime(2022, 2, 1),
                DtRaitenYotei = "20220101",
                DtChudan = new DateTime(2022, 2, 1)
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 2, 1),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest011()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "08",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 6),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = new DateTime(2022, 4, 1)
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
            Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
            Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
            Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
            Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
            Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
            Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);

        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest012()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "08",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 5),
                DtRaitenYotei = "20220101",
                DtChudan = new DateTime(2022, 4, 5)
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "08",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 5),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201",
                DtChudan = new DateTime(2022, 4, 1)
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220201",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 5),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            for (int i = 0; i < checkData.Count; i++)
            {
                Assert.AreEqual(checkData[i].noYoyakuID, result[i].noYoyakuID);
                Assert.AreEqual(checkData[i].DtRaitenYotei, result[i].DtRaitenYotei);
                Assert.AreEqual(checkData[i].CdSttsWork, result[i].CdSttsWork);
                Assert.AreEqual(checkData[i].CdMaintStat, result[i].CdMaintStat);
                Assert.AreEqual(checkData[i].DtJisekiSt, result[i].DtJisekiSt);
                Assert.AreEqual(checkData[i].DtJisekiEnd, result[i].DtJisekiEnd);
                Assert.AreEqual(checkData[i].DtKosin, result[i].DtKosin);
            }
        }

        [TestMethod]
        public void ConvertJudgedWorkStatusListUnitTest013()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            //テストデータ
            List<WorkStatusSMBDTO> testData = new List<WorkStatusSMBDTO>();
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 1,
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 10),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = new DateTime(2022, 4, 1)
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (6).ToString(),
                DtJisekiSt = new DateTime(2022, 1, 30),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 2,
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 4, 1),
                NoJiseki = (2).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101",
                DtChudan = null
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdYoykMsai = 3,
                CdJissekiStatus = "07",
                DtKosin = new DateTime(2022, 2, 1),
                NoJiseki = (1).ToString(),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201",
                DtChudan = null
            });

            // チェック用のデータ
            List<JudgedWorkStatusModel> checkData = new List<JudgedWorkStatusModel>();
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220101",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 1, 30),
                DtJisekiEnd = null,
                DtKosin = new DateTime(2022, 4, 1)
            });
            checkData.Add(new JudgedWorkStatusModel()
            {
                noYoyakuID = "12345",
                DtRaitenYotei = "20220201",
                CdSttsWork = "11",
                CdMaintStat = "10",
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtKosin = new DateTime(2022, 2, 1)
            });

            List<JudgedWorkStatusModel> result = (List<JudgedWorkStatusModel>)privateObject.Invoke("convertJudgedWorkStatusList", testData);

            Assert.AreEqual(checkData.Count, result.Count);
            for (int i = 0; i < checkData.Count; i++)
            {
                Assert.AreEqual(checkData[i].noYoyakuID, result[i].noYoyakuID);
                Assert.AreEqual(checkData[i].DtRaitenYotei, result[i].DtRaitenYotei);
                Assert.AreEqual(checkData[i].CdSttsWork, result[i].CdSttsWork);
                Assert.AreEqual(checkData[i].CdMaintStat, result[i].CdMaintStat);
                Assert.AreEqual(checkData[i].DtJisekiSt, result[i].DtJisekiSt);
                Assert.AreEqual(checkData[i].DtJisekiEnd, result[i].DtJisekiEnd);
                Assert.AreEqual(checkData[i].DtKosin, result[i].DtKosin);
            }
        }
        #endregion


        #region judgeWorkStatusメソッドの単体テストケース

        [TestMethod]
        public void JudgeWorkStatusUnitTest001()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("00");
            list.Add("01");
            list.Add("02");
            list.Add("03");
            list.Add("04");
            list.Add("05");
            list.Add("06");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("10", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest002()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("07");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest003()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("08");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest004()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("09");
            list.Add("10");
            list.Add("11");
            list.Add("12");
            list.Add("13");
            list.Add("14");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("12", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest005()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("01");
            list.Add("07");
            list.Add("08");
            list.Add("09");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest006()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("01");
            list.Add("07");
            list.Add("08");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest007()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("01");
            list.Add("07");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest008()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("07");
            list.Add("08");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest009()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("07");
            list.Add("08");
            list.Add("09");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        [TestMethod]
        public void JudgeWorkStatusUnitTest010()
        {
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            List<string> list = new List<string>();
            list.Add("08");
            list.Add("09");
            IEnumerable ie = list;
            //IEnumerator ier = ie.GetEnumerator();

            string value = (string)privateObject.Invoke("judgeWorkStatus", ie);
            Assert.AreEqual("11", value);
        }

        #endregion


        #region judgeMaintenanceStatusメソッドの単体テストケース

        // private系
        [TestMethod]
        public void JudgeMaintenanceStatusUnitTest001()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            string value = (string)privateObject.Invoke("judgeMaintenanceStatus", "10");
            Assert.AreEqual("01", value);
        }

        [TestMethod]
        public void JudgeMaintenanceStatusUnitTest002()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            string value = (string)privateObject.Invoke("judgeMaintenanceStatus", "11");
            Assert.AreEqual("10", value);
        }

        [TestMethod]
        public void JudgeMaintenanceStatusUnitTest003()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            string value = (string)privateObject.Invoke("judgeMaintenanceStatus", "12");
            Assert.AreEqual("30", value);
        }

        [TestMethod]
        public void JudgeMaintenanceStatusUnitTest004()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);

            string value = (string)privateObject.Invoke("judgeMaintenanceStatus", "");
            Assert.AreEqual("01", value);
        }



        #endregion



        #region CheckChangedWorkStatus

        [TestMethod]
        public void CheckChangedWorkStatus185()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "11",
                CdMaintStatUpd = "30",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-01-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = DateTime.Parse("2022-06-01"),
                DtJisekiEndCurrent = DateTime.Parse("2022-06-01")

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);

                Assert.IsFalse(isUpdate);


        }

        [TestMethod]
        public void CheckChangedWorkStatus186()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "11",
                CdMaintStatUpd = "30",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-01-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = null,
                DtJisekiEndCurrent = null

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);

            Assert.IsFalse(isUpdate);

        }

        [TestMethod]
        public void CheckChangedWorkStatus187()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "12",
                CdMaintStatUpd = "30",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-01-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = DateTime.Parse("2022-06-01"),
                DtJisekiEndCurrent = DateTime.Parse("2022-06-01")

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);


            Assert.IsTrue(isUpdate);

        }

        [TestMethod]
        public void CheckChangedWorkStatus188()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "11",
                CdMaintStatUpd = "10",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-01-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = DateTime.Parse("2022-06-01"),
                DtJisekiEndCurrent = DateTime.Parse("2022-06-01")

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);


            Assert.IsTrue(isUpdate);

        }

        [TestMethod]
        public void CheckChangedWorkStatus189()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "11",
                CdMaintStatUpd = "30",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-02-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = DateTime.Parse("2022-06-01"),
                DtJisekiEndCurrent = DateTime.Parse("2022-06-01")

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);


            Assert.IsTrue(isUpdate);

        }

        [TestMethod]
        public void CheckChangedWorkStatus190()
        {
            // PrivateObjectを作成して、AddValueメソッドを呼び出す
            L3ServiceContext l3Context = new L3ServiceContext("TEST01");
            VehicleWorkStatusSerive targetClass = new Lexus.Omotenashi.L3Biz.Service.Api.VehicleWorkStatusSerive(l3Context);

            var privateObject = new PrivateObject(targetClass);
            WorkStatusModel tesinput = new WorkStatusModel()
            {
                CdSttsWorkUpd = "11",
                CdSttsWorkCurrent = "11",
                CdMaintStatUpd = "30",
                CdMaintStatCurrent = "30",
                DtJisekiStUpd = DateTime.Parse("2022-01-01"),
                DtJisekiStCurrent = DateTime.Parse("2022-01-01"),
                DtJisekiEndUpd = DateTime.Parse("2022-07-01"),
                DtJisekiEndCurrent = DateTime.Parse("2022-06-01")

            };
            bool isUpdate = (bool)privateObject.Invoke("CheckChangedWorkStatus", tesinput);


            Assert.IsTrue(isUpdate);

        }

        #endregion
    }
}

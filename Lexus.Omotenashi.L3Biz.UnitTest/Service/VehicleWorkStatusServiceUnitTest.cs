using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022,2,1),
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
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

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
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

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = null,
                DtJisekiEnd = null,
                DtRaitenYotei = "20220201"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
                CdJissekiStatus = "03",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "09",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220101"
            });
            testData.Add(new WorkStatusSMBDTO()
            {
                noYoyakuID = "12345",
                CdJissekiStatus = "07",
                DtKosin = new DateTime(2022, 2, 1),
                DtJisekiSt = new DateTime(2022, 3, 1),
                DtJisekiEnd = new DateTime(2022, 4, 1),
                DtRaitenYotei = "20220201"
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
            foreach (JudgedWorkStatusModel i in checkData)
            {
                Assert.AreEqual(checkData.Count, result.Count);
                Assert.AreEqual(checkData[0].noYoyakuID, result[0].noYoyakuID);
                Assert.AreEqual(checkData[0].DtRaitenYotei, result[0].DtRaitenYotei);
                Assert.AreEqual(checkData[0].CdSttsWork, result[0].CdSttsWork);
                Assert.AreEqual(checkData[0].CdMaintStat, result[0].CdMaintStat);
                Assert.AreEqual(checkData[0].DtJisekiSt, result[0].DtJisekiSt);
                Assert.AreEqual(checkData[0].DtJisekiEnd, result[0].DtJisekiEnd);
                Assert.AreEqual(checkData[0].DtKosin, result[0].DtKosin);
            }

            //TODO:ほんとはオブジェクト同士を比較する仕組みを入れたい
            //Assert.IsTrue(Object.Equals(checkData[0], checkData[0]));
            //Assert.IsTrue(result[0].Equals(checkData[0]));
            //Assert.IsTrue(Object.Equals(checkData[0], result[0]));
            //Assert.AreEqual(checkData[0], result[0]);
            //CollectionAssert.AreEqual(checkData, result);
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
    }
}

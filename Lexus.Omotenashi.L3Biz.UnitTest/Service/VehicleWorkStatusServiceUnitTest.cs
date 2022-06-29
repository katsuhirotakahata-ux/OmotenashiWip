using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using System.Collections;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L3Biz.UnitTest.Service
{
    [TestClass]
    public class VehicleWorkStatusServiceUnitTest
    {

        // public系
        //[TestMethod]
        //public void TestMethod1()
        //{
        //    var l3Context = new L3ServiceContext("TEST01");
        //    string a = l3Context.VehicleWorkStatus.UpdeteWorkJiSeki();

        //    Assert.AreEqual("01", a);
        //}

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

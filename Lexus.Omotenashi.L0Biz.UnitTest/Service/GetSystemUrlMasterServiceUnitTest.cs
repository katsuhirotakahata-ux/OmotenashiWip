using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class GetSystemUrlMasterServiceUnitTest
    {        
        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_001()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "108", "01");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "01");
            Assert.AreEqual(ret.MjUrl, "http:test1");
        }


        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_002()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "109", "01");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "01");
            Assert.AreEqual(ret.MjUrl, "http:test2");
        }


        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_003()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "   ", "01");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "01");
            Assert.AreEqual(ret.MjUrl, "http:test3");
        }


        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_004()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "111", "01");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "01");
            Assert.AreEqual(ret.MjUrl, "http:test3");
        }

        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_005()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "108", "02");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "02");
            Assert.AreEqual(ret.MjUrl, "http:kb_url=02");
        }

        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_006()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("01", "108", "01");

            Assert.IsNotNull(ret);
            Assert.AreEqual(ret.KbUrl, "01");
            Assert.AreEqual(ret.MjUrl, "http:cd_kaisya=01");
        }


        [TestMethod, TestCategory("GetSystemUrlMaster")]
        public void GetSystemUrlMaster_007()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("03", "108", "01");

            Assert.IsNull(ret);
        }


        //エクセプションテスト
        [TestMethod, TestCategory("GetSystemUrlMaster"), ExpectedException(typeof(ArgumentException))]
        public void GetSystemUrlMaster_008()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster(null, "108", "01");
        }


        //エクセプションテスト
        [TestMethod, TestCategory("GetSystemUrlMaster"), ExpectedException(typeof(ArgumentException))]
        public void GetSystemUrlMaster_009()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster(" ", "108", "01");
        }


        //エクセプションテスト
        [TestMethod, TestCategory("GetSystemUrlMaster"), ExpectedException(typeof(ArgumentException))]
        public void GetSystemUrlMaster_010()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "108", null);
        }


        //エクセプションテスト
        [TestMethod, TestCategory("GetSystemUrlMaster"), ExpectedException(typeof(ArgumentException))]
        public void GetSystemUrlMaster_011()
        {
            L0ServiceContext con = new L0ServiceContext("UnitTest");

            var ret = con.SystemUrlMaster.GetSystemUrlMaster("02", "108", " ");
        }



    }
}

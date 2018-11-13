using System;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class OmotenashiKokyakuServiceUnitTest
    {
        #region CreateUpdate関数

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test001()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel() 
            { 
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test002()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = null
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test003()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = string.Empty
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test004()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = "1"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test005()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = "1"
            };
            var shiyo = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ｼﾞﾛｳ"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, shiyo);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test006()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = "1"
            };
            var shiyo = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ｼﾞﾛｳ",
                KbItigen = null
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, shiyo);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test007()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = "1"
            };
            var shiyo = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ｼﾞﾛｳ",
                KbItigen = string.Empty
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, shiyo);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Test008()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ﾀﾛｳ",
                KbItigen = "1"
            };
            var shiyo = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdKaisya = "99",
                KnOkyakuse = "ﾃｽﾄ",
                KnOkyakume = "ｼﾞﾛｳ",
                KbItigen = "1"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, shiyo);

            Assert.AreEqual(result, "0");
        }
        #endregion

        #region おもてなし-1049対応
        
        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Omo1049_001()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdDcstmr = "A18111301",
                CdKaisya = "02",
                KnOkyakuse = "ﾃｽﾄｾｲ",
                KnOkyakume = "ﾃｽﾄﾒｲ",
                KjOkyakum = "テスト姓名"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("CreateUpdate"), TestCategory("疎通確認用")]
        public void CreateUpdate_Omo1049_002()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            var meigi = new OmotenashiKokyakuModel()
            {
                CdCstmr = 0,
                CdDcstmr = "A18111302",
                CdKaisya = "02",
                KnOkyakuse = "ﾃｽﾄｾｲ",
                KnOkyakume = "ﾃｽﾄﾒｲ",
                KjOkyakum = "テスト姓名"
            };

            string result = context.OmotenashiKokyakuService.CreateUpdate(meigi, null);

            Assert.AreEqual(result, "0");
        }
        #endregion
    }
}

using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// お客様表示名取得の単体テスト
    /// </summary>
    [TestClass]
    public class GetCustomerDisplayNameServiceUnitTest
    {
        public GetCustomerDisplayNameServiceUnitTest()
        {
        }

        private TestContext testContextInstance;

        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        /// <summary>
        /// おもてなし顧客基本に顧客情報が存在しない
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest001()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            try
            {
                CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(0);
            }
            catch (ArgumentException e)
            {
                Assert.AreEqual("データ存在エラー", e.Message);
            }
        }

        /// <summary>
        /// お客様カナ名がある顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest002()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030101);
            Assert.AreEqual("ﾔﾏﾀﾞ ﾀﾛｳ", model.KnOkyakum);
            Assert.AreEqual(string.Empty, model.KjOkyakum);
        }

        /// <summary>
        /// お客様漢字名がある顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest003()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030102);
            Assert.AreEqual(string.Empty, model.KnOkyakum);
            Assert.AreEqual("山田　太郎", model.KjOkyakum);
        }

        /// <summary>
        /// お客様名がnullで予約がある顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest004()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030103);
            Assert.AreEqual(string.Empty, model.KnOkyakum);
            Assert.AreEqual("予約お客様", model.KjOkyakum);
        }

        /// <summary>
        /// お客様名がnullで削除済の予約がある顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest005()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030104);
            Assert.AreEqual(string.Empty, model.KnOkyakum);
            Assert.AreEqual("新規お客様", model.KjOkyakum);
        }

        /// <summary>
        /// お客様名がnullで予約がない顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest006()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030105);
            Assert.AreEqual(string.Empty, model.KnOkyakum);
            Assert.AreEqual("新規お客様", model.KjOkyakum);
        }

        /// <summary>
        /// お客様カナ名、お客様漢字名がある顧客情報
        /// </summary>
        [TestMethod]
        public void GetCustomerDisplayNameUnitTest007()
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            CustomerDisplayNameModel model = context.GetCustomerDisplayNameService.GetCustomerDisplayName(2017030106);
            Assert.AreEqual("ﾔﾏﾀﾞ ﾀﾛｳ", model.KnOkyakum);
            Assert.AreEqual("山田　太郎", model.KjOkyakum);
        }
    }
}

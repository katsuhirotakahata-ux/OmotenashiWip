using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// GeneralNotificationService の単体テスト
    /// </summary>
    [TestClass]
    public class GeneralNotificationServiceUnitTest
    {
        public GeneralNotificationServiceUnitTest()
        {
        }

        private TestContext testContextInstance;

        /// <summary>
        ///現在のテストの実行についての情報および機能を
        ///提供するテスト コンテキストを取得または設定します。
        ///</summary>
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

        #region 追加のテスト属性
        //
        // テストを作成する際には、次の追加属性を使用できます:
        //
        // クラス内で最初のテストを実行する前に、ClassInitialize を使用してコードを実行してください
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // クラス内のテストをすべて実行したら、ClassCleanup を使用してコードを実行してください
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // 各テストを実行する前に、TestInitialize を使用してコードを実行してください
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // 各テストを実行した後に、TestCleanup を使用してコードを実行してください
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void Notify2340()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();

            context.GeneralPurposeNotification.Notify("02", "108", "2340", parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyKaisyaCdIsNull()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify(null, "108", "1000", parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyKaisyaCdIsEmpty()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify("", "108", "1000", parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyTenpoCdIsNull()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify("02", null, "1000", parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyTenpoCdIsEmpty()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify("02", "", "1000", parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyTutiCdIsNull()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify("02", "108", null, parameters);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotifyTutiCdIsEmpty()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            context.GeneralPurposeNotification.Notify("02", "108", "", parameters);
        }

        [TestMethod]
        public void NotifyParametersIsNull()
        {
            var context = new L0ServiceContext("OC9L00301");

            int re = context.GeneralPurposeNotification.Notify("02", "108", "1000", null);
            Assert.IsTrue(re >= 0);
        }

        [TestMethod]
        public void NotifyParametersIsEmpty()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();

            int re = context.GeneralPurposeNotification.Notify("02", "108", "1000", parameters);
            Assert.IsTrue(re >= 0);
        }

        [TestMethod]
        public void NotifyCount0()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            int re = context.GeneralPurposeNotification.Notify("02", "108", "9999", parameters);
            Assert.AreEqual(0, re);

            
        }

        [TestMethod]
        public void NotifyCount1()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            int re = context.GeneralPurposeNotification.Notify("02", "108", "2010", parameters);
            Assert.AreEqual(1, re);
        }

        [TestMethod]
        public void NotifyCount2()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            int re = context.GeneralPurposeNotification.Notify("02", "108", "2070", parameters);
            Assert.AreEqual(2, re);
        }

        [TestMethod]
        public void NotifyRaiten()
        {
            var context = new L0ServiceContext("OC9L00301");
            var parameters = new Dictionary<string, string>();
            parameters["TUTI"] = "";
            parameters["JIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            parameters["OKYAKU"] = "";
            parameters["SYABAN"] = "";
            parameters["MOKUTEKI"] = "";
            parameters["SYASYU"] = "";
            parameters["IRO"] = "";
            parameters["RYUI"] = "";

            int re = context.GeneralPurposeNotification.Notify("02", "108", "XXXX", parameters);
            Assert.IsTrue(re >= 0);
        }

        [TestMethod]
        public void CreateAPNsPayload()
        {
            var context = new L0ServiceContext("OC9L00301");
            var dest = new NotificationDestinationDTO();
            dest.CdKaisya = "02";
            dest.CdTenpo = "108";
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";
            var date = new DateTime(2016, 10, 18, 11, 19, 56, 123);

            var obj = new PrivateObject(context.GeneralPurposeNotification);
            var payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"key\":\"value\"}]}", payload);

            parameters.Clear();
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{}]}", payload);

            parameters.Clear();
            parameters["NAME"] = "トヨタタロウ";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"NAME\":\"トヨタタロウ\"}]}", payload);

            parameters.Clear();
            parameters["NUMBER"] = "7789";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"NUMBER\":\"7789\"}]}", payload);

            parameters.Clear();
            parameters["ORDER"] = "商談";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"ORDER\":\"商談\"}]}", payload);

            parameters.Clear();
            parameters["TIME"] = "10:15";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"TIME\":\"10:15\"}]}", payload);

            parameters.Clear();
            parameters["TYPE"] = "LX";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"TYPE\":\"LX\"}]}", payload);

            parameters.Clear();
            parameters["COLOR"] = "黒";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"COLOR\":\"黒\"}]}", payload);

            parameters.Clear();
            parameters["CREFUL"] = "test";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"CREFUL\":\"test\"}]}", payload);

            parameters.Clear();
            parameters["NAME"] = "トヨタタロウ";
            parameters["NUMBER"] = "7789";
            parameters["ORDER"] = "商談";
            parameters["TIME"] = "10:15";
            parameters["TYPE"] = "LX";
            parameters["COLOR"] = "黒";
            parameters["CREFUL"] = "test";
            payload = obj.Invoke("CreateAPNsPayload", dest, "1000", parameters, date);
            Assert.AreEqual("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{\"KAISYACD\":\"02\", \"TENPOCD\":\"108\", \"TUTIID\":\"1000\", \"DATE\":\"2016/10/18 11:19:56.123\"}], \"DATAS\":[{\"NAME\":\"トヨタタロウ\", \"NUMBER\":\"7789\", \"ORDER\":\"商談\", \"TIME\":\"10:15\", \"TYPE\":\"LX\", \"COLOR\":\"黒\", \"CREFUL\":\"test\"}]}", payload);
        }

        [TestMethod]
        public void CreateDetail()
        {
            var context = new L0ServiceContext("OC9L00301");
            var dest = new NotificationDestinationDTO();
            dest.CdKaisya = "02";
            dest.CdTenpo = "108";
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";
            var date = new DateTime(2016, 10, 18, 11, 19, 56, 123);

            var obj = new PrivateObject(context.GeneralPurposeNotification);
            var detail = obj.Invoke("CreateDetail", dest, "1000", parameters, date);
            string s
                = "    <Request>\r\n"
                + "      <Destination>\r\n"
                + "        <KaisyaCD>02</KaisyaCD>\r\n"
                + "        <TenpoCD>108</TenpoCD>\r\n"
                + "        <TutiID>1000</TutiID>\r\n"
                + "        <TransmissionDate>2016/10/18 11:19:56.123</TransmissionDate>\r\n"
                + "      </Destination>\r\n"
                + "      <Parameters>\r\n"
                + "        <item>\r\n"
                + "          <key>key</key>\r\n"
                + "          <value>value</value>\r\n"
                + "        </item>\r\n"
                + "      </Parameters>\r\n"
                + "    </Request>\r\n";

            Assert.AreEqual(s, detail);
        }

        [TestMethod]
        public void CreateNotificationXml()
        {
            var context = new L0ServiceContext("OC9L00301");
            var dest = new NotificationDestinationDTO()
            {
                CdKaisya = "02",
                CdTenpo = "108",
                CdTuti = "XXXX",
                CdProgram = "XXXXXXXX"
            };
            var parameters = new Dictionary<string, string>();
            parameters["key"] = "value";

            var obj = new PrivateObject(context.GeneralPurposeNotification);
            var xml = obj.Invoke("CreateNotificationXml", dest, "XXXX", parameters) as string;

            var doc = new XmlDocument();
            doc.LoadXml(xml);

            var orgId = GetElement(doc.GetElementsByTagName("Origin")[0], "UserID");
            Assert.AreEqual("OC9L00301@02108", orgId.InnerText);

            var destId = GetElement(doc.GetElementsByTagName("Destination")[0], "UserID");
            Assert.AreEqual("XXXXXXXX@02108", destId.InnerText);
        }

        private XmlNode GetElement(XmlNode node, string tagName)
        {
            for (int i = 0; i < node.ChildNodes.Count; i++)
            {
                var elem = node.ChildNodes[i];
                if (elem.Name == tagName)
                {
                    return elem;
                }
            }
            return null;
        }
    }
}

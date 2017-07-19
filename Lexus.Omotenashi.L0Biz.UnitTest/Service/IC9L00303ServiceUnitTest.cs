using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Web.WebService;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// iBeacon設定取得のUnitTest
    /// </summary>
    [TestClass]
    public class IC9L00303ServiceUnitTest
    {
        public IC9L00303ServiceUnitTest()
        {
        }

        private TestContext testContextInstance;

        /// <summary>
        /// 現在のテストの実行についての情報および機能を
        /// 提供するテスト コンテキストを取得または設定します。
        /// </summary>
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
        #endregion

        /// <summary>
        /// 存在しない会社コード
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest001()
        {
            string kaisyaCd = "99";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(0, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// 存在しない店舗コード
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest002()
        {
            string kaisyaCd = "00";
            string tenpoCd = "999";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(0, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// 設定されている値を取得する
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest003()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(1, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// デフォルトの値を取得する(設定値が0)
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest004()
        {
            string kaisyaCd = "00";
            string tenpoCd = "002";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(3, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// デフォルトの値を取得する(設定値がNULL)
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest005()
        {
            string kaisyaCd = "00";
            string tenpoCd = "003";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(3, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// デフォルトの値を取得する(設定値が数値以外)
        /// </summary>
        [TestMethod]
        public void GetBeaconNumberUnitTest006()
        {
            string kaisyaCd = "00";
            string tenpoCd = "004";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(3, context.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd));
        }

        /// <summary>
        /// 存在しない会社コード
        /// </summary>
        [TestMethod]
        public void GetBeaconSettingListUnitTest007()
        {
            string kaisyaCd = "99";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(0, context.IC9L00303Repository.GetBeaconSettingList(kaisyaCd, tenpoCd).Count);
        }

        /// <summary>
        /// 存在しない店舗コード
        /// </summary>
        [TestMethod]
        public void GetBeaconSettingListUnitTest008()
        {
            string kaisyaCd = "00";
            string tenpoCd = "999";
            var context = new L0DbAccessContext("IC9L00303");

            Assert.AreEqual(0, context.IC9L00303Repository.GetBeaconSettingList(kaisyaCd, tenpoCd).Count);
        }

        /// <summary>
        /// Beacon設定情報を取得する
        /// </summary>
        [TestMethod]
        public void GetBeaconSettingListUnitTest009()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00303");
            List<IC9L00303DTO> list = context.IC9L00303Repository.GetBeaconSettingList(kaisyaCd, tenpoCd);

            Assert.AreEqual(4, list.Count);

            Assert.AreEqual("00000000-0000-0000-0000-000000000000", list[0].CdUuid);
            Assert.AreEqual(1, list[0].NuBeacoma);
            Assert.AreEqual(1, list[0].NuBeacomi);
            Assert.AreEqual(-50, list[0].MjRssi);
            Assert.AreEqual("01", list[0].CdTarea);
            Assert.AreEqual("01", list[0].CdTableno);

            Assert.AreEqual("99999999-9999-9999-9999-999999999999", list[1].CdUuid);
            Assert.AreEqual(1, list[1].NuBeacoma);
            Assert.AreEqual(1, list[1].NuBeacomi);
            Assert.AreEqual(-40, list[1].MjRssi);
            Assert.AreEqual("01", list[1].CdTarea);
            Assert.AreEqual("01", list[1].CdTableno);

            Assert.AreEqual("00000000-0000-0000-0000-000000000000", list[2].CdUuid);
            Assert.AreEqual(1, list[2].NuBeacoma);
            Assert.AreEqual(2, list[2].NuBeacomi);
            Assert.AreEqual(-60, list[2].MjRssi);
            Assert.AreEqual("01", list[2].CdTarea);
            Assert.AreEqual("02", list[2].CdTableno);

            Assert.AreEqual("00000000-0000-0000-0000-000000000000", list[3].CdUuid);
            Assert.AreEqual(2, list[3].NuBeacoma);
            Assert.AreEqual(1, list[3].NuBeacomi);
            Assert.AreEqual(-70, list[3].MjRssi);
            Assert.AreEqual("02", list[3].CdTarea);
            Assert.AreEqual("01", list[3].CdTableno);
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest010()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00303(null);

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>9999</ResultCode>");
            responseSb.AppendLine("      <Message>値を Null にすることはできません。パラメーター名:s</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest011()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00303("");

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>-1</ResultCode>");
            responseSb.AppendLine("      <Message>XML ドキュメント (0,0) でエラーが発生しました。</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest012()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00303("<Request></Request");

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>-1</ResultCode>");
            responseSb.AppendLine("      <Message>XML ドキュメント (1,19) でエラーが発生しました。</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が空
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest013()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate></TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>1001</ResultCode>");
            responseSb.AppendLine("      <Message>項目必須エラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest014()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya></CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>1002</ResultCode>");
            responseSb.AppendLine("      <Message>項目必須エラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest015()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo></CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>1003</ResultCode>");
            responseSb.AppendLine("      <Message>項目必須エラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest016()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>AAAA/BB/CC DD:EE:FF</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>2001</ResultCode>");
            responseSb.AppendLine("      <Message>項目型エラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest017()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>4001</ResultCode>");
            responseSb.AppendLine("      <Message>値チェックエラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest018()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>12345678901234567890</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>3001</ResultCode>");
            responseSb.AppendLine("      <Message>項目サイズエラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest019()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>123</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>3002</ResultCode>");
            responseSb.AppendLine("      <Message>項目サイズエラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest020()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>1234</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>3003</ResultCode>");
            responseSb.AppendLine("      <Message>項目サイズエラー</Message>");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// Beacon設定情報がない店舗
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest021()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>99</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>999</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>0</ResultCode>");
            responseSb.AppendLine("      <Message />");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 4件のBeacon設定情報を取得
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest022()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>0</ResultCode>");
            responseSb.AppendLine("      <Message />");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("    <BeaconSettingModelList>");
            responseSb.AppendLine("      <beaconNumber>1</beaconNumber>");
            responseSb.AppendLine("      <CdUuid>00000000-0000-0000-0000-000000000000</CdUuid>");
            responseSb.AppendLine("      <CdMajor>1</CdMajor>");
            responseSb.AppendLine("      <CdMinor>1</CdMinor>");
            responseSb.AppendLine("      <MjRssi>-50</MjRssi>");
            responseSb.AppendLine("      <CdTarea>01</CdTarea>");
            responseSb.AppendLine("      <CdTableno>01</CdTableno>");
            responseSb.AppendLine("    </BeaconSettingModelList>");
            responseSb.AppendLine("    <BeaconSettingModelList>");
            responseSb.AppendLine("      <beaconNumber>1</beaconNumber>");
            responseSb.AppendLine("      <CdUuid>99999999-9999-9999-9999-999999999999</CdUuid>");
            responseSb.AppendLine("      <CdMajor>1</CdMajor>");
            responseSb.AppendLine("      <CdMinor>1</CdMinor>");
            responseSb.AppendLine("      <MjRssi>-40</MjRssi>");
            responseSb.AppendLine("      <CdTarea>01</CdTarea>");
            responseSb.AppendLine("      <CdTableno>01</CdTableno>");
            responseSb.AppendLine("    </BeaconSettingModelList>");
            responseSb.AppendLine("    <BeaconSettingModelList>");
            responseSb.AppendLine("      <beaconNumber>1</beaconNumber>");
            responseSb.AppendLine("      <CdUuid>00000000-0000-0000-0000-000000000000</CdUuid>");
            responseSb.AppendLine("      <CdMajor>1</CdMajor>");
            responseSb.AppendLine("      <CdMinor>2</CdMinor>");
            responseSb.AppendLine("      <MjRssi>-60</MjRssi>");
            responseSb.AppendLine("      <CdTarea>01</CdTarea>");
            responseSb.AppendLine("      <CdTableno>02</CdTableno>");
            responseSb.AppendLine("    </BeaconSettingModelList>");
            responseSb.AppendLine("    <BeaconSettingModelList>");
            responseSb.AppendLine("      <beaconNumber>1</beaconNumber>");
            responseSb.AppendLine("      <CdUuid>00000000-0000-0000-0000-000000000000</CdUuid>");
            responseSb.AppendLine("      <CdMajor>2</CdMajor>");
            responseSb.AppendLine("      <CdMinor>1</CdMinor>");
            responseSb.AppendLine("      <MjRssi>-70</MjRssi>");
            responseSb.AppendLine("      <CdTarea>02</CdTarea>");
            responseSb.AppendLine("      <CdTableno>01</CdTableno>");
            responseSb.AppendLine("    </BeaconSettingModelList>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 設定値マスタにBeacon取得数がない為、Beacon設定情報を取得しない
        /// </summary>
        [TestMethod]
        public void IC9L00303UnitTest023()
        {
            StringBuilder requestSb = new StringBuilder();
            requestSb.AppendLine("<Request>");
            requestSb.AppendLine("  <Head>");
            requestSb.AppendLine("    <TransmissionDate>2017/02/08 12:00:00</TransmissionDate>");
            requestSb.AppendLine("  </Head>");
            requestSb.AppendLine("  <Detail>");
            requestSb.AppendLine("    <CdKaisya>00</CdKaisya>");
            requestSb.AppendLine("    <CdTenpo>001</CdTenpo>");
            requestSb.AppendLine("  </Detail>");
            requestSb.Append("</Request>");

            WebService WebService = new WebService();
            var response = WebService.IC9L00303(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00303Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>0</ResultCode>");
            responseSb.AppendLine("      <Message />");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }
    }
}
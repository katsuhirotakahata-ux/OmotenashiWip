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
    /// 工程情報取得のUnitTest
    /// </summary>
    [TestClass]
    public class IC9L00304ServiceUnitTest
    {
        public IC9L00304ServiceUnitTest()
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
        public void GetProcessListUnitTest001()
        {
            string kaisyaCd = "99";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00304");

            Assert.AreEqual(0, context.IC9L00304Repository.GetProcessList(kaisyaCd, tenpoCd).Count);
        }

        /// <summary>
        /// 存在しない店舗コード
        /// </summary>
        [TestMethod]
        public void GetProcessListUnitTest002()
        {
            string kaisyaCd = "00";
            string tenpoCd = "999";
            var context = new L0DbAccessContext("IC9L00304");

            Assert.AreEqual(0, context.IC9L00304Repository.GetProcessList(kaisyaCd, tenpoCd).Count);
        }

        /// <summary>
        /// 工程情報を取得
        /// </summary>
        [TestMethod]
        public void GetProcessListUnitTest003()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            var context = new L0DbAccessContext("IC9L00304");

            List<IC9L00304DTO> list = context.IC9L00304Repository.GetProcessList(kaisyaCd, tenpoCd);
            Assert.AreEqual(5, list.Count);

            Assert.AreEqual("02", list[0].CdProcess);
            Assert.AreEqual("テストデータ02", list[0].MjProcess);
            Assert.AreEqual("1", list[0].NoDispodr);

            Assert.AreEqual("03", list[1].CdProcess);
            Assert.AreEqual("テストデータ03", list[1].MjProcess);
            Assert.AreEqual("1", list[1].NoDispodr);

            Assert.AreEqual("AA", list[2].CdProcess);
            Assert.AreEqual("テストデータ05", list[2].MjProcess);
            Assert.AreEqual("1", list[2].NoDispodr);

            Assert.AreEqual("04", list[3].CdProcess);
            Assert.AreEqual("テストデータ04", list[3].MjProcess);
            Assert.AreEqual("2", list[3].NoDispodr);

            Assert.AreEqual("01", list[4].CdProcess);
            Assert.AreEqual("テストデータ01", list[4].MjProcess);
            Assert.AreEqual(null, list[4].NoDispodr);
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest004()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00304(null);

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest005()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00304("");

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest006()
        {
            WebService WebService = new WebService();
            var response = WebService.IC9L00304("<Request></Request");

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が空
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest007()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest008()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest009()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest010()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest011()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest012()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest013()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest014()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 工程情報がない店舗
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest015()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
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
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }

        /// <summary>
        /// 5件の工程情報を取得
        /// </summary>
        [TestMethod]
        public void IC9L00304UnitTest016()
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
            var response = WebService.IC9L00304(requestSb.ToString());

            StringBuilder responseSb = new StringBuilder();
            responseSb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-16\"?>");
            responseSb.AppendLine("<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/IC9L00304Response.xsd\">");
            responseSb.AppendLine("  <Head>");
            responseSb.AppendLine(string.Format("    <ReceivedDate>{0}</ReceivedDate>", response.Head.ReceivedDate));
            responseSb.AppendLine(string.Format("    <TransmissionDate>{0}</TransmissionDate>", response.Head.TransmissionDate));
            responseSb.AppendLine("  </Head>");
            responseSb.AppendLine("  <Detail>");
            responseSb.AppendLine("    <Common>");
            responseSb.AppendLine("      <ResultCode>0</ResultCode>");
            responseSb.AppendLine("      <Message />");
            responseSb.AppendLine("    </Common>");
            responseSb.AppendLine("    <ProcessList>");
            responseSb.AppendLine("      <ProcessCode>02</ProcessCode>");
            responseSb.AppendLine("      <ProcessName>テストデータ02</ProcessName>");
            responseSb.AppendLine("      <DisplayOrder>1</DisplayOrder>");
            responseSb.AppendLine("    </ProcessList>");
            responseSb.AppendLine("    <ProcessList>");
            responseSb.AppendLine("      <ProcessCode>03</ProcessCode>");
            responseSb.AppendLine("      <ProcessName>テストデータ03</ProcessName>");
            responseSb.AppendLine("      <DisplayOrder>1</DisplayOrder>");
            responseSb.AppendLine("    </ProcessList>");
            responseSb.AppendLine("    <ProcessList>");
            responseSb.AppendLine("      <ProcessCode>AA</ProcessCode>");
            responseSb.AppendLine("      <ProcessName>テストデータ05</ProcessName>");
            responseSb.AppendLine("      <DisplayOrder>1</DisplayOrder>");
            responseSb.AppendLine("    </ProcessList>");
            responseSb.AppendLine("    <ProcessList>");
            responseSb.AppendLine("      <ProcessCode>04</ProcessCode>");
            responseSb.AppendLine("      <ProcessName>テストデータ04</ProcessName>");
            responseSb.AppendLine("      <DisplayOrder>2</DisplayOrder>");
            responseSb.AppendLine("    </ProcessList>");
            responseSb.AppendLine("    <ProcessList>");
            responseSb.AppendLine("      <ProcessCode>01</ProcessCode>");
            responseSb.AppendLine("      <ProcessName>テストデータ01</ProcessName>");
            responseSb.AppendLine("      <DisplayOrder />");
            responseSb.AppendLine("    </ProcessList>");
            responseSb.AppendLine("  </Detail>");
            responseSb.Append("</Response>");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(responseSb.ToString(), writer.ToString());
            }
        }
    }
}
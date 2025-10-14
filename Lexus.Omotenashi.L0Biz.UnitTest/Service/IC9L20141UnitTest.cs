using System;
using System.Text;
using System.Collections.Generic;
using System.Security;
using System.IO;
using System.Xml.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class IC9L20141UnitTest
    {
        //送信XMLのテンプレート
        string paraxml = @"<?xml version=""1.0"" encoding=""utf-16""?>
        <Request xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"">
            <Head>
                <TransmissionDate>{1}</TransmissionDate>
            </Head>
            <Detail>
                <CdKaisya>02</CdKaisya>
                <CdTenpo>108</CdTenpo>
                <CdNotifyVisit>{0}</CdNotifyVisit>
                <CdRaitenMokuteki>99</CdRaitenMokuteki>
                <MjRaitenMokuteki>その他</MjRaitenMokuteki>
                <KbGaisyutu>1</KbGaisyutu>
                <DdModori>20210101</DdModori>
                <TmModori>0000</TmModori>
                <CdSntagyme></CdSntagyme>
            </Detail>
        </Request>";

        [TestMethod]
        public void TestFuguai_034()
        {
            var srv = new Lexus.Omotenashi.L2Web.WebService.WebServices();

            srv.FUNC_ID_RECV_NUMBER = "UNIT_TEST";

            var target = new List<string[]>();
            target.Add(new string[] { "1", "16369" });
            target.Add(new string[] { "2", "99999" });

            foreach (var t in target)
            {
                IC9L20141ResponseXmlData result = srv.IC9L20141(string.Format(paraxml, t[1], DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));

                //取得結果比較
                switch (t[0])
                {
                    case "1":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        Assert.AreEqual("", result.Detail.Message.ToString());
                        break;

                    case "2":
                        Assert.AreEqual("5004", result.Detail.ResultCode.ToString());
                        Assert.AreEqual("来店通知_モジュール固有エラー", result.Detail.Message.ToString());
                        break;
                }
            }
        }
    }
}

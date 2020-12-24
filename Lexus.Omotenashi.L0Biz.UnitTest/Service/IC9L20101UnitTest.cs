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
    public class IC9L20101UnitTest
    {
        //送信XMLのテンプレート
        string paraxml = @"<?xml version=""1.0"" encoding=""utf-16""?>
<Request xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"">
  <Head>
    <TransmissionDate>{4}</TransmissionDate>
  </Head>
  <Detail>
    <DdKenchi>{4}</DdKenchi>
    <CdKaisya>02</CdKaisya>
    <CdTenpo>108</CdTenpo>
    <CdHanbaitn>24765</CdHanbaitn>
    <CdKamera>A</CdKamera>
    <NoRikush>{0}</NoRikush>
    <NoSyasyu>{1}</NoSyasyu>
    <NoGyotai>{2}</NoGyotai>
    <NoSeiri>{3}</NoSeiri>
    <KbSyasyu>1</KbSyasyu>
    <KbInOut>1</KbInOut>
    <VclPicNm>a.jpg</VclPicNm>
  </Detail>
</Request>";


        [TestMethod]
        public void TestKyakuzokusei()
        {
            var srv = new Lexus.Omotenashi.L2Web.WebService.WebServices();

            srv.FUNC_ID_RECV_NUMBER = "UNIT_TEST";

            var target = new List<string[]>();
            target.Add(new string[] { "1", "060700072", "尾張小牧", "335", "ち", "0707" });
            target.Add(new string[] { "2", "090600030", "名古屋", "333", "ね", "0414" });
            target.Add(new string[] { "3", "140500106", "名古屋", "330", "ゆ", "9630" });
            target.Add(new string[] { "4", "120100116", "岡崎", "330", "さ", "4345" });
            target.Add(new string[] { "5", "100300044", "名古屋", "336", "ひ", "0617" });
            target.Add(new string[] { "6", "091100090", "名古屋", "330", "ち", "1895" });
            target.Add(new string[] { "7", "100300098", "豊田", "330", "の", "1222" });
            target.Add(new string[] { "8", "060700013", "三河", "332", "の", "5050" });
            target.Add(new string[] { "9", "080300046", "名古屋", "334", "そ", "2112" });
            target.Add(new string[] { "10", "080700001", "大阪", "330", "る", "3993" });
            target.Add(new string[] { "11", "050800017", "名古屋", "346", "さ", "0345" });
            target.Add(new string[] { "12", "050900029", "品川", "339", "ら", "1031" });
            target.Add(new string[] { "13", "050800009", "名古屋", "337", "り", "0020" });
            target.Add(new string[] { "14", "050400919", "名古屋", "333", "ぬ", "8888" });
            target.Add(new string[] { "15", "050800002", "名古屋", "331", "て", "8998" });  //  ai客だけど車がJのみ
            target.Add(new string[] { "151", "J01193624", "名古屋", "539", "せ", "0118" }); //　Jのみ担当無し
            target.Add(new string[] { "152", "J00405219", "名古屋", "300", "め", "2515" }); //　Jのみ担当あり
            target.Add(new string[] { "17", "", "名古屋", "333", "あ", "0817" });           //　新規
            target.Add(new string[] { "12", "050900033", "名古屋", "342", "り", "0919" });
            target.Add(new string[] { "12", "050900042", "春日井", "310", "さ", "0291" });
            target.Add(new string[] { "12", "050900043", "春日井", "310", "す", "0755" });
            target.Add(new string[] { "12", "051000031", "名古屋", "304", "つ", "4821" });
            target.Add(new string[] { "12", "051000033", "名古屋", "335", "さ", "0529" });
            target.Add(new string[] { "12", "051000044", "名古屋", "339", "も", "1129" });
            target.Add(new string[] { "12", "051000048", "尾張小牧", "363", "と", "0011" });
            target.Add(new string[] { "12", "051000008", "名古屋", "349", "ら", "1211" });

            foreach (var t in target)
            {
                Assert.IsNotNull(srv.IC9L20101(string.Format(paraxml, t[2], t[3], t[4], t[5], DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))));
            }

        }

        [TestMethod]
        public void TestKyakuzokusei2()
        {
            var srv = new Lexus.Omotenashi.L2Web.WebService.WebServices();

            srv.FUNC_ID_RECV_NUMBER = "UNIT_TEST";

            var target = new List<string[]>();
            target.Add(new string[] { "12", "050900053", "名古屋", "350", "り", "1515" });

            foreach (var t in target)
            {
                Assert.IsNotNull(srv.IC9L20101(string.Format(paraxml, t[2], t[3], t[4], t[5], DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))));
            }

        }


        [TestMethod]
        public void TestKyakuzokusei3()
        {
            var context = new L0ServiceContext("UNIT_TEST2");
            var srv = new Lexus.Omotenashi.L0Biz.Service.NotifyVisitInfomationService(context);

            Assert.IsNotNull( srv.Leave(699,DateTime.Now,"0" ));

        }

        [TestMethod]
        public void TestFuguai_112()
        {
            var srv = new Lexus.Omotenashi.L2Web.WebService.WebServices();

            srv.FUNC_ID_RECV_NUMBER = "UNIT_TEST";

            var target = new List<string[]>();
            target.Add(new string[] { "1", "123456789", "名古屋", "304", "た", "6604" });//既存車両
            target.Add(new string[] { "2", "123456789", "名古屋", "301", "ア", "6601" });//既存車両
            target.Add(new string[] { "3", "123456789", "名古屋", "333", "ｻ", "3333" });
            target.Add(new string[] { "4", "123456789", "名古屋", "360", "１", "1121" });//既存車両
            target.Add(new string[] { "5", "123456789", "名古屋", "555", "2", "5555" });
            target.Add(new string[] { "6", "123456789", "名古屋", "678", "Ｋ", "4563" });//既存車両
            target.Add(new string[] { "7", "123456789", "名古屋", "777", "B", "7777" });
            target.Add(new string[] { "8", "123456789", "名古屋", "888", "？", "8888" });
            target.Add(new string[] { "9", "123456789", "名古屋", "999", "?", "9999" });
            target.Add(new string[] { "10", "123456789", "名古屋", "304", "ﾀ", "6604" });//既存車両
            target.Add(new string[] { "11", "123456789", "名古屋", "360", "1", "1121" });//既存車両
            target.Add(new string[] { "12", "123456789", "名古屋", "678", "K", "4563" });//既存車両
            target.Add(new string[] { "13", "123456789", "名古屋", "310", "わ", "6610" });//既存車両(Aiのみ)
            target.Add(new string[] { "14", "123456789", "名古屋", "346", "り", "0007" });//既存車両(iCJのみ)
            target.Add(new string[] { "15", "123456789", "名古屋", "012", "あ", "8888" });//既存車両(おもてなしのみ)
            target.Add(new string[] { "16", "123456789", "名古屋", "310", "わ", "6610" });//既存車両(Aiとおもてなしのみ)
            target.Add(new string[] { "17", "123456789", "名古屋", "346", "り", "0007" });//既存車両(iCJとおもてなしのみ)
            target.Add(new string[] { "18", "123456789", "名古屋", "999", "あ", "9999" });//既存車両(AiとiCJとおもてなし)
            target.Add(new string[] { "19", "123456789", "名古屋", "951", "え", "3589" });//新規車両(Ai、iCJ、おもてなし)
            target.Add(new string[] { "20", "123456789", "名古屋", "341", "Ｅ", "7000" });//既存車両(Aiのみ)
            target.Add(new string[] { "21", "123456789", "名古屋", "000", "Ｈ", "9154" });//既存車両(iCJのみ)
            target.Add(new string[] { "22", "123456789", "名古屋", "678", "Ｍ", "4563" });//既存車両(おもてなしのみ)
            target.Add(new string[] { "23", "123456789", "名古屋", "341", "Ｅ", "7000" });//既存車両(Aiとおもてなしのみ)
            target.Add(new string[] { "24", "123456789", "名古屋", "000", "Ｈ", "9154" });//既存車両(iCJとおもてなしのみ)
            target.Add(new string[] { "25", "123456789", "名古屋", "000", "Ｈ", "9154" });//既存車両(AiとiCJとおもてなし)
            target.Add(new string[] { "26", "123456789", "名古屋", "123", "Ｚ", "1234" });//新規車両(Ai、iCJ、おもてなし)

            foreach (var t in target)
            {
                IC9L20101ResponseXmlData result =  srv.IC9L20101(string.Format(paraxml, t[2], t[3], t[4], t[5], DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));

                //取得結果比較
                switch (t[0])
                {
                    case "1":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "2":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "3":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "4":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "5":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "6":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "7":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "8":
                        Assert.AreEqual("4009", result.Detail.ResultCode.ToString());
                        Assert.AreEqual("値チェックエラー", result.Detail.Message.ToString());
                        break;

                    case "9":
                        Assert.AreEqual("4009", result.Detail.ResultCode.ToString());
                        Assert.AreEqual("値チェックエラー", result.Detail.Message.ToString());
                        break;

                    case "10":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "11":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "12":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "13":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "14":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "15":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "16":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "17":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "18":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "19":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "20":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "21":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "22":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "23":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "24":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "25":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    case "26":
                        Assert.AreEqual("0", result.Detail.ResultCode.ToString());
                        break;

                    default:
                        break;
                }
            }
        }
    
    }
}

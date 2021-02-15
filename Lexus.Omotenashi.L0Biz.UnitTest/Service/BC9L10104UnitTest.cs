using System;
using System.Text;
using System.Collections.Generic;
using System.Security;
using System.IO;
using System.Xml.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{


    [TestClass]
    public class BC9L10104UnitTest
    {
        [TestMethod]
        public void TestFuguai_129()
        {
            //下記の処理をL2WebからL1Biz.serviceに変更したい
            var srv = new Lexus.Omotenashi.L2Web.WebService.WebServices();

            var target = new List<string[]>();
            target.Add(new string[] { "1", "02", "108", "12345"});
            target.Add(new string[] { "2", "02", "108", "12345" });
            target.Add(new string[] { "3", "02", "108", "12345" });
            target.Add(new string[] { "4", null, "108", "12345" });
            target.Add(new string[] { "5", "02", null, "12345" });
            target.Add(new string[] { "6", "02", "108", "あ" });
            target.Add(new string[] { "7", "02", "108", "12345", "123", "12345" });
            target.Add(new string[] { "8", "02", "108", "12345", "123", "12345" });
            target.Add(new string[] { "9", "02", "108", "12345", "123", "12345" });
            target.Add(new string[] { "10", null, "108", "12345", "123", "12345" });
            target.Add(new string[] { "11", "02", null, "12345", "123", "12345" });
            target.Add(new string[] { "12", "02", "108", "あ", "123", "12345" });
            target.Add(new string[] { "13", "02", "108", "12345", "あ", "12345" });
            target.Add(new string[] { "14", "02", "108", "12345", "123", "あ" });

            foreach (var t in target)
            {
                switch (t[0])
                {
                    case "1":
                        break;

                    default:
                        break;
                }
            }
        }
    }
}

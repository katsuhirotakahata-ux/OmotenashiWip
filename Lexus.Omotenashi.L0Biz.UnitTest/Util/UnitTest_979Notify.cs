using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    [TestClass]
    public class UnitTest_979Notify
    {
        [TestMethod]
        public void TestNomal()
        {
            L0ServiceContext context = new L0ServiceContext("");
            Dictionary<string,string> parameters = new Dictionary<string,string>();
            parameters.Add("OTAIKBN", "4310");
            context.GeneralPurposeNotification.Notify("02", "108", "4310", parameters);
        }
    }
}

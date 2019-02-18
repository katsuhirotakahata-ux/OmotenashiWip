using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    [TestClass]
    public class UnitTest_664
    {
        [TestMethod]
        public void testMain()
        {
            L1Biz.Service.L1ServiceContext context = new L1Biz.Service.L1ServiceContext("");
            context.ReservationRefreshBatch.ReservationRefresh("02", "108", "20170529");


        }
    }
}

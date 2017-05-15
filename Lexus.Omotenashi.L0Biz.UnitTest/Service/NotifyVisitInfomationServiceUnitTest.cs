using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 来店通知情報操作APIのUnitTest
    /// </summary>
    [TestClass]
    public class NotifyVisitInfomationServiceUnitTest
    {
        #region Leave関数

        [TestMethod]
        public void Leave_Test001()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 345;
            string FgCancel = "0";
            string result = context.NotifyVisitInfomationService.Leave(cdRtt, DateTime.Now, FgCancel);

            Assert.AreEqual(result, "0");
        }

        [TestMethod]
        public void Leave_Test002()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 345;
            string FgCancel = "1";
            string result = context.NotifyVisitInfomationService.Leave(cdRtt, DateTime.Now, FgCancel);

            Assert.AreEqual(result, "0");
        }






        #endregion


    }
}

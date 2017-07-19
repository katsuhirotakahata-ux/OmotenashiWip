using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class TenpoFloorServiceUnitTest
    {
        // 引数
        private string cdKaisya = "02";
        private string cdTenpo = "108";

        private L0ServiceContext l0context = new L0ServiceContext("AC9L30XXX");

        [TestMethod]
        public void TestMethod1()
        {
            var cp = new CommonParameter("AC9L30XXX")
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo
            };
            var ret = l0context.TenpoFloorService.GetTFloorInfo(cp);
        }
    }
}

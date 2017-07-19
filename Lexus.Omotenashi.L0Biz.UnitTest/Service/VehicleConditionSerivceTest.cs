using System;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleCondition;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class VehicleConditionServiceTest
    {
        //CommonParameter cp = new CommonParameter("TESTCP")
        //{
        //    cdKaisya = "02",
        //    cdTenpo = "108"
        //};

        private L0ServiceContext l0context = new L0ServiceContext("MOCK");

        /// <summary>
        /// 作業進捗予実取得API
        /// </summary>
        [TestMethod]
        public void GetWorkSequenceTest()
        {
            var cp = new CommonParameter("TEST00")
            {
                cdKaisya = "02",
                cdTenpo = "108"
            };
            //var rttId = 2481;
            var rttId = 2514;
            var mokutekiCd = "10";

            var l0Context = new L0ServiceContext("TEST01");
            try
            {
                //l0context.Start();
                var ret = l0Context.VehicleConditionService.GetWorkSequence(cp.cdKaisya, cp.cdTenpo, rttId, mokutekiCd);
                //l0context.Success();
            }
            catch (Exception e)
            {
                //l0context.Abort();
                Log.Error(e.Message);
                throw;
            }
        }
    }
}

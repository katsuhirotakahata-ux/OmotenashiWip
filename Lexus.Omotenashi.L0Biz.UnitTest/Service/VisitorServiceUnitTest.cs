using System;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Visitor;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class VisitorServiceUnitTest
    {
        CommonParameter cp = new CommonParameter("TESTCP")
        {
            cdKaisya = "02",
            cdTenpo = "108"
        };

        /// <summary>
        /// 外出エリア移動テスト01
        /// </summary>
        [TestMethod]
        public void SetOutAreaTest01()
        {
            var l0Context = new L0ServiceContext("TEST01");

            var rttCd = 1894;   // 来店通知ID
            var chipNo = 1;     // チップNo

            var ret = new OutAreaModel();

            try
            {
                l0Context.Start();

                // 外出エリア登録
                ret = l0Context.VisitorService.SetOutArea(cp, rttCd, chipNo);

                l0Context.Success();

                // APIの実行結果が0：成功の場合
                if (ret.Result == 0)
                {
                    // 顧客情報更新通知(エリア移動時)
                }
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreNotEqual(new OutAreaModel(), ret);
            Assert.AreEqual(0, ret.Result);

        }
    }
}

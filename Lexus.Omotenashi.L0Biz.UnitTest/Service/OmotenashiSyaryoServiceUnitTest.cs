using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class OmotenashiSyaryoServiceUnitTest
    {
        #region HasRecall

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        [ExpectedException(typeof(ArgumentException))]
        public void HasRecall_FT_001()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 0;
            decimal cdCstmr = 1805090201;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            // 例外が送出されるはずなので正常に処理を抜けたらエラー
            Assert.Fail();
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        [ExpectedException(typeof(ArgumentException))]
        public void HasRecall_FT_002()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090301;
            decimal cdCstmr = 0;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            // 例外が送出されるはずなので正常に処理を抜けたらエラー
            Assert.Fail();
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_003()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090301;
            decimal cdCstmr = 1805090201;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_004()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090302;
            decimal cdCstmr = 1805090202;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_005()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090303;
            decimal cdCstmr = 1805090203;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_006()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090304;
            decimal cdCstmr = 1805090204;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_007()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090305;
            decimal cdCstmr = 1805090205;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_008()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090306;
            decimal cdCstmr = 1805090206;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_009()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090307;
            decimal cdCstmr = 1805090207;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_010()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090308;
            decimal cdCstmr = 1805090208;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_011()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090309;
            decimal cdCstmr = 1805090209;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_012()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090310;
            decimal cdCstmr = 1805090210;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_013()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090311;
            decimal cdCstmr = 1805090211;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsTrue(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_014()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090312;
            decimal cdCstmr = 1805090212;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsTrue(result);
        }

        [TestMethod, TestCategory("HasRecall"), TestCategory("福岡AppleWatch追加要望対応")]
        public void HasRecall_FT_015()
        {
            L0ServiceContext context = new L0ServiceContext("UNITTEST");
            // パラメータ
            decimal cdVcl = 1805090313;
            decimal cdCstmr = 1805090213;
            bool result = context.OmotenashiSyaryoService.HasRecall(cdVcl, cdCstmr);

            Assert.IsFalse(result);
        }
        #endregion
    }
}

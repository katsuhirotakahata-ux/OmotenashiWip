using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 顔認証関連共通処理 の UnitTestクラス
    /// </summary>
    [TestClass]
    public class FaceAuthenticationServiceUnitTest
    {
        #region UT-622

        #region 共通

        private VisitNoticeLinkedFaceData CreateParam(decimal cdRtt, decimal cdKaotuti, decimal cdCstmr, string kbZokugara)
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // 顔認証情報リスト
            var faceDataList = new List<FaceChipData>();
            var facedata1 = new FaceChipData()
            {
                CdKaotuti = cdKaotuti,
                CdCstmr = cdCstmr,
                KbZokugara = kbZokugara
            };

            faceDataList.Add(facedata1);

            var data = new VisitNoticeLinkedFaceData()
            {
                CdRtt = cdRtt,
                FaceChipList = faceDataList
            };

            return data;
        }

        #endregion

        #region テスト関数

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_001()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300001, 6682301001, 0, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_002()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");
            
            // パラメタ―生成
            var data = CreateParam(6682300002, 6682301002, 0, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_003()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300003, 6682301003, 6682302003, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_004()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300004, 6682301004, 6682302004, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_005()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300005, 6682301005, 10005, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_006()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300006, 6682301006, 10006, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_007()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300007, 6682301007, 0, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_008()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300008, 6682301008, 0, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_009()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300009, 6682301009, 0, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_010()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300010, 6682301010, 0, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_011()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300011, 6682301011, 6682302011, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_012()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300012, 6682301012, 6682302012, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_013()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300013, 6682301013, 6682302013, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_014()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300014, 6682301014, 6682302014, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_015()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300015, 6682301015, 10015, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_016()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300016, 6682301016, 10016, "0");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_017()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300017, 6682301017, 10017, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateLinkedFaceInfo"), TestCategory("UT622")]
        public void UT622_018()
        {
            L0ServiceContext context = new L0ServiceContext("UT622");

            // パラメタ―生成
            var data = CreateParam(6682300018, 6682301018, 10018, "9");

            string result = context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);

            Assert.AreEqual(result, "0");
        }
        
        
        #endregion



        #endregion
    }
}

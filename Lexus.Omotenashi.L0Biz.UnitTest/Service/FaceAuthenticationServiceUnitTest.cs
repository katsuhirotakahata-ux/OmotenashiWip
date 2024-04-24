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
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string settingValue = "1";
           // context.SC9L09804.UpdateStaffInformation(kaisyaCd, tenpoCd, settingValue);
        }

        
        
        #endregion



        #endregion
    }
}

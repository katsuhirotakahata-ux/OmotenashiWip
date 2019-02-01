using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    [TestClass]
    public class UnitTest_895
    {
        [TestMethod]
        public void UnitTest895()
        {
            //インフォメーションマーク表示判定API （単体）
            TestCheckInformationMarkDisplay();

            //インフォメーションマーク表示判定API （複数）
            TestCheckInformationMarkDisplayList();
        }

        public void TestCheckInformationMarkDisplay()
        {
            L0ServiceContext context = new L0ServiceContext("");

            InformationMarkDisplayResultInfo resultInfo = new InformationMarkDisplayResultInfo();

            InformationMarkDisplayJudgeInfo judgeInfo = new InformationMarkDisplayJudgeInfo();

            judgeInfo.Key = "あいうえお";
            judgeInfo.Ryuui = "りゅうい";

            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfo);

            string strKey = resultInfo.Key;
            bool strFlg = resultInfo.Result;

        }

        public void TestCheckInformationMarkDisplayList()
        {
            L0ServiceContext context = new L0ServiceContext("");
            List<InformationMarkDisplayResultInfo> resultInfoList = new List<InformationMarkDisplayResultInfo>();
            List<InformationMarkDisplayJudgeInfo> judgeInfoList = new List<InformationMarkDisplayJudgeInfo>();

            for (int i = 0; i < 10; i++)
            {
                InformationMarkDisplayJudgeInfo judgeInfo = new InformationMarkDisplayJudgeInfo();

                judgeInfo.Key = "あいうえお" + i;

                if (i % 2 == 1)
                {
                    judgeInfo.Ryuui = "りゅうい" + i;
                }

                judgeInfoList.Add(judgeInfo);
            }

            resultInfoList = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfoList);

            for (int i = 0; i < resultInfoList.Count; i++)
            {
                string strKey = resultInfoList[i].Key;
                bool strFlg = resultInfoList[i].Result;
            }
        }

    }
}

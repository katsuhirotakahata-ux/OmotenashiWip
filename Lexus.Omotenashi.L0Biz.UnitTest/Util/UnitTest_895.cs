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
        L0ServiceContext context = new L0ServiceContext("");
        InformationMarkDisplayResultInfo resultInfo;
        InformationMarkDisplayJudgeInfo judgeInfo;
        List<InformationMarkDisplayResultInfo> resultInfoList;
        List<InformationMarkDisplayJudgeInfo> judgeInfoList;

        [TestMethod]
        public void UnitTest895()
        {
            //test006to15ForList();
            TestCheckInformationMarkDisplayList();
            TestCheckInformationMarkDisplayList();
        }

        public void test006to15ForList()
        {
            judgeInfoList = new List<InformationMarkDisplayJudgeInfo>();

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー①";
            judgeInfo.Memo = "メモ";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー②";
            judgeInfo.Goyomei = "ご用命あり";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー③";
            judgeInfo.Ryuui = "留意事項";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー④";
            judgeInfo.CarYobiKbn = "車両予備区分";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑤";
            judgeInfo.CustomersYobiKbn = "カスタマー予備区分";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑥";
            judgeInfo.ECare = "eケア検知あり";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑦";
            judgeInfo.Birthday = "誕生日登録者前後1週間該当あり";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑧";
            judgeInfo.Daisya = "代車あり";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑨";
            judgeInfo.Okonomi = "お好み有り";
            judgeInfoList.Add(judgeInfo);

            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー⑩";
            judgeInfo.Recall = "リコールあり";
            judgeInfoList.Add(judgeInfo);

            //テスト18
            //judgeInfo = new InformationMarkDisplayJudgeInfo();
            //judgeInfo.Key = "キー⑩";
            //judgeInfo.Recall = "リコールあり";
            //judgeInfoList.Add(judgeInfo);

            //judgeInfo = new InformationMarkDisplayJudgeInfo();
            //judgeInfo.Key = null;
            //judgeInfo.Memo = "メモ";
            //judgeInfoList.Add(judgeInfo);

            resultInfoList = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfoList);

            if (resultInfoList == null)
            {
                return;
            }

            Log.Info("結果リスト件数:" + resultInfoList.Count);
            Log.Info("****** 結果リスト内容確認開始 ******* ");
            foreach (InformationMarkDisplayResultInfo resultInfo in resultInfoList)
            {
                Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
            }
            Log.Info("****** 結果リスト内容確認終了 ********");
        }

        public void test006to15()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "⑥";
            judgeInfo.Memo = "メモ";
            judgeInfo.Key = "テスト７";
            judgeInfo.Goyomei = "ご用命あり";
            judgeInfo.Key = "テスト8";
            judgeInfo.Ryuui = "留意事項";
            judgeInfo.Key = "テスト9";
            judgeInfo.CarYobiKbn = "車両予備区分";
            judgeInfo.Key = "テスト10";
            judgeInfo.CustomersYobiKbn = "カスタマー予備区分";
            judgeInfo.Key = "テスト11";
            judgeInfo.ECare = "eケア検知あり";
            judgeInfo.Key = "テスト12";
            judgeInfo.Birthday = "誕生日登録者前後1週間該当あり";
            judgeInfo.Key = "テスト13";
            judgeInfo.Daisya = "代車あり";
            judgeInfo.Key = "テスト14";
            judgeInfo.Okonomi = "お好み有り";
            judgeInfo.Key = "テスト15";
            judgeInfo.Recall = "リコールあり";

            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }



        public void test001List()
        {
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "キー";
            judgeInfo.Ryuui = "りゅうい";
            judgeInfoList = new List<InformationMarkDisplayJudgeInfo>();
            judgeInfoList.Add(null);

            resultInfoList = context.InformationMarkService.CheckInformationMarkDisplay("04", "108", judgeInfoList);

            if (resultInfoList == null)
            {
                return;
            }

            Log.Info("結果リスト件数:" + resultInfoList.Count);
            Log.Info("****** 結果リスト内容確認開始 ******* ");
            foreach (InformationMarkDisplayResultInfo resultInfo in resultInfoList)
            {
                Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
            }
            Log.Info("****** 結果リスト内容確認終了 ********");
        }

        public void test001()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "あいうえお";
            judgeInfo.Ryuui = "りゅうい";
            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("", "108", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }

        public void test002()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "あいうえお";
            judgeInfo.Ryuui = "りゅうい";
            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }

        public void test003()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = null;
            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }

        public void test004()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "";
            judgeInfo.Ryuui = "りゅうい";
            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }

        public void test005()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();
            judgeInfo.Key = "あいうえお";
            judgeInfo.Ryuui = "りゅうい";
            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("03", "108", judgeInfo);

            Log.Info("キー = [" + resultInfo.Key + "]、結果 = [" + resultInfo.Result + "]");
        }



        public void TestCheckInformationMarkDisplay()
        {
            resultInfo = new InformationMarkDisplayResultInfo();
            judgeInfo = new InformationMarkDisplayJudgeInfo();

            judgeInfo.Key = "あいうえお";
            judgeInfo.Ryuui = "りゅうい";

            resultInfo = context.InformationMarkService.CheckInformationMarkDisplay("02", "108", judgeInfo);

            string strKey = resultInfo.Key;
            bool strFlg = resultInfo.Result;

            Log.Info("strFlg = " + strFlg);

            //System.Diagnostics.Debug.WriteLine("Key = " + resultInfo.Key + "strFlg = " + resultInfo.Result);
            
        }
        ////////////////////////////////////////////////////

        public void TestCheckInformationMarkDisplayList()
        {
            resultInfoList = new List<InformationMarkDisplayResultInfo>();
            judgeInfoList = new List<InformationMarkDisplayJudgeInfo>();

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

                Log.Info(" item" + i + " , strFlg = " + strFlg);

                System.Diagnostics.Debug.WriteLine(" item" + i + " , key = " + resultInfoList[i].Key + " , result " + resultInfoList[i].Result);
            }
        }
        ///////////////////////////////////////////////////////

    }
}

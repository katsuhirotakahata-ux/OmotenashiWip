using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// LoginServiceUnitTest の概要の説明
    /// </summary>
    [TestClass]
    public class LoginServiceUnitTest
    {
        public LoginServiceUnitTest()
        {
            //
            // TODO: コンストラクター ロジックをここに追加します
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///現在のテストの実行についての情報および機能を
        ///提供するテスト コンテキストを取得または設定します。
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region 追加のテスト属性
        //
        // テストを作成する際には、次の追加属性を使用できます:
        //
        // クラス内で最初のテストを実行する前に、ClassInitialize を使用してコードを実行してください
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // クラス内のテストをすべて実行したら、ClassCleanup を使用してコードを実行してください
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // 各テストを実行する前に、TestInitialize を使用してコードを実行してください
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // 各テストを実行した後に、TestCleanup を使用してコードを実行してください
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestMethod1()
        {
            //			
            // TODO: テスト ロジックをここに追加します			
            //			
            L0ServiceContext UnitTest = new L0ServiceContext("UnitTest");

            var rnt = UnitTest.NotifyVisitService.Notify(new L0Biz.Models.NotifyVisitInfo()
            {
                Notification = new L0DbAccess.DTO.TVWL225TDTO()
                {
                    CdRtt = 1,
                    CdKaisya = "02",
                    CdTenpo = "108",
                    DtKenti = new DateTime(),
                    KjRikusim = "名古屋",
                    KbNosyasyu = "305",
                    CdNogyotai = "ほ",
                    NoNoseiri = "8888",
                    CdGcamera = "100",
                    KbSyasyu = "1",
                    KbInout = "2",
                    MjVclpicnm = "car.jpg",
                    CdCstmr = 10027,
                    CdVcl = 20026

                },
                CustomerInfo = new L0DbAccess.DTO.TVWL010TDTO() { CdCstmr = 10027 },
                VehicleInfo = new L0DbAccess.DTO.TVWL011TDTO() { CdCstmr = 10027, CdVcl = 20026 },
                PlanInfoList = new List<L0DbAccess.DTO.TVWL101TDTO>() { 			
                new L0DbAccess.DTO.TVWL101TDTO(){			
                CdYoyaku=1003,			
                CdTodoid=33,			
                CdMokuteki="30",			
                KjMokuteki="洗車",			
                CdNyusyukko="10",			
                TmYotei="10:40",			
                TmHkyotei = "14:40",			
                MjMem="メモ3",			
                MjSyamei="",DdSgyoed="20170214",			
                TmSgyoed="0900"
                }	,
		        new L0DbAccess.DTO.TVWL101TDTO(){			
                CdYoyaku=1004,			
                CdTodoid=33,			
                CdMokuteki="30",			
                KjMokuteki="洗車",			
                CdNyusyukko="19",			
                TmYotei="10:40",			
                TmHkyotei = "14:40",			
                MjMem="メモ3",			
                MjSyamei="",DdSgyoed="20170214",			
                TmSgyoed="0900",
                CdSmbyoyaku="123"
                }		
                },
                FgToho = "0",
                FgSraiten = "0",
            });
        }
    }
}

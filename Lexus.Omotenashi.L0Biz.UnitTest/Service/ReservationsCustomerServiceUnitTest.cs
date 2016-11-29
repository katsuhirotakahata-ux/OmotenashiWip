using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// ReservationsCustomerServiceUnitTest の概要の説明
    /// </summary>
    [TestClass]
    public class ReservationsCustomerServiceUnitTest
    {
        public ReservationsCustomerServiceUnitTest()
        {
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
        public void VisitUnitTest001()
        {
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Visit(1010501, 1010501, 1010501);
        }

        [TestMethod]
        public void VisitUnitTest002()
        {
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Visit(1010502, 1010502);
        }

        [TestMethod]
        public void LeaveUnitTest()
        {
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Leave(1010501);
        }

        [TestMethod]
        public void LeaveCancelUnitTest()
        {
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.LeaveCancel(1010501);
        }
    }
}

using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    [TestClass]
    public class TeicyaServiceUnitTest
    {
        const string API = "APITest";

        // 共通キークラス
        CommonParameter cp = new CommonParameter(API)
        {
            cdKaisya = "02",
            cdTenpo = "108"
        };

        // L0サービスコンテキスト
        L0ServiceContext l0Context = new L0ServiceContext(API);

        #region 呈茶実績登録API

        #region 共通情報
        decimal rttId = 529;  // 来店通知ID
        decimal chipNo = 1;   // チップNo
        decimal cstmr1 = 713; // 顧客1
        decimal cstmr2 = 714; // 顧客2
        decimal cstmr3 = 718; // 顧客3
        #endregion

        #region Test01
        /// <summary>
        /// 呈茶不要区分が「呈茶必要」な場合
        /// </summary>
        [TestMethod]
        public void SetJisseki1_01()
        {
            // 顧客1
            var cstmr = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr1,
                DrinkId = "01",
                //DrinkId2 = "09",
                HuyoKbn = "0"   // 呈茶必要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(cstmr);

            var sr = new ServingResultInfo(){
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };
            
            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #region Test02
        /// <summary>
        /// 呈茶不要区分が「呈茶不要」な場合
        /// </summary>
        [TestMethod]
        public void SetJisseki1_02()
        {
            // 顧客1
            var cstmr = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr1,
                DrinkId = "00",
                //DrinkId2 = "09",
                HuyoKbn = "1"   // 呈茶不要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(cstmr);

            var sr = new ServingResultInfo()
            {
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #region Test03
        /// <summary>
        /// 複数人に対して呈茶する場合
        /// </summary>
        [TestMethod]
        public void SetJisseki1_03()
        {
            // 顧客1
            var c1 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr1,
                DrinkId = "01",
                //DrinkId2 = "09",
                HuyoKbn = "0"   // 呈茶必要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(c1);

            // 顧客2
            var c2 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr2,
                DrinkId = "15",
                //DrinkId2 = "09",
                HuyoKbn = "0"   // 呈茶必要
            };
            cstmrs.Add(c2);

            var sr = new ServingResultInfo()
            {
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #region Test04
        /// <summary>
        /// 複数呈茶1人（1個目、2個目あり）
        /// </summary>
        [TestMethod]
        public void SetJisseki1_04()
        {
            // 顧客1
            var c1 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr1,
                DrinkId = "12",
                DrinkId2 = "09",
                HuyoKbn = "0"   // 呈茶必要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(c1);

            var sr = new ServingResultInfo()
            {
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #region Test05
        /// <summary>
        /// 複数呈茶1人（1個目あり、2個目なし）
        /// </summary>
        [TestMethod]
        public void SetJisseki1_05()
        {
            // 顧客1
            var c1 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr2,
                DrinkId = "11",
                DrinkId2 = "",
                HuyoKbn = "0"   // 呈茶必要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(c1);

            var sr = new ServingResultInfo()
            {
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #region Test06
        /// <summary>
        /// 複数呈茶複数人
        /// </summary>
        [TestMethod]
        public void SetJisseki1_06()
        {
            var cstmrs = new List<CustomerTeicyaInfo>();

            // 顧客1
            var c1 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr1,
                DrinkId = "03",
                DrinkId2 = "11",
                HuyoKbn = "0"   // 呈茶必要
            };

            cstmrs.Add(c1);

            // 顧客2
            var c2 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr2,
                DrinkId = "00",
                //DrinkId2 = "09",
                HuyoKbn = "1"   // 呈茶不要
            };
            cstmrs.Add(c2);

            // 顧客3
            var c3 = new CustomerTeicyaInfo()
            {
                CstmrCd = cstmr3,
                DrinkId = "10",
                DrinkId2 = "32",
                HuyoKbn = "0"   // 呈茶必要
            };
            cstmrs.Add(c3);

            var sr = new ServingResultInfo()
            {
                RttCd = rttId,
                RchipNo = chipNo,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        #endregion

        #endregion

        #region 呈茶実績削除API
        /// <summary>
        /// 呈茶不要区分が「呈茶必要」な場合
        /// </summary>
        [TestMethod]
        public void testSetJisseki1()
        {
            // 顧客1
            var c1 = new CustomerTeicyaInfo()
            {
                CstmrCd = 4099,
                DrinkId = "01",
                DrinkId2 = "02",
                HuyoKbn = "0"   // 呈茶必要
            };

            var cstmrs = new List<CustomerTeicyaInfo>();
            cstmrs.Add(c1);

            // 顧客2
            var c2 = new CustomerTeicyaInfo()
            {
                CstmrCd = 4100,
                DrinkId = "11",
                DrinkId2 = "12",
                HuyoKbn = "0"   // 呈茶必要
            };
            cstmrs.Add(c2);

            var sr = new ServingResultInfo()
            {
                RttCd = 3614,
                RchipNo = 1,
                CustomerTeicyaInfoArray = cstmrs.ToArray()
            };

            var ret = -1;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.SetJisseki(cp, sr);
                l0Context.Success();
            }
            catch (Exception e)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }
        /// <summary>
        /// 呈茶実績削除
        /// </summary>
        [TestMethod]
        public void testDelJisseki1_01()
        {

            var ret = -1;
            var RttCd = 3614;
            try
            {

                l0Context.Start();
                ret = l0Context.TeicyaService.DeleteJisseki(cp, RttCd);
                l0Context.Success();
            }
            catch (Exception e)
            {
                l0Context.Abort();
                throw;
            }

            Assert.AreEqual(0, ret);
        }

        /// <summary>
        /// 呈茶実績削除
        /// </summary>
        [TestMethod]
        public void testGetTeicyaActual1_01()
        {

            //var ret = -1;
            var RttCd = 3614;
            try
            {

                var ret = l0Context.TeicyaService.GetTeicyaActual(cp.cdKaisya,cp.cdTenpo, RttCd,1,10);
            }
            catch (Exception e)
            {
                l0Context.Abort();
                throw;
            }

            //Assert.AreEqual(0, ret);
        }
        #endregion        #endregion

        #region 呈茶情報取得
        [TestMethod]
        public void GetJisseki()
        {
            try
            {
                var ret = l0Context.TeicyaService.GetTeicyaActual(cp.cdKaisya, cp.cdTenpo, rttId, chipNo, 5);
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }
        #endregion
    }
}

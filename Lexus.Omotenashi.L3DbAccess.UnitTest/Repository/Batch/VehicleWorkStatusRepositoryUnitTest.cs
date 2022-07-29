using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L3DbAccess.UnitTest.Repository
{
    [TestClass]
    public class VehicleWorkStatusRepositoryUnitTest_202207RelationChip
    {
        /* ◆作成の目的
         * 　・機能の処理の深くで呼ばれるDBAメソッドだけをテストしたい為
         * 　・DTOへの格納まで確認する為(SQLの正しさだけならSQLDeveloperなどでも可)
         * 　・開発DBレベルではあるがDBAメソッド単位での呼出実行時間が計測する為
         * 
         * ◆テストデータについて：
         * 　テストデータの再現性の観点から
         * 　開発DB側には以下で必要データを作成する。
         * 　・会社コード："UT"
         * 　・店舗コード："U01"
         */

        #region 在店車両情報取得
        [TestMethod]
        public void GetInStoreVehicleList001_016()
        {
            L3DbAccessContext L3DbContext = new L3DbAccessContext("TEST01");
            VehicleWorkStatusRepository targetRepository = new VehicleWorkStatusRepository(L3DbContext);

            List<InStoreVehicleDTO> result = L3DbContext.VehicleWorkStatus.GetInStoreVehicleList("UT", "U01", "20220407");

            Assert.AreEqual(3, result.Count);
            
        }

        [TestMethod]
        public void GetInStoreVehicleLis_0Cnt()
        {
            L3DbAccessContext L3DbContext = new L3DbAccessContext("TEST01");
            VehicleWorkStatusRepository targetRepository = new VehicleWorkStatusRepository(L3DbContext);

            List<InStoreVehicleDTO> result = L3DbContext.VehicleWorkStatus.GetInStoreVehicleList("UT", "U99", "20990407");

            Assert.IsNull(result);

        }

        #endregion
    }
}

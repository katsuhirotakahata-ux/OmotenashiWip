using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Azure.Core;
using Lexus.Omotenashi.BC9L09919Biz;
using Lexus.Omotenashi.BC9L09919Biz.Service;
using Lexus.Omotenashi.BC9L09919Biz.Models;
using Lexus.Omotenashi.BC9L09919DBAccess;
using Lexus.Omotenashi.BC9L09919Common.BatchException;
using Lexus.Omotenashi.BC9L09919Common.Constant;
using static Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper.BC9L09919SqlBuilder;

namespace Lexus.Omotenashi.BC9L09919Test
{
    [TestClass]
    public class BC9L09919ServiceTest
    {
        [TestMethod]
        public void No1_GetAzureCert_InvalidCertificatePath_ThrowsAzureAuthError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var config = new Dictionary<string, string>
            {
                ["AZURE_CERTIFICATE_PATH"] = "invalid_path.pfx",
                ["AZURE_TENANT_ID"] = "test-tenant-id",
                ["AZURE_CLIENT_ID"] = "test-client-id"
            };

            // Act & Assert
            try
            {
                service.GetAzureCert(config);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.AZURE_AUTH_ERR, ex.ExitCode);
                Assert.AreEqual("Azure認証エラー", ex.Message);
            }
        }

        [TestMethod]
        public async Task No1_GetAzureToken_NullCredential_ThrowsAzureAuthError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var config = new Dictionary<string, string>
            {
                ["REST_API_ID"] = "test-api-id"
            };

            // Act & Assert
            try
            {
                await service.GetAzureToken(config, null);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.AZURE_AUTH_ERR, ex.ExitCode);
                Assert.AreEqual("Azure認証エラー", ex.Message);
            }
        }

        [TestMethod]
        public async Task No2_GetPubSubFileList_NullHttpClient_ThrowsPubSubApiError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var azureToken = new AccessToken("test-token", DateTimeOffset.Now.AddHours(1));

            // Act & Assert
            try
            {
                await service.getPubSubFileList(null, azureToken, "dealer1", "table1", DateTime.Now, DateTime.Now);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.PUBSUB_API_ERR, ex.ExitCode);
                Assert.AreEqual("差分ファイル名取得エラー", ex.Message);
            }
        }

        [TestMethod]
        public async Task No3_GetDeltaData_NullCredential_ThrowsPubSubApiError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var fileList = new string[] { "test-file.json" };

            // Act & Assert
            try
            {
                await service.getDeltaData(null, "dealer1", fileList, "table1");
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.PUBSUB_API_ERR, ex.ExitCode);
                Assert.AreEqual("差分ファイル取得エラー", ex.Message);
            }
        }

        [TestMethod]
        public void No4_ExecuteImportSql_NullSqlResults_ThrowsImportDbError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var startTime = DateTime.Now.AddMinutes(-10);
            var endTime = DateTime.Now;

            // Act & Assert
            try
            {
                service.executeImportSql(null, startTime, endTime, "TEST_TABLE");
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.IMPORT_DB_ERR, ex.ExitCode);
                Assert.AreEqual("差分データ取込エラー", ex.Message);
            }
        }

        [TestMethod]
        public void No5_GetTargetTime_ValidParameters_ReturnsTimeMinusConfigMinutes()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            string dealerCode = "99999";
            string tableId = "TBV0200M";
            var config = new Dictionary<string, string>
            {
                ["DUP_FETCH_MINUTES"] = "5"
            };
            var expectedTime = new DateTime(2025, 10, 30, 17, 10, 30);

            // Act
            var result = service.getTargetTime(dealerCode, tableId, config);

            // Assert
            Assert.AreEqual(expectedTime, result);
        }

        [TestMethod]
        public void No7_ExecuteImportSql_ValidSql_ExecutesSuccessfully()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var sqlResults = new List<SqlBuildResult>
            {
                new SqlBuildResult("INSERT INTO TBV0200M (CD_KAISYA,CD_HANBAITN,MJ_TENPOKET,KJ_KAISYATN,KJ_KAISYA,KB_DUOUMU,MJ_2JIKADO,CD_C90KAISY,KB_LEXTNUMU,NO_MYNO,MJ_IVTOROKU,DD_SAISINUP,TM_JIKKOU,TM_TORIKOMI,CD_HANBAITEN) VALUES ('02','53101','2','Ｉ７０３　２','ネッツトヨタ水戸ＩＴ７０３株式会社　　　',' ','1','01','1','HOUJINNO01002','T5310112345678',TO_DATE('2025-01-23 00:00:00', 'YYYY-MM-DD HH24:MI:SS'),TO_DATE('2024-01-15 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),TO_DATE('2024-01-15 11:00:00', 'YYYY-MM-DD HH24:MI:SS'),'99999')", DateTime.Now)
            };
            var startTime = DateTime.Now.AddMinutes(-10);
            var endTime = DateTime.Now;

            // Act - 正常パターンはAssert不要
            service.executeImportSql(sqlResults, startTime, endTime, "TBV0200M");
        }

        [TestMethod]
        public void No8_ExecuteImportSql_ValidSql_ExecutesSuccessfully()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var sqlResults = new List<SqlBuildResult>
            {
                new SqlBuildResult("UPDATE TBV0200M SET CD_HANBAITN = '53101', MJ_TENPOKET = '2', KJ_KAISYATN = 'Ｉ７０３　２', KJ_KAISYA = 'ネッツトヨタ水戸ＩＴ９９９株式会社　　　', KB_DUOUMU = ' ', MJ_2JIKADO = '1', CD_C90KAISY = '01', KB_LEXTNUMU = '1', NO_MYNO = 'HOUJINNO01002', MJ_IVTOROKU = 'T5310112345678', DD_SAISINUP = TO_DATE('2025-01-23 00:00:00', 'YYYY-MM-DD HH24:MI:SS'), TM_JIKKOU = TO_DATE('2024-01-15 12:00:00', 'YYYY-MM-DD HH24:MI:SS'), TM_TORIKOMI = TO_DATE('2024-01-15 11:00:00', 'YYYY-MM-DD HH24:MI:SS') WHERE CD_KAISYA = '02' AND CD_HANBAITEN = '99999'", DateTime.Now)
            };
            var startTime = DateTime.Now.AddMinutes(-10);
            var endTime = DateTime.Now;

            // Act - 正常パターンはAssert不要
            service.executeImportSql(sqlResults, startTime, endTime, "TBV0200M");
        }

        [TestMethod]
        public void No9_ExecuteImportSql_ValidSql_ExecutesSuccessfully()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var sqlResults = new List<SqlBuildResult>
            {
                new SqlBuildResult("DELETE FROM TBV0200M WHERE CD_KAISYA = '02' AND CD_HANBAITEN = '99999'", DateTime.Now)
            };
            var startTime = DateTime.Now.AddMinutes(-10);
            var endTime = DateTime.Now;

            // Act - 正常パターンはAssert不要
            service.executeImportSql(sqlResults, startTime, endTime, "TEST_TABLE");
        }

        [TestMethod]
        public void No10_UpdateLastImport_ValidParameters_UpdatesSuccessfully()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            string dealerCode = "99999";
            string tableId = "TBV0200M";
            DateTime nowJst = DateTime.Now;

            // Act
            service.updateLastImport(dealerCode, tableId, nowJst);
        }

        [TestMethod]
        public void No11_GetTargetCdHanbaiten_EmptyDlrArray_ThrowsNoConfigDirError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var options = BC9L09919ImportOptions.FromArgs(new string[] { });

            // Act & Assert
            try
            {
                service.getTargetCdHanbaiten(options);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.NO_CONFIG_DIR_ERR, ex.ExitCode);
                Assert.AreEqual("取込対象販売店登録なし", ex.Message);
            }
        }

        [TestMethod]
        public void No12_GetTargetCdHanbaiten_InvalidDlrGroup_ThrowsNoConfigDirgError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var options = BC9L09919ImportOptions.FromArgs(new string[] { "--dlrg", "INVALID_DLR_GROUP" });

            // Act & Assert
            try
            {
                service.getTargetCdHanbaiten(options);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, ex.ExitCode);
                Assert.AreEqual("販売店グループConfig定義なし", ex.Message);
            }
        }

        [TestMethod]
        public void No13_GetTargetTbl_EmptyTblArray_ThrowsNoConfigTblError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var options = BC9L09919ImportOptions.FromArgs(new string[] { "--tbl" });

            // Act & Assert
            try
            {
                service.getTargetTbl(options);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, ex.ExitCode);
                Assert.AreEqual("取込対象テーブル定義なし", ex.Message);
            }
        }

        [TestMethod]
        public void No14_GetTargetTbl_EmptyTblGroup_ThrowsNoConfigTblgError()
        {
            // Arrange
            var dbContext = new BC9L09919DbAccessContext("BC9L09919");
            var serviceContext = new BC9L09919ServiceContext("BC9L09919", dbContext);
            var service = new BC9L09919Service(serviceContext);
            var options = BC9L09919ImportOptions.FromArgs(new string[] { "--tblg", "INVALID_GROUP" });

            // Act & Assert
            try
            {
                service.getTargetTbl(options);
                Assert.Fail("例外が発生しませんでした");
            }
            catch (BC9L09919Exception ex)
            {
                Assert.AreEqual(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, ex.ExitCode);
                Assert.AreEqual("テーブルグループConfig定義なし", ex.Message);
            }
        }
    }
}
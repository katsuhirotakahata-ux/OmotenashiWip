using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class SendNotifyUpdateCustomerInfoRepository : BaseRepository, ISendNotifyUpdateCustomerInfoRepository
    {
        #region コンストラクタ
        public SendNotifyUpdateCustomerInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 顧客詳細情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdNotifyVisit"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public UpdateCustomerInfo_DTO GetCustomerInfo(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal chipNo)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                var sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(AC9L30331)");
                sql.AppendLine("SELECT L310T.CD_CSTMR                       ");
                //sql.AppendLine("     , CASE L310T.DD_TAITEN WHEN NULL THEN L310T.CD_TAREA   ELSE ''                 END AS CD_TAREA");
                //sql.AppendLine("     , CASE L310T.DD_TAITEN WHEN NULL THEN L310T.CD_TABLENO ELSE ''                 END AS CD_TABLENO");
                sql.AppendLine("     , L310T.CD_TAREA                       ");
                sql.AppendLine("     , L310T.CD_TABLENO                     ");
                sql.AppendLine("     , L310T.KB_DELETE                      ");
                sql.AppendLine("     , L310T.DD_TAITEN                      ");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN '新規お客様'     ELSE L225T.KN_OKYAKUSE  END AS KN_OKYAKUSE");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_OKYAKUME  END AS KN_OKYAKUME");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_SIYOSEI   END AS KN_SIYOSEI");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_SIYOMEI   END AS KN_SIYOMEI");
                sql.AppendLine("     , L225T.FG_RYUUI    AS FG_RYUUI        ");
                sql.AppendLine("     , L226T.MJ_SSKAOIMG AS MJ_SKAOIMG      ");
                sql.AppendLine("     , L225T.CD_CSTMR    AS VCL_CUSTOMR     ");
                sql.AppendLine("     , L225T.CD_VCL      AS CD_VCL          ");
                sql.AppendLine("  FROM TVWL310T L310T                       ");
                sql.AppendLine(" INNER JOIN TVWL225T L225T                  ");     // 来店通知
                sql.AppendLine("    ON L225T.CD_RTT     = L310T.CD_RTT      ");
                sql.AppendLine(" INNER JOIN TVWL227T L227T                  ");     // 来店_客リスト
                sql.AppendLine("    ON L225T.CD_RTT     = L227T.CD_RTT      ");
                sql.AppendLine("   AND L310T.CD_CSTMR   = L227T.CD_CSTMR    ");
                sql.AppendLine("  LEFT JOIN TVWL226T L226T                  ");     // 顔通知履歴
                sql.AppendLine("    ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI  ");
                sql.AppendLine("   AND L225T.CD_KAISYA  = L226T.CD_KAISYA   ");
                sql.AppendLine("   AND L225T.CD_TENPO   = L226T.CD_TENPO    ");
                sql.AppendLine("  LEFT JOIN TVWL010T L010T                  ");     // 顧客詳細
                sql.AppendLine("    ON L310T.CD_CSTMR   = L010T.CD_CSTMR    ");
                sql.AppendLine(" WHERE L310T.CD_KAISYA  = :CD_KAISYA        ");
                sql.AppendLine("   AND L310T.CD_TENPO   = :CD_TENPO         ");
                sql.AppendLine("   AND L310T.CD_RTT     = :CD_RTT           ");
                sql.AppendLine("   AND L310T.NO_RCHIP   = :NO_RCHIP         ");
                //sql.AppendLine("    AND L310T.KB_DELETE   = :KB_DELETE   ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":NO_RCHIP", chipNo);
                // 実行
                Fill(dt, command);

                // データの領域確保
                var custmerInfo = new UpdateCustomerInfo_DTO();
                CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

                return custmerInfo;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdNotifyVisit"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public UpdateCustomerInfo_DTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal chipNo)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                var sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(AC9L30331)");
                sql.AppendLine("SELECT L310T.CD_CSTMR                       ");
                //sql.AppendLine("     , CASE L310T.DD_TAITEN WHEN NULL THEN L310T.CD_TAREA   ELSE ''                 END CD_TAREA");
                //sql.AppendLine("     , CASE L310T.DD_TAITEN WHEN NULL THEN L310T.CD_TABLENO ELSE ''                 END CD_TABLENO");
                sql.AppendLine("     , L310T.CD_TAREA                       ");
                sql.AppendLine("     , L310T.CD_TABLENO                     ");
                sql.AppendLine("     , L310T.KB_DELETE                      ");
                sql.AppendLine("     , L310T.DD_TAITEN                      ");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN '新規お客様'     ELSE L225T.KN_OKYAKUSE  END AS KN_OKYAKUSE");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_OKYAKUME  END AS KN_OKYAKUME");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_SIYOSEI   END AS KN_SIYOSEI");
                sql.AppendLine("     , CASE L225T.FG_NEW    WHEN '1'  THEN NULL             ELSE L225T.KN_SIYOMEI   END AS KN_SIYOMEI");
                sql.AppendLine("     , L225T.FG_RYUUI AS FG_RYUUI           ");
                sql.AppendLine("     , NULL           AS MJ_SKAOIMG         ");
                sql.AppendLine("	 , L225T.CD_CSTMR AS VCL_CUSTOMR        ");
                sql.AppendLine("	 , L225T.CD_VCL   AS CD_VCL             ");
                sql.AppendLine("  FROM TVWL310T L310T                       ");
                sql.AppendLine(" INNER JOIN TVWL301T L301T                  "); // 来店者/同伴者ステータス
                sql.AppendLine("    ON L310T.CD_KAISYA = L301T.CD_KAISYA    ");
                sql.AppendLine("   AND L310T.CD_TENPO  = L301T.CD_TENPO     ");
                sql.AppendLine("   AND L310T.CD_CSTMR  = L301T.CD_CSTMR     ");
                sql.AppendLine("   AND L301T.DD_RAITEN = :NOW_DATE          ");
                sql.AppendLine("  LEFT JOIN TVWL010T L010T                  "); // 顧客詳細
                sql.AppendLine("    ON L301T.CD_CSTMR  = L010T.CD_CSTMR     ");
                sql.AppendLine("  LEFT JOIN TVWL225T L225T                  "); // 来店通知
                sql.AppendLine("    ON L310T.CD_RTT    = L225T.CD_RTT       ");
                sql.AppendLine(" WHERE L310T.CD_KAISYA = :CD_KAISYA         ");
                sql.AppendLine("   AND L310T.CD_TENPO  = :CD_TENPO          ");
                sql.AppendLine("   AND L310T.CD_RTT    = :CD_RTT            ");
                sql.AppendLine("   AND L310T.NO_RCHIP  = :NO_RCHIP          ");
                //sql.AppendLine("    AND L310T.KB_DELETE   = :KB_DELETE   ");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":NO_RCHIP", chipNo);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // 実行
                Fill(dt, command);

                // データの領域確保
                var custmerInfo = new UpdateCustomerInfo_DTO();
                CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

                return custmerInfo;
            }
        }

        /// <summary>
        /// 顧客ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public IEnumerable<UpdateCustomerInfo_DTO> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客ID取得(AC9L30331)");
                sql.AppendLine("SELECT                          ");
                sql.AppendLine("  L310T.NO_RCHIP,               ");
                sql.AppendLine("  L310T.CD_TAREA,               ");
                sql.AppendLine("  L310T.CD_TABLENO,             ");
                sql.AppendLine("  L310T.CD_CSTMR                ");
                sql.AppendLine("FROM                            ");
                sql.AppendLine("  TVWL310T L310T                ");
                sql.AppendLine("WHERE                           ");
                sql.AppendLine("      L310T.CD_KAISYA = :kaisya ");
                sql.AppendLine("  AND L310T.CD_TENPO  = :tenpo  ");
                sql.AppendLine("  AND L310T.CD_RTT    = :rtt    ");
                sql.AppendLine("  AND L310T.NO_RCHIP  = :chipNo ");
                command.CommandText = sql.ToString();

                command.Add(":kaisya", kaisyaCd);
                command.Add(":tenpo", tenpoCd);
                command.Add(":rtt", rttId);
                command.Add(":chipNo", chipNo);

                Fill(dt, command);

                var result = new List<UpdateCustomerInfo_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(result, dt);
                return result;
            }
        }

        /// <summary>
        /// 顧客ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public IEnumerable<UpdateCustomerInfo_DTO> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客ID取得(AC9L30331)");
                sql.AppendLine("SELECT                          ");
                sql.AppendLine("  L310T.NO_RCHIP,               ");
                sql.AppendLine("  L310T.CD_TAREA,               ");
                sql.AppendLine("  L310T.CD_TABLENO,             ");
                sql.AppendLine("  L310T.CD_CSTMR,               ");
                sql.AppendLine("  L310T.KB_DELETE,              ");
                sql.AppendLine("  L310T.DD_TAITEN               ");
                sql.AppendLine("FROM                            ");
                sql.AppendLine("  TVWL310T L310T                ");
                sql.AppendLine("WHERE                           ");
                sql.AppendLine("      L310T.CD_KAISYA = :kaisya ");
                sql.AppendLine("  AND L310T.CD_TENPO  = :tenpo  ");
                sql.AppendLine("  AND L310T.CD_RTT    = :rtt    ");
                sql.AppendLine("  AND L310T.KB_RCHIP  = :chip   ");
                command.CommandText = sql.ToString();

                command.Add(":kaisya", kaisyaCd);
                command.Add(":tenpo", tenpoCd);
                command.Add(":rtt", rttId);
                command.Add(":chip", L3Constant.DB.KB_RCHIP.PARENT);

                Fill(dt, command);

                var result = new List<UpdateCustomerInfo_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(result, dt);
                return result;
            }
        }

        /// <summary>
        /// 削除済み顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<UpdateCustomerInfo_DTO> GetDeletedCustomer(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 削除顧客ID取得(AC9L30331)            ");
                sql.AppendLine("SELECT                                  ");
                sql.AppendLine("  L310T.CD_TAREA,                       ");
                sql.AppendLine("  L310T.CD_CSTMR,                       ");
                sql.AppendLine("  L310T.KB_DELETE,                      ");
                sql.AppendLine("  L310T.DD_TAITEN                       ");
                sql.AppendLine("FROM                                    ");
                sql.AppendLine("  TVWL310T L310T                        ");
                sql.AppendLine("LEFT JOIN                               ");
                sql.AppendLine("  TVWL225T L225T                        ");
                sql.AppendLine("ON                                      ");
                sql.AppendLine("      L310T.CD_KAISYA = L225T.CD_KAISYA ");
                sql.AppendLine("  AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
                sql.AppendLine("  AND L310T.CD_RTT    = L225T.CD_RTT    ");
                sql.AppendLine("WHERE                                   ");
                sql.AppendLine("      L310T.CD_KAISYA     = :kaisya     ");
                sql.AppendLine("  AND L310T.CD_TENPO      = :tenpo      ");
                sql.AppendLine("  AND L310T.CD_RTT        = :rtt        ");
                sql.AppendLine("  AND (   L310T.KB_DELETE = :del        ");
                sql.AppendLine("       OR L310T.KB_DELETE = :delMerge   ");
                sql.AppendLine("       OR L310T.DD_TAITEN IS NOT NULL)  ");
                command.CommandText = sql.ToString();

                command.Add(":kaisya", kaisyaCd);
                command.Add(":tenpo", tenpoCd);
                command.Add(":rtt", rttId);
                command.Add(":del", L3Constant.DB.KB_DELETE.DELETE);
                command.Add(":delMerge", L3Constant.DB.KB_DELETE.DELETE_MERGE);

                Fill(dt, command);

                var result = new List<UpdateCustomerInfo_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(result, dt);
                return result;
            }
        }
    }
}

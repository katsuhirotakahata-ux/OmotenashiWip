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

                sql.AppendLine("-- 顧客情報取得(AC9L30331-1)                                   ");
                sql.AppendLine("SELECT L310T.CD_CSTMR                   -- 顧客ID              ");
                sql.AppendLine("     , L310T.CD_TAREA                   -- 店内エリアコード    ");
                sql.AppendLine("     , L310T.CD_TABLENO                 -- テーブルNo          ");
                sql.AppendLine("     , L310T.KB_DELETE                  -- 削除フラグ          ");
                sql.AppendLine("     , L310T.DD_TAITEN                  -- 退店日              ");
                sql.AppendLine("     , L240V.KN_OKYAKUSE                -- お客様名カナ姓      ");
                sql.AppendLine("     , L240V.KN_OKYAKUME                -- お客様名カナ名      ");
                sql.AppendLine("     , L240V.KJ_OKYAKUM                 -- お客さま名漢字      ");
                sql.AppendLine("     , L240V.FG_NEW                     -- 新規フラグ          ");
                sql.AppendLine("     , L240V.FG_RYUUI    AS FG_RYUUI    -- 留意事項フラグ      ");
                sql.AppendLine("     , L241V.MJ_SSKAOIMG AS MJ_SKAOIMG  -- 顔画像              ");
                sql.AppendLine("     , L240V.CD_CSTMR    AS VCL_CUSTOMR -- 来店通知の顧客ID    ");
                sql.AppendLine("     , L240V.CD_VCL      AS CD_VCL      -- 車両ID              ");
                sql.AppendLine("  FROM TVWL310T L310T                                          ");
                sql.AppendLine(" INNER JOIN TVWL240V L240V -- 来店リストView                   ");
                sql.AppendLine("    ON L310T.CD_HANBAITEN = L240V.CD_HANBAITEN                 ");
                sql.AppendLine("   AND L310T.CD_RTT     = L240V.CD_RTT                         ");
                sql.AppendLine(" INNER JOIN TVWL241V L241V -- 来店客リストView                 ");
                sql.AppendLine("    ON L240V.CD_HANBAITEN = L241V.CD_HANBAITEN                 ");
                sql.AppendLine("   AND L240V.CD_RTT     = L241V.CD_RTT                         ");
                sql.AppendLine("   AND L310T.CD_CSTMR   = L241V.CD_CSTMR                       ");
                sql.AppendLine(" WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN                      ");
                sql.AppendLine("   AND L310T.CD_KAISYA  = :CD_KAISYA                           ");
                sql.AppendLine("   AND L310T.CD_TENPO   = :CD_TENPO                            ");
                sql.AppendLine("   AND L310T.CD_RTT     = :CD_RTT                              ");
                sql.AppendLine("   AND L310T.NO_RCHIP   = :NO_RCHIP                            ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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

                sql.AppendLine("-- 顧客情報取得(AC9L30331-2)                             ");
                sql.AppendLine("SELECT L310T.CD_CSTMR                -- 顧客ID           ");
                sql.AppendLine("     , L310T.CD_TAREA                -- 店内エリアコード ");
                sql.AppendLine("     , L310T.CD_TABLENO              -- テーブルNo       ");
                sql.AppendLine("     , L310T.KB_DELETE               -- 削除フラグ       ");
                sql.AppendLine("     , L310T.DD_TAITEN               -- 退店日           ");
                sql.AppendLine("     , L240V.KN_OKYAKUSE             -- お客様名カナ姓   ");
                sql.AppendLine("     , L240V.KN_OKYAKUME             -- お客様名カナ名   ");
                sql.AppendLine("     , L240V.KJ_OKYAKUM              -- お客さま名漢字   ");
                sql.AppendLine("     , L240V.FG_NEW                  -- 新規フラグ       ");
                sql.AppendLine("     , L240V.FG_RYUUI AS FG_RYUUI    -- 留意事項フラグ   ");
                sql.AppendLine("     , NULL           AS MJ_SKAOIMG  -- 顔画像           ");
                sql.AppendLine("     , L240V.CD_CSTMR AS VCL_CUSTOMR -- 来店通知の顧客ID ");
                sql.AppendLine("     , L240V.CD_VCL   AS CD_VCL      -- 車両ID           ");
                sql.AppendLine("  FROM TVWL310T L310T                                    ");
                sql.AppendLine(" INNER JOIN TVWL301T L301T -- 来店者/同伴者              ");
                sql.AppendLine("    ON L310T.CD_HANBAITEN = L301T.CD_HANBAITEN           ");
                sql.AppendLine("   AND L310T.CD_KAISYA = L301T.CD_KAISYA                 ");
                sql.AppendLine("   AND L310T.CD_TENPO  = L301T.CD_TENPO                  ");
                sql.AppendLine("   AND L310T.CD_CSTMR  = L301T.CD_CSTMR                  ");
                sql.AppendLine("   AND L301T.DD_RAITEN = :NOW_DATE                       ");
                sql.AppendLine("  LEFT JOIN TVWL240V L240V -- 来店リストView             ");
                sql.AppendLine("    ON L310T.CD_HANBAITEN = L240V.CD_HANBAITEN           ");
                sql.AppendLine("   AND L310T.CD_RTT    = L240V.CD_RTT                    ");
                sql.AppendLine(" WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN                ");
                sql.AppendLine("   AND L310T.CD_KAISYA = :CD_KAISYA                      ");
                sql.AppendLine("   AND L310T.CD_TENPO  = :CD_TENPO                       ");
                sql.AppendLine("   AND L310T.CD_RTT    = :CD_RTT                         ");
                sql.AppendLine("   AND L310T.NO_RCHIP  = :NO_RCHIP                       ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("      L310T.CD_HANBAITEN = :hanbaiten ");
                sql.AppendLine("  AND L310T.CD_KAISYA = :kaisya ");
                sql.AppendLine("  AND L310T.CD_TENPO  = :tenpo  ");
                sql.AppendLine("  AND L310T.CD_RTT    = :rtt    ");
                sql.AppendLine("  AND L310T.NO_RCHIP  = :chipNo ");
                command.CommandText = sql.ToString();

                command.Add(":hanbaiten", this.HanbaitenCd);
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
                sql.AppendLine("      L310T.CD_HANBAITEN = :hanbaiten ");
                sql.AppendLine("  AND L310T.CD_KAISYA = :kaisya ");
                sql.AppendLine("  AND L310T.CD_TENPO  = :tenpo  ");
                sql.AppendLine("  AND L310T.CD_RTT    = :rtt    ");
                sql.AppendLine("  AND L310T.KB_RCHIP  = :chip   ");
                command.CommandText = sql.ToString();

                command.Add(":hanbaiten", this.HanbaitenCd);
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
                sql.AppendLine("      L310T.CD_HANBAITEN = L225T.CD_HANBAITEN ");
                sql.AppendLine("  AND L310T.CD_KAISYA = L225T.CD_KAISYA ");
                sql.AppendLine("  AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
                sql.AppendLine("  AND L310T.CD_RTT    = L225T.CD_RTT    ");
                sql.AppendLine("WHERE                                   ");
                sql.AppendLine("      L310T.CD_HANBAITEN  = :hanbaiten  ");
                sql.AppendLine("  AND L310T.CD_KAISYA     = :kaisya     ");
                sql.AppendLine("  AND L310T.CD_TENPO      = :tenpo      ");
                sql.AppendLine("  AND L310T.CD_RTT        = :rtt        ");
                sql.AppendLine("  AND (   L310T.KB_DELETE = :del        ");
                sql.AppendLine("       OR L310T.KB_DELETE = :delMerge   ");
                sql.AppendLine("       OR L310T.DD_TAITEN IS NOT NULL)  ");
                command.CommandText = sql.ToString();

                command.Add(":hanbaiten", this.HanbaitenCd);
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

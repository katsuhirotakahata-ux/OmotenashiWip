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
        /// <param name="customerId"></param>
        /// <returns></returns>
        public UpdateCustomerInfo_DTO GetCustomerInfo(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(AC9L30331)");

                sql.AppendLine("    SELECT ");
                sql.AppendLine("        L310T.CD_CSTMR, ");
                sql.AppendLine("        L310T.CD_TAREA, ");
                sql.AppendLine("        L310T.CD_TABLENO, ");
                sql.AppendLine("        CASE L225T.FG_NEW WHEN '1'  THEN '新規お客様' ELSE L225T.KN_OKYAKUSE  END KN_OKYAKUSE, ");
                sql.AppendLine("        CASE L225T.FG_NEW WHEN '1'  THEN NULL         ELSE L225T.KN_OKYAKUME  END KN_OKYAKUME, ");
                sql.AppendLine("        CASE L225T.FG_NEW WHEN '1'  THEN NULL         ELSE L225T.KN_SIYOSEI   END KN_SIYOSEI, ");
                sql.AppendLine("        CASE L225T.FG_NEW WHEN '1'  THEN NULL         ELSE L225T.KN_SIYOMEI   END KN_SIYOMEI, ");
                sql.AppendLine("        L225T.KJ_TANSCMEI KJ_TANSCMEI, ");
                sql.AppendLine("        L225T.KJ_TANSCPMEI KJ_TANSCPMEI, ");
                sql.AppendLine("        L225T.CD_UMOKUTEKI CD_UMOKUTEKI, ");
                sql.AppendLine("        L225T.FG_RYUUI FG_RYUUI, ");
                sql.AppendLine("        L226T.MJ_SSKAOIMG MJ_SKAOIMG, ");
                sql.AppendLine("        L010T.MJ_RTMEMO MJ_RTMEMO, ");
                sql.AppendLine("        L225T.MJ_MEM SYODAN_MEMO,");
                sql.AppendLine("        L012T.CD_KOTEI CD_KOTEI, ");
                sql.AppendLine("      CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))  ");
                sql.AppendLine("        WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("        ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("        END MJ_RYUUI, ");
                sql.AppendLine("	    L225T.CD_CSTMR AS VCL_CUSTOMR,");
                sql.AppendLine("	    L225T.CD_VCL   AS CD_VCL");
                sql.AppendLine("  FROM TVWL310T L310T                            ");
                sql.AppendLine("  INNER JOIN TVWL225T L225T                   -- 来店通知 ");
                sql.AppendLine("     ON L225T.CD_RTT      = L310T.CD_RTT ");
                sql.AppendLine("  INNER JOIN TVWL227T L227T                           -- 来店_客リスト ");
                sql.AppendLine("     ON L225T.CD_RTT =   L227T.CD_RTT ");
                sql.AppendLine("    AND L310T.CD_CSTMR = L227T.CD_CSTMR ");
                sql.AppendLine("  LEFT JOIN TVWL226T L226T                -- 顔通知履歴 ");
                sql.AppendLine("     ON L227T.CD_KAOTUTI  = L226T.CD_KAOTUTI ");
                sql.AppendLine("    AND L225T.CD_KAISYA   = L226T.CD_KAISYA ");
                sql.AppendLine("    AND L225T.CD_TENPO    = L226T.CD_TENPO ");
                sql.AppendLine("   LEFT JOIN TVWL010T L010T                -- 顧客詳細 ");
                sql.AppendLine("     ON L310T.CD_CSTMR    = L010T.CD_CSTMR ");

                sql.AppendLine("   LEFT JOIN TVWL012T L012T                -- 留意事項(店内) ");
                sql.AppendLine("     ON L225T.CD_KAISYA   = L012T.CD_KAISYA ");
                sql.AppendLine("    AND L225T.CD_TENPO    = L012T.CD_TENPO ");
                sql.AppendLine("    AND L225T.CD_CSTMR    = L012T.CD_CSTMR ");
                sql.AppendLine("    AND L012T.CD_KOTEI    = :TENNAI ");
                sql.AppendLine("   LEFT JOIN TVWL012T L012T2               -- 留意事項(共通) ");
                sql.AppendLine("     ON L225T.CD_KAISYA   = L012T2.CD_KAISYA ");
                sql.AppendLine("    AND L225T.CD_TENPO    = L012T2.CD_TENPO ");
                sql.AppendLine("    AND L225T.CD_CSTMR    = L012T2.CD_CSTMR ");
                sql.AppendLine("    AND L012T2.CD_KOTEI   = :KYOTSU ");

                sql.AppendLine("  WHERE L310T.CD_KAISYA   = :CD_KAISYA   ");
                sql.AppendLine("    AND L310T.CD_TENPO    = :CD_TENPO    ");
                sql.AppendLine("    AND L310T.CD_RTT      = :CD_RTT      ");
                sql.AppendLine("    AND L310T.CD_CSTMR    = :CD_CSTMR    ");
                //sql.AppendLine("    AND L310T.KB_DELETE   = :KB_DELETE   ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":KYOTSU", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU);//2017-01-16 add
                //command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);   //2017-01-16 add
                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            UpdateCustomerInfo_DTO custmerInfo = new UpdateCustomerInfo_DTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdNotifyVisit"></param>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public UpdateCustomerInfo_DTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(AC9L30331)");
                sql.AppendLine("SELECT  ");
                sql.AppendLine("	  L310T.CD_CSTMR,");
                sql.AppendLine("      L310T.CD_TAREA, ");
                sql.AppendLine("      CASE L225T.FG_NEW WHEN '1'  THEN '新規お客様' ELSE L225T.KN_OKYAKUSE  END KN_OKYAKUSE, ");
                sql.AppendLine("      CASE L225T.FG_NEW WHEN '1'  THEN NULL 	    ELSE L225T.KN_OKYAKUME  END KN_OKYAKUME, ");
                sql.AppendLine("      CASE L225T.FG_NEW WHEN '1'  THEN NULL         ELSE L225T.KN_SIYOSEI   END KN_SIYOSEI, ");
                sql.AppendLine("      CASE L225T.FG_NEW WHEN '1'  THEN NULL         ELSE L225T.KN_SIYOMEI   END KN_SIYOMEI, ");
                sql.AppendLine("      L225T.KJ_TANSCMEI KJ_TANSCMEI,  ");
                sql.AppendLine("      L225T.KJ_TANSCPMEI KJ_TANSCPMEI,  ");
                sql.AppendLine("      L225T.CD_UMOKUTEKI CD_UMOKUTEKI,  ");
                sql.AppendLine("      L225T.FG_RYUUI FG_RYUUI,  ");
                sql.AppendLine("      NULL MJ_SKAOIMG ,  ");
                sql.AppendLine("      L301T.DT_TJISSEKI DT_TJISSEKI,  ");
                sql.AppendLine("      L010T.MJ_RTMEMO MJ_RTMEMO,  ");
                sql.AppendLine("      L225T.MJ_MEM SYODAN_MEMO, ");
                sql.AppendLine("      L012T.CD_KOTEI CD_KOTEI,");
                sql.AppendLine("      CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))  ");
                sql.AppendLine("        WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("        ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("        END MJ_RYUUI, ");
                sql.AppendLine("	  L225T.CD_CSTMR AS VCL_CUSTOMR,");
                sql.AppendLine("	  L225T.CD_VCL   AS CD_VCL");
                sql.AppendLine(" FROM TVWL310T L310T ");
                sql.AppendLine(" INNER JOIN TVWL301T L301T                -- 来店者/同伴者ステータス  ");
                sql.AppendLine("    ON L310T.CD_KAISYA   = L301T.CD_KAISYA  ");
                sql.AppendLine("   AND L310T.CD_TENPO    = L301T.CD_TENPO  ");
                sql.AppendLine("   AND L310T.CD_CSTMR    = L301T.CD_CSTMR  ");
                sql.AppendLine("   AND L301T.DD_RAITEN   = :NOW_DATE ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ  ");
                sql.AppendLine("    ON L301T.CD_KAISYA   = L303M.CD_KAISYA  ");
                sql.AppendLine("   AND L301T.CD_TENPO    = L303M.CD_TENPO  ");
                sql.AppendLine("   AND L301T.CD_DRINK    = L303M.CD_DRINK  ");
                sql.AppendLine("  LEFT JOIN TVWL010T L010T                -- 顧客詳細  ");
                sql.AppendLine("    ON L301T.CD_CSTMR    = L010T.CD_CSTMR  ");
                sql.AppendLine("  LEFT JOIN TVWL225T L225T                        -- 来店通知 ");
                sql.AppendLine("    ON L310T.CD_RTT = L225T.CD_RTT");
                sql.AppendLine("  LEFT JOIN TVWL012T L012T                -- 留意事項  ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L012T.CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L012T.CD_TENPO  ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = L012T.CD_CSTMR  ");
                sql.AppendLine("   AND L012T.CD_KOTEI    = :TENNAI ");
                sql.AppendLine("  LEFT JOIN TVWL012T L012T2                -- 留意事項  ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L012T2.CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L012T2.CD_TENPO  ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = L012T2.CD_CSTMR  ");
                sql.AppendLine("   AND L012T2.CD_KOTEI   = :KYOTSU ");

                sql.AppendLine("  WHERE L310T.CD_KAISYA   = :CD_KAISYA   ");
                sql.AppendLine("    AND L310T.CD_TENPO    = :CD_TENPO    ");
                sql.AppendLine("    AND L310T.CD_RTT      = :CD_RTT      ");
                sql.AppendLine("    AND L310T.CD_CSTMR    = :CD_CSTMR    ");
                //sql.AppendLine("    AND L310T.KB_DELETE   = :KB_DELETE   ");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":KYOTSU", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU);//2017-01-16 add
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                //command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);   //2017-01-16 add


                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            var custmerInfo = new UpdateCustomerInfo_DTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }

        /// <summary>
        /// 顧客ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public decimal GetCustomerId(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            using (DataTable dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客ID取得(AC9L30XXX)");
                sql.AppendLine("SELECT                          ");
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

                if (dt.Rows.Count > 0)
                {
                    return (decimal)dt.Rows[0][0];
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}

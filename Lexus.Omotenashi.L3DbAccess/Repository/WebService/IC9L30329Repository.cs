using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30329;


namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30329Repository _IC9L30329 = null;
        public IC9L30329Repository IC9L30329
        {
            get { return _IC9L30329 ?? (_IC9L30329 = new IC9L30329Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30329_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30329Repository : BaseRepository, IIC9L30329Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30329Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 顧客情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public IC9L30329CustomerInfoDataDTO GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(IC9L30329)");
                sql.AppendLine("SELECT ");
                sql.AppendLine("       L227T.CD_CSTMR, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN '新規お客様' ");
                sql.AppendLine("        ELSE L225T.KN_OKYAKUSE  ");
                sql.AppendLine("       END KN_OKYAKUSE, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_OKYAKUME  ");
                sql.AppendLine("       END KN_OKYAKUME, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_SIYOSEI  ");
                sql.AppendLine("       END KN_SIYOSEI, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_SIYOMEI  ");
                sql.AppendLine("       END KN_SIYOMEI, ");
                sql.AppendLine("       L225T.KJ_TANSCMEI, ");
                sql.AppendLine("       L225T.KJ_TANSCPMEI, ");
                sql.AppendLine("       L225T.CD_UMOKUTEKI, ");
                sql.AppendLine("       L226T.MJ_SKAOIMG, ");
                sql.AppendLine("       L012T.MJ_RYUUI, ");
                sql.AppendLine("       L301T.DT_TJISSEKI, ");
                sql.AppendLine("       L010T.MJ_RTMEMO, ");
                sql.AppendLine("       L101T.MJ_ZYUYOMEM ");
                sql.AppendLine("  FROM TVWL227T L227T                           -- 来店_客リスト ");
                sql.AppendLine(" INNER JOIN TVWL225T L225T                   -- 来店通知 ");
                sql.AppendLine("    ON L225T.CD_RTT      = L227T.CD_RTT ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = L227T.CD_CSTMR ");
                sql.AppendLine("   AND L225T.CD_KAISYA   = :CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = :CD_TENPO ");
                sql.AppendLine("   AND L227T.CD_RTT      = :CD_RTT ");
                sql.AppendLine("   AND L227T.CD_CSTMR    = :CD_CSTMR ");
                sql.AppendLine(" INNER JOIN TVWL301T L301T                -- 来店者/同伴者ステータス ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L301T.CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L301T.CD_TENPO ");
                sql.AppendLine("   AND L227T.CD_CSTMR    = L301T.CD_CSTMR ");
                sql.AppendLine("   AND L301T.DD_RAITEN   = :NOW_DATE      ");
                sql.AppendLine("  LEFT JOIN TVWL226T L226T                -- 顔通知履歴 ");
                sql.AppendLine("    ON L227T.CD_KAOTUTI  = L226T.CD_KAOTUTI ");
                sql.AppendLine("   AND L225T.CD_KAISYA   = L226T.CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L226T.CD_TENPO ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ ");
                sql.AppendLine("    ON L301T.CD_KAISYA   = L303M.CD_KAISYA ");
                sql.AppendLine("   AND L301T.CD_TENPO    = L303M.CD_TENPO ");
                sql.AppendLine("   AND L301T.CD_DRINK    = L303M.CD_DRINK ");
                sql.AppendLine("  LEFT JOIN TVWL010T L010T                -- 顧客詳細 ");
                sql.AppendLine("    ON L227T.CD_CSTMR    = L010T.CD_CSTMR ");
                sql.AppendLine("  LEFT JOIN TVWL012T L012T                -- 留意事項 ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L012T.CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L012T.CD_TENPO ");
                sql.AppendLine("   AND L227T.CD_CSTMR    = L012T.CD_CSTMR ");
                sql.AppendLine("   AND L012T.CD_KOTEI    = :TENNAI ");
                sql.AppendLine("  LEFT JOIN TVWL101T L101T                -- 来店予定リスト");
                sql.AppendLine("    ON L225T.CD_YOYAKU   = L101T.CD_YOYAKU ");
                sql.AppendLine(" ");
                
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IC9L30329CustomerInfoDataDTO custmerInfo = new IC9L30329CustomerInfoDataDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }


        /// <summary>
        /// 顧客情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public IC9L30329CustomerInfoDataDTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(IC9L30329)");
                sql.AppendLine("SELECT  ");
                sql.AppendLine("       L225T.CD_CSTMR,  ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN '新規お客様' ");
                sql.AppendLine("        ELSE L225T.KN_OKYAKUSE  ");
                sql.AppendLine("       END KN_OKYAKUSE, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_OKYAKUME  ");
                sql.AppendLine("       END KN_OKYAKUME, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_SIYOSEI  ");
                sql.AppendLine("       END KN_SIYOSEI, ");
                sql.AppendLine("       CASE L225T.FG_NEW ");
                sql.AppendLine("        WHEN '1'  THEN NULL ");
                sql.AppendLine("        ELSE L225T.KN_SIYOMEI  ");
                sql.AppendLine("       END KN_SIYOMEI, ");
                sql.AppendLine("       L225T.KJ_TANSCMEI,  ");
                sql.AppendLine("       L225T.KJ_TANSCPMEI,  ");
                sql.AppendLine("       L225T.CD_UMOKUTEKI,  ");
                sql.AppendLine("       NULL MJ_SKAOIMG,  ");
                sql.AppendLine("       L012T.MJ_RYUUI,  ");
                sql.AppendLine("       L301T.DT_TJISSEKI,  ");
                sql.AppendLine("       L010T.MJ_RTMEMO,  ");
                sql.AppendLine("       L101T.MJ_ZYUYOMEM  ");
                sql.AppendLine("  FROM TVWL225T L225T                        -- 来店通知 ");
                sql.AppendLine(" INNER JOIN TVWL301T L301T                -- 来店者/同伴者ステータス  ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L301T.CD_KAISYA  ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L301T.CD_TENPO  ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = L301T.CD_CSTMR  ");
                sql.AppendLine("   AND L225T.CD_KAISYA   = :CD_KAISYA ");
                sql.AppendLine("   AND L225T.CD_TENPO    = :CD_TENPO ");
                sql.AppendLine("   AND L225T.CD_RTT      = :CD_RTT ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = :CD_CSTMR ");
                sql.AppendLine("   AND L301T.DD_RAITEN   = :NOW_DATE ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ  ");
                sql.AppendLine("    ON L301T.CD_KAISYA   = L303M.CD_KAISYA  ");
                sql.AppendLine("   AND L301T.CD_TENPO    = L303M.CD_TENPO  ");
                sql.AppendLine("   AND L301T.CD_DRINK    = L303M.CD_DRINK  ");
                sql.AppendLine("  LEFT JOIN TVWL010T L010T                -- 顧客詳細  ");
                sql.AppendLine("    ON L225T.CD_CSTMR    = L010T.CD_CSTMR  ");
                sql.AppendLine("  LEFT JOIN TVWL012T L012T                -- 留意事項  ");
                sql.AppendLine("    ON L225T.CD_KAISYA   = L012T.CD_KAISYA  ");
                sql.AppendLine("   AND L225T.CD_TENPO    = L012T.CD_TENPO  ");
                sql.AppendLine("   AND L225T.CD_CSTMR    = L012T.CD_CSTMR  ");
                sql.AppendLine("   AND L012T.CD_KOTEI    = :TENNAI ");
                sql.AppendLine("  LEFT JOIN TVWL101T L101T                -- 来店予定リスト ");
                sql.AppendLine("    ON L225T.CD_YOYAKU   = L101T.CD_YOYAKU  ");
                sql.AppendLine(" ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IC9L30329CustomerInfoDataDTO custmerInfo = new IC9L30329CustomerInfoDataDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }

        
        
        
        /// <summary>
        /// 呈茶実績情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>呈茶実績情報</returns>
        public List<IC9L30329DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 呈茶実績情報取得(IC9L30329)");
                sql.AppendLine("SELECT L303T.DT_TEICYA, ");
                sql.AppendLine("       L303M.MJ_DNAMEA ");
                sql.AppendLine("  FROM TVWL303T L303T ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ ");
                sql.AppendLine("    ON L303T.CD_KAISYA = L303M.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK  = L303M.CD_DRINK ");
                sql.AppendLine("   AND L303T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("   AND L303T.CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("   AND L303T.CD_RTT    = :CD_RTT  ");
                sql.AppendLine("   AND L303T.CD_CSTMR  = :CD_CSTMR ");
                sql.AppendLine(" WHERE L303T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("   AND L303T.CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("   AND L303T.CD_RTT    = :CD_RTT  ");
                sql.AppendLine("   AND L303T.CD_CSTMR  = :CD_CSTMR ");
                sql.AppendLine(" ORDER BY L303T.DT_TEICYA DESC ");
                sql.AppendLine("  ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);

                // 実行
                this.Fill(dt, command);
            }


            // データの領域確保
            List<IC9L30329DrinkInfoDataDTO> drinkInfoDataList = new List<IC9L30329DrinkInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(drinkInfoDataList, dt);

            return drinkInfoDataList;
        }

        #endregion
    }
}

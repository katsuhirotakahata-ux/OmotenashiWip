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

                sql.AppendLine("-- 顧客情報取得(IC9L30329-1)");
                sql.AppendLine("SELECT");
                sql.AppendLine("    L310T.CD_CSTMR,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN '新規お客様' ELSE L225T.KN_OKYAKUSE  END KN_OKYAKUSE,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_OKYAKUME  END KN_OKYAKUME,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_SIYOSEI   END KN_SIYOSEI,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_SIYOMEI   END KN_SIYOMEI,");
                sql.AppendLine("    L225T.TM_SGYOED,");
                sql.AppendLine("    L225T.KJ_TANSCMEI KJ_TANSCMEI,");
                sql.AppendLine("    L225T.KJ_TANSCPMEI KJ_TANSCPMEI,");
                sql.AppendLine("    L225T.CD_UMOKUTEKI CD_UMOKUTEKI,");
                sql.AppendLine("    L225T.MJ_UMOKUTEKI,");
                sql.AppendLine("    L225T.KB_UMATIGAISYUTU,");
                sql.AppendLine("    L225T.TM_UMODORI, -- 受付時戻り時刻");
                sql.AppendLine("    L101T.TM_HKYOTEI, -- 引渡時間");
                sql.AppendLine("    L226T.MJ_SSKAOIMG MJ_SKAOIMG,");
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");
                sql.AppendLine("    L225T.MJ_MEM SYODAN_MEMO,");
                sql.AppendLine("    L012T.CD_KOTEI CD_KOTEI,");
                sql.AppendLine("    CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))");
                sql.AppendLine("         WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("         ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("         END MJ_RYUUI,");
                sql.AppendLine("    L225T.CD_CSTMR AS VCL_CUSTOMR,");
                sql.AppendLine("    L225T.CD_VCL   AS CD_VCL,");
                sql.AppendLine("    L225T.MJ_SYASYU,");
                sql.AppendLine("    L225T.MJ_COLOR,");
                sql.AppendLine("    L225T.CD_UKEST,");
                sql.AppendLine("    L225T.NO_NOSEIRI,");
                sql.AppendLine("    CASE WHEN L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_CLEANING OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE_TOBI");
                sql.AppendLine("                THEN L306T.CD_STTSWORK ELSE ''");
                sql.AppendLine("         END AS CD_STTSWORK,");
                sql.AppendLine("    L306T.CD_PAREA,");
                sql.AppendLine("    CASE L225T.CD_UMOKUTEKI WHEN :CD_UMOKUTEKI_SERVICE THEN L101T.DD_HKYOTEI ELSE L225T.DD_UMODORI END RECV_DATE,");
                sql.AppendLine("    CASE L225T.CD_UMOKUTEKI WHEN :CD_UMOKUTEKI_SERVICE THEN L101T.TM_HKYOTEI ELSE L225T.TM_UMODORI END RECV_TIME");
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("INNER JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("        ON L225T.CD_RTT     = L310T.CD_RTT"); 
                sql.AppendLine("INNER JOIN TVWL227T L227T -- 来店_客リスト");
                sql.AppendLine("        ON L225T.CD_RTT     =   L227T.CD_RTT");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L227T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL226T L226T -- 顔通知履歴");
                sql.AppendLine("       ON L227T.CD_KAOTUTI  = L226T.CD_KAOTUTI");
                sql.AppendLine("      AND L225T.CD_KAISYA   = L226T.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_TENPO    = L226T.CD_TENPO");
                sql.AppendLine("LEFT JOIN TVWL303M L303M -- 呈茶ドリンクマスタ");
                sql.AppendLine("       ON L301T.CD_KAISYA   = L303M.CD_KAISYA");
                sql.AppendLine("      AND L301T.CD_TENPO    = L303M.CD_TENPO");
                sql.AppendLine("      AND L301T.CD_DRINK    = L303M.CD_DRINK");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L310T.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL012T L012T -- 留意事項(店内)");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L012T.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_TENPO    = L012T.CD_TENPO");
                sql.AppendLine("      AND L225T.CD_CSTMR    = L012T.CD_CSTMR");
                sql.AppendLine("      AND L012T.CD_KOTEI    = :TENNAI");
                sql.AppendLine("LEFT JOIN TVWL012T L012T2 -- 留意事項(共通)");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L012T2.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_TENPO    = L012T2.CD_TENPO");
                sql.AppendLine("      AND L225T.CD_CSTMR    = L012T2.CD_CSTMR");
                sql.AppendLine("      AND L012T2.CD_KOTEI   = :KYOTSU");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L225T.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("WHERE L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":KYOTSU", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":FG_NEW", L2Constant.TVWL225TConst.FG_NEW.New);
                command.Add(":CD_UMOKUTEKI_SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                command.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
                command.Add(":CD_UMOKUTEKI_CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                command.Add(":CD_UMOKUTEKI_SERVICE_TOBI", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);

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

                sql.AppendLine("-- 顧客情報取得(IC9L30329-2)");
                sql.AppendLine("SELECT");
                sql.AppendLine("    L310T.CD_CSTMR,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN '新規お客様' ELSE L225T.KN_OKYAKUSE  END KN_OKYAKUSE,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_OKYAKUME  END KN_OKYAKUME,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_SIYOSEI   END KN_SIYOSEI,");
                sql.AppendLine("    CASE L225T.FG_NEW WHEN :FG_NEW THEN NULL        ELSE L225T.KN_SIYOMEI   END KN_SIYOMEI,");
                sql.AppendLine("    L225T.TM_SGYOED,");
                sql.AppendLine("    L225T.KJ_TANSCMEI KJ_TANSCMEI,");
                sql.AppendLine("    L225T.KJ_TANSCPMEI KJ_TANSCPMEI,");
                sql.AppendLine("    L225T.CD_UMOKUTEKI CD_UMOKUTEKI,");
                sql.AppendLine("    L225T.MJ_UMOKUTEKI,");
                sql.AppendLine("    L225T.KB_UMATIGAISYUTU,");
                sql.AppendLine("    L225T.TM_UMODORI, -- 受付時戻り時刻");
                sql.AppendLine("    L101T.TM_HKYOTEI, -- 引渡時間");
                sql.AppendLine("    NULL MJ_SKAOIMG,");
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");
                sql.AppendLine("    L225T.MJ_MEM SYODAN_MEMO,");
                sql.AppendLine("    L012T.CD_KOTEI CD_KOTEI,");
                sql.AppendLine("    CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))");
                sql.AppendLine("         WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("         ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("         END MJ_RYUUI,");
                sql.AppendLine("    L225T.CD_CSTMR AS VCL_CUSTOMR,");
                sql.AppendLine("    L225T.CD_VCL   AS CD_VCL,");
                sql.AppendLine("    L225T.MJ_SYASYU,");
                sql.AppendLine("    L225T.MJ_COLOR,");
                sql.AppendLine("    L225T.CD_UKEST,");
                sql.AppendLine("    L225T.NO_NOSEIRI,");
                sql.AppendLine("    CASE WHEN L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_CLEANING OR");
                sql.AppendLine("              L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE_TOBI");
                sql.AppendLine("                THEN L306T.CD_STTSWORK ELSE ''");
                sql.AppendLine("         END AS CD_STTSWORK,");
                sql.AppendLine("    L306T.CD_PAREA,");
                sql.AppendLine("    CASE L225T.CD_UMOKUTEKI WHEN :CD_UMOKUTEKI_SERVICE THEN L101T.DD_HKYOTEI ELSE L225T.DD_UMODORI END RECV_DATE,");
                sql.AppendLine("    CASE L225T.CD_UMOKUTEKI WHEN :CD_UMOKUTEKI_SERVICE THEN L101T.TM_HKYOTEI ELSE L225T.TM_UMODORI END RECV_TIME");
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("LEFT JOIN TVWL303M L303M -- 呈茶ドリンクマスタ");
                sql.AppendLine("       ON L301T.CD_KAISYA   = L303M.CD_KAISYA");
                sql.AppendLine("      AND L301T.CD_TENPO    = L303M.CD_TENPO");
                sql.AppendLine("      AND L301T.CD_DRINK    = L303M.CD_DRINK");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L301T.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("       ON L310T.CD_RTT = L225T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL012T L012T -- 留意事項");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L012T.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_TENPO    = L012T.CD_TENPO");
                sql.AppendLine("      AND L225T.CD_CSTMR    = L012T.CD_CSTMR");
                sql.AppendLine("      AND L012T.CD_KOTEI    = :TENNAI");
                sql.AppendLine("LEFT JOIN TVWL012T L012T2 -- 留意事項");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L012T2.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_TENPO    = L012T2.CD_TENPO");
                sql.AppendLine("      AND L225T.CD_CSTMR    = L012T2.CD_CSTMR");
                sql.AppendLine("      AND L012T2.CD_KOTEI   = :KYOTSU");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L225T.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L225T.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L225T.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("WHERE L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":TENNAI", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI);
                command.Add(":KYOTSU", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":FG_NEW", L2Constant.TVWL225TConst.FG_NEW.New);
                command.Add(":CD_UMOKUTEKI_SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                command.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
                command.Add(":CD_UMOKUTEKI_CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                command.Add(":CD_UMOKUTEKI_SERVICE_TOBI", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);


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

                sql.AppendLine("-- 呈茶実績情報取得(IC9L30329-3)");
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

        /// <summary>
        /// 入出庫区分のリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<IC9L30329NyusyukkoDataDTO> GetNyusyukkoNameInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 入出庫区分のリスト取得(IC9L30329-4)");
                sql.AppendLine(" SELECT CD_NYUSYUKKO ");
                sql.AppendLine("      , MJ_NYUSYUKKO ");
                sql.AppendLine("   FROM TVWL105M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO  = :CD_TENPO ");
                command.CommandText = sql.ToString();

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                this.Fill(dt, command);
            }

            List<IC9L30329NyusyukkoDataDTO> List = new List<IC9L30329NyusyukkoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(List, dt);

            return List;
        }


        #endregion
    }
}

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
                // ----------------  CustomerInfo ----------------
                sql.AppendLine("    L310T.CD_CSTMR,");                      // 顧客ID
                sql.AppendLine("    L240V.KN_SIYOSEI,");                    // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_SIYOMEI,");                    // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_SIYOM,");                      // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.KJ_TANSCMEI KJ_TANSCMEI,");       // 担当SC
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    L226T.MJ_SSKAOIMG MJ_SKAOIMG,");        // 顔画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))");
                sql.AppendLine("         WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("         ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("         END MJ_RYUUI,");                   // 留意事項
                sql.AppendLine("    L240V.MJ_UMOKUTEKI,");                  // 来店目的
                sql.AppendLine("    L240V.MJ_MEM,");                        // メモ
                sql.AppendLine("    L240V.CD_CSTMR AS VCL_CUSTOMR,");       // 名義人
                // ----------------  DrinkInfo ----------------
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");       // 呈茶日時（最新）
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");           // 呈茶メモ
                // ----------------  CarInfo ----------------
                sql.AppendLine("    L240V.CD_VCL   AS CD_VCL,");            // 車両ID
                sql.AppendLine("    L240V.MJ_SYASYU,");                     // 車両名
                sql.AppendLine("    L240V.MJ_COLOR,");                      // 車両カラー名称
                sql.AppendLine("    L240V.NO_NOSEIRI,");                    // 整理番号
                sql.AppendLine("    L101T.DT_YOYAKU,");                     // 予約年月日
                sql.AppendLine("    L101T.TM_YOTEI,");                      // 予約時間
                sql.AppendLine("    CASE WHEN L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE OR"); 
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH OR");    
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_CLEANING OR");
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE_TOBI");
                sql.AppendLine("                THEN L306T.CD_STTSWORK ELSE ''");
                sql.AppendLine("         END AS CD_STTSWORK,");             // 作業状況
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 作業状況
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME ");                   // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("INNER JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("        ON L240V.CD_RTT     = L310T.CD_RTT"); 
                sql.AppendLine("INNER JOIN TVWL227T L227T -- 来店_客リスト");
                sql.AppendLine("        ON L240V.CD_RTT     =   L227T.CD_RTT");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L227T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL226T L226T -- 顔通知履歴");
                sql.AppendLine("       ON L227T.CD_KAOTUTI  = L226T.CD_KAOTUTI");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L226T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L226T.CD_TENPO");
                sql.AppendLine("LEFT JOIN TVWL303M L303M -- 呈茶ドリンクマスタ");
                sql.AppendLine("       ON L301T.CD_KAISYA   = L303M.CD_KAISYA");
                sql.AppendLine("      AND L301T.CD_TENPO    = L303M.CD_TENPO");
                sql.AppendLine("      AND L301T.CD_DRINK    = L303M.CD_DRINK");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L310T.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL012T L012T -- 留意事項(店内)");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L012T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L012T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L012T.CD_CSTMR");
                sql.AppendLine("      AND L012T.CD_KOTEI    = :TENNAI");
                sql.AppendLine("LEFT JOIN TVWL012T L012T2 -- 留意事項(共通)");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L012T2.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L012T2.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L012T2.CD_CSTMR");
                sql.AppendLine("      AND L012T2.CD_KOTEI   = :KYOTSU");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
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
                // ----------------  CustomerInfo ----------------
                sql.AppendLine("    L310T.CD_CSTMR,");                      // 顧客ID
                sql.AppendLine("    L240V.KN_SIYOSEI,");                    // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_SIYOMEI,");                    // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_SIYOM,");                      // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.KJ_TANSCMEI KJ_TANSCMEI,");       // 担当SC
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    NULL MJ_SKAOIMG,");                     // 顔画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    CASE WHEN L012T.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN   concat(L012T.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))");
                sql.AppendLine("         WHEN L012T.MJ_RYUUI IS NOT NULL THEN L012T.MJ_RYUUI");
                sql.AppendLine("         ELSE L012T2.MJ_RYUUI");
                sql.AppendLine("         END MJ_RYUUI,");                   // 留意事項
                sql.AppendLine("    L240V.MJ_UMOKUTEKI,");                  // 来店目的
                sql.AppendLine("    L240V.MJ_MEM,");                        // メモ
                sql.AppendLine("    L240V.CD_CSTMR AS VCL_CUSTOMR,");       // 名義人
                // ----------------  DrinkInfo ----------------
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");       // 呈茶日時（最新）
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");           // 呈茶メモ
                // ----------------  CarInfo ----------------
                sql.AppendLine("    L240V.CD_VCL   AS CD_VCL,");            // 車両ID
                sql.AppendLine("    L240V.MJ_SYASYU,");                     // 車両名
                sql.AppendLine("    L240V.MJ_COLOR,");                      // 車両カラー名称
                sql.AppendLine("    L240V.NO_NOSEIRI,");                    // 整理番号
                sql.AppendLine("    L101T.DT_YOYAKU,");                     // 予約年月日
                sql.AppendLine("    L101T.TM_YOTEI,");                      // 予約時間
                sql.AppendLine("    CASE WHEN L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE OR");
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH OR");
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_CLEANING OR");
                sql.AppendLine("              L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE_TOBI");
                sql.AppendLine("                THEN L306T.CD_STTSWORK ELSE ''");
                sql.AppendLine("         END AS CD_STTSWORK,");             // 作業状況
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 作業状況
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME ");                   // その他ご用命
                // ----------------       END       ----------------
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
                sql.AppendLine("LEFT JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("       ON L310T.CD_RTT = L240V.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL012T L012T -- 留意事項");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L012T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L012T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L012T.CD_CSTMR");
                sql.AppendLine("      AND L012T.CD_KOTEI    = :TENNAI");
                sql.AppendLine("LEFT JOIN TVWL012T L012T2 -- 留意事項");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L012T2.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L012T2.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L012T2.CD_CSTMR");
                sql.AppendLine("      AND L012T2.CD_KOTEI   = :KYOTSU");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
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

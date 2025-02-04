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
                sql.AppendLine("    L240V.KN_OKYAKUSE,");                   // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_OKYAKUME,");                   // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_OKYAKUM,");                    // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.MJ_WTANTO KJ_TANSCMEI,");         // 担当SC
                sql.AppendLine("    L240V.KJ_MEKA   KJ_MEKA,");             // 担当TS名
                sql.AppendLine("    L240V.CD_STAFF CD_STAFF,");             // 担当SCコード
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    L241V.MJ_SSKAOIMG MJ_SKAOIMG,");        // 顔画像
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    L240V.MJ_RYUUI,");                      // 留意事項
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // 申し送り事項
                sql.AppendLine("    L240V.MJ_SNTAGYME,");                   // ご用命
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // メモ
                sql.AppendLine("    L240V.MJ_UMOKUTEKI,");                  // 来店目的
                sql.AppendLine("    L240V.MJ_DAISYAME,");                   // 代車名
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
                sql.AppendLine("    L313T.CD_MAINTSTAT CD_MAINTSTAT,");     // 整備ステータス
                sql.AppendLine("    L313T.CD_WASHSTAT CD_WASHSTAT,");       // 洗車ステータス
                sql.AppendLine("    L313T.CD_WIPESTAT CD_WIPESTAT,");       // 拭上ステータス
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 来店目的コード
                sql.AppendLine("    L101T.DD_SGYOST,");                     // 作業開始年月日
                sql.AppendLine("    L101T.TM_SGYOST,");                     // 作業開始時間
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                // おもてなし-1278 add start
                sql.AppendLine("    L240V.FG_KYUKEIGAISYUTU,");             // 休憩外出区分
                // おもてなし-1278 add end
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                sql.AppendLine("    L101T.CD_NYUSYUKKO, ");                 // 入出庫区分
                sql.AppendLine("    L101T.CD_SMBYOYAKU, ");                 // SMB予約ID
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("INNER JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("        ON L240V.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("INNER JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("        ON L225T.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("INNER JOIN TVWL241V L241V  -- 来店_客リスト");
                sql.AppendLine("        ON L240V.CD_RTT     = L241V.CD_RTT");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L241V.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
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
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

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
                sql.AppendLine("    L240V.KN_OKYAKUSE,");                   // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_OKYAKUME,");                   // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_OKYAKUM,");                    // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.MJ_WTANTO KJ_TANSCMEI,");         // 担当SC
                sql.AppendLine("    L240V.KJ_MEKA   KJ_MEKA,");             // 担当TS名
                sql.AppendLine("    L240V.CD_STAFF CD_STAFF,");             // 担当SCコード
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    NULL MJ_SKAOIMG,");                     // 顔画像
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    L240V.MJ_RYUUI,");                      // 留意事項
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // 申し送り事項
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
                sql.AppendLine("    L313T.CD_MAINTSTAT CD_MAINTSTAT,");     // 整備ステータス
                sql.AppendLine("    L313T.CD_WASHSTAT CD_WASHSTAT,");       // 洗車ステータス
                sql.AppendLine("    L313T.CD_WIPESTAT CD_WIPESTAT,");       // 拭上ステータス
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 来店目的コード
                sql.AppendLine("    L101T.DD_SGYOST,");                     // 作業開始年月日
                sql.AppendLine("    L101T.TM_SGYOST,");                     // 作業開始時間
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                // おもてなし-1278 add start
                sql.AppendLine("    L240V.FG_KYUKEIGAISYUTU,");             // 休憩外出区分
                // おもてなし-1278 add end
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                sql.AppendLine("    L101T.CD_NYUSYUKKO, ");                 // 入出庫区分
                sql.AppendLine("    L101T.CD_SMBYOYAKU, ");                 // SMB予約ID
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("LEFT JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("       ON L310T.CD_RTT = L240V.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("       ON L310T.CD_RTT = L225T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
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
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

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
        public List<IC9L30329DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, decimal customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 呈茶実績情報取得(IC9L30329-3)");
                sql.AppendLine("SELECT L303T.DT_TEICYA, ");
                sql.AppendLine("       L303M.MJ_DNAMEA, ");
                sql.AppendLine("       L303M2.MJ_DNAMEA MJ_DNAMEA2 ");
                sql.AppendLine("  FROM TVWL303T L303T ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ ");
                sql.AppendLine("    ON L303T.CD_KAISYA = L303M.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK  = L303M.CD_DRINK ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M2               -- 呈茶ドリンクマスタ2 ");
                sql.AppendLine("    ON L303T.CD_KAISYA = L303M2.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M2.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK2 = L303M2.CD_DRINK ");
                sql.AppendLine(" WHERE L303T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("   AND L303T.CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("   AND L303T.CD_RTT    = :CD_RTT  ");
                sql.AppendLine("   AND L303T.CD_CSTMR  = :CD_CSTMR ");
                sql.AppendLine("   AND L303T.KB_DELETE = :KB_DELETE ");
                sql.AppendLine(" ORDER BY L303T.DT_TEICYA DESC ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }


            // データの領域確保
            List<IC9L30329DrinkInfoDataDTO> drinkInfoDataList = new List<IC9L30329DrinkInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(drinkInfoDataList, dt);

            return drinkInfoDataList;
        }

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<IC9L30329_CustomerDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, string rttId)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("--顧客詳細情報取得IF(IC9L30329-5)");
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_CSTMR,");
                sb.AppendLine("  MJ_SSKAOIMG,");
                sb.AppendLine("  MIN(KB_ZOKUGARA) KB_ZOKUGARA");
                sb.AppendLine("FROM TVWL241V");
                sb.AppendLine("WHERE CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
                sb.AppendLine("  AND CD_RTT    = :CD_RTT");
                sb.AppendLine("GROUP BY");
                sb.AppendLine("  CD_CSTMR, MJ_SSKAOIMG");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  KB_ZOKUGARA , CD_CSTMR  ASC");

                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<IC9L30329_CustomerDTO> list = new List<IC9L30329_CustomerDTO>();
                CommonUtil.SetDTOListValueFromDataTable<IC9L30329_CustomerDTO>(list, dt);

                return list;
            }
        }


        #endregion
    }
}

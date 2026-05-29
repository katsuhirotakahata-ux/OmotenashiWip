using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static Lexus.Omotenashi.Common.Constant.L2Constant.TVWL225TConst;

namespace Lexus.Omotenashi.L0DbAccess
{
    class GeneralNotificationRepository : BaseRepository, IGeneralNotificationRepository
    {
        #region コンストラクタ
        public GeneralNotificationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        public List<NotificationDestinationDTO> GetNotificationDestination(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn)
        {
            Log.Trace("programId.." + this.ProgramId);

            //おもてなし-979 p.sandymyat 2019/01/07 upd start
            string sql =
                "SELECT CD_KAISYA, CD_TENPO, CD_TUTI, CD_PROGRAM "
                + "FROM TVWL002M "
                + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + "  AND CD_KAISYA = :CD_KAISYA "
                + "  AND CD_TENPO = :CD_TENPO "
                + "  AND CD_TUTI = :CD_TUTI "
                + "  AND KB_SUB = :KB_SUB "
                + "  AND KB_TUTI = '1' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_TUTI", tutiCd);
            command.Add(":KB_SUB", subKbn);
            //おもてなし-979 p.sandymyat 2019/01/07 upd end

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<NotificationDestinationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<NotificationDestinationDTO>(list, dt);

            return list;
        }
        #endregion

        /// <summary>
        /// エリア名を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <returns>エリア名</returns>
        public string GetBoothName(string kaisyaCd, string tenpoCd, string areaCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT L301M.MJ_TANAMEA                 ");
                sql.AppendLine("   FROM TVWL301M L301M                   ");
                sql.AppendLine("  WHERE L301M.CD_HANBAITEN  = :CD_HANBAITEN ");
                sql.AppendLine("    AND L301M.CD_KAISYA     = :CD_KAISYA ");
                sql.AppendLine("    AND L301M.CD_TENPO      = :CD_TENPO  ");
                sql.AppendLine("    AND L301M.CD_TAREA      = :CD_TAREA  ");

                command.CommandText = sql.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_TAREA", areaCd);

                Fill(dt, command);
            }

            List<BoothInfoDTO> list = new List<BoothInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list.Select(x => x.MjTanamea).FirstOrDefault();
        }

        /// <summary>
        /// 顧客情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public CustomerInfoDTO GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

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
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_HANBAITEN = L301T.CD_HANBAITEN");
                sql.AppendLine("       AND L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("INNER JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("        ON L240V.CD_HANBAITEN = L310T.CD_HANBAITEN ");
                sql.AppendLine("       AND L240V.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("INNER JOIN TVWL241V L241V  -- 来店_客リスト");
                sql.AppendLine("        ON L240V.CD_HANBAITEN = L241V.CD_HANBAITEN");
                sql.AppendLine("       AND L240V.CD_RTT     = L241V.CD_RTT");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L241V.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("        ON L225T.CD_HANBAITEN = L310T.CD_HANBAITEN");
                sql.AppendLine("       AND L225T.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L010T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L306T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L101T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_HANBAITEN = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
                sql.AppendLine("WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
            CustomerInfoDTO custmerInfo = new CustomerInfoDTO();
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
        public CustomerInfoDTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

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
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_HANBAITEN = L301T.CD_HANBAITEN");
                sql.AppendLine("       AND L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("LEFT JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("       ON L310T.CD_HANBAITEN = L240V.CD_HANBAITEN");
                sql.AppendLine("      AND L310T.CD_RTT = L240V.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("       ON L225T.CD_HANBAITEN = L310T.CD_HANBAITEN");
                sql.AppendLine("      AND L225T.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L010T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L306T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L101T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_HANBAITEN = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_HANBAITEN = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
                sql.AppendLine("WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
            CustomerInfoDTO custmerInfo = new CustomerInfoDTO();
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
        public List<DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, decimal customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT L303T.DT_TEICYA, ");
                sql.AppendLine("       L303M.MJ_DNAMEA, ");
                sql.AppendLine("       L303M2.MJ_DNAMEA MJ_DNAMEA2 ");
                sql.AppendLine("  FROM TVWL303T L303T ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ ");
                sql.AppendLine("    ON L303T.CD_HANBAITEN = L303M.CD_HANBAITEN ");
                sql.AppendLine("   AND L303T.CD_KAISYA = L303M.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK  = L303M.CD_DRINK ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M2               -- 呈茶ドリンクマスタ2 ");
                sql.AppendLine("    ON L303T.CD_HANBAITEN = L303M2.CD_HANBAITEN ");
                sql.AppendLine("   AND L303T.CD_KAISYA = L303M2.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M2.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK2 = L303M2.CD_DRINK ");
                sql.AppendLine(" WHERE L303T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("   AND L303T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("   AND L303T.CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("   AND L303T.CD_RTT    = :CD_RTT  ");
                sql.AppendLine("   AND L303T.CD_CSTMR  = :CD_CSTMR ");
                sql.AppendLine("   AND L303T.KB_DELETE = :KB_DELETE ");
                sql.AppendLine(" ORDER BY L303T.DT_TEICYA DESC ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }


            // データの領域確保
            List<DrinkInfoDataDTO> drinkInfoDataList = new List<DrinkInfoDataDTO>();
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
        public List<CustomerVisitorDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, string rttId)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_CSTMR,");
                sb.AppendLine("  MJ_SSKAOIMG,");
                sb.AppendLine("  MIN(KB_ZOKUGARA) KB_ZOKUGARA");
                sb.AppendLine("FROM TVWL241V");
                sb.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
                sb.AppendLine("  AND CD_RTT    = :CD_RTT");
                sb.AppendLine("GROUP BY");
                sb.AppendLine("  CD_CSTMR, MJ_SSKAOIMG");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  KB_ZOKUGARA , CD_CSTMR  ASC");

                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<CustomerVisitorDTO> list = new List<CustomerVisitorDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);

                return list;
            }
        }

        /// <summary>
        /// APNsプッシュでのお出迎え通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tantoCode">担当コード</param>
        /// <param name="cameraCode">カメラコード</param>
        /// <returns>結果</returns>
        public List<PushAPNsUserDTO> GetPushAPNsWelcomeInsertTargetUserList(string kaisyaCd, string tenpoCd, string notificationTantoCode, string notificationCameraCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT PROC.CD_SYAIN
      FROM TVWL045T PROC
INNER JOIN TVWL019M PROCM
        ON PROCM.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND PROCM.CD_KAISYA  = PROC.CD_KAISYA
       AND PROCM.CD_TENPO   = PROC.CD_TENPO
       AND PROCM.CD_PROCESS = PROC.CD_PROCESS
INNER JOIN TVWL230T CAMERA
        ON CAMERA.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND CAMERA.CD_KAISYA  = PROC.CD_KAISYA
       AND CAMERA.CD_TENPO   = PROC.CD_TENPO
       AND CAMERA.CD_SYAIN   = PROC.CD_SYAIN
       AND CAMERA.CD_GCAMERA = :NOTI_CD_CAMERA
       AND CAMERA.FL_SELECT  = '1'
INNER JOIN TVWL201M CAMERAM
        ON CAMERAM.CD_HANBAITEN = CAMERA.CD_HANBAITEN
       AND CAMERAM.CD_KAISYA  = CAMERA.CD_KAISYA
       AND CAMERAM.CD_TENPO   = CAMERA.CD_TENPO
       AND CAMERAM.CD_GETO    = CAMERA.CD_GCAMERA
     WHERE PROC.CD_HANBAITEN  = :CD_HANBAITEN
       AND PROC.CD_KAISYA     = :CD_KAISYA
       AND PROC.CD_TENPO      = :CD_TENPO
       AND PROC.CD_PROCESS    = '01'
       AND PROC.FL_SELECT     = '1'
       AND PROC.FL_NOTI       = '1'
       AND (
               (
                            PROC.FL_OWNASGONLY = '1'
                        AND PROC.CD_SYAIN      = :NOTI_CD_TANTO
               ) OR (
                            PROC.FL_OWNASGONLY = '0'
               )
       )
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":NOTI_CD_TANTO", notificationTantoCode ?? "");
                cmd.Add(":NOTI_CD_CAMERA", notificationCameraCode.PadRight(128));

                Fill(dt, cmd);

                List<PushAPNsUserDTO> list = new List<PushAPNsUserDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// APNsプッシュでのお見送り通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>結果</returns>
        public List<PushAPNsUserDTO> GetPushAPNsSendOffInsertTargetUserList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT PROC.CD_SYAIN
      FROM TVWL045T PROC
INNER JOIN TVWL019M PROCM
        ON PROCM.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND PROCM.CD_KAISYA  = PROC.CD_KAISYA
       AND PROCM.CD_TENPO   = PROC.CD_TENPO
       AND PROCM.CD_PROCESS = PROC.CD_PROCESS
     WHERE PROC.CD_HANBAITEN = :CD_HANBAITEN
       AND PROC.CD_KAISYA  = :CD_KAISYA
       AND PROC.CD_TENPO   = :CD_TENPO
       AND PROC.CD_PROCESS = '03'
       AND PROC.FL_SELECT  = '1'
       AND PROC.FL_NOTI    = '1'
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);

                List<PushAPNsUserDTO> list = new List<PushAPNsUserDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// APNsプッシュでの店内移動通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationAreaCode">通知エリアコード</param>
        /// <returns>結果</returns>
        public List<PushAPNsUserDTO> GetPushAPNsCustomerUpdateTargetUserList(string kaisyaCd, string tenpoCd, string notificationAreaCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT PROC.CD_SYAIN
      FROM TVWL045T PROC
INNER JOIN TVWL019M PROCM
        ON PROCM.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND PROCM.CD_KAISYA  = PROC.CD_KAISYA
       AND PROCM.CD_TENPO   = PROC.CD_TENPO
       AND PROCM.CD_PROCESS = PROC.CD_PROCESS
INNER JOIN TVWL319T AREA
        ON AREA.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND AREA.CD_KAISYA    = PROC.CD_KAISYA
       AND AREA.CD_TENPO     = PROC.CD_TENPO
       AND AREA.CD_SYAIN     = PROC.CD_SYAIN
       AND AREA.CD_TAREA     = :NOTI_CD_AREA
       AND AREA.FL_SELECT    = '1'
       AND AREA.FL_FLOORMOVE = '1'
INNER JOIN TVWL301M AREAM
        ON AREAM.CD_HANBAITEN = AREA.CD_HANBAITEN
       AND AREAM.CD_KAISYA  = AREA.CD_KAISYA
       AND AREAM.CD_TENPO   = AREA.CD_TENPO
       AND AREAM.CD_TAREA   = AREA.CD_TAREA
     WHERE PROC.CD_HANBAITEN  = :CD_HANBAITEN
       AND PROC.CD_KAISYA     = :CD_KAISYA
       AND PROC.CD_TENPO      = :CD_TENPO
       AND PROC.CD_PROCESS    = '02'
       AND PROC.FL_SELECT     = '1'
       AND PROC.FL_NOTI       = '1'
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":NOTI_CD_AREA", notificationAreaCode);

                Fill(dt, cmd);

                List<PushAPNsUserDTO> list = new List<PushAPNsUserDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// APNsプッシュでの作業通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationNoticeCode">通知作業通知コード</param>
        /// <param name="notificationAreaCode">通知エリアコード</param>
        /// <param name="notificationIncludeVisitPurposeType">通知来店目的タイプ</param>
        /// <returns>結果</returns>
        public List<PushAPNsUserDTO> GetPushAPNsWorkInsertTargetUserList(string kaisyaCd, string tenpoCd, string notificationNoticeCode, string notificationAreaCode, NotificationVisitPurposeTypes notificationIncludeVisitPurposeType)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT PROC.CD_SYAIN
      FROM TVWL045T PROC
INNER JOIN TVWL019M PROCM
        ON PROCM.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND PROCM.CD_KAISYA  = PROC.CD_KAISYA
       AND PROCM.CD_TENPO   = PROC.CD_TENPO
       AND PROCM.CD_PROCESS = PROC.CD_PROCESS
INNER JOIN TVWL319T AREA
        ON AREA.CD_HANBAITEN = PROC.CD_HANBAITEN
       AND AREA.CD_KAISYA    = PROC.CD_KAISYA
       AND AREA.CD_TENPO     = PROC.CD_TENPO
       AND AREA.CD_SYAIN     = PROC.CD_SYAIN
       AND AREA.CD_TAREA     = :NOTI_CD_AREA
       AND AREA.FL_WORKNOTI  = '1'
INNER JOIN TVWL301M AREAM
        ON AREAM.CD_HANBAITEN = AREA.CD_HANBAITEN
       AND AREAM.CD_KAISYA  = AREA.CD_KAISYA
       AND AREAM.CD_TENPO   = AREA.CD_TENPO
       AND AREAM.CD_TAREA   = AREA.CD_TAREA
INNER JOIN TVWL320T WORKT
        ON WORKT.CD_HANBAITEN  = PROC.CD_HANBAITEN
       AND WORKT.CD_KAISYA     = PROC.CD_KAISYA
       AND WORKT.CD_TENPO      = PROC.CD_TENPO
       AND WORKT.CD_SYAIN      = PROC.CD_SYAIN
       AND WORKT.FL_SELECT     = '1'
       AND WORKT.CD_WORKNOTI   = :NOTI_CD_WORK
       AND (
               (
                         :NOTI_INCL_VP       = '1'
                     AND WORKT.FL_SMBSERV    = '1'
               ) OR (
                         :NOTI_INCL_VP       = '2'
                     AND WORKT.FL_WASH       = '1'
               ) OR (
                         :NOTI_INCL_VP       = '3'
               )
       )
     WHERE PROC.CD_HANBAITEN  = :CD_HANBAITEN
       AND PROC.CD_KAISYA     = :CD_KAISYA
       AND PROC.CD_TENPO      = :CD_TENPO
       AND PROC.CD_PROCESS    = '02'
       AND PROC.FL_SELECT     = '1'
       AND PROC.FL_NOTI       = '1'
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":NOTI_CD_WORK", notificationNoticeCode);
                cmd.Add(":NOTI_CD_AREA", notificationAreaCode);
                cmd.Add(":NOTI_INCL_VP", ((int)notificationIncludeVisitPurposeType).ToString());

                Fill(dt, cmd);

                List<PushAPNsUserDTO> list = new List<PushAPNsUserDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// APNsプッシュでの作業完了前通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationTantoCode">通知担当コード</param>
        /// <returns>結果</returns>
        public List<PushAPNsUserDTO> GetPushAPNsBeforeCompleteNotifyTargetUserList(string kaisyaCd, string tenpoCd, string notificationTantoCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT WORKT.CD_SYAIN
      FROM TVWL320T WORKT
     WHERE WORKT.CD_HANBAITEN  = :CD_HANBAITEN
       AND WORKT.CD_KAISYA     = :CD_KAISYA
       AND WORKT.CD_TENPO      = :CD_TENPO
       AND WORKT.FL_SELECT     = '1'
       AND WORKT.CD_WORKNOTI   = '4'
       AND (
               (
                            WORKT.FL_OWNASGONLY = '1'
                        AND WORKT.CD_SYAIN      = :NOTI_CD_TANTO
               ) OR (
                            WORKT.FL_OWNASGONLY = '0'
               )
           )
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":NOTI_CD_TANTO", notificationTantoCode ?? "");

                Fill(dt, cmd);

                List<PushAPNsUserDTO> list = new List<PushAPNsUserDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// お出迎え用の顧客情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdStaff">担当SCコード</param>
        /// <returns>顧客情報</returns>
        public IncomeWelcomeCustomerInfoDTO GetIncomeWelcomeCustomerInfo(string kaisyaCd, string tenpoCd, string cdRtt, string cdStaff)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    V225.KN_OKYAKUSE");                      // お客様カナ性
                sql.AppendLine("    , V225.KN_OKYAKUME");                   // お客様カナ名

                // お客さま名漢字を追加
                sql.AppendLine("    , V225.KJ_OKYAKUM");                   // お客さま名漢字

                // 担当SCコードがnull以外の場合
                if (!String.IsNullOrEmpty(cdStaff))
                {
                    // スタッフマスタの担当SC(社員名カナ)をセット
                    sql.AppendLine("    ,  CASE WHEN T222.KN_SYAINMEI IS NOT NULL THEN T222.KN_SYAINMEI");                   // 担当SC(社員名カナ)
                    sql.AppendLine("       WHEN T222.KJ_SYAINMEI IS NOT NULL THEN T222.KJ_SYAINMEI");
                    sql.AppendLine("       ELSE '' END MJ_WTANTO");
                }
                // 担当SCコードがnullの場合、空を設定
                else
                {
                    sql.AppendLine(", '' AS MJ_WTANTO");
                }
                sql.AppendLine("    , V225.KJ_RIKUSIM");                    // 登録NO陸支名称
                sql.AppendLine("    , V225.KB_NOSYASYU");                   // 登録NO車種区分
                sql.AppendLine("    , V225.CD_NOGYOTAI");                   // 登録NO業態コード(表示)
                sql.AppendLine("    , V225.NO_NOSEIRI");                      // 登録NO整理番号
                sql.AppendLine("    , REPLACE(V225.MJ_RYUUI, ',', '　') AS MJ_RYUUI"); // 留意事項
                sql.AppendLine("    , V225.CD_UMOKUTEKI_ALL");                                  // 受付時来店目的コード全部
                sql.AppendLine("    , REPLACE(V225.MJ_MIRAIYOTEI, '/', ',') AS MJ_MIRAIYOTEI"); // 未来来店予定目的
                sql.AppendLine("FROM TVWL225V V225");
                sql.AppendLine("LEFT JOIN TVWL101T T101 --来店予定リストDB");
                sql.AppendLine("       ON T101.CD_HANBAITEN = V225.CD_HANBAITEN");
                sql.AppendLine("       AND T101.CD_KAISYA = V225.CD_KAISYA");
                sql.AppendLine("       AND T101.CD_TENPO = V225.CD_TENPO");
                sql.AppendLine("       AND T101.CD_RTT = V225.CD_RTT");

                // 担当SCコードがnull以外の場合
                if (!String.IsNullOrEmpty(cdStaff))
                {
                    // スタッフマスタより社員名カナを取得
                    sql.AppendLine("LEFT JOIN TVWL222M T222");
                    sql.AppendLine("       ON T222.CD_HANBAITEN = V225.CD_HANBAITEN");
                    sql.AppendLine("       AND T222.CD_KAISYA = V225.CD_KAISYA");
                    sql.AppendLine("       AND T222.CD_SYAIN = :CD_STAFF");
                }
                sql.AppendLine("WHERE V225.CD_HANBAITEN   = :CD_HANBAITEN");
                sql.AppendLine("  AND V225.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND V225.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND V225.CD_RTT      = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdRtt);
                command.Add(":CD_STAFF", cdStaff);

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IncomeWelcomeCustomerInfoDTO custmerInfo = new IncomeWelcomeCustomerInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }

        /// <summary>
        /// お出迎え以外の顧客情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>顧客情報</returns>
        public IncomeNotWelcomeCustomerInfoDTO GetIncomeNotWelcomeCustomerInfo(string kaisyaCd, string tenpoCd, string cdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    V240.KN_OKYAKUSE");                      // お客様カナ性
                sql.AppendLine("    , V240.KN_OKYAKUME");                   // お客様カナ名

                // お客さま名漢字を追加
                sql.AppendLine("    , V240.KJ_OKYAKUM");                   // お客さま名漢字

                // スタッフマスタの担当SC(社員名カナ)をセット
                /* sql.AppendLine("    , V240.MJ_WTANTO");                       // 担当SC */
                sql.AppendLine("    , CASE WHEN T222.KN_SYAINMEI IS NOT NULL THEN T222.KN_SYAINMEI");   // 担当SC(社員名カナ)
                sql.AppendLine("      WHEN T222.KJ_SYAINMEI IS NOT NULL THEN T222.KJ_SYAINMEI");
                sql.AppendLine("      ELSE '' END MJ_WTANTO");

                sql.AppendLine("    , V240.KJ_RIKUSIM");                       // 登録NO陸支名称
                sql.AppendLine("    , V240.KB_NOSYASYU");                   // 登録NO車種区分
                sql.AppendLine("    , V240.CD_NOGYOTAI");                   // 登録NO業態コード(表示)
                sql.AppendLine("    , V240.NO_NOSEIRI");                      // 登録NO整理番号
                sql.AppendLine("    , REPLACE(V240.MJ_RYUUI, ',', '　') AS MJ_RYUUI"); // 留意事項
                sql.AppendLine("    , V240.DD_SGYOED");                       // 完了予定日付
                sql.AppendLine("    , V240.TM_SGYOED");                       // 完了予定時刻
                sql.AppendLine("    , V240.DD_HKYOTEI");                      // 引渡予定日付
                sql.AppendLine("    , V240.TM_HKYOTEI");                      // 引渡予定時間

                /* sql.AppendLine("    , M301.MJ_TANAME"); */                      // エリア名
                sql.AppendLine("    , CASE WHEN M301.KN_TANAME IS NOT NULL THEN M301.KN_TANAME");
                sql.AppendLine("      ELSE M301.MJ_TANAME END MJ_TANAME");

                sql.AppendLine("    , M302.MJ_TABLENO");                      // テーブル名
                sql.AppendLine("    , T010.MJ_RTMEMO");                      // 呈茶お好み
                sql.AppendLine("    , (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            T303.DT_TEICYA");
                sql.AppendLine("                FROM");
                sql.AppendLine("                    TVWL303T T303");
                sql.AppendLine("                WHERE");
                sql.AppendLine("                    T303.CD_HANBAITEN = T310.CD_HANBAITEN");
                sql.AppendLine("                    AND T303.CD_KAISYA = T310.CD_KAISYA");
                sql.AppendLine("                    AND T303.CD_TENPO = T310.CD_TENPO");
                sql.AppendLine("                    AND T303.CD_RTT = T310.CD_RTT");
                sql.AppendLine("                    AND T303.CD_CSTMR = T303.CD_CSTMR");
                sql.AppendLine("                ORDER BY");
                sql.AppendLine("                    T303.NO_SEQ DESC FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("      ) AS DT_TEICYA");                         // 呈茶実績日時
                sql.AppendLine("    , V240.CD_UMOKUTEKI_ALL");                  // 受付時来店目的コード全部
                sql.AppendLine("FROM TVWL310T T310");
                sql.AppendLine("LEFT JOIN TVWL240V V240 --来店リストView");
                sql.AppendLine("       ON V240.CD_HANBAITEN = T310.CD_HANBAITEN");
                sql.AppendLine("       AND V240.CD_KAISYA = T310.CD_KAISYA");
                sql.AppendLine("       AND V240.CD_TENPO = T310.CD_TENPO");
                sql.AppendLine("       AND V240.CD_RTT = T310.CD_RTT");

                // スタッフマスタより社員名カナを取得
                sql.AppendLine("LEFT JOIN TVWL222M T222");
                sql.AppendLine("       ON T222.CD_HANBAITEN = V240.CD_HANBAITEN");
                sql.AppendLine("       AND T222.CD_KAISYA = V240.CD_KAISYA");
                sql.AppendLine("       AND T222.CD_SYAIN = V240.CD_STAFF");

                sql.AppendLine("LEFT JOIN TVWL301M M301 --店内エリアマスタ");
                sql.AppendLine("       ON M301.CD_HANBAITEN = T310.CD_HANBAITEN");
                sql.AppendLine("       AND M301.CD_KAISYA = T310.CD_KAISYA");
                sql.AppendLine("       AND M301.CD_TENPO = T310.CD_TENPO");
                sql.AppendLine("       AND M301.CD_TAREA = T310.CD_TAREA");
                sql.AppendLine("LEFT JOIN TVWL302M M302 --店内エリアテーブルマスタ");
                sql.AppendLine("       ON M302.CD_HANBAITEN = T310.CD_HANBAITEN");
                sql.AppendLine("       AND M302.CD_KAISYA = T310.CD_KAISYA");
                sql.AppendLine("       AND M302.CD_TENPO = T310.CD_TENPO");
                sql.AppendLine("       AND M302.CD_TAREA = T310.CD_TAREA");
                sql.AppendLine("       AND M302.CD_TABLENO = T310.CD_TABLENO");
                sql.AppendLine("LEFT JOIN TVWL010T T010 --おもてなし_顧客基本");
                sql.AppendLine("       ON T010.CD_HANBAITEN = T310.CD_HANBAITEN");
                sql.AppendLine("       AND T010.CD_CSTMR = T310.CD_CSTMR");
                sql.AppendLine("WHERE T310.CD_HANBAITEN   = :CD_HANBAITEN");
                sql.AppendLine("  AND T310.CD_KAISYA    = :CD_KAISYA");
                sql.AppendLine("  AND T310.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND T310.CD_RTT      = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdRtt);

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IncomeNotWelcomeCustomerInfoDTO custmerInfo = new IncomeNotWelcomeCustomerInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }

        /// <summary>
        /// インカム通知情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">インカム通知コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns>インカム通知</returns>
        public IncomeMasterDTO GetIncomeMaster(string kaisyaCd, string tenpoCd, string tutiCd, string ltcFlg)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    MJ_SIYO");                      // 使用フラグ
                // 通常の顧客の場合
                if (ltcFlg == "0" || string.IsNullOrEmpty(ltcFlg))
                {
                    sql.AppendLine("    , CHIME");                       // チャイム
                                                                         // LTC顧客の場合
                }
                else
                {
                    sql.AppendLine("    , CHIME_LTC");                       // LTCチャイム
                }
                sql.AppendLine("    , NOTICE_TEXT");                   // 読上げテキスト
                sql.AppendLine("FROM TVWL041M ");
                sql.AppendLine("WHERE CD_HANBAITEN   = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_KAISYA    = :CD_KAISYA");
                sql.AppendLine("  AND CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND CD_INCOME      = :CD_INCOME");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_INCOME", tutiCd);

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IncomeMasterDTO incomeMaster = new IncomeMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(incomeMaster, dt);

            return incomeMaster;
        }
        /// <summary>
        /// テーブル名を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaId">エリアID</param>
        /// <param name="tableId">テーブルID</param>
        /// <returns>来店通知ID</returns>
        public CdTableDTO GetCdTable(string kaisyaCd, string tenpoCd, string areaId, string tableId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT                                          ");
                sql.AppendLine("    TRIM(L302M.MJ_TABLENO) AS MJ_TABLENO        ");
                sql.AppendLine("FROM                                            ");
                sql.AppendLine("    TVWL302M L302M                              ");
                sql.AppendLine("WHERE                                           ");
                sql.AppendLine("    L302M.CD_HANBAITEN = :CD_HANBAITEN          ");
                sql.AppendLine("    AND L302M.CD_KAISYA = :CD_KAISYA            ");
                sql.AppendLine("    AND L302M.CD_TENPO = :CD_TENPO              ");
                sql.AppendLine("    AND L302M.CD_TAREA = :CD_TAREA              ");
                sql.AppendLine("    AND L302M.CD_TABLENO = :CD_TABLENO          ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_TAREA", areaId);
                command.Add(":CD_TABLENO", tableId);

                // 実行
                this.Fill(dt, command);
            }
            List<CdTableDTO> list = new List<CdTableDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            if (list.Count < 1)
            {
                // リストが空の場合nullを返却
                return null;
            }

            // データの領域確保
            return list[0];
        }

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="customerId">顧客コード</param>
        /// <returns>結果</returns>
        public string GetCdRtt(string kaisyaCd, string tenpoCd, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT                                      ");
                sql.AppendLine("    CD_RTT                                  ");
                sql.AppendLine("FROM TVWL225V                               ");
                sql.AppendLine("WHERE                                       ");
                sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN            ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA              ");
                sql.AppendLine("    AND CD_TENPO    = :CD_TENPO             ");
                sql.AppendLine("    AND CD_CSTMR    = :CD_CSTMR             ");
                sql.AppendLine(" ORDER BY                                   ");
                sql.AppendLine("    DT_SAKUSEI DESC FETCH FIRST 1 ROW ONLY  ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_CSTMR", customerId);

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count < 1)
            {
                // リストが空の場合nullを返却
                return null;
            }

            // データの領域確保
            return dt.Rows[0]["CD_RTT"].ToString();
        }

        /// <summary>
        /// ユーザー情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        public ApnsCustomerInfoDTO GetCustomerInfo(string cdKaisya, string cdTenpo, string cdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("SELECT                               ");
                sb.AppendLine(" MJ_SYASYU                           ");
                sb.AppendLine(" ,KB_NOSYASYU                        ");
                sb.AppendLine(" ,CD_NOGYOTAI                        ");
                sb.AppendLine(" ,KJ_RIKUSIM                         ");
                sb.AppendLine(" ,MJ_RYUUI                           ");
                sb.AppendLine("FROM                                 ");
                sb.AppendLine(" TVWL240V                            ");
                sb.AppendLine("WHERE                                ");
                sb.AppendLine(" CD_HANBAITEN    = :CD_HANBAITEN     ");
                sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA        ");
                sb.AppendLine(" AND CD_TENPO    = :CD_TENPO         ");
                sb.AppendLine(" AND CD_RTT      = :CD_RTT           ");

                cmd.CommandText = sb.ToString();

                // パラメータ構築
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", cdRtt);

                // 実行
                this.Fill(dt, cmd);
            }

            List<ApnsCustomerInfoDTO> list = new List<ApnsCustomerInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            // データの領域確保
            return list[0];
        }

        /// <summary>
        /// 来店目的カナを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="mjMiraiyotei">未来来店予定目的</param>
        /// <returns></returns>
        public string GetKnMokutekiByName(string kaisyaCd, string tenpoCd, List<string> mjMiraiyotei)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    LISTAGG(COALESCE(KN_MOKUTEKI, MJ_MOKUTEKI), '　') WITHIN GROUP (ORDER BY KB_MOKUTEKI, TO_NUMBER(CD_MOKUTEKI)) as MOKUTEKI");
                sql.AppendLine("FROM TVWL221M");
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_HANBAITEN     = :CD_HANBAITEN");
                sql.AppendLine("    AND CD_KAISYA    = :CD_KAISYA");
                sql.AppendLine("    AND CD_TENPO     = :CD_TENPO");
                sql.AppendLine("    AND MJ_MOKUTEKI  IN (");
                for (int i = 0; i < mjMiraiyotei.Count; i++)
                {
                    sql.Append("'"+ mjMiraiyotei[i].ToString() + "'");
                    if (i < mjMiraiyotei.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine(")");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count < 1)
            {
                // リストが空の場合nullを返却
                return null;
            }

            // データの領域確保
            return dt.Rows[0]["MOKUTEKI"].ToString();
        }

        /// <summary>
        /// 来店目的カナを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdMokteki">受付時来店目的コード全部</param>
        /// <returns></returns>
        public string GetKnMokutekiByCode(string kaisyaCd, string tenpoCd, List<string> cdMokteki)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    LISTAGG(COALESCE(KN_MOKUTEKI, MJ_MOKUTEKI), '　') WITHIN GROUP (ORDER BY KB_MOKUTEKI, TO_NUMBER(CD_MOKUTEKI)) as MOKUTEKI");
                sql.AppendLine("FROM TVWL221M");
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_HANBAITEN     = :CD_HANBAITEN");
                sql.AppendLine("    AND CD_KAISYA    = :CD_KAISYA");
                sql.AppendLine("    AND CD_TENPO     = :CD_TENPO");
                sql.AppendLine("    AND CD_MOKUTEKI  IN (");
                for (int i = 0; i < cdMokteki.Count; i++)
                {
                    sql.Append(cdMokteki[i].ToString());
                    if (i < cdMokteki.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine(")");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count < 1)
            {
                // リストが空の場合nullを返却
                return null;
            }

            // データの領域確保
            return dt.Rows[0]["MOKUTEKI"].ToString();
        }
    }
}

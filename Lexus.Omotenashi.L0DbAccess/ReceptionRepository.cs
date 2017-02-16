using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 受付共通処理データアクセス
    /// </summary>
    class ReceptionRepository : BaseRepository, IReceptionRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public ReceptionRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        public int ReceptionCompletion(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            // 来店通知テーブル更新処理
            ret = UpdateRaitenTuti(dto);

            return ret;
        }
        
        /// <summary>
        /// 来店通知の受付ステータスチェック
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="statusList">チェック対象の受付ステータスリスト</param>
        /// <returns>
        /// 引数[raitenTutiId]に該当する来店通知の受付ステータスが引数[statusList]と一致する場合True
        /// 上記外の場合はFalse
        /// </returns>
        public bool ReceptionStatusCheck(decimal raitenTutiId, string[] statusList)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * "); 
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");
                sql.Append("    AND CD_UKEST IN(");
                for (int i = 0; i < statusList.Length; i++)
                {
                    if (i == 0)
                    {
                        sql.Append("'" + statusList[i] + "'");
                    }
                    else
                    {
                        sql.Append(", '" + statusList[i] + "'");
                    }
                }
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", raitenTutiId);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 受付仮登録処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        public int ReceptionTemporarilyRegister(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UMOKUTEKI = :CD_MOKUTEKI ");
                sql.AppendLine("      , MJ_UMOKUTEKI = :MJ_MOKUTEKI ");
                sql.AppendLine("      , KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
                sql.AppendLine("      , DD_UMODORI = :DD_MODORI ");
                sql.AppendLine("      , TM_UMODORI = :TM_MODORI ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_MOKUTEKI", dto.RaitenMokutekiCd);
                command.Add(":MJ_MOKUTEKI", dto.RaitenMokutekiName);
                command.Add(":KB_UMATIGAISYUTU", dto.MatiazukariKbn ?? string.Empty);
                command.Add(":DD_MODORI", dto.ModoriDate);
                command.Add(":TM_MODORI", dto.ModoriTime);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストよりメインとなる顧客IDを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>メイン顧客の顧客ID</returns>
        public decimal GetRaitenKyakuMeinKyakuId(decimal raitenTutiId)
        {
            decimal mainCstid = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_CSTMR ");
                sql.AppendLine("   FROM TVWL227T T1  ");
                sql.AppendLine("  INNER JOIN TVWL226T T2  ");
                sql.AppendLine("     ON T1.CD_KAOTUTI = T2.CD_KAOTUTI  ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("  ORDER BY  ");
                sql.AppendLine("        T1.CD_RTT  ");
                sql.AppendLine("      , T1.KB_ZOKUGARA  ");
                sql.AppendLine("      , T1.DT_SAKUSEI  "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", raitenTutiId);

                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    mainCstid = (decimal)dt.Rows[0]["CD_CSTMR"];
                }
            }
            return mainCstid;
        }

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public TVWL225TDTO GetRaitenTutiData(decimal raitenTutiId)
        {
            TVWL225TDTO dto = new TVWL225TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", raitenTutiId);

                DataTable dt = new DataTable();
                this.Fill(dt, command);
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」「洗車予約取得元区分」)を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="NoWash">洗車No</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        public int UpdateCarWashReservInfo(decimal NotifyVisitID, string NoWash, string DdSgyoed, string TmSgyoed, string KbWashMoto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.NO_WASH = :NO_WASH ");
                sql.AppendLine("      , T1.DD_SGYOED = :DD_SGYOED ");
                sql.AppendLine("      , T1.TM_SGYOED = :TM_SGYOED ");
                sql.AppendLine("      , T1.KB_WASHMOTO = :KB_WASHMOTO ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (!string.IsNullOrWhiteSpace(NoWash))
                {
                    command.Add(":NO_WASH", NoWash);
                }
                else
                {
                    command.Add(":NO_WASH", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(DdSgyoed))
                {
                    command.Add(":DD_SGYOED", DdSgyoed);
                }
                else
                {
                    command.Add(":DD_SGYOED", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(TmSgyoed))
                {
                    command.Add(":TM_SGYOED", TmSgyoed);
                }
                else
                {
                    command.Add(":TM_SGYOED", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(KbWashMoto))
                {
                    command.Add(":KB_WASHMOTO", KbWashMoto);
                }
                else
                {
                    command.Add(":KB_WASHMOTO", DBNull.Value);
                }

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", NotifyVisitID);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        
        /// <summary>
        /// 来店目的コードに紐付く来店目的分類を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRaitenMokuteki">来店目的コード</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetKbRaitenMokuteki(string kaisyaCd, string tenpoCd, string cdRaitenMokuteki)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_MOKUTEKI");
                sb.AppendLine("  , KB_MOKUTEKI");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL221M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND CD_MOKUTEKI = :CD_MOKUTEKI");
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_MOKUTEKI", cdRaitenMokuteki);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの受付情報(「待ち外出区分」「戻り予定日時」「戻り予定時間」)を初期化する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        public int ClearReceptionInfo(decimal NotifyVisitID)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
                sql.AppendLine("      , T1.DD_UMODORI = :DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI = :TM_UMODORI ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":KB_UMATIGAISYUTU", DBNull.Value);
                command.Add(":DD_UMODORI", DBNull.Value);
                command.Add(":TM_UMODORI", DBNull.Value);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", NotifyVisitID);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        
        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaitenTuti(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UKEST = :CD_UKEST "); 
                sql.AppendLine("      , DT_UKETSIKE = SYSDATE "); 
                sql.AppendLine("      , CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("      , CD_UMOKUTEKI = :CD_MOKUTEKI ");
                sql.AppendLine("      , MJ_UMOKUTEKI = :MJ_MOKUTEKI ");
                sql.AppendLine("      , KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");

                // 受付時戻り予定日
                if (!string.IsNullOrEmpty(dto.ModoriDate))
                {
                    sql.AppendLine("      , DD_UMODORI = :DD_MODORI ");
                    command.Add(":DD_MODORI", dto.ModoriDate);
                }

                // 受付時戻り予定時間
                if (!string.IsNullOrEmpty(dto.ModoriTime))
                {
                    sql.AppendLine("      , TM_UMODORI = :TM_MODORI ");
                    command.Add(":TM_MODORI", dto.ModoriTime);
                }

                // 作業終了年月日
                if (!string.IsNullOrEmpty(dto.WorkEndDate))
                {
                    sql.AppendLine("      , DD_SGYOED = :DD_SGYOED ");
                    command.Add(":DD_SGYOED", dto.WorkEndDate);
                }

                // 作業終了時間
                if (!string.IsNullOrEmpty(dto.WorkEndTime))
                {
                    sql.AppendLine("      , TM_SGYOED = :TM_SGYOED ");
                    command.Add(":TM_SGYOED", dto.WorkEndTime);
                }

                sql.AppendLine("      , DT_KOSIN = SYSDATE "); 
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA "); 
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKESYA", dto.UketukeId.Split('@')[0]);
                command.Add(":CD_MOKUTEKI", dto.RaitenMokutekiCd);
                command.Add(":MJ_MOKUTEKI", dto.RaitenMokutekiName);
                command.Add(":KB_UMATIGAISYUTU", dto.MatiazukariKbn);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顔通知履歴を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateFaceHistory(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL226T T1 ");
                sql.AppendLine("    SET T1.KB_ZYOUTAI = :KB_ZYOUTAI ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE EXISTS ( ");
                sql.AppendLine("     SELECT * ");
                sql.AppendLine("       FROM TVWL227T T2 ");
                sql.AppendLine("      WHERE T2.CD_KAOTUTI = T1.CD_KAOTUTI ");
                sql.AppendLine("        AND T2.CD_RTT = :CD_RTT ");
                sql.AppendLine("  ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし_顧客基本を作成/更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateOmotenashiCustomer(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL010T CS ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("      SELECT T2.CD_CSTMR ");
                sql.AppendLine("           , NVL(T2.KN_OKYAKUSE, T4.KN_OKYAKUSE) AS KN_OKYAKUSE ");
                sql.AppendLine("           , NVL(T2.KN_OKYAKUME, T4.KN_OKYAKUME) AS KN_OKYAKUME ");
                sql.AppendLine("           , NVL(T2.KJ_OKYAKUSE, T4.KJ_OKYAKUSE) AS KJ_OKYAKUSE ");
                sql.AppendLine("           , NVL(T2.KJ_OKYAKUME, T4.KJ_OKYAKUME) AS KJ_OKYAKUME ");
                sql.AppendLine("           , T3.MJ_SKAOIMG ");
                sql.AppendLine("           , T3.MJ_LKAOIMG ");
                sql.AppendLine("        FROM TVWL227T T2 ");
                sql.AppendLine("       INNER JOIN TVWL226T T3 ");
                sql.AppendLine("          ON T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("        LEFT JOIN TVWL010T T4 ");
                sql.AppendLine("          ON T4.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("       WHERE T2.CD_RTT = :CD_RTT ");
                sql.AppendLine(" ) UI ");
                sql.AppendLine(" ON (CS.CD_CSTMR = UI.CD_CSTMR) ");
                sql.AppendLine(" WHEN MATCHED THEN ");
                sql.AppendLine(" UPDATE  ");
                sql.AppendLine("    SET KN_OKYAKUSE = UI.KN_OKYAKUSE ");
                sql.AppendLine("      , KN_OKYAKUME = UI.KN_OKYAKUME ");
                sql.AppendLine("      , KJ_OKYAKUSE = UI.KJ_OKYAKUSE ");
                sql.AppendLine("      , KJ_OKYAKUME = UI.KJ_OKYAKUME ");
                sql.AppendLine("      , MJ_SKAOIMG = UI.MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG = UI.MJ_LKAOIMG ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHEN NOT MATCHED THEN ");
                sql.AppendLine(" INSERT ( ");
                sql.AppendLine("        CD_CSTMR ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , KN_OKYAKUSE ");
                sql.AppendLine("      , KN_OKYAKUME ");
                sql.AppendLine("      , KJ_OKYAKUSE ");
                sql.AppendLine("      , KJ_OKYAKUME ");
                sql.AppendLine("      , MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) VALUES ( ");
                sql.AppendLine("        TVWL010S.NEXTVAL ");
                sql.AppendLine("      , :CD_KAISYA ");
                sql.AppendLine("      , UI.KN_OKYAKUSE ");
                sql.AppendLine("      , UI.KN_OKYAKUME ");
                sql.AppendLine("      , UI.KJ_OKYAKUSE ");
                sql.AppendLine("      , UI.KJ_OKYAKUME ");
                sql.AppendLine("      , UI.MJ_SKAOIMG ");
                sql.AppendLine("      , UI.MJ_LKAOIMG ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine(" ) "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", dto.RaitenTutiId);
                command.Add(":CD_KAISYA", dto.KaisyaCd);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を作成/更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateCustomerRelationship(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL013T M1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT T1.CD_VCL ");
                sql.AppendLine("            , T1.CD_CSTMR AS CD_USCSTMR ");
                sql.AppendLine("            , T4.CD_CSTMR ");
                sql.AppendLine("            , T2.KB_ZOKUGARA ");
                sql.AppendLine("         FROM TVWL225T T1 ");
                sql.AppendLine("        INNER JOIN TVWL227T T2 ");
                sql.AppendLine("           ON T1.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("        INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T2.CD_KAOTUTI = T3.CD_KAOTUTI ");
                sql.AppendLine("        INNER JOIN TVWL010T T4 ");
                sql.AppendLine("           ON T3.MJ_SKAOIMG = T4.MJ_SKAOIMG ");
                sql.AppendLine("        WHERE T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("       ) T3 ");
                sql.AppendLine("    ON (  ");
                sql.AppendLine("           M1.CD_VCL = T3.CD_VCL ");
                sql.AppendLine("       AND M1.CD_OWCSTMR = T3.CD_USCSTMR ");
                sql.AppendLine("       AND M1.CD_CSTMR = T3.CD_CSTMR ");
                sql.AppendLine("       ) ");
                sql.AppendLine(" WHEN MATCHED THEN ");
                sql.AppendLine(" UPDATE  ");
                sql.AppendLine("    SET KB_ZOKUGARA = T3.KB_ZOKUGARA ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHEN NOT MATCHED THEN ");
                sql.AppendLine(" INSERT ( ");
                sql.AppendLine("        CD_VCL ");
                sql.AppendLine("      , CD_OWCSTMR ");
                sql.AppendLine("      , CD_CSTMR ");
                sql.AppendLine("      , KB_ZOKUGARA ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) VALUES ( ");
                sql.AppendLine("        T3.CD_VCL ");
                sql.AppendLine("      , T3.CD_USCSTMR ");
                sql.AppendLine("      , T3.CD_CSTMR ");
                sql.AppendLine("      , T3.KB_ZOKUGARA ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine(" ) "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", dto.RaitenTutiId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストを更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaitenKyakuList(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL227T T5 "); 
                sql.AppendLine("    SET ( "); 
                sql.AppendLine("         T5.CD_CSTMR "); 
                sql.AppendLine("       , T5.DT_KOSIN ");
                sql.AppendLine("       , T5.CD_KSNSYA "); 
                sql.AppendLine("       , T5.CD_KSNKINO "); 
                sql.AppendLine("    ) = ( "); 
                sql.AppendLine("       SELECT T4.CD_CSTMR "); 
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , :CD_KSNSYA ");
                sql.AppendLine("            , :CD_KSNKINO "); 
                sql.AppendLine("         FROM TVWL225T T1 "); 
                sql.AppendLine("        INNER JOIN TVWL227T T2 "); 
                sql.AppendLine("           ON T1.CD_RTT = T2.CD_RTT "); 
                sql.AppendLine("        INNER JOIN TVWL226T T3 "); 
                sql.AppendLine("           ON T2.CD_KAOTUTI = T3.CD_KAOTUTI "); 
                sql.AppendLine("        INNER JOIN TVWL010T T4 "); 
                sql.AppendLine("           ON T3.MJ_SKAOIMG = T4.MJ_SKAOIMG "); 
                sql.AppendLine("        WHERE T5.CD_RTT = T1.CD_RTT "); 
                sql.AppendLine("          AND T5.CD_KAOTUTI = T2.CD_KAOTUTI "); 
                sql.AppendLine("          AND T2.CD_CSTMR = 0 ");
                sql.AppendLine("          AND T1.CD_RTT = :CD_RTT "); 
                sql.AppendLine("    ) "); 
                sql.AppendLine("    WHERE EXISTS ( "); 
                sql.AppendLine("       SELECT 1 "); 
                sql.AppendLine("         FROM TVWL225T T1 "); 
                sql.AppendLine("        INNER JOIN TVWL227T T2 "); 
                sql.AppendLine("           ON T1.CD_RTT = T2.CD_RTT "); 
                sql.AppendLine("        INNER JOIN TVWL226T T3 "); 
                sql.AppendLine("           ON T2.CD_KAOTUTI = T3.CD_KAOTUTI "); 
                sql.AppendLine("        INNER JOIN TVWL010T T4 "); 
                sql.AppendLine("           ON T3.MJ_SKAOIMG = T4.MJ_SKAOIMG "); 
                sql.AppendLine("        WHERE T5.CD_RTT = T1.CD_RTT "); 
                sql.AppendLine("          AND T5.CD_KAOTUTI = T2.CD_KAOTUTI "); 
                sql.AppendLine("          AND T2.CD_CSTMR = 0 ");
                sql.AppendLine("          AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("    )  "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion
    }
}

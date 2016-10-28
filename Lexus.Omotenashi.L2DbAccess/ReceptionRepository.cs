using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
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
        public ReceptionRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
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

            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        // 予約有無
                        if (dto.RaihoId == 0)
                        {
                            // 来訪者リストにデータが存在しない場合(新規客or既存客(予約無))
                            // 来訪者リストを作成する
                            dto.RaihoId = GetRaihoId(tx);
                            InsertRaihoList(tx, dto);
                        }
                        else
                        {
                            // 来訪者リストにデータが存在する場合(既存客(予約有))
                            // 来訪者リストを更新する
                            UpdateRaihoList(tx, dto);
                        }

                        // 来店通知テーブル更新処理
                        UpdateRaitenTuti(tx, dto);

                        // 顔通知履歴を更新する
                        UpdateFaceHistory(tx, dto);

                        // おもてなし_顧客基本を作成/更新する
                        InsertOrUpdateOmotenashiCustomer(tx, dto);

                        // 顧客関連性を作成or更新する
                        InsertOrUpdateCustomerRelationship(tx, dto);

                        // 来店_客リストを更新する
                        UpdateRaitenKyakuList(tx, dto);

                        // コミット
                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }
        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaitenTuti(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UKEST = '30' ");
                sql.AppendLine("      , DT_UKETSIKE = SYSDATE ");
                sql.AppendLine("      , CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("      , CD_RAIHOID = :CD_RAIHOID ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKESYA", dto.UketukeId.Split('@')[0]);
                command.Add(":CD_RAIHOID", dto.RaihoId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来訪リストIDを取得
        /// </summary>
        /// <returns>来訪リストID</returns>
        private decimal GetRaihoId(DbTransaction tx)
        {
            decimal ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT SEQ_CD_RAIHOID.NEXTVAL AS CD_RAIHOID ");
                sql.AppendLine("  FROM DUAL ");

                command.CommandText = sql.ToString();

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        ret = (decimal)dt.Rows[0]["CD_RAIHOID"];
                    }
                    catch (Exception)
                    {
                        ret = 0;
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 来訪リストを作成
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int InsertRaihoList(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder(); 
                sql.AppendLine(" INSERT ");
                sql.AppendLine("   INTO TVWL223T ( ");
                sql.AppendLine("        CD_RAIHOID ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , CD_VCL ");
                sql.AppendLine("      , CD_CSTMR ");
                sql.AppendLine("      , CD_MOKUTEKI ");
                sql.AppendLine("      , MJ_MOKUTEKI ");
                sql.AppendLine("      , KB_MATIAZUKARI ");
                sql.AppendLine("      , TM_MODORI ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT :CD_RAIHOID ");
                sql.AppendLine("      , T1.CD_KAISYA ");
                sql.AppendLine("      , T1.CD_TENPO ");
                sql.AppendLine("      , T1.CD_VCL ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , :CD_MOKUTEKI ");
                sql.AppendLine("      , (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND CD_MOKUTEKI = :CD_MOKUTEKI) ");
                sql.AppendLine("      , :KB_MATIAZUKARI ");
                sql.AppendLine("      , :TM_MODORI ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RAIHOID", dto.RaihoId);
                command.Add(":CD_MOKUTEKI", dto.RaitenMokutekiCd);
                command.Add(":KB_MATIAZUKARI", dto.MatiazukariKbn);
                command.Add(":TM_MODORI", dto.ModoriDate);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来訪リストを更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaihoList(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder(); 
                sql.AppendLine(" UPDATE TVWL223T ");
                sql.AppendLine("    SET KB_MATIAZUKARI = :KB_MATIAZUKARI ");
                sql.AppendLine("      , TM_MODORI = :TM_MODORI ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RAIHOID = :CD_RAIHOID ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":KB_MATIAZUKARI", dto.MatiazukariKbn);
                command.Add(":TM_MODORI", dto.ModoriDate);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RAIHOID", dto.RaihoId);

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
                sql.AppendLine("    SET T1.KB_ZYOUTAI = '1' ");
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
                sql.AppendLine(" MERGE INTO TVWL215M CS ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("      SELECT T2.CD_CSTMR ");
                sql.AppendLine("           , NVL(T2.KN_SIMEI, T4.KN_SIMEI) AS KN_SIMEI ");
                sql.AppendLine("           , NVL(T2.KJ_SIMEI, T4.KJ_SIMEI) AS KJ_SIMEI ");
                sql.AppendLine("           , T3.MJ_SKAOIMG ");
                sql.AppendLine("           , T3.MJ_LKAOIMG ");
                sql.AppendLine("        FROM TVWL227T T2 ");
                sql.AppendLine("       INNER JOIN TVWL226T T3 ");
                sql.AppendLine("          ON T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("        LEFT JOIN TVWL215M T4 ");
                sql.AppendLine("          ON T4.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("       WHERE T2.CD_RTT = :CD_RTT ");
                sql.AppendLine(" ) UI ");
                sql.AppendLine(" ON (CS.CD_CSTMR = UI.CD_CSTMR) ");
                sql.AppendLine(" WHEN MATCHED THEN ");
                sql.AppendLine(" UPDATE  ");
                sql.AppendLine("    SET KN_SIMEI = UI.KN_SIMEI ");
                sql.AppendLine("      , KJ_SIMEI = UI.KJ_SIMEI ");
                sql.AppendLine("      , MJ_SKAOIMG = UI.MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG = UI.MJ_LKAOIMG ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHEN NOT MATCHED THEN ");
                sql.AppendLine(" INSERT ( ");
                sql.AppendLine("        CD_CSTMR ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , KN_SIMEI ");
                sql.AppendLine("      , KJ_SIMEI ");
                sql.AppendLine("      , MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) VALUES ( ");
                sql.AppendLine("        SEQ_CD_CSTMR.NEXTVAL ");
                sql.AppendLine("      , :CD_KAISYA ");
                sql.AppendLine("      , :CD_TENPO ");
                sql.AppendLine("      , UI.KN_SIMEI ");
                sql.AppendLine("      , UI.KJ_SIMEI ");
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
                command.Add(":CD_TENPO", dto.TenpoCd);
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
                sql.AppendLine(" MERGE INTO TVWL218M M1 "); 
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
                sql.AppendLine("        INNER JOIN TVWL215M T4 "); 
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
                sql.AppendLine(" 		T5.CD_CSTMR ");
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
                sql.AppendLine("        INNER JOIN TVWL215M T4 ");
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
                sql.AppendLine("        INNER JOIN TVWL215M T4 ");
                sql.AppendLine("           ON T3.MJ_SKAOIMG = T4.MJ_SKAOIMG ");
                sql.AppendLine("        WHERE T5.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("          AND T5.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("          AND T2.CD_CSTMR = 0 ");
                sql.AppendLine("          AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("    ) "); 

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

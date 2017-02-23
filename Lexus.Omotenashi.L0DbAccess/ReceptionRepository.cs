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

                if (dto.SyaryoId != 0 && dto.MeiKokyakuId != 0)
                {
                    // 車両ID及び名義人顧客IDが共に指定されている場合は
                    // 同一顧客車両の来店通知情報を一律更新する
                    sql.AppendLine("  WHERE CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                    sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                    sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                    command.Add(":CD_CSTMR", dto.MeiKokyakuId);
                    command.Add(":CD_VCL", dto.SyaryoId);
                    command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                    command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                    command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                }
                else
                {
                    // 車両ID及び名義人顧客IDのいづれかでも指定されていない場合は
                    // 指定された来店通知IDに紐づく来店通知のみ更新する
                    sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");
                    command.Add(":CD_RTT", dto.RaitenTutiId);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_MOKUTEKI", dto.RaitenMokutekiCd);
                command.Add(":MJ_MOKUTEKI", dto.RaitenMokutekiName);
                command.Add(":KB_UMATIGAISYUTU", dto.MatiazukariKbn ?? string.Empty);
                command.Add(":DD_MODORI", dto.ModoriDate);
                command.Add(":TM_MODORI", dto.ModoriTime);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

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
        public DataTable GetRaitenTutiData(decimal raitenTutiId)
        {
            DataTable dt = new DataTable();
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

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」「洗車予約取得元区分」)を更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <param name="kbWashMoto">洗車予約取得元区分</param>
        /// <returns>処理結果コード</returns>
        public int UpdateCarWashReservInfo(decimal cdRtt, decimal cdCstmr, decimal cdVcl, string noWash, string ddSgyoed, string tmSgyoed, string kbWashMoto)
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

                if (cdCstmr != 0 && cdVcl != 0)
                {
                    sql.AppendLine("  WHERE T1.CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                    sql.AppendLine("    AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                    sql.AppendLine("    AND TO_CHAR(T1.DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') "); 
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                    command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                    command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                }
                else
                {
                    sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");
                    command.Add(":CD_RTT", cdRtt);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (!string.IsNullOrWhiteSpace(noWash))
                {
                    command.Add(":NO_WASH", noWash);
                }
                else
                {
                    command.Add(":NO_WASH", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(ddSgyoed))
                {
                    command.Add(":DD_SGYOED", ddSgyoed);
                }
                else
                {
                    command.Add(":DD_SGYOED", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(tmSgyoed))
                {
                    command.Add(":TM_SGYOED", tmSgyoed);
                }
                else
                {
                    command.Add(":TM_SGYOED", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(kbWashMoto))
                {
                    command.Add(":KB_WASHMOTO", kbWashMoto);
                }
                else
                {
                    command.Add(":KB_WASHMOTO", DBNull.Value);
                }

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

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

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public DataTable GetRaitenTutiData(decimal cdCstmr, decimal cdVcl)
        {
            var dt = new DataTable();
            using (var command = this.Connection.CreateCommand())
            {
                // SQL構築
                var sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 受付ｽﾃｰﾀｽを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdUkest">受付ステータス</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        public int UpdateUketukeStatus(decimal cdRtt, string cdUkest)
        {
            var ret = 0;
            using (var command = this.Connection.CreateCommand())
            {
                // SQL構築
                var sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.CD_UKEST = :CD_UKEST ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", cdUkest);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", cdRtt);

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
        #endregion
    }
}

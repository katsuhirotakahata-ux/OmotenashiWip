using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess
{
    class IC9L20130Repository : BaseRepository, IIC9L20130Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20130Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 顔認証カメラから受信した顔情報を登録する
        /// </summary>
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiDt">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="zyotaiKb">状態区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        public void SaveKaoNinsho(int kaotutiCd, string kaisyaCd, string tenpoCd, DateTime tutiDt, int kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string zyotaiKb, string userId, string programId)
        {
            try
            {
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        // SQL構築
                        StringBuilder sql = new StringBuilder();

                        sql.AppendLine("INSERT ");
                        sql.AppendLine("  INTO TVWL213T ( ");
                        sql.AppendLine("       CD_KAOTUTI ");
                        sql.AppendLine("     , CD_KAISYA ");
                        sql.AppendLine("     , CD_TENPO ");
                        sql.AppendLine("     , DT_KAOTUTI ");
                        sql.AppendLine("     , CD_KAOTOROKU ");
                        sql.AppendLine("     , MJ_SKAOIMG ");
                        sql.AppendLine("     , MJ_LKAOIMG ");
                        sql.AppendLine("     , KB_ZYOUTAI ");
                        sql.AppendLine("     , DT_SAKUSEI ");
                        sql.AppendLine("     , DT_KOSIN ");
                        sql.AppendLine("     , CD_SKSISYA ");
                        sql.AppendLine("     , CD_KSNSYA ");
                        sql.AppendLine("     , CD_SKSIKINO ");
                        sql.AppendLine("     , CD_KSNKINO ");
                        sql.AppendLine(") ");
                        sql.AppendLine("VALUES ( ");
                        sql.AppendLine("       :CD_KAOTUTI ");
                        sql.AppendLine("     , :CD_KAISYA ");
                        sql.AppendLine("     , :CD_TENPO ");
                        sql.AppendLine("     , :DT_KAOTUTI ");
                        sql.AppendLine("     , :CD_KAOTOROKU ");
                        sql.AppendLine("     , :MJ_SKAOIMG ");
                        sql.AppendLine("     , :MJ_LKAOIMG ");
                        sql.AppendLine("     , :KB_ZYOUTAI ");
                        sql.AppendLine("     , :DT_SAKUSEI ");
                        sql.AppendLine("     , :DT_KOSIN ");
                        sql.AppendLine("     , :CD_SKSISYA ");
                        sql.AppendLine("     , :CD_KSNSYA ");
                        sql.AppendLine("     , :CD_SKSIKINO ");
                        sql.AppendLine("     , :CD_KSNKINO ");
                        sql.AppendLine(") ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_KAOTUTI", kaotutiCd);
                        command.Add(":CD_KAISYA", kaisyaCd);
                        command.Add(":CD_TENPO", tenpoCd);
                        command.Add(":DT_KAOTUTI", tutiDt);
                        command.Add(":CD_KAOTOROKU", kaoTourokuId);
                        command.Add(":MJ_SKAOIMG", kaoImageSPath);
                        command.Add(":MJ_LKAOIMG", kaoImageLPath);
                        command.Add(":KB_ZYOUTAI", zyotaiKb);
                        command.Add(":DT_SAKUSEI", DateTime.Now);
                        command.Add(":DT_KOSIN", DateTime.Now);
                        command.Add(":CD_SKSISYA", userId);
                        command.Add(":CD_KSNSYA", userId);
                        command.Add(":CD_SKSIKINO", programId);
                        command.Add(":CD_KSNKINO", programId);

                        /*ret = */
                        this.ExecuteNonQuery(command);

                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;// TODO: L2WebServiceException("9001", WebServiceUtil.ErrorTypeMessage.Update);
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// 顔通知履歴の顔通知ID用にシーケンスを取得
        /// </summary>
        /// <returns>シーケンス</returns>
        public int GetSequence()
        {
            // シーケンス取得
            DbCommand seqcommand = this.Connection.CreateCommand();
            StringBuilder seq = new StringBuilder();

            seq.AppendLine("SELECT SEQ_CD_KAOTUTI.NEXTVAL FROM DUAL");
            seqcommand.CommandText = seq.ToString();

            int kaotutiCd = this.ExecuteNonQuery(seqcommand);

            return kaotutiCd;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKihon(int kaoTourokuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_CSTMR ");
                sql.AppendLine("     , CD_DCSTMR ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , KN_SIMEI ");
                sql.AppendLine("     , KJ_SIMEI ");
                sql.AppendLine("     , NO_KAOTUTI ");
                sql.AppendLine("     , MJ_SKAOIMG ");
                sql.AppendLine("     , MJ_LKAOIMG ");
                sql.AppendLine("     , MJ_VIP ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("  FROM TVWL215T ");
                sql.AppendLine(" WHERE NO_KAOTUTI = :NO_KAOTUTI ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":NO_KAOTUTI", kaoTourokuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// おもてなし_顧客基本を更新する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録Id</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        public void UpdateKokyakuKihon(int kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string userId, string programId)
        {
            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        using (DbCommand command = this.Connection.CreateCommand())
                        {
                            command.Transaction = tx;

                            // SQL構築
                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine("UPDATE TVWL215T ");
                            sql.AppendLine("   SET MJ_SKAOIMG = :MJ_SKAOIMG ");
                            sql.AppendLine("     , MJ_LKAOIMG = :MJ_LKAOIMG ");
                            sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine(" WHERE NO_KAOTUTI = :NO_KAOTUTI ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Add(":MJ_SKAOIMG", kaoImageSPath);
                            command.Add(":MJ_LKAOIMG", kaoImageLPath);
                            command.Add(":NO_KAOTUTI", kaoTourokuId);
                            command.Add(":CD_KSNSYA", userId);
                            command.Add(":CD_KSNKINO", programId);

                            /*ret = */this.ExecuteNonQuery(command);
                        }

                        // コミット
                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;// TODO: L2WebServiceException("9002",);
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// 顧客関連性を取得する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKanrensei(int kokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_VCL ");
                sql.AppendLine("     , CD_OWCSTMR ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , KB_ZOKUGARA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_CSTMR = :CD_CSTMR ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店_車両を取得する
        /// </summary>
        /// <param name="syaryoId">syaryoID</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        /*public DataTable GetRaitenSyaryo(int syaryoId, int ownKokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_VCL ");
                sql.AppendLine("     , CD_OWCSTMR ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , KB_ZOKUGARA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_CSTMR = :CD_CSTMR ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }*/

        /// <summary>
        /// 来店_客リストを登録する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kana">氏名カナ</param>
        /// <param name="knj">氏名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        public void SaveRaitenKyakuList(int raitenTutiId, int kaoTutiId, string kaisyaCd, string tenpoCd, int kokyakuId, string kana, string knj, string zokugaraKb, string userId, string programId)
        {
            try
            {
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        // SQL構築
                        StringBuilder sql = new StringBuilder();

                        sql.AppendLine("INSERT ");
                        sql.AppendLine("  INTO TVWL217T ( ");
                        sql.AppendLine("       CD_RIT ");
                        sql.AppendLine("     , CD_KAOTUTI ");
                        sql.AppendLine("     , CD_KAISYA ");
                        sql.AppendLine("     , CD_TENPO ");
                        sql.AppendLine("     , CD_CSTMR ");
                        sql.AppendLine("     , KN_SIMEI ");
                        sql.AppendLine("     , KJ_SIMEI");
                        sql.AppendLine("     , KB_ZOKUGARA ");
                        sql.AppendLine("     , DT_SAKUSEI ");
                        sql.AppendLine("     , DT_KOSIN ");
                        sql.AppendLine("     , CD_SKSISYA ");
                        sql.AppendLine("     , CD_KSNSYA ");
                        sql.AppendLine("     , CD_SKSIKINO ");
                        sql.AppendLine("     , CD_KSNKINO ");
                        sql.AppendLine(") ");
                        sql.AppendLine("VALUES ( ");
                        sql.AppendLine("       :CD_RIT ");
                        sql.AppendLine("     , :CD_KAOTUTI ");
                        sql.AppendLine("     , :CD_KAISYA ");
                        sql.AppendLine("     , :CD_TENPO ");
                        sql.AppendLine("     , :CD_CSTMR ");
                        sql.AppendLine("     , :KN_SIMEI ");
                        sql.AppendLine("     , :KJ_SIMEI ");
                        sql.AppendLine("     , :KB_ZOKUGARA ");
                        sql.AppendLine("     , :DT_SAKUSEI ");
                        sql.AppendLine("     , :DT_KOSIN ");
                        sql.AppendLine("     , :CD_SKSISYA ");
                        sql.AppendLine("     , :CD_KSNSYA ");
                        sql.AppendLine("     , :CD_SKSIKINO ");
                        sql.AppendLine("     , :CD_KSNKINO ");
                        sql.AppendLine(") ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_RIT", raitenTutiId);
                        command.Add(":CD_KAOTUTI", kaoTutiId);
                        command.Add(":CD_KAISYA", kaisyaCd);
                        command.Add(":CD_TENPO", tenpoCd);
                        command.Add(":CD_CSTMR", kokyakuId);
                        command.Add(":KN_SIMEI", kana);
                        command.Add(":KJ_SIMEI", knj);
                        command.Add(":KB_ZOKUGARA", zokugaraKb);
                        command.Add(":DT_SAKUSEI", DateTime.Now);
                        command.Add(":DT_KOSIN", DateTime.Now);
                        command.Add(":CD_SKSISYA", userId);
                        command.Add(":CD_KSNSYA", userId);
                        command.Add(":CD_SKSIKINO", programId);
                        command.Add(":CD_KSNKINO", programId);

                        /*ret = */
                        this.ExecuteNonQuery(command);

                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;// TODO: L2WebServiceException("9003",);
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        #endregion
    }
}

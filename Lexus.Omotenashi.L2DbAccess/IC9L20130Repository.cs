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
        public void SaveKaoTuti(decimal kaotutiCd, string kaisyaCd, string tenpoCd, DateTime tutiDt, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string zyotaiKb, string userId, string programId)
        {
            try
            {
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        // SQL構築
                        StringBuilder sql = new StringBuilder();

                        sql.AppendLine("INSERT ");
                        sql.AppendLine("  INTO TVWL226T ( ");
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
                        sql.AppendLine("     , SYSDATE ");
                        sql.AppendLine("     , SYSDATE ");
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
                        throw;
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
        public decimal GetSequence(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT SEQ_CD_KAOTUTI.NEXTVAL AS CD_KAOTUTI ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            //取得した値を取り出す
            decimal kaotutiCd = dt.Rows[0].Field<decimal>("CD_KAOTUTI");

            return kaotutiCd;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKihon(decimal kaoTourokuId)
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
                sql.AppendLine("     , CD_TNTSC ");
                sql.AppendLine("     , NO_TEL ");
                sql.AppendLine("     , MJ_TUNAGARI ");
                sql.AppendLine("     , MJ_JUYO ");
                sql.AppendLine("     , CD_KAOTOROKU ");
                sql.AppendLine("     , MJ_SKAOIMG ");
                sql.AppendLine("     , MJ_LKAOIMG ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("  FROM TVWL215M ");
                sql.AppendLine(" WHERE CD_KAOTOROKU = :CD_KAOTOROKU ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAOTOROKU", kaoTourokuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顧客関連性を取得する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKanrensei(decimal kokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_VCL ");
                sql.AppendLine("     , CD_OWCSTMR ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , KB_ZOKUGARA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("  FROM TVWL218M ");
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
        /// 来店通知を取得する
        /// </summary>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        public DataTable GetRaitenTuti(decimal syaryoId, decimal ownKokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_RTT ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , DT_KENTI ");
                sql.AppendLine("     , DT_UKETSIKE ");
                sql.AppendLine("     , KJ_RIKUSIM ");
                sql.AppendLine("     , KB_NOSYASYU ");
                sql.AppendLine("     , CD_NOGYOTAI ");
                sql.AppendLine("     , NO_NOSEIRI ");
                sql.AppendLine("     , CD_GCAMERA ");
                sql.AppendLine("     , KB_SYASYU ");
                sql.AppendLine("     , MJ_VCLPICNM ");
                sql.AppendLine("     , KB_RTT ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , KN_MEIGIMEI ");
                sql.AppendLine("     , KJ_MEIGIMEI ");
                sql.AppendLine("     , KN_SIYOMEI ");
                sql.AppendLine("     , KJ_SIYOMEI ");
                sql.AppendLine("     , KB_ONAJI ");
                sql.AppendLine("     , KJ_TANSCMEI ");
                sql.AppendLine("     , KJ_TANSCPMEI ");
                sql.AppendLine("     , MJ_TUNAGARI ");
                sql.AppendLine("     , MJ_JUYO ");
                sql.AppendLine("     , CD_VCL ");
                sql.AppendLine("     , MJ_SYASYU ");
                sql.AppendLine("     , MJ_COLOR ");
                sql.AppendLine("     , DT_SHODO ");
                sql.AppendLine("     , MJ_KONYUTENPO ");
                sql.AppendLine("     , FG_NEW ");
                sql.AppendLine("     , FG_YOTEI ");
                sql.AppendLine("     , FG_TOHO ");
                sql.AppendLine("     , CD_RAIHOID ");
                sql.AppendLine("     , CD_UKEST ");
                sql.AppendLine("     , DT_WEL ");
                sql.AppendLine("     , CD_WELST ");
                sql.AppendLine("     , MJ_WELST ");
                sql.AppendLine("     , CD_UKESYA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("  FROM TVWL225T ");
                sql.AppendLine(" WHERE CD_VCL = :CD_VCL ");
                sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_VCL", syaryoId);
                command.Add(":CD_CSTMR", ownKokyakuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 受信した情報がDBの登録情報に紐付く場合、
        /// おもてなし_顧客基本の更新と来店_客リストの登録を実施する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kana">氏名カナ</param>
        /// <param name="knj">氏名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        public void UpdateKokyakuKihonAndInsertRaitenkyakuList(decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kana, string knj, string zokugaraKb, string userId, string programId)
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

                            // 顧客基本更新のSQL構築
                            StringBuilder kokyakukihonSql = new StringBuilder();
                            kokyakukihonSql.AppendLine("UPDATE TVWL215M ");
                            kokyakukihonSql.AppendLine("   SET MJ_SKAOIMG = :MJ_SKAOIMG ");
                            kokyakukihonSql.AppendLine("     , MJ_LKAOIMG = :MJ_LKAOIMG ");
                            kokyakukihonSql.AppendLine("     , DT_KOSIN = SYSDATE ");
                            kokyakukihonSql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                            kokyakukihonSql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                            kokyakukihonSql.AppendLine(" WHERE CD_KAOTOROKU = :CD_KAOTOROKU ");

                            command.CommandText = kokyakukihonSql.ToString();

                            // パラメータ構築
                            command.Add(":MJ_SKAOIMG", kaoImageSPath);
                            command.Add(":MJ_LKAOIMG", kaoImageLPath);
                            command.Add(":CD_KAOTOROKU", kaoTourokuId);
                            command.Add(":CD_KSNSYA", userId);
                            command.Add(":CD_KSNKINO", programId);

                            int ret = this.ExecuteNonQuery(command);

                            //更新されたレコードがなかった場合はロールバックする
                            if (ret < 1)
                            {
                                tx.Rollback();
                            }
                            else
                            {
                                //パラメータをクリアする
                                command.Parameters.Clear();

                                // 来店_客リスト登録のSQL構築
                                StringBuilder raitenkyakulistSql = new StringBuilder();
                                raitenkyakulistSql.AppendLine("INSERT ");
                                raitenkyakulistSql.AppendLine("  INTO TVWL227T ( ");
                                raitenkyakulistSql.AppendLine("       CD_RTT ");
                                raitenkyakulistSql.AppendLine("     , CD_KAOTUTI ");
                                raitenkyakulistSql.AppendLine("     , CD_CSTMR ");
                                raitenkyakulistSql.AppendLine("     , KN_SIMEI ");
                                raitenkyakulistSql.AppendLine("     , KJ_SIMEI");
                                raitenkyakulistSql.AppendLine("     , KB_ZOKUGARA ");
                                raitenkyakulistSql.AppendLine("     , DT_SAKUSEI ");
                                raitenkyakulistSql.AppendLine("     , DT_KOSIN ");
                                raitenkyakulistSql.AppendLine("     , CD_SKSISYA ");
                                raitenkyakulistSql.AppendLine("     , CD_KSNSYA ");
                                raitenkyakulistSql.AppendLine("     , CD_SKSIKINO ");
                                raitenkyakulistSql.AppendLine("     , CD_KSNKINO ");
                                raitenkyakulistSql.AppendLine(") ");
                                raitenkyakulistSql.AppendLine("VALUES ( ");
                                raitenkyakulistSql.AppendLine("       :CD_RTT ");
                                raitenkyakulistSql.AppendLine("     , :CD_KAOTUTI ");
                                raitenkyakulistSql.AppendLine("     , :CD_CSTMR ");
                                raitenkyakulistSql.AppendLine("     , :KN_SIMEI ");
                                raitenkyakulistSql.AppendLine("     , :KJ_SIMEI");
                                raitenkyakulistSql.AppendLine("     , :KB_ZOKUGARA ");
                                raitenkyakulistSql.AppendLine("     , SYSDATE ");
                                raitenkyakulistSql.AppendLine("     , SYSDATE ");
                                raitenkyakulistSql.AppendLine("     , :CD_SKSISYA ");
                                raitenkyakulistSql.AppendLine("     , :CD_KSNSYA ");
                                raitenkyakulistSql.AppendLine("     , :CD_SKSIKINO ");
                                raitenkyakulistSql.AppendLine("     , :CD_KSNKINO ");
                                raitenkyakulistSql.AppendLine(") ");

                                command.CommandText = raitenkyakulistSql.ToString();

                                // パラメータ構築
                                command.Add(":CD_RTT", raitenTutiId);
                                command.Add(":CD_KAOTUTI", kaoTutiId);
                                command.Add(":CD_CSTMR", kokyakuId);
                                command.Add(":KN_SIMEI", kana);
                                command.Add(":KJ_SIMEI", knj);
                                command.Add(":KB_ZOKUGARA", zokugaraKb);
                                command.Add(":CD_SKSISYA", userId);
                                command.Add(":CD_KSNSYA", userId);
                                command.Add(":CD_SKSIKINO", programId);
                                command.Add(":CD_KSNKINO", programId);

                                this.ExecuteNonQuery(command);
                                // コミット
                                tx.Commit();
                            }
                        }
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
        }

        /// <summary>
        /// おもてなし_顧客基本を更新する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録Id</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        public int UpdateKokyakuKihon(decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string userId, string programId)
        {
            //更新結果
            int ret;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL215M ");
                    sql.AppendLine("   SET MJ_SKAOIMG = :MJ_SKAOIMG ");
                    sql.AppendLine("     , MJ_LKAOIMG = :MJ_LKAOIMG ");
                    sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine(" WHERE CD_KAOTOROKU = :CD_KAOTOROKU ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":MJ_SKAOIMG", kaoImageSPath);
                    command.Add(":MJ_LKAOIMG", kaoImageLPath);
                    command.Add(":CD_KAOTOROKU", kaoTourokuId);
                    command.Add(":CD_KSNSYA", userId);
                    command.Add(":CD_KSNKINO", programId);

                    ret = this.ExecuteNonQuery(command);
                }

            }
            catch (Exception)
            {
                throw;
            }
            return ret;
        }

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
        public void SaveRaitenKyakuList(decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kana, string knj, string zokugaraKb, string userId, string programId)
        {
            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("INSERT ");
                sql.AppendLine("  INTO TVWL227T ( ");
                sql.AppendLine("       CD_RTT ");
                sql.AppendLine("     , CD_KAOTUTI ");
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
                sql.AppendLine("       :CD_RTT ");
                sql.AppendLine("     , :CD_KAOTUTI ");
                sql.AppendLine("     , :CD_CSTMR ");
                sql.AppendLine("     , :KN_SIMEI ");
                sql.AppendLine("     , :KJ_SIMEI");
                sql.AppendLine("     , :KB_ZOKUGARA ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , :CD_SKSISYA ");
                sql.AppendLine("     , :CD_KSNSYA ");
                sql.AppendLine("     , :CD_SKSIKINO ");
                sql.AppendLine("     , :CD_KSNKINO ");
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RIT", raitenTutiId);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":KN_SIMEI", kana);
                command.Add(":KJ_SIMEI", knj);
                command.Add(":KB_ZOKUGARA", zokugaraKb);
                command.Add(":CD_SKSISYA", userId);
                command.Add(":CD_KSNSYA", userId);
                command.Add(":CD_SKSIKINO", programId);
                command.Add(":CD_KSNKINO", programId);

                this.ExecuteNonQuery(command);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}

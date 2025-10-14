using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20137_顔認証登録結果受信IFのデータアクセスクラス
    /// </summary>
    class IC9L20137Repository : BaseRepository, IIC9L20137Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20137Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <returns></returns>
        public int UpdateFaceNotificationHisInfo(string IdKaoTuuti)
        {
            int ret;
            //顔通知履歴
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL226T");
                sql.AppendLine("SET");
                sql.AppendLine("  KB_ZYOUTAI = :KB_ZYOUTAI");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);
                command.Add(":CD_KAOTUTI", IdKaoTuuti);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);

                return ret;
            }
        }

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdCustomer">顧客ID</param>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <returns></returns>
        public void UpdateFaceNotificationHisInfo(string IdKaoTouroku, string IdCustomer, string IdKaoTuuti, ref int ret)
        {
            //顔通知履歴
            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        //おもてなし_顧客基本
                        using (DbCommand command = this.Connection.CreateCommand())
                        {
                            command.Transaction = tx;

                            // SQL構築
                            StringBuilder sql1 = new StringBuilder();
                            sql1.AppendLine("UPDATE TVWL010T");
                            sql1.AppendLine("SET");
                            sql1.AppendLine("  CD_KAOTOROKU = :NO_KAOTUTI");
                            sql1.AppendLine("  , DT_KOSIN = SYSDATE ");
                            sql1.AppendLine("  , CD_KSNSYA = :CD_KSNSYA ");
                            sql1.AppendLine("  , CD_KSNKINO = :CD_KSNKINO ");
                            sql1.AppendLine("WHERE");
                            sql1.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                            sql1.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

                            command.CommandText = sql1.ToString();
                            
                            // パラメータ構築
                            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                            command.Add(":NO_KAOTUTI", IdKaoTouroku);
                            command.Add(":CD_CSTMR", IdCustomer);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

                            ret = this.ExecuteNonQuery(command);

                            if (ret == 0)
                            {
                                tx.Rollback();
                                ret = -10;
                            }
                            else
                            {
                                //顔通知履歴
                                // SQL構築
                                StringBuilder sql2 = new StringBuilder();
                                sql2.AppendLine("UPDATE TVWL226T");
                                sql2.AppendLine("SET");
                                sql2.AppendLine("  CD_KAOTOROKU = :CD_KAOTOROKU");
                                sql2.AppendLine("  , KB_ZYOUTAI = :KB_ZYOUTAI");
                                sql2.AppendLine("  , DT_KOSIN = SYSDATE ");
                                sql2.AppendLine("  , CD_KSNSYA = :CD_KSNSYA ");
                                sql2.AppendLine("  , CD_KSNKINO = :CD_KSNKINO ");
                                sql2.AppendLine("WHERE");
                                sql2.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                                sql2.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");

                                command.CommandText = sql2.ToString();

                                // パラメータ構築
                                command.Parameters.Clear();
                                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                                command.Add(":CD_KAOTOROKU", IdKaoTouroku);
                                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete);
                                command.Add(":CD_KAOTUTI", IdKaoTuuti);
                                command.Add(":CD_KSNSYA", this.UserId);
                                command.Add(":CD_KSNKINO", this.ProgramId);

                                ret = this.ExecuteNonQuery(command);
                            }
                        }

                        if (ret == 0)
                        {
                            tx.Rollback();
                            ret = -20;
                        }

                        if (ret > 0)
                        {
                            // コミット
                            tx.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw ex;
                    }
                    finally
                    {
                        this.Connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <returns></returns>
        public int UpdateKaotorokuCodeForIdKaoTuuti(string IdKaoTuuti, string IdKaoTouroku)
        {
            int ret;
            //顔通知履歴
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL226T");
                sql.AppendLine("SET");
                sql.AppendLine("  CD_KAOTOROKU = :CD_KAOTOROKU");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", IdKaoTuuti);
                command.Add(":CD_KAOTOROKU", IdKaoTouroku);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);

                return ret;
            }
        }

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdNonNotification">顔認証非通知ID</param>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <returns></returns>
        public int UpdateKaotorokuCodeForIdNonNotification(string IdNonNotification, string IdKaoTouroku)
        {
            int ret;
            //顔認証非通知設定
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL229T");
                sql.AppendLine("SET");
                sql.AppendLine("  CD_KAOTOROKU = :CD_KAOTOROKU");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_KAOHTT = :CD_KAOHTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOHTT", IdNonNotification);
                command.Add(":CD_KAOTOROKU", IdKaoTouroku);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);

                return ret;
            }
        }

        #endregion
    }
}

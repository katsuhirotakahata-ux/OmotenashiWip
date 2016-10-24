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
        public IC9L20137Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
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
                sql.AppendLine("  KB_ZYOUTAI = '1'/*1:連携前*/");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_KAOTUTI = :CD_KAOTUTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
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
        public int UpdateFaceNotificationHisInfo(string IdKaoTouroku, string IdCustomer, string IdKaoTuuti)
        {
            int ret = -100;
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
                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine("UPDATE TVWL215M");
                            sql.AppendLine("SET");
                            sql.AppendLine("  CD_KAOTOROKU = :NO_KAOTUTI");
                            sql.AppendLine("  , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine("WHERE");
                            sql.AppendLine("  CD_CSTMR = :CD_CSTMR");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Add(":NO_KAOTUTI", IdKaoTouroku);
                            command.Add(":CD_CSTMR", IdCustomer);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

                            ret = this.ExecuteNonQuery(command);

                        }
                        if (ret == 0)
                        {
                            tx.Rollback();
                            ret = -10;
                        }
                        else
                        {

                            //顔通知履歴
                            using (DbCommand command = this.Connection.CreateCommand())
                            {
                                command.Transaction = tx;

                                // SQL構築
                                StringBuilder sql = new StringBuilder();
                                sql.AppendLine("UPDATE TVWL226T");
                                sql.AppendLine("SET");
                                sql.AppendLine("  CD_KAOTOROKU = :CD_KAOTOROKU");
                                sql.AppendLine("  , KB_ZYOUTAI = '3'/*3:登録完了*/");
                                sql.AppendLine("  , DT_KOSIN = SYSDATE ");
                                sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA ");
                                sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO ");
                                sql.AppendLine("WHERE");
                                sql.AppendLine("  CD_KAOTUTI = :CD_KAOTUTI");

                                command.CommandText = sql.ToString();

                                // パラメータ構築
                                command.Add(":CD_KAOTOROKU", IdKaoTouroku);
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
                        
                        if(ret > 0)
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

            return ret;

        }
        #endregion
    }
}

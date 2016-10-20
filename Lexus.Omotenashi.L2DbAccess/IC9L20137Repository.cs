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

        #region 定数
        /// <summary>
        /// エラーコード：正常終了
        /// </summary>
        public static readonly string Succeed = "0";
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <param name="IdCustomer">顧客ID</param>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="ResultCode">終了コード</param>
        /// <returns></returns>
        public int UpdateFaceCheckInfo(string IdKaoTouroku, string IdCustomer, string IdKaoTuuti, string ResultCode)
        {
            int ret;
            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        //リクエストXMLの終了コードの値が 「0:正常終了」でない場合
                        if (ResultCode != Succeed)
                        {
                            //顔通知履歴
                            using (DbCommand command = this.Connection.CreateCommand())
                            {
                                command.Transaction = tx;

                                // SQL構築
                                StringBuilder sql = new StringBuilder();
                                sql.AppendLine("UPDATE TVWL213T");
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

                                if (ret == 0)
                                {
                                    tx.Rollback();
                                    return ret;
                                }
                            }
                        }
                        else
                        {
                            //リクエストXMLの終了コードの値が 「0:正常終了」の場合
                            //おもてなし_顧客基本
                            using (DbCommand command = this.Connection.CreateCommand())
                            {
                                command.Transaction = tx;

                                // SQL構築
                                StringBuilder sql = new StringBuilder();
                                sql.AppendLine("UPDATE TVWL215T");
                                sql.AppendLine("SET");
                                sql.AppendLine("  NO_KAOTUTI = :NO_KAOTUTI");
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

                                if (ret == 0)
                                {
                                    tx.Rollback();
                                    return ret;
                                }
                            }

                            //顔通知履歴
                            using (DbCommand command = this.Connection.CreateCommand())
                            {
                                command.Transaction = tx;

                                // SQL構築
                                StringBuilder sql = new StringBuilder();
                                sql.AppendLine("UPDATE TVWL213T");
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

                                if (ret == 0)
                                {
                                    tx.Rollback();
                                    return ret;
                                }
                            }
                        }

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
    }
}

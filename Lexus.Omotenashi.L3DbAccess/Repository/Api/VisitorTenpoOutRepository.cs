using System;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVisitorTenpoOutRepository _visitorTenpoOut = null;
        public IVisitorTenpoOutRepository visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = new VisitorTenpoOutRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class VisitorTenpoOutRepository : L3BaseRepository, IVisitorTenpoOutRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VisitorTenpoOutRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 退店登録

        #region 削除メソッド

//        /// <summary>
//        /// 退店登録する
//        /// </summary>
//        /// <param name="dto">アップデートデータ</param>
//        /// <param name="cstmrCd">顔通知ID</param>
//        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
//        /// <param name="txn">トランザクション</param>
//        /// <returns>更新件数</returns>
//        public int RegisterTaiten(VisitorStatusT_DTO dto, int[] cstmrCd)
//        {
//            DbCommand cmd = this.Connection.CreateCommand();
//            cmd.CommandText =
//                @"--退店登録(退店登録する)(AC9L30703)
//                UPDATE 
//                  TVWL301T
//                SET
//                  DD_TAITEN  = SYSDATE,
//                  DT_KOSIN   = SYSTIMESTAMP,
//                  CD_KSNSYA  = :CD_KSNSYA,
//                  CD_KSNKINO = :CD_KSNKINO
//                WHERE
//                      CD_KAISYA   = :CD_KAISYA
//                  AND CD_TENPO    = :CD_TENPO
//                  AND CD_RTT      = :CD_RTT
//                  AND CD_CSTMR IN (";

//            for (int i = 0; i < cstmrCd.Length; i++)
//            {
//                if (i != 0) cmd.CommandText += ", ";
//                cmd.CommandText += ":CD_CSTMR" + i;
//                cmd.Add(":CD_CSTMR" + i, cstmrCd[i]);
//            }
//            cmd.CommandText += ")";

//            // パラメータ設定
//            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
//            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
//            cmd.Add(":CD_KAISYA", dto.CdKaisya);
//            cmd.Add(":CD_TENPO", dto.CdTenpo);
//            cmd.Add(":CD_RTT", dto.CdRtt);

//            // コマンド実行
//            int count = this.ExecuteNonQuery(cmd);
//            return count;
        //        }

        #endregion

        /// <summary>
        /// 対象チップの区分取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public string GetChipKbn(VisitorStatusT_DTO dto, decimal chipNo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--対象チップの区分取得(退店登録)(AC9L30703)
                      SELECT  
                        KB_RCHIP
                      FROM 
                        TVWL310T L310T
                      WHERE 
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT
                        AND NO_RCHIP    = :NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_RTT", dto.CdRtt);
                cmd.Add(":NO_RCHIP", chipNo);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                    return string.Empty;

                var row = dt.Rows[0];
                return row["KB_RCHIP"].ToString();
            }
        }


        /// <summary>
        /// チップ退店
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public int SetTaiten(VisitorStatusT_DTO dto, string strchipKbn, decimal chipNo = 0M)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--来店者/店内情報テーブルの更新(退店登録)(AC9L30703)
                      UPDATE 
                        TVWL310T
                      SET
                        DD_TAITEN  = SYSTIMESTAMP,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT";

                if (strchipKbn.Equals(L3Constant.DB.KB_RCHIP.PARENT))
                {
                    cmd.CommandText += "   AND DD_TAITEN IS NULL";
                }
                else
                {
                    cmd.CommandText += "   AND NO_RCHIP    = :NO_RCHIP";
                }
                // パラメータ設定
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_RTT", dto.CdRtt);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                if (strchipKbn.Equals(L3Constant.DB.KB_RCHIP.CHILD))
                {
                    cmd.Add(":NO_RCHIP", chipNo);
                }

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }


        /// <summary>
        /// 退店登録した来客通知IDに紐付く顧客全ての呈茶指示情報をクリアする
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="strchipKbn"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int ClearTeicya(VisitorStatusT_DTO dto, string strchipKbn, decimal cstmrCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--来店者/同伴者ステータステーブルの更新(退店登録)(AC9L30703)
                      UPDATE 
                        TVWL301T
                      SET
                        KB_THUYO   = :KB_THUYO,
                        DT_TJISSEKI= NULL,
                        CD_DRINK   = NULL,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO";

                if (strchipKbn.Equals(L3Constant.DB.KB_RCHIP.PARENT))
                {
                    cmd.CommandText += @"
                  AND CD_CSTMR IN (
                    SELECT 
                      CD_CSTMR 
                    FROM 
                      TVWL227T 
                    WHERE 
                      CD_RTT = :CD_RTT)";
                    // パラメータ設定
                    cmd.Add(":CD_RTT", dto.CdRtt);
                }
                else
                {
                    cmd.CommandText += "   AND CD_CSTMR    = :CD_CSTMR";
                    // パラメータ設定
                    cmd.Add(":CD_CSTMR", cstmrCd);
                }



                // パラメータ設定
                cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion

        #region 退店取消

        #region 削除メソッド
//        /// <summary>
//        /// 退店取消する
//        /// </summary>
//        /// <param name="dto">アップデートデータ</param>
//        /// <param name="cstmrCd">顔通知ID</param>
//        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
//        /// <param name="txn">トランザクション</param>
//        /// <returns>更新件数</returns>
//        public int CancelTaiten(VisitorStatusT_DTO dto, int[] cstmrCd)
//        {
//            DbCommand cmd = this.Connection.CreateCommand();
//            cmd.CommandText =
//                @"--退店登録(退店取消する)(AC9L30703)
//                UPDATE 
//                  TVWL301T
//                SET
//                  DD_TAITEN  = NULL,
//                  DT_KOSIN   = SYSTIMESTAMP,
//                  CD_KSNSYA  = :CD_KSNSYA,
//                  CD_KSNKINO = :CD_KSNKINO
//                WHERE
//                      CD_KAISYA   = :CD_KAISYA
//                  AND CD_TENPO    = :CD_TENPO
//                  AND CD_RTT      = :CD_RTT
//                  AND CD_CSTMR IN (";

//            for (int i = 0; i < cstmrCd.Length; i++)
//            {
//                if (i != 0) cmd.CommandText += ", ";
//                cmd.CommandText += ":CD_CSTMR" + i;
//                cmd.Add(":CD_CSTMR" + i, cstmrCd[i]);
//            }
//            cmd.CommandText += ")";

//            // パラメータ設定
//            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
//            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
//            cmd.Add(":CD_KAISYA", dto.CdKaisya);
//            cmd.Add(":CD_TENPO", dto.CdTenpo);
//            cmd.Add(":CD_RTT", dto.CdRtt);

//            // コマンド実行
//            int count = this.ExecuteNonQuery(cmd);
//            return count;
        //        }
        #endregion

        /// <summary>
        /// 退店取消対象の顧客ID取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public decimal GetTargetCustomer(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--退店取消対象の顧客ID取得(退店取消)(AC9L30703)
                      SELECT  
                        CD_CSTMR
                      FROM 
                        TVWL310T L310T
                      WHERE 
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT
                        AND NO_RCHIP    = :NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":NO_RCHIP", chipNo);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                    return 0;

                var row = dt.Rows[0];
                return decimal.Parse(row["CD_CSTMR"].ToString());
            }
        }

        /// <summary>
        /// 来店者/店内情報テーブルの更新
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--来店者/店内情報テーブルの更新(退店取消)(AC9L30703)
                      UPDATE 
                        TVWL310T
                      SET
                        DD_TAITEN  = NULL,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT
                        AND NO_RCHIP    = :NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_RTT", dto.CdRtt);
                cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);


                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }


        /// <summary>
        /// 呈茶履歴より対象顧客の呈茶履歴を取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public int GetTargetCustomerTeicyaRireki(VisitorStatusT_DTO dto, decimal cstmrCd, ref DateTime dtteicya, ref string cdDrink)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--呈茶履歴より対象顧客の呈茶履歴を取得(退店取消)(AC9L30703)
                      SELECT  
                        DT_TEICYA,
                        CD_DRINK
                      FROM 
                        TVWL303T
                      WHERE 
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_CSTMR    = :CD_CSTMR
                        AND DT_TEICYA  >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND DT_TEICYA   < TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                      ORDER BY 
                        DT_TEICYA DESC";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_CSTMR", cstmrCd);
                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    dtteicya = DateTime.Parse(row["DT_TEICYA"].ToString());
                    cdDrink = row["CD_DRINK"].ToString();
                }
                return dt.Rows.Count;
            }
        }


       
        /// <summary>
        /// 来店者/同伴者ステータステーブルの更新
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="dtteicya"></param>
        /// <param name="cdDrink"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int ClearTeicya(VisitorStatusT_DTO dto, decimal cstmrCd, DateTime dtteicya, string cdDrink, int count)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--来店者/同伴者ステータステーブルの更新(退店取消)(AC9L30703)
                      UPDATE 
                        TVWL301T
                      SET
                        KB_THUYO   = :KB_THUYO,
                        DT_TJISSEKI= :DT_TJISSEKI,
                        CD_DRINK   = :CD_DRINK,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_CSTMR    = :CD_CSTMR";

                // パラメータ設定
                cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo.PadRight(3, ' '));
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                //該当呈茶履歴レコードが存在しない場合
                if (count == 0)
                {
                    cmd.Add(":CD_DRINK", DBNull.Value);
                    cmd.Add(":DT_TJISSEKI", DBNull.Value);
                }
                else
                {
                    cmd.Add(":CD_DRINK", cdDrink);
                    cmd.Add(":DT_TJISSEKI", dtteicya);
                }

                // コマンド実行
                return this.ExecuteNonQuery(cmd);
            }
        }



        #endregion
    }
}

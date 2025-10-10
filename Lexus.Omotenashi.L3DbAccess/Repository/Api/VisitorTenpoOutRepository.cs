using System;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;

namespace Lexus.Omotenashi.L3DbAccess.Repository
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
                            CD_HANBAITEN = :CD_HANBAITEN
                        AND CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT
                        AND NO_RCHIP    = :NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        /// ゲートカメラ検知日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public DateTime? GetKentiDate(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (DataTable dt = new DataTable())
            {
                cmd.CommandText =
                    @"--来店日時取得(退店登録API AC9L30703)
                      SELECT DT_KENTI
                        FROM TVWL240V
                       WHERE CD_HANBAITEN = :CD_HANBAITEN
                         AND CD_KAISYA = :CD_KAISYA
                         AND CD_TENPO  = :CD_TENPO
                         AND CD_RTT    = :CD_RTT";
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", rttId);

                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                    return null;
                else
                {
                    var row = dt.Rows[0];
                    if (row["DT_KENTI"] == DBNull.Value)
                    {
                        return null;
                    }
                    else {
                        return (DateTime)row["DT_KENTI"];
                    }
                }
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
                        CD_TABLENO = NULL,
                        DD_TAITEN  = SYSTIMESTAMP,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_HANBAITEN = :CD_HANBAITEN
                        AND CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT";

                if (strchipKbn.Equals(L3Constant.DB.KB_RCHIP.PARENT))
                {
                    //cmd.CommandText += "   AND DD_TAITEN IS NULL";
                    //cmd.CommandText += "   AND DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')";
                    //cmd.CommandText += "   AND DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')";

                }
                else
                {
                    cmd.CommandText += "   AND NO_RCHIP    = :NO_RCHIP";
                }
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        #endregion

        #region 退店取消
        /// <summary>
        /// 来店者/店内情報テーブルの更新 [AF対応]
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="tTableNo">テーブルNo<param>
        /// <returns></returns>
        public int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo, string tAreaCd, string tTableNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--来店者/店内情報テーブルの更新(退店取消)(AC9L30703)
                      UPDATE 
                        TVWL310T
                      SET
                        DD_TAITEN  = NULL,
                        CD_TAREA   = :CD_TAREA,
                        CD_TABLENO = :CD_TABLENO,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_HANBAITEN = :CD_HANBAITEN
                        AND CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT
                        AND NO_RCHIP    = :NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                if (string.IsNullOrEmpty(tTableNo)) {
                    cmd.Add(":CD_TABLENO", DBNull.Value);
                } else {
                    cmd.Add(":CD_TABLENO", tTableNo);
                }
                cmd.Add(":CD_TAREA", tAreaCd);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_RTT", dto.CdRtt);
                cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // コマンド実行
                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

// 使用しなくなったメソッド
//        /// <summary>
//        /// 来店者/店内情報テーブルの更新 [AF対応変更前 ]
//        /// </summary>
//        /// <param name="dto">アップデートデータ</param>
//        /// <param name="chipNo">チップNo</param>
//        /// <returns></returns>
//        public int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo)
//        {
//            using (DbCommand cmd = this.Connection.CreateCommand())
//            {
//                cmd.CommandText =
//                    @"--来店者/店内情報テーブルの更新(退店取消)(AC9L30703)
//                      UPDATE 
//                        TVWL310T
//                      SET
//                        DD_TAITEN  = NULL,
//                        DT_KOSIN   = SYSTIMESTAMP,
//                        CD_KSNSYA  = :CD_KSNSYA,
//                        CD_KSNKINO = :CD_KSNKINO
//                      WHERE
//                            CD_KAISYA   = :CD_KAISYA
//                        AND CD_TENPO    = :CD_TENPO
//                        AND CD_RTT      = :CD_RTT
//                        AND NO_RCHIP    = :NO_RCHIP";
//
//                // パラメータ設定
//                cmd.Add(":CD_KAISYA", dto.CdKaisya);
//                cmd.Add(":CD_TENPO", dto.CdTenpo);
//                cmd.Add(":CD_RTT", dto.CdRtt);
//                cmd.Add(":NO_RCHIP", chipNo);
//                cmd.Add(":CD_KSNSYA", UserId);
//                cmd.Add(":CD_KSNKINO", ProgramId);
//
//
//                // コマンド実行
//                int count = this.ExecuteNonQuery(cmd);
//                return count;
//            }
//        }
//        
        
        #endregion
    }
}

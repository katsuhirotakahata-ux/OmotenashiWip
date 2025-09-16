using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Repository : L3BaseRepository, ISC9L30333Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// フロアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public FloorM_DTO GetFloorMaster(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- フロアマスタ取得
                      SELECT
                          L316M.KB_TFLOOR
                        , L316M.MJ_TFLOORP
                        , L316M.MJ_TFLOORA
                        , L316M.KB_MGRTFLR
                        --, L316M.CD_MVTFAREA
                        , L316M.FL_TAITEN
                        , L316M.NO_DISPORDR
                      FROM
                        TVWL316M L316M
                      WHERE
                            L316M.CD_HANBAITEN = :hanbaiten
                        AND L316M.CD_KAISYA = :kaisya
                        AND L316M.CD_TENPO  = :tenpo
                        AND L316M.CD_TFLOOR = :floor";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new FloorM_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333Companion_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- 同伴者ステータス取得(SC9L30333-GetCompanionList)
                          SELECT L241V.CD_RTT
                               , L241V.CD_CSTMR
                               , L241V.MJ_SKAOIMG
                            FROM TVWL241V L241V
                           WHERE L241V.CD_HANBAITEN = :hanbaiten
                             AND L241V.CD_KAISYA = :kaisya
                             AND L241V.CD_TENPO  = :tenpo
                             AND L241V.CD_RTT    = :rtt";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rtt", rttId);
                Fill(dt, cmd);

                var result = new List<SC9L30333Companion_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="includeOut">退店済みも結果に含めるかのフラグ</param>
        /// <returns></returns>
        public SC9L30333_DTO GetAreaCode(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                          L310T.CD_TAREA
                        , L310T.CD_TABLENO
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_HANBAITEN = :hanbaiten
                        AND L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.NO_RCHIP  = :chipNo
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDel";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, cmd);
                var dto = new SC9L30333_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 移動履歴を登録
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="chipNo">チップNO</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <exception cref="ApplicationException"></exception>
        public void CreateMoveHistory(string cdKaisya, string cdTenpo, decimal cdRtt, string cdTarea, string cdTableNo, string cdTfloor, string chipNo, string kbTfloor)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL321T ( ");
                sql.AppendLine("   CD_HANBAITEN");
                sql.AppendLine("   , CD_LOG ");
                sql.AppendLine("   , CD_KAISYA ");
                sql.AppendLine("   , CD_TENPO ");
                sql.AppendLine("   , CD_RTT ");
                sql.AppendLine("   , KB_TFLOOR ");
                sql.AppendLine("   , CD_TFLOOR ");
                sql.AppendLine("   , CD_TAREA ");
                sql.AppendLine("   , CD_TABLENO ");
                sql.AppendLine("   , DT_MOVE ");
                sql.AppendLine("   , KB_RCHIP ");
                sql.AppendLine("   , DT_SAKUSEI ");
                sql.AppendLine("   , DT_KOSIN ");
                sql.AppendLine("   , CD_SKSISYA ");
                sql.AppendLine("   , CD_KSNSYA ");
                sql.AppendLine("   , CD_SKSIKINO ");
                sql.AppendLine("   , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" VALUES ( ");
                sql.AppendLine("   :CD_HANBAITEN");
                sql.AppendLine("   , TVWL321S.NEXTVAL ");
                sql.AppendLine("   , :CD_KAISYA ");
                sql.AppendLine("   , :CD_TENPO ");
                sql.AppendLine("   , :CD_RTT ");
                sql.AppendLine("   , :KB_TFLOOR ");
                sql.AppendLine("   , :CD_TFLOOR ");
                sql.AppendLine("   , :CD_TAREA ");
                sql.AppendLine("   , :CD_TABLENO ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , :KB_RCHIP ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , :CD_SKSISYA ");
                sql.AppendLine("   , :CD_KSNSYA ");
                sql.AppendLine("   , :CD_SKSIKINO ");
                sql.AppendLine("   , :CD_KSNKINO ");
                sql.AppendLine(" ) ");

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_RTT", cdRtt);
                command.Add(":CD_TAREA", cdTarea);
                command.Add(":CD_TABLENO", cdTableNo);
                command.Add(":CD_TFLOOR", cdTfloor);
                command.Add(":KB_TFLOOR", kbTfloor);

                if (chipNo == L3Constant.DB.KB_RCHIP.PARENT)
                {
                    command.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                }
                else
                {
                    command.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
                }
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                command.CommandText = sql.ToString();

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        /// 移動回数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfoor">フロアコード</param>
        /// <param name="cdTarea">エリアコード</param>
        /// <returns>使用回数</returns>
        public List<CountList_DTO> GetSeatCount(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfoor, List<string> cdTarea)
        {

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    CD_TAREA");
                sql.AppendLine("    , CD_TABLENO");
                sql.AppendLine("    , COUNT");
                sql.AppendLine(" FROM ");
                sql.AppendLine("    (");
                sql.AppendLine("        SELECT ");
                sql.AppendLine("            T321.CD_TAREA ");
                sql.AppendLine("            , T321.CD_TABLENO ");
                sql.AppendLine("            , COUNT(T321.CD_LOG) AS COUNT ");
                sql.AppendLine("        FROM ");
                sql.AppendLine("            TVWL321T T321 ");
                sql.AppendLine("            INNER JOIN TVWL302M M302 ");
                sql.AppendLine("                ON T321.CD_HANBAITEN = M302.CD_HANBAITEN ");
                sql.AppendLine("                AND T321.CD_KAISYA = M302.CD_KAISYA ");
                sql.AppendLine("                AND T321.CD_TENPO = M302.CD_TENPO ");
                sql.AppendLine("                AND T321.CD_TAREA = M302.CD_TAREA ");
                sql.AppendLine("                AND T321.CD_TABLENO = M302.CD_TABLENO ");
                sql.AppendLine("            INNER JOIN TVWL301M M301 ");
                sql.AppendLine("                ON M302.CD_HANBAITEN = M301.CD_HANBAITEN ");
                sql.AppendLine("                AND M302.CD_KAISYA = M301.CD_KAISYA ");
                sql.AppendLine("                AND M302.CD_TENPO = M301.CD_TENPO ");
                sql.AppendLine("                AND M302.CD_TAREA = M301.CD_TAREA ");
                sql.AppendLine("            WHERE ");
                sql.AppendLine("                T321.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("                AND T321.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("                AND T321.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("                AND T321.KB_TFLOOR = :KB_TFLOOR  ");
                sql.AppendLine("                AND T321.CD_TFLOOR = :CD_TFLOOR ");
                sql.AppendLine("                AND T321.CD_TAREA IN (" + string.Join(",", cdTarea) + ")");
                sql.AppendLine("                AND TRUNC(T321.DT_MOVE) = TRUNC(SYSDATE) ");
                sql.AppendLine("            GROUP BY ");
                sql.AppendLine("                T321.CD_TAREA ");
                sql.AppendLine("                , T321.CD_TABLENO   "); 
                sql.AppendLine("            UNION  ");
                sql.AppendLine("         SELECT  ");
                sql.AppendLine("            T321.CD_TAREA  ");
                sql.AppendLine("            , T321.CD_TABLENO  ");
                sql.AppendLine("            , COUNT(T321.CD_LOG) AS COUNT ");
                sql.AppendLine("         FROM  ");
                sql.AppendLine("            TVWL321T T321 ");
                sql.AppendLine("            INNER JOIN TVWL301M M301 ");
                sql.AppendLine("                ON M301.CD_HANBAITEN = T321.CD_HANBAITEN ");
                sql.AppendLine("                AND M301.CD_KAISYA = T321.CD_KAISYA ");
                sql.AppendLine("                AND M301.CD_TENPO = T321.CD_TENPO ");
                sql.AppendLine("                AND M301.CD_TAREA = T321.CD_TAREA ");
                sql.AppendLine("        WHERE ");
                sql.AppendLine("            T321.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("            AND T321.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND T321.CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("            AND T321.KB_TFLOOR = :KB_TFLOOR ");
                sql.AppendLine("            AND T321.CD_TFLOOR = :CD_TFLOOR ");
                sql.AppendLine("            AND T321.CD_TAREA IN (" + string.Join(",", cdTarea) + ")");
                sql.AppendLine("            AND T321.CD_TABLENO IS NULL ");
                sql.AppendLine("            AND TRUNC(T321.DT_MOVE) = TRUNC(SYSDATE)  ");
                sql.AppendLine("        GROUP BY ");
                sql.AppendLine("             T321.CD_TAREA "); 
                sql.AppendLine("            , T321.CD_TABLENO ");
                sql.AppendLine("    )");
                sql.AppendLine(" ORDER BY");
                sql.AppendLine("    CD_TAREA");
                sql.AppendLine("    , CD_TABLENO");


                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":KB_TFLOOR", kbTfloor);
                cmd.Add(":CD_TFLOOR", cdTfoor);

                cmd.CommandText = sql.ToString();

                Fill(dt, cmd);

                var list = new List<CountList_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<CountList_DTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns>座席使用情報</returns>
        public List<SC9L30333SeatList_DTO> GetSeatList(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfloor, string cdTarea, string cdTableNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("  T321.DT_MOVE ");            // 移動時間
                sql.AppendLine("  , T321.KB_RCHIP ");         // チップ区分
                sql.AppendLine("  , T225.KJ_OKYAKUM ");       // お客さま名漢字
                sql.AppendLine("  , T225.KJ_TANSCMEI ");      // 担当SC名
                sql.AppendLine("  , T225.MJ_SYASYU ");　　　　// 車名
                sql.AppendLine("  , T225.KJ_RIKUSIM  ");      // 登録NO陸士名称
                sql.AppendLine("  , T225.KB_NOSYASYU ");      // 登録NO車種区分
                sql.AppendLine("  , T225.CD_NOGYOTAI ");      // 登録NO業態コード(表示)
                sql.AppendLine("  , T225.NO_NOSEIRI ");       // 登録NO整理番号
                sql.AppendLine("  , T225.MJ_RTMOKUTEKI ");    // 来店通知来店目的名称
                sql.AppendLine("  , T225.CD_UKEST ");         // 受付ステータス
                sql.AppendLine(" FROM ");
                sql.AppendLine("  TVWL321T T321 ");
                sql.AppendLine("  INNER JOIN TVWL225T T225 ");
                sql.AppendLine("   ON T321.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("   AND T321.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("   AND T321.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("   AND T321.CD_RTT = T225.CD_RTT ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  T321.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND T321.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("  AND T321.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  AND T321.KB_TFLOOR = :KB_TFLOOR ");
                sql.AppendLine("  AND T321.CD_TFLOOR = :CD_TFLOOR ");
                sql.AppendLine("  AND T321.CD_TAREA = :CD_TAREA ");

                // テーブル管理をしているエリアの場合
                if (cdTableNo != null)
                {
                    sql.AppendLine(" AND T321.CD_TABLENO = :CD_TABLENO ");
                }
                sql.AppendLine("  AND TRUNC(T321.DT_MOVE) = TRUNC(SYSDATE) ");
                sql.AppendLine(" ORDER BY ");
                sql.AppendLine("  T321.DT_MOVE DESC, T321.CD_LOG DESC ");

                // パラメータ構築
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":KB_TFLOOR", kbTfloor);
                cmd.Add(":CD_TFLOOR", cdTfloor);
                cmd.Add(":CD_TAREA", cdTarea);

                // テーブル管理をしているエリアの場合
                if (cdTableNo != null)
                {
                    cmd.Add(":CD_TABLENO", cdTableNo);
                }

                cmd.CommandText = sql.ToString();

                Fill(dt, cmd);

                var list = new List<SC9L30333SeatList_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30333SeatList_DTO>(list, dt);

                return list;
            }
        }
    }
}

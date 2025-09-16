using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09814_フロアレイアウト設定マスメンデータアクセス
    /// </summary>
    class SC9L09814Repository : BaseRepository, ISC9L09814Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09814Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<TabM_DTO> GetTabMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT L315M.CD_VTAB
                           , L315M.MJ_VTAB
                           , L315M.NO_DISPORDR
                           , L315M.MJ_VTABURL
                       FROM TVWL315M L315M
                      WHERE L315M.CD_HANBAITEN = :hanbaiten
                        AND L315M.CD_KAISYA = :kaisya
                        AND L315M.CD_TENPO  = :tenpo
                        AND L315M.MJ_VTABURL LIKE '%SC9L30333%'
                   ORDER BY L315M.NO_DISPORDR";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                Fill(dt, cmd);

                var result = new List<TabM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }
        
        /// <summary>
        /// エリアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public IEnumerable<TenpoAreaM_DTO> GetAreaMaster(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                        L301M.CD_TAREA,
                        L301M.MJ_TANAME,
                        L301M.KB_DISPCAPA
                      FROM
                        TVWL301M L301M
                      WHERE
                            L301M.CD_HANBAITEN = :hanbaiten
                        AND L301M.CD_KAISYA = :kaisya
                        AND L301M.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor
                        AND L301M.KB_TAREA = '01'   -- 店内エリアのみ
                        AND NOT EXISTS(    -- 同一フロアの他タブで割り当てられていないもの
                            SELECT 1
                            FROM TVWL312M L312M
                            WHERE
                                L312M.CD_HANBAITEN  = :hanbaiten
                            AND L312M.CD_KAISYA  = :kaisya
                            AND L312M.CD_TENPO   = :tenpo
                            AND L312M.CD_TFLOOR  = :floor
                            AND L312M.CD_VLAYOUT <> :layout
                            AND L301M.CD_HANBAITEN = L312M.CD_HANBAITEN
                            AND L301M.CD_KAISYA = L312M.CD_KAISYA
                            AND L301M.CD_TENPO  = L312M.CD_TENPO
                            AND L301M.CD_TFLOOR = L312M.CD_TFLOOR
                            AND L301M.CD_TAREA  = L312M.CD_TAREA
                        )
                      ORDER BY
                            L301M.NU_DISPORDR";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);

                Fill(dt, cmd);

                var result = new List<TenpoAreaM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        
        }

        /// <summary>
        /// フロアマスタの退店フラグ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public bool GetFloorTaiten(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT L316M.FL_TAITEN
                       FROM TVWL316M L316M
                      WHERE L316M.CD_HANBAITEN = :hanbaiten
                        AND L316M.CD_KAISYA = :kaisya
                        AND L316M.CD_TENPO  = :tenpo
                        AND L316M.CD_TFLOOR = :floor
                        AND L316M.FL_TAITEN = '1'";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = false;

                // データあり = 退店ありフロアなのでtrueを返す
                if (dt.Rows.Count > 0)
                {
                    result = true;
                }

                return result;
            }
        }

        /// <summary>
        /// エリアテーブルマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public IEnumerable<TenpoAreaTableM_DTO> GetAreaTableMaster(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアテーブルマスタ取得
                      SELECT
                        L302M.CD_TAREA,
                        L302M.CD_TABLENO,
                        L302M.MJ_TABLENO,
                        L302M.NO_PEOPLE,
                        L302M.NO_LDISPORDR
                      FROM
                        TVWL302M L302M
                      INNER JOIN TVWL301M L301M
                        ON L302M.CD_HANBAITEN = L301M.CD_HANBAITEN
                       AND L302M.CD_KAISYA = L301M.CD_KAISYA
                       AND L302M.CD_TENPO  = L301M.CD_TENPO
                       AND L302M.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L302M.CD_HANBAITEN = :hanbaiten
                        AND L302M.CD_KAISYA = :kaisya
                        AND L302M.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor
                      ORDER BY 
                        L302M.CD_TAREA,
                        L302M.NO_LDISPORDR";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new List<TenpoAreaTableM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// エリアテーブルマスタの最終更新日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public string GetAreaTableMasterKosin(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアテーブルマスタ取得
                      SELECT
                        MAX(TO_CHAR(L302M.DT_KOSIN, 'YYYY/MM/DD HH24:MI:SS.FF3')) AS DT_KOSIN
                      FROM
                        TVWL302M L302M
                      INNER JOIN TVWL301M L301M
                        ON L302M.CD_HANBAITEN = L301M.CD_HANBAITEN
                       AND L302M.CD_KAISYA = L301M.CD_KAISYA
                       AND L302M.CD_TENPO  = L301M.CD_TENPO
                       AND L302M.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L302M.CD_HANBAITEN = :hanbaiten
                        AND L302M.CD_KAISYA = :kaisya
                        AND L302M.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor
                      GROUP BY 
                        L302M.CD_KAISYA,
                        L302M.CD_TENPO";

                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = "";

                if (dt.Rows.Count > 0) {
                    result = dt.Rows[0]["DT_KOSIN"].ToString();
                }

                return result;
            }
        }

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public IEnumerable<FloorLayoutM_DTO> GetLayoutMaster(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT
                        L312M.CD_TFLOOR,
                        L312M.CD_VLAYOUT,
                        L312M.NO_DISPAREA,
                        L312M.CD_TAREA
                      FROM
                        TVWL312M L312M
                      WHERE
                            L312M.CD_HANBAITEN  = :hanbaiten
                        AND L312M.CD_KAISYA  = :kaisya
                        AND L312M.CD_TENPO   = :tenpo
                        AND L312M.CD_TFLOOR  = :floor
                        AND L312M.CD_VLAYOUT = :layout
                      ORDER BY
                            L312M.NO_DISPAREA";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);
                Fill(dt, cmd);

                var result = new List<FloorLayoutM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// レイアウトマスタの最終更新日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public string GetLayoutMasterKosin(string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- レイアウトマスタ取得
                      SELECT
                        MAX(TO_CHAR(L312M.DT_KOSIN, 'YYYY/MM/DD HH24:MI:SS.FF3')) AS DT_KOSIN
                      FROM
                        TVWL312M L312M
                      WHERE
                            L312M.CD_HANBAITEN  = :hanbaiten
                        AND L312M.CD_KAISYA  = :kaisya
                        AND L312M.CD_TENPO   = :tenpo
                        AND L312M.CD_TFLOOR  = :floor
                        AND L312M.CD_VLAYOUT = :layout
                      GROUP BY 
                        L312M.CD_KAISYA,
                        L312M.CD_TENPO,
                        L312M.CD_TFLOOR,
                        L312M.CD_VLAYOUT";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);

                Fill(dt, cmd);

                var result = "";

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["DT_KOSIN"].ToString();
                }

                return result;
            }
        }

        /// <summary>
        /// エリアテーブルマスタの新規追加
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="dto">エリアテーブルdto</param>
        public int InsertAreaTableMaster(DbTransaction tran, TenpoAreaTableM_DTO dto)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.Transaction = tran;

                cmd.CommandText =
                    @"-- エリアテーブルマスタ追加
                    INSERT INTO TVWL302M( 
                        CD_HANBAITEN,
                        CD_KAISYA,
                        CD_TENPO,
                        CD_TAREA,
                        CD_TABLENO,
                        MJ_TABLENO,
                        NO_PEOPLE,
                        NO_LDISPORDR,
                        NU_BEACOMI,
                        DT_SAKUSEI,
                        DT_KOSIN,
                        CD_SKSISYA,
                        CD_KSNSYA,
                        CD_SKSIKINO,
                        CD_KSNKINO
                    ) 
                    VALUES( 
                        :CD_HANBAITEN,
                        :CD_KAISYA,
                        :CD_TENPO,
                        :CD_TAREA,
                        :CD_TABLENO,
                        :MJ_TABLENO,
                        :NO_PEOPLE,
                        :NO_LDISPORDR,
                        NULL,
                        SYSTIMESTAMP,
                        SYSTIMESTAMP,
                        :CD_SKSISYA,
                        :CD_KSNSYA,
                        :CD_SKSIKINO,
                        :CD_KSNKINO

                    )";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_TAREA", dto.CdTarea);
                cmd.Add(":CD_TABLENO", dto.NoTable);
                cmd.Add(":MJ_TABLENO", (dto.TableDispName != null ? dto.TableDispName : ""));
                cmd.Add(":NO_PEOPLE", dto.NoPeople);
                cmd.Add(":NO_LDISPORDR", dto.DispOrder);
                cmd.Add(":CD_SKSISYA", this.UserId);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_SKSIKINO", this.ProgramId);
                cmd.Add(":CD_KSNKINO", this.ProgramId);

                var result = ExecuteNonQuery(cmd);

                return result;
            }
        }

        /// <summary>
        /// エリアテーブルマスタ削除
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public int DeleteAreaTableMaster(DbTransaction tran, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.Transaction = tran;

                cmd.CommandText =
                    @"-- エリアテーブルマスタ削除
                    DELETE FROM TVWL302M L302M
                    WHERE
                        EXISTS(
                            SELECT
                                1
                            FROM
                                TVWL312M L312M
                            WHERE
                                L312M.CD_HANBAITEN  = :hanbaiten
                            AND L312M.CD_KAISYA  = :kaisya
                            AND L312M.CD_TENPO   = :tenpo
                            AND L312M.CD_TFLOOR  = :floor
                            AND L312M.CD_VLAYOUT = :layout
                            AND L302M.CD_HANBAITEN = L312M.CD_HANBAITEN
                            AND L302M.CD_KAISYA = L312M.CD_KAISYA
                            AND L302M.CD_TENPO  = L312M.CD_TENPO
                            AND L302M.CD_TAREA  = L312M.CD_TAREA
                        )";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);

                var count = ExecuteNonQuery(cmd);

                return count;
            }
        }

        /// <summary>
        /// レイアウトマスタの新規追加
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="dto">レイアウトマスタ</param>
        public int InsertLayoutMaster(DbTransaction tran, FloorLayoutM_DTO dto)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.Transaction = tran;

                cmd.CommandText =
                    @"-- フロアレイアウトマスタ追加
                    INSERT INTO TVWL312M( 
                        CD_HANBAITEN,
                        CD_KAISYA,
                        CD_TENPO,
                        CD_TFLOOR,
                        CD_VLAYOUT,
                        NO_DISPAREA,
                        CD_TAREA,
                        DT_SAKUSEI,
                        DT_KOSIN,
                        CD_SKSISYA,
                        CD_KSNSYA,
                        CD_SKSIKINO,
                        CD_KSNKINO
                    ) 
                    VALUES(  
                        :CD_HANBAITEN,
                        :CD_KAISYA,
                        :CD_TENPO,
                        :CD_TFLOOR,
                        :CD_VLAYOUT,
                        :NO_DISPAREA,
                        :CD_TAREA,
                        SYSTIMESTAMP,
                        SYSTIMESTAMP,
                        :CD_SKSISYA,
                        :CD_KSNSYA,
                        :CD_SKSIKINO,
                        :CD_KSNKINO
                    )";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":CD_TFLOOR", dto.CdFloor);
                cmd.Add(":CD_VLAYOUT", dto.CdLayout);
                cmd.Add(":NO_DISPAREA", dto.CdClass);
                cmd.Add(":CD_TAREA", dto.CdTarea);
                cmd.Add(":CD_SKSISYA", this.UserId);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_SKSIKINO", this.ProgramId);
                cmd.Add(":CD_KSNKINO", this.ProgramId);

                var result = ExecuteNonQuery(cmd);

                return result;
            }
        }

        /// <summary>
        /// レイアウトマスタ削除
        /// </summary>
        /// <param name="tran">トランザクション</param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public int DeleteLayoutMaster(DbTransaction tran, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.Transaction = tran;

                cmd.CommandText =
                    @"-- エリアテーブルマスタ削除
                    DELETE FROM TVWL312M L312M
                    WHERE
                        L312M.CD_HANBAITEN  = :hanbaiten
                    AND L312M.CD_KAISYA  = :kaisya
                    AND L312M.CD_TENPO   = :tenpo
                    AND L312M.CD_TFLOOR  = :floor
                    AND L312M.CD_VLAYOUT = :layout";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);

                var result = ExecuteNonQuery(cmd);

                return result;
            }
        }

        #endregion

        #region 非公開関数

        #endregion

    }
}

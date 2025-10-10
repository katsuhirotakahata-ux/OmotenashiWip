using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using static Lexus.Omotenashi.Common.Constant.L3Constant.DB;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SC9L09915Repository : BaseRepository, ISC9L09915Repository
    {
        #region コンストラクタ
        public SC9L09915Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        //詳細並び順定数
        private const string TEICYA = "呈茶";
        private const string SYARYO = "車両進捗";
        private const string MEMO = "メモ";
        private const string GOYOMEI = "ご用命";
        private const string ECARE = "eケア";
        #endregion

        /// <summary>
        /// 工程情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        /// 
        public List<SC9L09915_GetProcessList_DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT
                    TRIM(PROCM.CD_PROCESS) AS CD_PROCESS
                    , PROCM.MJ_PROCESS
                    , PROCM.NO_DISPODR
                    , PROCM.KB_NOTICE
                    , PROC.FL_SELECT
                    , PROC.FL_NOTI
                    , PROC.FL_OWNASGONLY
                    , FL_SERVICE
                    , FL_REFERENCE
                    , NO_REFERENCE
                    , NO_SENDOFF
                FROM
                    TVWL019M PROCM 
                    LEFT JOIN TVWL045T PROC
                        ON PROC.CD_HANBAITEN = PROCM.CD_HANBAITEN
                        AND PROC.CD_KAISYA    = PROCM.CD_KAISYA 
                        AND PROC.CD_TENPO = PROCM.CD_TENPO 
                        AND PROC.CD_PROCESS = PROCM.CD_PROCESS 
                        AND PROC.CD_SYAIN = :CD_SYAIN 
                WHERE 
                    PROCM.CD_HANBAITEN = :CD_HANBAITEN 
                    AND PROCM.CD_KAISYA = :CD_KAISYA 
                    AND PROCM.CD_TENPO = :CD_TENPO 
                ORDER BY
                    PROCM.NO_DISPODR
                    , PROCM.CD_PROCESS
                ";

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<SC9L09915_GetProcessList_DTO> list = new List<SC9L09915_GetProcessList_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="processCd">工程コード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="notificationFlag">通知選択フラグ/param>
        /// <param name="ownAssignedOnlyFlag">担当顧客のみ通知選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string selectionFlag, string notificationFlag, string ownAssignedOnlyFlag, string FlService, string FlReference, string NoReference, string NoSendoff, string FlDefault)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT INTO TVWL045T (
                      CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_PROCESS
                    , FL_SELECT
                    , FL_NOTI
                    , FL_OWNASGONLY
                    , FL_SERVICE
                    , FL_REFERENCE
                    , NO_REFERENCE
                    , NO_SENDOFF
                    , FL_DEFAULT
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) VALUES ( 
                      :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_PROCESS
                    , :FL_SELECT
                    , :FL_NOTI
                    , :FL_OWNASGONLY
                    , :FL_SERVICE
                    , :FL_REFERENCE
                    , :NO_REFERENCE
                    , :NO_SENDOFF
                    , :FL_DEFAULT
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_PROCESS", processCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":FL_NOTI", notificationFlag);
                cmd.Add(":FL_OWNASGONLY", ownAssignedOnlyFlag);
                cmd.Add(":FL_SERVICE", FlService);
                cmd.Add(":FL_REFERENCE", FlReference);
                cmd.Add(":NO_REFERENCE", NoReference);
                cmd.Add(":NO_SENDOFF", NoSendoff);
                cmd.Add(":FL_DEFAULT", FlDefault);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        /// 
        public int DeleteProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                DELETE FROM TVWL045T
                WHERE CD_HANBAITEN = :CD_HANBAITEN
                AND CD_KAISYA  = :CD_KAISYA
                AND CD_TENPO   = :CD_TENPO
                AND CD_SYAIN   = :CD_SYAIN
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 初期表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>初期表示</returns>
        public List<SC9L09915InitialData> GetInitialDisplayList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT
                    TRIM(PROCM.CD_PROCESS) AS CD_PROCESS
                    , PROCM.MJ_PROCESS
                    , PROCM.NO_DISPODR
                    , PROC.FL_DEFAULT
                FROM
                    TVWL019M PROCM 
                    LEFT JOIN TVWL045T PROC 
                        ON PROC.CD_HANBAITEN = PROCM.CD_HANBAITEN 
                        AND PROC.CD_KAISYA = PROCM.CD_KAISYA 
                        AND PROC.CD_TENPO = PROCM.CD_TENPO 
                        AND PROC.CD_PROCESS = PROCM.CD_PROCESS 
                        AND PROC.CD_SYAIN = :CD_SYAIN 
                WHERE
                    PROCM.CD_HANBAITEN = :CD_HANBAITEN 
                    AND PROCM.CD_KAISYA = :CD_KAISYA 
                    AND PROCM.CD_TENPO = :CD_TENPO 
                ORDER BY
                    PROCM.NO_DISPODR
                    , PROCM.CD_PROCESS
                ";

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<SC9L09915InitialData> list = new List<SC9L09915InitialData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 初期表示情報を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="processCd">工程コード</param>
        /// <param name="FlDefault">初期表示設定フラグ</param>
        /// <returns>初期表示</returns>
        public int InsertProcessInitialDisplay(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string FlDefault)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT INTO TVWL045T (
                      CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_PROCESS
                    , FL_DEFAULT
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) VALUES ( 
                      :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_PROCESS
                    , :FL_DEFAULT
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_PROCESS", processCd);
                cmd.Add(":FL_DEFAULT", FlDefault);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }


        /// <summary>
        /// エリア情報一覧を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報一覧</returns>
        /// 
        public List<SC9L09915AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT
                    MAIN.CD_TAREA
                    , MAIN.KB_TAREA
                    , MAIN.MJ_TANAME
                    , MAIN.NU_DSPORDRA
                    , MAIN.EMPTY_TABLE
                    , MAIN.KB_MANSEKI
                    , AREA.FL_SELECT
                    , AREA.FL_WORKNOTI
                    , AREA.FL_FLOORMOVE 
                FROM
                    ( 
                        SELECT
                            T1.CD_HANBAITEN
                            , T1.CD_KAISYA
                            , T1.CD_TENPO
                            , T1.CD_TAREA
                            , T1.KB_TAREA
                            , T1.MJ_TANAME
                            , T1.NU_DSPORDRA
                            , CASE 
                                WHEN T1.KB_DISPCAPA = '0' 
                                    THEN '' 
                                ELSE TO_CHAR(COUNT(T1.CD_TAREA)) 
                                END CAPACITY_TABLE
                            , CASE 
                                WHEN T1.KB_DISPCAPA = '0' 
                                    THEN '' 
                                ELSE TO_CHAR( 
                                    SUM( 
                                        CASE 
                                            WHEN T2.CD_KAISYA IS NULL 
                                                THEN '1' 
                                            ELSE '0' 
                                            END
                                    )
                                ) 
                                END EMPTY_TABLE
                            , T1.KB_MANSEKI 
                        FROM
                            ( 
                                SELECT
                                    L301M.CD_HANBAITEN
                                    , L301M.CD_KAISYA
                                    , L301M.CD_TENPO
                                    , L301M.CD_TAREA
                                    , L301M.KB_TAREA
                                    , L301M.MJ_TANAMEA AS MJ_TANAME
                                    , L301M.KB_DISPCAPA
                                    , L301M.KB_MANSEKI
                                    , L301M.NU_DSPORDRA
                                    , L302M.CD_TABLENO 
                                FROM
                                    TVWL301M L301M 
                                    LEFT JOIN TVWL302M L302M 
                                        ON L301M.CD_HANBAITEN = L302M.CD_HANBAITEN 
                                        AND L301M.CD_KAISYA = L302M.CD_KAISYA 
                                        AND L301M.CD_TENPO = L302M.CD_TENPO 
                                        AND L301M.CD_TAREA = L302M.CD_TAREA 
                                WHERE
                                    L301M.CD_HANBAITEN = :CD_HANBAITEN 
                                    AND L301M.CD_KAISYA = :CD_KAISYA 
                                    AND L301M.CD_TENPO = :CD_TENPO
                            ) T1 
                            LEFT JOIN ( 
                                SELECT
                                    L310T.CD_HANBAITEN
                                    , L310T.CD_KAISYA
                                    , L310T.CD_TENPO
                                    , L310T.CD_TAREA
                                    , L310T.CD_TABLENO 
                                FROM
                                    TVWL310T L310T 
                                WHERE
                                    L310T.CD_HANBAITEN = :CD_HANBAITEN 
                                    AND L310T.CD_KAISYA = :CD_KAISYA 
                                    AND L310T.CD_TENPO = :CD_TENPO 
                                    AND L310T.KB_DELETE = :KB_DELETE 
                                    AND L310T.DD_TAITEN IS NULL 
                                    AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE, 'YYYY-MM-DD'), 'YYYY-MM-DD') 
                                    AND L310T.DT_SAKUSEI < TO_DATE( 
                                        TO_CHAR(SYSDATE + 1, 'YYYY-MM-DD')
                                        , 'YYYY-MM-DD'
                                    ) 
                                GROUP BY
                                    L310T.CD_HANBAITEN
                                    , L310T.CD_KAISYA
                                    , L310T.CD_TENPO
                                    , L310T.CD_TAREA
                                    , L310T.CD_TABLENO
                            ) T2 
                                ON T1.CD_HANBAITEN = T2.CD_HANBAITEN 
                                AND T1.CD_KAISYA = T2.CD_KAISYA 
                                AND T1.CD_TENPO = T2.CD_TENPO 
                                AND T1.CD_TAREA = T2.CD_TAREA 
                                AND T1.CD_TABLENO = T2.CD_TABLENO 
                        GROUP BY
                            T1.CD_HANBAITEN
                            , T1.CD_KAISYA
                            , T1.CD_TENPO
                            , T1.CD_TAREA
                            , T1.KB_TAREA
                            , T1.MJ_TANAME
                            , T1.KB_DISPCAPA
                            , T1.KB_MANSEKI
                            , T1.NU_DSPORDRA
                    ) MAIN 
                    LEFT JOIN TVWL319T AREA 
                        ON AREA.CD_HANBAITEN = MAIN.CD_HANBAITEN 
                        AND AREA.CD_KAISYA = MAIN.CD_KAISYA 
                        AND AREA.CD_TENPO = MAIN.CD_TENPO 
                        AND AREA.CD_TAREA = MAIN.CD_TAREA 
                       AND AREA.CD_SYAIN = :CD_SYAIN 
                ORDER BY
                    NU_DSPORDRA
                ";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, command);
            }

            List<SC9L09915AreaInfoDataDTO> list = new List<SC9L09915AreaInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        ///  店内エリア別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="workNotiectionFlag">作業通知選択フラグ/param>
        /// <param name="floorMoveNotiectionFlag">店内移動通知選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string tAreaCd, string selectionFlag, string workNotiectionFlag, string floorMoveNotiectionFlag)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT INTO TVWL319T (
                      CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_TAREA
                    , FL_SELECT
                    , FL_WORKNOTI
                    , FL_FLOORMOVE
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) VALUES ( 
                      :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_TAREA
                    , :FL_SELECT
                    , :FL_WORKNOTI
                    , :FL_FLOORMOVE
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_TAREA", tAreaCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":FL_WORKNOTI", workNotiectionFlag);
                cmd.Add(":FL_FLOORMOVE", floorMoveNotiectionFlag);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        ///  店内エリア別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        /// 
        public int DeleteInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                DELETE FROM TVWL319T
                WHERE CD_HANBAITEN  = :CD_HANBAITEN
                AND CD_KAISYA  = :CD_KAISYA
                AND CD_TENPO   = :CD_TENPO
                AND CD_SYAIN   = :CD_SYAIN
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        public List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT WORKT.CD_WORKNOTI
                , WORKT.FL_SELECT
                , WORKT.FL_SMBSERV
                , WORKT.FL_WASH
                , WORKT.FL_OWNASGONLY
                FROM TVWL320T WORKT
                WHERE WORKT.CD_HANBAITEN     = :CD_HANBAITEN
                AND WORKT.CD_KAISYA     = :CD_KAISYA
                AND WORKT.CD_TENPO      = :CD_TENPO
                AND WORKT.CD_SYAIN      = :CD_SYAIN
                ORDER BY WORKT.CD_WORKNOTI
                ";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> list = new List<SC9L09915WorkNotificationWatchDisplaySelectionDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="workNotificationCd">作業通知コード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="smbServiceNotificationFlag">SMBサービス通知選択フラグ</param>
        /// <param name="washNotificationFlag">洗車通知選択フラグ</param>
        /// <param name="ownAssignedOnlyNotificationFlag">担当顧客のみ通知選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string workNotificationCd, string selectionFlag, string smbServiceNotificationFlag, string washNotificationFlag, string ownAssignedOnlyNotificationFlag)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT 
                INTO TVWL320T( 
                    CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_WORKNOTI
                    , FL_SELECT
                    , FL_SMBSERV
                    , FL_WASH
                    , FL_OWNASGONLY
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) 
                VALUES ( 
                    :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_WORKNOTI
                    , :FL_SELECT
                    , :FL_SMBSERV
                    , :FL_WASH
                    , :FL_OWNASGONLY
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_WORKNOTI", workNotificationCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":FL_SMBSERV", smbServiceNotificationFlag);
                cmd.Add(":FL_WASH", washNotificationFlag);
                cmd.Add(":FL_OWNASGONLY", ownAssignedOnlyNotificationFlag);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        /// 
        public int DeleteWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                DELETE FROM TVWL320T
                WHERE CD_HANBAITEN  = :CD_HANBAITEN
                AND CD_KAISYA  = :CD_KAISYA
                AND CD_TENPO   = :CD_TENPO
                AND CD_SYAIN   = :CD_SYAIN
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        /// 
        public List<SC9L09915GateCameraDataDTO> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT
                    TRIM(MAIN.CD_GETO) AS CD_GCAMERA
                    , MAIN.MJ_GCAMERANM
                    , MAIN.NO_DISPODR
                , MAIN.CD_PAREA
                    , CAMERA.FL_SELECT 
                FROM
                    ( 
                        SELECT
                            CAMERAM.CD_HANBAITEN
                            , CAMERAM.CD_KAISYA
                            , CAMERAM.CD_TENPO
                            , CAMERAM.CD_GETO
                            , CAMERAM.MJ_GCAMERANM
                            , MIN(CAMERAM.NO_DISPODR) AS NO_DISPODR
                            , CAMERAM.CD_PAREA 
                        FROM
                            TVWL201M CAMERAM 
                        WHERE
                            CAMERAM.CD_HANBAITEN = :CD_HANBAITEN 
                            AND CAMERAM.CD_KAISYA = :CD_KAISYA 
                            AND CAMERAM.CD_TENPO = :CD_TENPO 
                        GROUP BY
                            CAMERAM.CD_HANBAITEN
                            , CAMERAM.CD_KAISYA
                            , CAMERAM.CD_TENPO
                            , CAMERAM.CD_GETO
                            , CAMERAM.MJ_GCAMERANM
                            , CAMERAM.CD_PAREA
                    ) MAIN 
                    LEFT JOIN TVWL230T CAMERA 
                        ON CAMERA.CD_HANBAITEN = MAIN.CD_HANBAITEN 
                        AND CAMERA.CD_KAISYA = MAIN.CD_KAISYA 
                        AND CAMERA.CD_TENPO = MAIN.CD_TENPO 
                        AND CAMERA.CD_GCAMERA = MAIN.CD_GETO 
                        AND CAMERA.CD_SYAIN = :CD_SYAIN 
                ORDER BY
                    NO_DISPODR
                ";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<SC9L09915GateCameraDataDTO> list = new List<SC9L09915GateCameraDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="gCameraCd">ゲートカメラコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string gCameraCd, string selectionFlag)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT 
                INTO TVWL230T( 
                    CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_GCAMERA
                    , FL_SELECT
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) 
                VALUES ( 
                    :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_GCAMERA
                    , :FL_SELECT
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_GCAMERA", gCameraCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        public int DeleteGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                DELETE FROM TVWL230T
                WHERE CD_HANBAITEN  = :CD_HANBAITEN
                AND CD_KAISYA   = :CD_KAISYA
                AND CD_TENPO   = :CD_TENPO
                AND CD_SYAIN   = :CD_SYAIN
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 詳細並び順を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>詳細並び順</returns>
        public List<SC9L09915DetailDataDTO> GetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
                SELECT
                    CD_DETAIL
                  , MJ_DETAIL 
                FROM
                    TVWL047M
                WHERE
                    CD_HANBAITEN = :CD_HANBAITEN 
                    AND CD_KAISYA = :CD_KAISYA 
                    AND CD_TENPO = :CD_TENPO 
                    AND CD_SYAIN = :CD_SYAIN 
                ORDER BY
                    NU_DISPORDR
                ";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<SC9L09915DetailDataDTO> list = new List<SC9L09915DetailDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 詳細並び順を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="CdDetail">詳細ID</param>
        /// <param name="NuDispordr">表示順</param>
        /// <returns>詳細並び順</returns>
        public int InsertGetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd, string CdDetail, string NuDispordr)
        {

            string MjDetail;
            switch (CdDetail)
            {
                case "01": MjDetail = TEICYA; break;
                case "02": MjDetail = SYARYO; break;
                case "03": MjDetail = MEMO; break;
                case "04": MjDetail = GOYOMEI; break;
                case "05": MjDetail = ECARE; break;
                default: throw new ArgumentOutOfRangeException(nameof(CdDetail));
            }

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT INTO TVWL047M (
                      CD_HANBAITEN
                    , CD_KAISYA
                    , CD_TENPO
                    , CD_SYAIN
                    , CD_DETAIL
                    , MJ_DETAIL
                    , NU_DISPORDR
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) VALUES ( 
                      :CD_HANBAITEN
                    , :CD_KAISYA
                    , :CD_TENPO
                    , :CD_SYAIN
                    , :CD_DETAIL
                    , :MJ_DETAIL
                    , :NU_DISPORDR
                    , SYSDATE
                    , SYSDATE
                    , :CD_SKSISYA
                    , :CD_KSNSYA
                    , :CD_SKSIKINO
                    , :CD_KSNKINO
                )
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_DETAIL", CdDetail);
                cmd.Add(":MJ_DETAIL", MjDetail);
                cmd.Add(":NU_DISPORDR", NuDispordr);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 詳細並び順を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        public int DeleteDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
                DELETE FROM TVWL047M
                WHERE CD_HANBAITEN  = :CD_HANBAITEN
                AND CD_KAISYA   = :CD_KAISYA
                AND CD_TENPO   = :CD_TENPO
                AND CD_SYAIN   = :CD_SYAIN
                ";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }
    }
}


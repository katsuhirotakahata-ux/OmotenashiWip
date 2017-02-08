using System;
using System.Text;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30302;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30302Repository _SC9L30302 = null;
        public ISC9L30302Repository SC9L30302
        {
            get { return _SC9L30302 ?? (_SC9L30302 = new SC9L30302Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30302Repository : L3BaseRepository, ISC9L30302Repository
    {
        public class Visitor_DTO
        {
            [Column("CD_RTT")]
            public decimal CdRtt { get; set; }
            
            [Column("CD_TAREA")]
            public string CdTArea { get; set; }

            [Column("NO_RCHIP")]
            public decimal NoRchip { get; set; }

            [Column("KB_DELETE")]
            public string KbDelete { get; set; }
        }

        private readonly string FUNC_ID = "SC9L30302";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30302Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// テーブルNo情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public DataTable GetTableNums(string kaisyaCd, string tenpoCd, string areaCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L302M.CD_KAISYA,
                        L302M.CD_TENPO,
                        L302M.CD_TAREA,
                        L302M.CD_TABLENO,
                        L302M.NO_PEOPLE
                      FROM
                        TVWL302M L302M
                      WHERE
                            L302M.CD_KAISYA = :kaisyaCd
                        AND L302M.CD_TENPO  = :tenpoCd
                        AND L302M.CD_TAREA  = :areaCd";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":areaCd", areaCd));

                var dt = new DataTable();
                Fill(dt, cmd);
                return dt;
            }
        }

        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public DataTable GetAreaData(string kaisyaCd, string tenpoCd, string layoutId = "0", string areaCd = null)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L312M.NO_DISPAREA,
                        L301M.CD_KAISYA,
                        L301M.CD_TENPO,
                        L301M.CD_TAREA,
                        L301M.MJ_TANAME,
                        L301M.KB_TAREA,
                        L301M.KB_DISPCAPA,
                        L301M.KB_MANSEKI,
                        L304M.CD_CAMERA
                      FROM
                        (SELECT
                           TVWL301M.CD_KAISYA,
                           TVWL301M.CD_TENPO,
                           TVWL301M.CD_TAREA,
                           TVWL301M.MJ_TANAME,
                           TVWL301M.KB_TAREA,
                           TVWL301M.KB_DISPCAPA,
                           TVWL301M.KB_MANSEKI
                         FROM
                           TVWL301M
                         WHERE
                           TVWL301M.CD_TAREA IN (
                             SELECT
                               TVWL312M.CD_TAREA
                             FROM
                               TVWL312M
                             WHERE
                               TVWL312M.CD_VLAYOUT = :layout
                            )
                           OR TVWL301M.KB_TAREA = :raiten
                           OR TVWL301M.KB_TAREA = :gaishutsu
                        ) L301M
                      LEFT JOIN
                        (SELECT
                           TVWL312M.CD_KAISYA,
                           TVWL312M.CD_TENPO,
                           TVWL312M.CD_TAREA,
                           TVWL312M.CD_VLAYOUT,
                           TVWL312M.NO_DISPAREA
                         FROM
                           TVWL312M
                         WHERE
                           TVWL312M.CD_VLAYOUT = :layout
                         ) L312M
                      ON
                            L301M.CD_KAISYA = L312M.CD_KAISYA
                        AND L301M.CD_TENPO  = L312M.CD_TENPO
                        AND L301M.CD_TAREA  = L312M.CD_TAREA
                      LEFT JOIN
                        TVWL304M L304M
                      ON
                            L301M.CD_TAREA  = L304M.CD_TAREA
                        AND L301M.CD_KAISYA = L304M.CD_KAISYA
                        AND L301M.CD_TENPO  = L304M.CD_TENPO
                      WHERE
                            L301M.CD_KAISYA = :kaisyaCd
                        AND L301M.CD_TENPO  = :tenpoCd";
                if (!string.IsNullOrEmpty(areaCd))
                {
                    cmd.CommandText +=
                        " AND L301M.CD_TAREA  = :areaCd ";
                }
                cmd.CommandText +=
                    @" ORDER BY
                        L312M.NO_DISPAREA";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":layout", layoutId));
                cmd.Parameters.Add(new OracleParameter(":raiten", L3Constant.DB.KB_TAREA.RAITEN));
                cmd.Parameters.Add(new OracleParameter(":gaishutsu", L3Constant.DB.KB_TAREA.TENPO_OUT));
                if (!string.IsNullOrEmpty(areaCd))
                {
                    cmd.Parameters.Add(new OracleParameter(":areaCd", areaCd));
                }
                var dt = new DataTable();

                Fill(dt, cmd);
                return dt;
            }
        }

        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public DataTable GetAllAreas(string kaisyaCd, string tenpoCd, string layoutId = "0")
        {
            return GetAreaData(kaisyaCd, tenpoCd, layoutId);
        }

        /// <summary>
        /// 全来店情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public IEnumerable<Visitor_DTO> GetAllVisitors(string kaisyaCd, string tenpoCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L310T.CD_RTT,
                        L310T.CD_TAREA,
                        L310T.NO_RCHIP,
                        L310T.KB_DELETE
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.KB_DELETE = :undelete
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":undelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);
                    var list = new List<Visitor_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable<Visitor_DTO>(list, dt);
                    return list;
                }
            }
        }

        public const string CD_CSTMR = "CD_CSTMR";          // 顧客ID
        public const string DT_UKETSUKE = "DT_UKETSIKE";    // 受付日時 TODO: typo確認
        public const string NO_NOSEIRI = "NO_NOSEIRI";      // 整理番号
        public const string CD_VCL = "CD_VCL";              // 車両ID
        public const string VEHICLE_ST = "VEHICLE_ST";      // 車両ステータス
        public const string MJ_SYASYU = "MJ_SYASYU";        // 車種
        public const string MJ_COLOR = "MJ_COLOR";          // 色
        public const string CD_MOKUTEKI = "CD_UMOKUTEKI";   // 来店目的コード
        public const string MJ_MOKUTEKI = "MJ_UMOKUTEKI";   // 来店目的
        public const string DD_MODORI = "DD_UMODORI";       // 受付時戻り予定日時
        public const string TM_MODORI = "TM_UMODORI";       // 受付時戻り予定時間
        public const string FG_RYUUI = "FG_RYUUI";          // 留意事項有無フラグ
        public const string MJ_RYUUI = "MJ_RYUUI";          // 留意事項区分
        public const string FG_TOKUBETU = "FG_TOKUBETU";    // 特記事項有無フラグ
        public const string FG_TANJYOBI = "FG_TANJYOBI";    // 誕生日フラグ
        public const string FG_NEW = "FG_NEW";              // 新規フラグ
        public const string KB_ONAJI = "KB_ONAJI";          // お客様名同一フラグ
        public const string KN_OKYAKUSE = "KN_OKYAKUSE";    // 名義カナ姓
        public const string KN_OKYAKUME = "KN_OKYAKUME";    // 名義カナ名
        public const string KN_SIYOSEI = "KN_SIYOSEI";      // 使用者カナ姓
        public const string KN_SIYOMEI = "KN_SIYOMEI";      // 使用者カナ名
        public const string MJ_SKAOIMG = "MJ_SKAOIMG";      // 顔写真パス
        public const string KJ_KYYOBIT1 = "KJ_KYYOBIT1"; 
        public const string KJ_KYAYOBI1 = "KJ_KYAYOBI1";
        public const string KJ_KYYOBIT2 = "KJ_KYYOBIT2";
        public const string KJ_KYAYOBI2 = "KJ_KYAYOBI2";
        public const string MJ_RTMEMO = "MJ_RTMEMO";        // 来店メモ
        public const string CD_TODOID = "CD_TODOID";        // TODO ID
        public const string CD_OUTAISC = "CD_OUTAISC";      // 応対SCスタッフ社員コード
        public const string KJ_SYAINMEI = "KJ_SYAINMEI";    // 応対SCスタッフ社員名
        public const string UKETUKE_ST = "UKETUKE_ST";      // 受付ステータス
        public const string KB_UMATIGAISYUTU = "KB_UMATIGAISYUTU";      // 受付時待ち外出区分
        
        /// <summary>
        /// DBNullをチェックして返す関数を生成する
        /// </summary>
        /// <typeparam name="T">最終的に返されるデータの型</typeparam>
        /// <param name="reader"></param>
        /// <param name="getter"></param>
        /// <returns></returns>
        private Func<int, T, T> GenSafeReader<T>(DbDataReader reader, Func<int, T> getter)
        {
            return new Func<int, T, T>((ord, empty) =>
            {
                return reader.IsDBNull(ord) ? empty : getter(ord);
            });
        }

        public class VisitorInfoDTO
        {
            #region TVWL310T
            /// <summary>来店通知ID</summary>
            [Column("CD_RTT")]
            public int CD_RTT { get; set; }
            /// <summary>テーブルNo</summary>
            [Column("CD_TABLENO")]
            public int CD_TABLENO { get; set; }
            /// <summary>顧客ID</summary>
            [Column("CD_CSTMR")]
            public int CD_CSTMR { get; set; }
            /// <summary>チップNo</summary>
            [Column("NO_RCHIP")]
            public int NO_RCHIP { get; set; }
            /// <summary>チップ区分</summary>
            [Column("KB_RCHIP")]
            public string KB_RCHIP { get; set; }
            /// <summary>呈茶指示</summary>
            [Column("KB_TSIJI")]
            public string KB_TSIJI { get; set; }
            /// <summary>削除区分</summary>
            [Column("KB_DELETE")]
            public string KB_DELETE { get; set; }
            #endregion
            #region TVWL301T
            /// <summary>呈茶不要区分</summary>
            [Column("KB_THUYO")]
            public string KB_THUYO { get; set; }
            #endregion
            #region TVWL225T
            [Column("DT_UKETSIKE")]
            public DateTime DT_UKETSIKE { get; set; }
            [Column("NO_NOSEIRI")]
            public int NO_NOSEIRI { get; set; }
            [Column("KN_MEIGISEI")]
            public string KN_MEIGISEI { get; set; }
            [Column("KN_MEIGIMEI")]
            public string KN_MEIGIMEI { get; set; }
            [Column("MJ_SYASYU")]
            public string MJ_SYASYU { get; set; }
            [Column("MJ_UCOLOR")]
            public string MJ_COLOR { get; set; }
            [Column("CD_UMOKUTEKI")]
            public string CD_MOKUTEKI { get; set; }
            [Column("MJ_UMOKUTEKI")]
            public string MJ_MOKUTEKI { get; set; }
            [Column("TM_UMODORI")]
            public string TM_MODORI { get; set; }
            #endregion
            #region TVWL010T
            [Column("MJ_SKAOIMG")]
            public string MJ_SKAOIMG { get; set; }
            #endregion
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public DataTable GetVisitorInfo(string kaisyaCd, string tenpoCd, IEnumerable<ChipKey> chipKeys)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L310T.CD_RTT,
                        L310T.CD_TABLENO,
                        L310T.NO_RCHIP,
                        L310T.CD_CSTMR,
                        L310T.KB_RCHIP,
                        L310T.KB_TSIJI,
                        L310T.KB_DELETE,
                        L310T.DT_NTEICYA,

                        L301T.CD_CSTMR,
                        L301T.KB_THUYO,
                        
                        L225T.CD_RTT,
                        L225T.CD_VCL,                         -- 車両ID
                        L225T.DT_KENTI AS DT_UKETSIKE,
                        L225T.NO_NOSEIRI,
                        L225T.CD_CSTMR,
                        L225T.KB_ONAJI,                       -- お客様名同一フラグ
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.KJ_KYYOBIT1,
                        L225T.KJ_KYAYOBI1,
                        L225T.KJ_KYYOBIT2,
                        L225T.KJ_KYAYOBI2,
                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.CD_UKEST AS UKETUKE_ST,         -- 受付ステータス
                        L225T.MJ_RTMOKUTEKI,                  -- 来店通知来店目的名称
                        L225T.KB_UMATIGAISYUTU AS KB_UMATIGAISYUTU,
                        L225T.CD_UMOKUTEKI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.CD_TODOID,
                        L225T.FG_RYUUI,
                        L225T.FG_TOKUBETU,
                        L225T.FG_TANJYOBI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.CD_OUTAISC,
                        L225T.CD_TODOID,
                        L225T.FG_RYUUI,
                        L225T.FG_TOKUBETU,
                        L225T.FG_TANJYOBI,
                        L225T.FG_NEW,

                        L227T.CD_RTT,
                        L227T.CD_CSTMR,
                        L227T.CD_KAOTUTI,

                        L226T.CD_KAOTUTI,
                        L226T.MJ_SKAOIMG,

                        L224V.CD_SYAIN,
                        L224V.KJ_SYAINMEI,

                        -- 暫定ステータス取得処理
                        L307T.CD_KAISYA,
                        L307T.CD_TENPO,
                        L307T.CD_RTT,
                        L307T.KB_YOTEI,
                        L307T.KB_KANRYO,
                        
                        -- 車両ステータス
                        L306T.CD_STTSWORK AS VEHICLE_ST ,       -- 作業状況

                        -- 顧客情報
                        L010T.CD_CSTMR,
                        L010T.KB_SEX,
                        --L010T.MJ_SKAOIMG,
                        L010T.MJ_RTMEMO,

                        L101T.DD_HKYOTEI,   -- 引渡年月日
                        L101T.TM_HKYOTEI    -- 引渡時間
                      FROM
                        (SELECT
                           TVWL310T.CD_KAISYA,
                           TVWL310T.CD_TENPO,
                           TVWL310T.CD_RTT,
                           TVWL310T.CD_TABLENO,
                           TVWL310T.NO_RCHIP,
                           TVWL310T.CD_CSTMR,
                           TVWL310T.KB_RCHIP,
                           TVWL310T.KB_TSIJI,
                           TVWL310T.KB_DELETE,
                           TVWL310T.DT_NTEICYA
                         FROM
                           TVWL310T
                         WHERE 
                               TVWL310T.CD_KAISYA = :kaisyaCd
                           AND TVWL310T.CD_TENPO  = :tenpoCd
                           AND (" + 
                                  string.Join(" OR ", chipKeys.Select(key => "(TVWL310T.CD_RTT = " + key.CdRtt + " AND TVWL310T.NO_RCHIP = " + key.ChipNo + ")"))
                           + @") AND TVWL310T.KB_DELETE = :kbDelete) L310T
                      LEFT JOIN
                        TVWL010T L010T
                      ON
                        L310T.CD_CSTMR = L010T.CD_CSTMR
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                        AND L301T.DD_RAITEN = :NOW_DATE    
                      LEFT JOIN
                        TVWL307T L307T
                      ON
                            L310T.CD_KAISYA = L307T.CD_KAISYA
                        AND L310T.CD_TENPO  = L307T.CD_TENPO
                        AND L310T.CD_RTT    = L307T.CD_RTT
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L310T.CD_RTT = L225T.CD_RTT
                      LEFT JOIN
                        TVWL306T L306T
                      ON
                            L310T.CD_KAISYA = L306T.CD_KAISYA
                        AND L310T.CD_TENPO  = L306T.CD_TENPO
                        AND L310T.CD_RTT    = L306T.CD_RTT
                        AND L225T.CD_VCL    = L306T.CD_VCL
                      LEFT JOIN
                        TVWL224V L224V
                      ON
                        L225T.CD_OUTAISC = L224V.CD_SYAIN
                      LEFT JOIN
                        TVWL227T L227T
                      ON
                            L310T.CD_RTT   = L227T.CD_RTT
                        AND L310T.CD_CSTMR = L227T.CD_CSTMR
                      LEFT JOIN
                        TVWL226T L226T
                      ON
                        L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                      LEFT JOIN
                        TVWL101T L101T
                      ON
                        L225T.CD_YOYAKU = L101T.CD_YOYAKU";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":kbDelete", L3Constant.DB.KB_DELETE.NO_DELETE));
                cmd.Parameters.Add(new OracleParameter(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN)));

                var dt = new DataTable();
                Fill(dt, cmd);
                return dt;
            }
        }

        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <returns></returns>
        public DataTable GetStaffData(string kaisyaCd, string tenpoCd)
        {
            var dt = new DataTable();
            DateTime today = DateTime.Now.Date;

            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                    SELECT
                      L224V.CD_KAISYA,
                      L224V.CD_TENPO,
                      L224V.CD_SYAIN,
                      L224V.KJ_SYAINMEI,
                      T2.DT_SCHEDULE,
                      T2.DT_SCHESTAT,
                      T2.DT_SCHEEND,
                      T2.KB_SCHEDULE,
                      T2.MJ_SCHEDULE
                    FROM
                      TVWL224V L224V
                    LEFT JOIN
                      (SELECT
                        TVWL224V.CD_KAISYA,
                        TVWL224V.CD_TENPO,
                        TVWL224V.CD_SYAIN,
                        TVWL224V.KJ_SYAINMEI,
                        L311T.DT_SCHEDULE,
                        L311T.DT_SCHESTAT,
                        L311T.DT_SCHEEND,
                        L311T.KB_SCHEDULE,
                        L311T.MJ_SCHEDULE,
                        T1.MAX_SEQ_NO
                      FROM
                        TVWL224V
                      LEFT JOIN
                        TVWL311T L311T
                      ON
                        TVWL224V.CD_SYAIN  = L311T.CD_SYAIN
                      LEFT JOIN
                        (SELECT
                           TVWL311T.CD_SYAIN,
                           MAX(TVWL311T.NO_SEQ) as MAX_SEQ_NO
                         FROM
                           TVWL311T
                         WHERE
                               TVWL311T.CD_KAISYA                = :kaisyaCd
                           AND TVWL311T.CD_TENPO                 = :tenpoCd
                           AND TRUNC(TVWL311T.DT_SCHEDULE, 'DD') >= TRUNC(:today, 'DD')
                           AND TRUNC(TVWL311T.DT_SCHEDULE, 'DD') < TRUNC(:today +1, 'DD')
                         GROUP BY
                           TVWL311T.CD_SYAIN) T1
                      ON
                        TVWL224V.CD_SYAIN = T1.CD_SYAIN
                      WHERE
                            TVWL224V.CD_KAISYA             = :kaisyaCd
                        AND TVWL224V.CD_TENPO              = :tenpoCd
                        AND TVWL224V.CD_YAKUSYOKU          = 
                            (SELECT
                                MJ_SETVALUE
                              FROM
                                TVWL003M
                              WHERE
                                    TVWL003M.CD_GMBLOCK = :block
                                AND TVWL003M.CD_SETTING = :scKbn)
                        AND L311T.NO_SEQ                   = T1.MAX_SEQ_NO
                        AND TRUNC(L311T.DT_SCHEDULE, 'DD') >= TRUNC(:today, 'DD')
                        AND TRUNC(L311T.DT_SCHEDULE, 'DD') < TRUNC(:today +1, 'DD')) T2
                    ON
                      L224V.CD_SYAIN  = T2.CD_SYAIN
                    WHERE
                          L224V.CD_KAISYA    = :kaisyaCd
                      AND L224V.CD_TENPO     = :tenpoCd
                      AND L224V.CD_YAKUSYOKU =
                        (SELECT
                           MJ_SETVALUE
                         FROM
                           TVWL003M
                         WHERE
                               TVWL003M.CD_GMBLOCK = :block
                           AND TVWL003M.CD_SETTING = :scKbn)";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":today", today));
                cmd.Parameters.Add(new OracleParameter(":block", L3Constant.DB.CD_GMBLOCK.L00));
                cmd.Parameters.Add(new OracleParameter(":scKbn", L3Constant.CD_SETTING.SC_STAFF_KB));

                Fill(dt, cmd);
            }

            return dt;
        }

        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        public int SetMansekiFlag(string kaisyaCd, string tenpoCd, string areaCd, string kbManseki)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      UPDATE
                        TVWL301M
                      SET
                        KB_MANSEKI = :kbManseki,
                        DT_KOSIN   = :now,
                        CD_KSNKINO = :funcId,
                        CD_KSNSYA  = :userId
                      WHERE
                            TVWL301M.CD_KAISYA = :cdKaisya
                        AND TVWL301M.CD_TENPO  = :cdTenpo
                        AND TVWL301M.CD_TAREA  = :cdTarea";

                cmd.Parameters.Add(new OracleParameter(":kbManseki", kbManseki));
                cmd.Parameters.Add(new OracleParameter(":now", DateTime.Now));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId));
                cmd.Parameters.Add(new OracleParameter(":funcId", FUNC_ID));


                cmd.Parameters.Add(new OracleParameter(":cdKaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":cdTenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":cdTarea", areaCd));

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 同伴者顔写真パス取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public DataTable GetCompanionImages(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId)
        {
            var dt = new DataTable();

            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--
                      SELECT
                        L227T.CD_RTT,
                        L227T.CD_CSTMR,
                        L227T.CD_KAOTUTI,
                        L227T.KB_ZOKUGARA,
                        L010T.CD_KAISYA,
                        L010T.CD_CSTMR,
                        --L010T.MJ_SKAOIMG,
                        L226T.MJ_SKAOIMG,
                        TAI.CD_CSTMR
                      FROM
                        TVWL227T L227T -- 来店/客リストテー
                      LEFT JOIN
                        TVWL010T L010T -- おもてなし/顧客基
                      ON
                        L227T.CD_CSTMR = L010T.CD_CSTMR
                      LEFT JOIN
                        TVWL226T L226T
                      ON
                        L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                      LEFT JOIN (
                        SELECT CD_CSTMR
                          FROM TVWL310T L310T
                         WHERE CD_KAISYA = :kaisyaCd
                           AND CD_TENPO  = :tenpoCd
                           AND CD_RTT = :rttId
                           AND KB_DELETE = :noDelete
                           AND DD_TAITEN  IS NOT NULL -- 退店日に変更して
                           --AND DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                           --AND DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                         GROUP BY CD_CSTMR
                        ) TAI
                      ON L227T.CD_CSTMR = TAI.CD_CSTMR
                      WHERE
                            L227T.CD_RTT     =  :rttId
                        AND (L010T.CD_KAISYA IS NULL OR
                            L010T.CD_KAISYA =  :kaisyaCd)
                        AND TAI.CD_CSTMR IS NULL
                        AND L227T.CD_CSTMR <> :cstmrId
                      ORDER BY
                        L227T.KB_ZOKUGARA ASC";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":cstmrId", cstmrId));
                cmd.Parameters.Add(new OracleParameter(":noDelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                Fill(dt, cmd);
            }

            return dt;
        }

        /// <summary>
        /// 留意事項取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public IDictionary<decimal, string> GetNotes(string kaisyaCd, string tenpoCd, IEnumerable<decimal> cstmrCd)
        {
            var dt = new DataTable();

            using (var cmd = Connection.CreateCommand())
            {
                var cstmrCdStr = string.Join(",", cstmrCd);
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L012T.CD_KAISYA,
                        L012T.CD_TENPO,
                        L012T.CD_CSTMR,
                        L012T.MJ_RYUUI
                      FROM
                        TVWL012T L012T
                      WHERE
                            L012T.CD_KAISYA = :kaisyaCd
                        AND L012T.CD_TENPO  = :tenpoCd
                        AND L012T.CD_CSTMR  IN (" + cstmrCdStr + @")
                        AND L012T.CD_KOTEI  = :kotei";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":kotei", L0Constant.TVWL012TConst.CD_KOTEI.TENNAI));

                Fill(dt, cmd);
            }

            var result = new ConcurrentDictionary<decimal, string>();
            foreach (DataRow row in dt.AsEnumerable())
            {
                result[(decimal)row["CD_CSTMR"]] = row["MJ_RYUUI"].ToString();
            }

            return result;
        }

        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="includeOut">退店済みも結果に含めるかのフラグ</param>
        /// <returns></returns>
        public IEnumerable<string> GetAreaCode(string kaisyaCd, string tenpoCd, int rttId, bool includeOut)
        {
            var dt = new DataTable();

            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L310T.CD_TAREA
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId";
                if (!includeOut)
                {
                    cmd.CommandText +=
                    @"  AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDel";
                    // AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    // AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                    cmd.Parameters.Add(new OracleParameter(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE));
                }

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                
                Fill(dt, cmd);
            }

            return dt.AsEnumerable().Select(r => r[VisitorTenpoInfoT_DTO.CD_TENPO_AREA].ToString());
        }

        /// <summary>
        /// 呈茶が必要な来店者か確認する (顔の紐づけなし：名義人のみ、顔紐づけあり：来店者リストから呈茶が必要な人数を算出する)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IDictionary<ChipKey, bool> IsTeicyaHuyo(string kaisyaCd, string tenpoCd)
        {
            var dt = new DataTable();
            using(var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(呈茶チェック)
                      SELECT
                         L310T.CD_RTT,
                         L310T.NO_RCHIP,
                         CASE WHEN T1.CNT IS NOT NULL THEN T1.CNT
                              WHEN L301T.KB_THUYO = :necessary THEN 1
                         ELSE 0
                         END AS CNT
                      FROM
                        TVWL310T L310T
                      LEFT JOIN 
                        TVWL225T L225T
                      ON 
                        L310T.CD_RTT = L225T.CD_RTT
                      LEFT JOIN 
                        TVWL301T L301T      -- 名義人の呈茶情報
                      ON 
                        L310T.CD_KAISYA       = L301T.CD_KAISYA
                        AND L310T.CD_TENPO    = L301T.CD_TENPO
                        AND L225T.CD_CSTMR    = L301T.CD_CSTMR
                        AND L301T.DD_RAITEN   = :NOW_DATE
                      
                      LEFT JOIN
                        (SELECT
                           L227T.CD_RTT AS RT,
                           COUNT(CASE WHEN NVL(L301T.KB_THUYO, :necessary) = '0'
                                 THEN 1 ELSE NULL END) AS CNT
                         FROM
                           TVWL227T L227T
                         LEFT JOIN
                           TVWL301T L301T
                         ON
                               L227T.CD_CSTMR = L301T.CD_CSTMR
                           AND DD_RAITEN      = :NOW_DATE
                         GROUP BY L227T.CD_RTT) T1
                      ON
                        T1.RT = L310T.CD_RTT
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.KB_DELETE = :noDel";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":necessary", L3Constant.DB.KB_THUYO.NECESSARY));
                cmd.Parameters.Add(new OracleParameter(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN)));
                cmd.Parameters.Add(new OracleParameter(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE));
                
                Fill(dt, cmd);
            }
            var result = new ConcurrentDictionary<ChipKey, bool>();
            foreach(DataRow row in dt.AsEnumerable())
            {
                result[new ChipKey((decimal)row["CD_RTT"], (decimal)row["NO_RCHIP"])] =
                    row["CNT"] != DBNull.Value ? (decimal)row["CNT"] == 0 : false;
            }
            return result;
        }

        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public string GetLayoutId(string kaisyaCd, string tenpoCd, string syainCd)
        {

            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        NVL(L224V.CD_VLAYOUT, '0')
                      FROM
                        TVWL224V L224V
                      WHERE
                            L224V.CD_KAISYA = :kaisyaCd
                        AND L224V.CD_TENPO  = :tenpoCd
                        AND L224V.CD_SYAIN  = :syainCd";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":syainCd", syainCd.PadRight(6, ' ')));
                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        return "0";
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public int CountOutaiVisitor(string kaisyaCd, string tenpoCd, string syainCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC9L30302 応対中客数をカウント
                      SELECT
                        COUNT(*) as CNT
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L310T.CD_RTT = L225T.CD_RTT
                      WHERE
                            L310T.CD_KAISYA  = :kaisyaCd
                        AND L310T.CD_TENPO   = :tenpoCd
                        AND L310T.DD_TAITEN  IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.KB_DELETE  = :notDel
                        AND L225T.CD_OUTAISC = :syainCd";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":syainCd", syainCd));
                cmd.Parameters.Add(new OracleParameter(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);
                    if (dt.Rows.Count > 0)
                    {
                        return Decimal.ToInt32((decimal)dt.Rows[0][0]);
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
        }

        /// <summary>
        /// 来店に紐づけられた応対社員コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public string GetOutaiSyainCode(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC9L30302 応対SCの社員コードを取得
                      SELECT
                        L225T.CD_OUTAISC
                      FROM
                        TVWL225T L225T
                      WHERE
                            L225T.CD_KAISYA = :kaisyaCd
                        AND L225T.CD_TENPO  = :tenpoCd
                        AND L225T.CD_RTT    = :rttId";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0][0] == DBNull.Value)
                        {
                            return null;
                        }
                        else
                        {
                            return (string)dt.Rows[0][0];
                        }
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public SC9L30302_vehicleDeliveryInfo_DTO GetVehicleNousyaStatus(string kaisyaCd, decimal rttId, decimal vclId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC9L30302 車両のステータスを取得する
                      SELECT L225T.CD_VCL
                           , L225T.DD_UMODORI
                           , L225T.TM_UMODORI
                           , L225T.FG_TOHO
                           , L306T.DT_DELIVERY
                        FROM TVWL225T L225T
                   LEFT JOIN TVWL306T L306T
                          ON L225T.CD_KAISYA = L306T.CD_KAISYA
                         AND L225T.CD_VCL    = L306T.CD_VCL
                         AND L225T.CD_RTT    = L306T.CD_RTT
                       WHERE L225T.CD_KAISYA = :kaisyaCd
                         AND L225T.CD_RTT    = :rttId
                         AND L225T.CD_VCL    = :vclId";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":vclId", vclId));

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                SC9L30302_vehicleDeliveryInfo_DTO para = new SC9L30302_vehicleDeliveryInfo_DTO();
                CommonUtil.SetDTOValueFromDataTable(para, dt);

                return para;
            }
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public List<SC9L30302_VehicleStatus_DTO> GetVehicleStatus(string kaisyaCd, string tenpoCd, List<SC9L30302_VehicleInfo_DTO> vehicleInfo)
        {
            using (var cmd = Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- SC9L30302 車両の作業ステータス取得");
                sql.AppendLine(" SELECT CD_RTT");
                sql.AppendLine("      , CD_VCL");
                sql.AppendLine("      , CD_STTSWORK");
                sql.AppendLine("   FROM TVWL306T");
                sql.AppendLine("  WHERE CD_KAISYA = :kaisyaCd ");
                sql.AppendLine("    AND CD_TENPO  = :tenpoCd ");
                for (int i = 0; i < vehicleInfo.Count; i++) 
                {
                    if (i == 0) 
                    {
                        sql.AppendLine("  AND (");
                    }
                    if (i == 0)
                        sql.AppendFormat("     (CD_VCL = {0} AND CD_RTT = {1})", vehicleInfo[i].idVehicle, vehicleInfo[i].rttid);
                    else 
                        sql.AppendFormat("  OR (CD_VCL = {0} AND CD_RTT = {1})", vehicleInfo[i].idVehicle, vehicleInfo[i].rttid);

                    if (i == vehicleInfo.Count -1) 
                    {
                        sql.AppendLine("      )");
                    }
                    
                }
                cmd.CommandText = sql.ToString();
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<SC9L30302_VehicleStatus_DTO> para = new List<SC9L30302_VehicleStatus_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30302_VehicleStatus_DTO>(para, dt);

                return para;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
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
            using (var cmd = this.Connection.CreateCommand())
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

                Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Columns.Add(new DataColumn(TenpoAreaTableM_DTO.CD_TAREA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaTableM_DTO.CD_TABLE_NO, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaTableM_DTO.NO_PEOPLE, typeof(int)));

                    if (reader.HasRows)
                    {
                        var cdTarea = reader.GetOrdinal(TenpoAreaM_DTO.CD_TAREA);
                        var noTable = reader.GetOrdinal(TenpoAreaTableM_DTO.CD_TABLE_NO);
                        var noPeople = reader.GetOrdinal(TenpoAreaTableM_DTO.NO_PEOPLE);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row[TenpoAreaM_DTO.CD_TAREA] = reader.GetString(cdTarea);
                            row[TenpoAreaTableM_DTO.CD_TABLE_NO] = reader.GetString(noTable);
                            row[TenpoAreaTableM_DTO.NO_PEOPLE] = reader.GetInt32(noPeople);
                            dt.Rows.Add(row);
                        }
                    }
                    Connection.Close();
                    return dt;
                }
            }
        }

        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public DataTable GetAreaData(string kaisyaCd, string tenpoCd, string areaCd = null)
        {
            using (var cmd = this.Connection.CreateCommand())
            {

                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L312M.CD_KAISYA,
                        L312M.CD_TENPO,
                        L312M.NO_DISPAREA,
                        L312M.CD_TAREA,
                        L301M.CD_KAISYA,
                        L301M.CD_TENPO,
                        L301M.CD_TAREA,
                        L301M.MJ_TANAME,
                        L301M.KB_TAREA,
                        L301M.KB_DISPCAPA,
                        L301M.NU_CAPACITY,
                        L301M.KB_MANSEKI,
                        L304M.CD_CAMERA
                      FROM
                        TVWL312M L312M,
                        TVWL301M L301M,
                        TVWL304M L304M
                      WHERE
                            L312M.CD_KAISYA = :kaisyaCd
                        AND L312M.CD_TENPO  = :tenpoCd
                        AND L312M.CD_KAISYA = L301M.CD_KAISYA(+)
                        AND L312M.CD_TENPO  = L301M.CD_TENPO(+)
                        AND L312M.CD_TAREA  = L301M.CD_TAREA(+)
                        AND L312M.CD_TAREA  = L304M.CD_TAREA(+)";
                if (!string.IsNullOrEmpty(areaCd))
                {
                    cmd.CommandText +=
                        " AND L312M.CD_TAREA  = :areaCd ";
                }
                cmd.CommandText +=
                    @"ORDER BY
                        L312M.NO_DISPAREA";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                if (!string.IsNullOrEmpty(areaCd))
                {
                    cmd.Parameters.Add(new OracleParameter(":areaCd", areaCd));
                }

                var dt = new DataTable();

                Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Columns.Add(new DataColumn(VisitorDispAreaM_DTO.NO_DISPAREA, typeof(int)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.CD_KAISYA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.CD_TENPO, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.CD_TAREA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.MJ_TANAME, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.KB_TAREA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.KB_DISPCAPA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.NU_CAPACITY, typeof(int)));
                    dt.Columns.Add(new DataColumn(WebCameraM_DTO.CD_CAMERA, typeof(string)));
                    dt.Columns.Add(new DataColumn(TenpoAreaM_DTO.KB_MANSEKI, typeof(string)));

                    if (reader.HasRows)
                    {
                        var cdTarea = reader.GetOrdinal(TenpoAreaM_DTO.CD_TAREA);
                        var mjTaname = reader.GetOrdinal(TenpoAreaM_DTO.MJ_TANAME);
                        var kbTarea = reader.GetOrdinal(TenpoAreaM_DTO.KB_TAREA);
                        var max = reader.GetOrdinal(TenpoAreaM_DTO.NU_CAPACITY);
                        var noDispArea = reader.GetOrdinal(VisitorDispAreaM_DTO.NO_DISPAREA);
                        var cdCamera = reader.GetOrdinal(WebCameraM_DTO.CD_CAMERA);
                        var kbManseki = reader.GetOrdinal(TenpoAreaM_DTO.KB_MANSEKI);
                        var kbDispCapa = reader.GetOrdinal(TenpoAreaM_DTO.KB_DISPCAPA);

                        var safeStringReader = GenSafeReader<string>(reader, reader.GetString);
                        var safeIntReader = GenSafeReader<int>(reader, reader.GetInt32);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row[TenpoAreaM_DTO.CD_KAISYA] = kaisyaCd;
                            row[TenpoAreaM_DTO.CD_TENPO] = tenpoCd;
                            row[TenpoAreaM_DTO.CD_TAREA] = reader.GetString(cdTarea);
                            row[TenpoAreaM_DTO.MJ_TANAME] = reader.GetString(mjTaname);
                            row[TenpoAreaM_DTO.KB_TAREA] = reader.GetString(kbTarea);
                            row[TenpoAreaM_DTO.NU_CAPACITY] = reader.GetInt32(max);
                            row[VisitorDispAreaM_DTO.NO_DISPAREA] = safeIntReader(noDispArea, 0);
                            row[WebCameraM_DTO.CD_CAMERA] = safeStringReader(cdCamera, string.Empty);
                            row[TenpoAreaM_DTO.KB_MANSEKI] = safeStringReader(kbManseki, L3Constant.DB.KB_MANSEKI.AVAILABLE);
                            row[TenpoAreaM_DTO.KB_DISPCAPA] = safeStringReader(kbDispCapa, "0");
                            dt.Rows.Add(row);
                        }
                    }
                    Connection.Close();
                    return dt;
                }
            }
        }

        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public DataTable GetAllAreas(string kaisyaCd, string tenpoCd)
        {
            return GetAreaData(kaisyaCd, tenpoCd, null);
        }

        /// <summary>
        /// 全来店情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public DataTable GetAllVisitors(string kaisyaCd, string tenpoCd)
        {
            using (var cmd = this.Connection.CreateCommand())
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
                        AND L310T.KB_DELETE = :undelete";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":undelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                var dt = new DataTable();

                Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.CD_RTT, typeof(int)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP, typeof(int)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.CD_TENPO_AREA, typeof(string)));

                    if (reader.HasRows)
                    {
                        var cdRtt = reader.GetOrdinal(VisitorTenpoInfoT_DTO.CD_RTT);
                        var noRchip = reader.GetOrdinal(VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP);
                        var cdTarea = reader.GetOrdinal(VisitorTenpoInfoT_DTO.CD_TENPO_AREA);

                        var safeStringReader = GenSafeReader<string>(reader, reader.GetString);
                        var safeIntReader = GenSafeReader<int>(reader, reader.GetInt32);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row[VisitorTenpoInfoT_DTO.CD_RTT] = reader.GetInt32(cdRtt);
                            row[VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP] = reader.GetInt32(noRchip);
                            row[VisitorTenpoInfoT_DTO.CD_TENPO_AREA] = safeStringReader(cdTarea, string.Empty);
                            dt.Rows.Add(row);
                        }
                    }
                }
                Connection.Close();
                return dt;
            }
        }

        public const string CD_CSTMR = "CD_CSTMR";          // 顧客ID
        public const string DT_UKETSUKE = "DT_UKETSIKE";    // 受付日時 TODO: typo確認
        public const string NO_NOSEIRI = "NO_NOSEIRI";      // 整理番号
        public const string MJ_SYASYU = "MJ_SYASYU";        // 車種
        public const string MJ_COLOR = "MJ_COLOR";          // 色
        public const string CD_MOKUTEKI = "CD_MOKUTEKI";    // 来店目的コード
        public const string MJ_MOKUTEKI = "MJ_MOKUTEKI";    // 来店目的
        public const string TM_MODORI = "TM_MODORI";        // 受付時戻り予定時間
        public const string MJ_RYUUI = "MJ_RYUUI";          // 留意事項区分
        public const string KN_MEIGISEI = "KN_MEIGISEI";    // 名義カナ姓
        public const string KN_MEIGIMEI = "KN_MEIGIMEI";    // 名義カナ名
        public const string KN_SIYOSEI = "KN_SIYOSEI";      // 使用者カナ姓
        public const string KN_SIYOMEI = "KN_SIYOMEI";      // 使用者カナ名
        public const string MJ_TUNAGARI = "MJ_TUNAGARI";    // 繋がり度
        public const string MJ_JUYO = "MJ_JUYO";            // 重要度
        public const string MJ_SKAOIMG = "MJ_SKAOIMG";      // 顔写真パス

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

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public DataTable GetVisitorInfo(string kaisyaCd, string tenpoCd, int rttId, int chipNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面(SC9L30302)
                      SELECT
                        L310T.CD_RTT,
                        -- L310T.CD_OUTAISC,
                        L310T.CD_TABLENO,
                        L310T.NO_RCHIP,
                        L310T.KB_RCHIP,
                        L301T.CD_RTT,
                        L310T.KB_TSIJI,
                        L301T.KB_THUYO,
                        L225T.CD_RTT,
                        L225T.DT_UKETSIKE,
                        L225T.NO_NOSEIRI,
                        L225T.CD_CSTMR,
                        L225T.KN_MEIGISEI,
                        L225T.KN_MEIGIMEI,
                        -- L225T.KJ_MEIGISEI,
                        -- L225T.KJ_MEIGIMEI,
                        -- L225T.KN_SIYOSEI,
                        -- L225T.KN_SIYOMEI,
                        -- L225T.KJ_SIYOSEI,
                        -- L225T.KJ_SIYOMEI,
                        -- L225T.KJ_TANSCMEI,
                        -- L225T.KJ_TANSCPMEI,
                        -- L225T.MJ_TUNAGARI,
                        -- L225T.MJ_JUYO,
                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.CD_MOKUTEKI,
                        L225T.MJ_MOKUTEKI,
                        L225T.TM_MODORI,
                        L226T.CD_KAOTUTI,
                        L226T.MJ_SKAOIMG,
                        L227T.CD_RTT,
                        L227T.CD_KAOTUTI,
                        T1.DT_TEICYA
                      FROM
                        TVWL310T L310T,
                        TVWL301T L301T,
                        TVWL225T L225T,
                        TVWL226T L226T,
                        TVWL227T L227T,
                        (SELECT
                           L303T.CD_RTT,
                           MAX(L303T.DT_TEICYA) as DT_TEICYA
                         FROM
                           TVWL303T L303T
                         WHERE
                               L303T.CD_RTT    = :rttId
                           AND L303T.CD_KAISYA = :kaisyaCd
                           AND L303T.CD_TENPO  = :tenpoCd
                         GROUP BY L303T.CD_RTT) T1
                      WHERE
                            L310T.CD_RTT     = :rttId
                        AND L310T.CD_KAISYA  = :kaisyaCd
                        AND L310T.CD_TENPO   = :tenpoCd
                        AND L310T.NO_RCHIP   = :chipNo
                        AND L310T.CD_RTT     = L301T.CD_RTT(+)
                        AND L310T.CD_RTT     = L225T.CD_RTT(+)
                        AND L310T.CD_RTT     = T1.CD_RTT(+)
                        AND L225T.CD_RTT     = L227T.CD_RTT(+)
                        AND L227T.CD_KAOTUTI = L226T.CD_KAOTUTI(+)";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":chipNo", chipNo));

                var dt = new DataTable();
                Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.CD_RTT, typeof(int)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.CD_TABLE_NO, typeof(string)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP, typeof(int)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.KB_RAITEN_CHIP, typeof(string)));
                    dt.Columns.Add(new DataColumn(VisitorTenpoInfoT_DTO.KB_TEICYA_SIJI, typeof(string)));
                    dt.Columns.Add(new DataColumn(VisitorStatusT_DTO.KB_THUYO, typeof(string)));
                    dt.Columns.Add(new DataColumn(TeicyaActualHistoryT_DTO.DT_TEICYA, typeof(DateTime)));
                    dt.Columns.Add(new DataColumn(DT_UKETSUKE, typeof(DateTime)));
                    dt.Columns.Add(new DataColumn(NO_NOSEIRI, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_SYASYU, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_COLOR, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_SKAOIMG, typeof(string)));
                    dt.Columns.Add(new DataColumn(CD_MOKUTEKI, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_MOKUTEKI, typeof(string)));
                    dt.Columns.Add(new DataColumn(TM_MODORI, typeof(string)));
                    dt.Columns.Add(new DataColumn(KN_MEIGIMEI, typeof(string)));
                    dt.Columns.Add(new DataColumn(KN_MEIGISEI, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_TUNAGARI, typeof(string)));
                    dt.Columns.Add(new DataColumn(MJ_JUYO, typeof(string)));
                    dt.Columns.Add(new DataColumn(CD_CSTMR, typeof(int)));

                    if (reader.HasRows)
                    {
                        //var cdOutaisc = reader.GetOrdinal(VisitorTenpoInfoT_DTO.CD_OUTAISC);
                        var noTable = reader.GetOrdinal(VisitorTenpoInfoT_DTO.CD_TABLE_NO);
                        var noRchip = reader.GetOrdinal(VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP);
                        var kbRchip = reader.GetOrdinal(VisitorTenpoInfoT_DTO.KB_RAITEN_CHIP);
                        var kbTsiji = reader.GetOrdinal(VisitorTenpoInfoT_DTO.KB_TEICYA_SIJI);
                        var kbThuyo = reader.GetOrdinal(VisitorStatusT_DTO.KB_THUYO);
                        var dtTeicya = reader.GetOrdinal(TeicyaActualHistoryT_DTO.DT_TEICYA);
                        var dtUketsuke = reader.GetOrdinal(DT_UKETSUKE);
                        var noNoseiri = reader.GetOrdinal(NO_NOSEIRI);
                        var mjSyasyu = reader.GetOrdinal(MJ_SYASYU);
                        var mjColor = reader.GetOrdinal(MJ_COLOR);
                        var mjSkaoimg = reader.GetOrdinal(MJ_SKAOIMG);
                        var cdMokuteki = reader.GetOrdinal(CD_MOKUTEKI);
                        var mjMokuteki = reader.GetOrdinal(MJ_MOKUTEKI);
                        var tmModori = reader.GetOrdinal(TM_MODORI);
                        var knMeigimei = reader.GetOrdinal(KN_MEIGIMEI);
                        var knMeigisei = reader.GetOrdinal(KN_MEIGISEI);
                        //var mjTunagari = reader.GetOrdinal(MJ_TUNAGARI);
                        //var mjJuyo = reader.GetOrdinal(MJ_JUYO);
                        var cdCstmr = reader.GetOrdinal(CD_CSTMR);

                        var safeReadString = GenSafeReader<string>(reader, reader.GetString);
                        var safeReadInt = GenSafeReader<int>(reader, reader.GetInt32);
                        var safeReadDateTime = GenSafeReader<DateTime>(reader, reader.GetDateTime);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row[VisitorTenpoInfoT_DTO.CD_RTT] = rttId;
                            //row[VisitorTenpoInfoT_DTO.CD_OUTAISC] = safeReadString(cdOutaisc, string.Empty);
                            row[VisitorTenpoInfoT_DTO.CD_TABLE_NO] = safeReadString(noTable, string.Empty);
                            row[VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP] = safeReadInt(noRchip, 1);
                            row[VisitorTenpoInfoT_DTO.KB_RAITEN_CHIP] = reader.GetString(kbRchip);
                            row[VisitorTenpoInfoT_DTO.KB_TEICYA_SIJI] = safeReadString(kbTsiji, L3Constant.DB.KB_TSIJI.NONE);
                            row[VisitorStatusT_DTO.KB_THUYO] = safeReadString(kbThuyo, L3Constant.DB.KB_THUYO.NECESSARY);
                            row[TeicyaActualHistoryT_DTO.DT_TEICYA] = safeReadDateTime(dtTeicya, DateTime.MinValue);
                            row[DT_UKETSUKE] = safeReadDateTime(dtUketsuke, DateTime.Parse("00:00"));
                            row[NO_NOSEIRI] = safeReadString(noNoseiri, "0000");
                            row[MJ_SYASYU] = safeReadString(mjSyasyu, string.Empty);
                            row[MJ_COLOR] = safeReadString(mjColor, string.Empty);
                            row[MJ_SKAOIMG] = safeReadString(mjSkaoimg, "/image/sc9l30302/NoImage1.png");
                            row[CD_MOKUTEKI] = safeReadString(cdMokuteki, "9");
                            row[MJ_MOKUTEKI] = safeReadString(mjMokuteki, "洗車");
                            row[TM_MODORI] = safeReadString(tmModori, "2359");
                            row[KN_MEIGIMEI] = safeReadString(knMeigimei, string.Empty);
                            row[KN_MEIGISEI] = safeReadString(knMeigisei, string.Empty);
                            row[MJ_TUNAGARI] = ""; //safeReadString(mjTunagari, string.Empty);
                            row[MJ_JUYO] = ""; //safeReadString(mjJuyo, string.Empty);
                            row[CD_CSTMR] = safeReadInt(cdCstmr, 1);
                            dt.Rows.Add(row);
                        }
                    }
                }
                Connection.Close();

                return dt;
            }
        }

        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <returns></returns>
        public DataTable GetStaffData(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();
            DateTime today = DateTime.Now;

            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L311T.CD_KAISYA,
                        L311T.CD_TENPO,
                        L311T.CD_SYAIN,
                        L311T.DT_SCHEDULE,
                        L311T.DT_SCHESTAT,
                        L311T.DT_SCHEEND,
                        L311T.KB_SCHEDULE,
                        L311T.MJ_SCHEDULE,
                        L222M.KJ_SYAINMEI,
                        T1.MAX_SEQ_NO
                      FROM
                        TVWL311T L311T,
                        TVWL222M L222M,
                        (select
                           TVWL311T.CD_SYAIN,
                           MAX(TVWL311T.NO_SEQ) as MAX_SEQ_NO
                         FROM
                           TVWL311T
                         WHERE
                               TVWL311T.CD_KAISYA   = :kaisyaCd
                           AND TVWL311T.CD_TENPO    = :tenpoCd
                           AND TO_DATE(TVWL311T.DT_SCHEDULE) = TO_DATE(:today)
                         GROUP BY
                           TVWL311T.CD_SYAIN) T1
                      WHERE
                            L311T.CD_KAISYA            = :kaisyaCd
                        AND L311T.CD_TENPO             = :tenpoCd
                        AND TO_DATE(L311T.DT_SCHEDULE) = TO_DATE(:today)
                        AND L311T.NO_SEQ               = T1.MAX_SEQ_NO
                        AND L311T.CD_SYAIN             = L222M.CD_SYAIN(+)
                        AND L311T.CD_SYAIN             = T1.CD_SYAIN(+)";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":today", today));

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.CD_KAISYA, typeof(string)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.CD_TENPO, typeof(string)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.CD_SYAIN, typeof(string)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.MJ_SCHEDULE, typeof(string)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.KB_SCHEDULE, typeof(string)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.DT_SCHEDULE, typeof(DateTime)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.DT_SCHEDULE_START, typeof(DateTime)));
                        dt.Columns.Add(new DataColumn(StaffScheduleT_DTO.DT_SCHEDULE_END, typeof(DateTime)));
                        dt.Columns.Add(new DataColumn("KJ_SYAINMEI", typeof(string)));

                        var safeStringReader = GenSafeReader<string>(reader, reader.GetString);
                        var safeIntReader = GenSafeReader<int>(reader, reader.GetInt32);
                        var safeDateTimeReader = GenSafeReader<DateTime>(reader, reader.GetDateTime);

                        var cdSyain = reader.GetOrdinal(StaffScheduleT_DTO.CD_SYAIN);
                        var mjSchedule = reader.GetOrdinal(StaffScheduleT_DTO.MJ_SCHEDULE);
                        var kbSchedule = reader.GetOrdinal(StaffScheduleT_DTO.KB_SCHEDULE);
                        var dtSchedule = reader.GetOrdinal(StaffScheduleT_DTO.DT_SCHEDULE);
                        var dtStart = reader.GetOrdinal(StaffScheduleT_DTO.DT_SCHEDULE_START);
                        var dtEnd = reader.GetOrdinal(StaffScheduleT_DTO.DT_SCHEDULE_END);
                        var kjSyainmei = reader.GetOrdinal("KJ_SYAINMEI");

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row[StaffScheduleT_DTO.CD_KAISYA] = kaisyaCd;
                            row[StaffScheduleT_DTO.CD_TENPO] = tenpoCd;
                            row[StaffScheduleT_DTO.CD_SYAIN] = reader.GetString(cdSyain);
                            row[StaffScheduleT_DTO.KB_SCHEDULE] = safeStringReader(kbSchedule, "1").Trim();
                            row[StaffScheduleT_DTO.MJ_SCHEDULE] = safeStringReader(mjSchedule, string.Empty);
                            row[StaffScheduleT_DTO.DT_SCHEDULE] = reader.GetDateTime(dtSchedule);
                            row[StaffScheduleT_DTO.DT_SCHEDULE_START] = reader.GetDateTime(dtStart);
                            row[StaffScheduleT_DTO.DT_SCHEDULE_END] = reader.GetDateTime(dtEnd);
                            row["KJ_SYAINMEI"] = safeStringReader(kjSyainmei, string.Empty);
                            dt.Rows.Add(row);
                        }
                    }
                }
                cmd.Connection.Close();
            }

            return dt;
        }

        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        public int SetMansekiFlag(string kaisyaCd, string tenpoCd, string areaCd, string kbManseki)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      UPDATE
                        TVWL301M
                      SET
                        KB_MANSEKI = :kbManseki,
                        DT_KOSIN = :now,
                        CD_KSNSYA = :funcId,
                        CD_KSNKINO = :userId
                      WHERE
                            TVWL301M.CD_KAISYA = :cdKaisya
                        AND TVWL301M.CD_TENPO  = :cdTenpo
                        AND TVWL301M.CD_TAREA  = :cdTarea";

                cmd.Parameters.Add(new OracleParameter(":kbManseki", kbManseki));
                cmd.Parameters.Add(new OracleParameter(":now", DateTime.Now));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId));
                cmd.Parameters.Add(new OracleParameter(":funcId", "SC9L30302"));


                cmd.Parameters.Add(new OracleParameter(":cdKaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":cdTenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":cdTarea", areaCd));

                DbTransaction txn = null;
                int count = 0;
                Connection.Open();
                try
                {
                    txn = Connection.BeginTransaction();
                    cmd.Transaction = txn;

                    count = cmd.ExecuteNonQuery();
                    txn.Commit();
                }
                catch (Exception ex)
                {
                    if (txn != null)
                        txn.Rollback();
                }
                Connection.Close();
                return count;
            }
        }

        /// <summary>
        /// テーブルNo設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        public int SetTableNo(string kaisyaCd, string tenpoCd, int rttId, int tableNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      UPDATE
                        TVWL310M
                      SET
                        NO_TABLE = :tableNo,
                        DT_KOSIN = :now,
                        CD_KSNSYA = :funcId,
                        CD_KSNKINO = :userId
                      WHERE
                            TVWL310M.CD_KAISYA = :cdKaisya
                        AND TVWL310M.CD_TENPO  = :cdTenpo
                        AND TVWL310M.CD_RTT    = :rttId";

                cmd.Parameters.Add(new OracleParameter(":tableNo", tableNo));
                cmd.Parameters.Add(new OracleParameter(":now", DateTime.Now));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId));
                cmd.Parameters.Add(new OracleParameter(":funcId", "SC9L30302"));


                cmd.Parameters.Add(new OracleParameter(":cdKaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":cdTenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));

                DbTransaction txn = null;
                int count = 0;
                Connection.Open();
                try
                {
                    txn = Connection.BeginTransaction();
                    cmd.Transaction = txn;

                    count = cmd.ExecuteNonQuery();
                    txn.Commit();
                }
                catch (Exception ex)
                {
                    if (txn != null)
                        txn.Rollback();
                }
                Connection.Close();
                return count;
            }
        }

        /// <summary>
        /// 同伴者顔写真パス取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public DataTable GetCompanionImages(string kaisyaCd, string tenpoCd, int rttId)
        {
            DataTable dt = new DataTable();

            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L227T.CD_RTT,
                        L227T.CD_KAOTUTI,
                        L226T.CD_KAISYA,
                        L226T.CD_TENPO,
                        L226T.CD_KAOTUTI,
                        L226T.MJ_SKAOIMG
                      FROM
                        TVWL227T L227T,
                        TVWL226T L226T
                      WHERE
                            L226T.CD_KAISYA   = :kaisyaCd
                        AND L226T.CD_TENPO    = :tenpoCd
                        AND L227T.CD_RTT      = :rttId
                        AND L227T.CD_KAOTUTI  = L226T.CD_KAOTUTI(+)
                        AND L227T.KB_ZOKUGARA <> '0'";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        dt.Columns.Add(new DataColumn("CD_KAISYA", typeof(string)));
                        dt.Columns.Add(new DataColumn("CD_TENPO", typeof(string)));
                        dt.Columns.Add(new DataColumn("CD_RTT", typeof(int)));
                        dt.Columns.Add(new DataColumn(MJ_SKAOIMG, typeof(string)));

                        var safeStringReader = GenSafeReader<string>(reader, reader.GetString);
                        var safeIntReader = GenSafeReader<int>(reader, reader.GetInt32);
                        var safeDateTimeReader = GenSafeReader<DateTime>(reader, reader.GetDateTime);

                        var cdSkaoimg = reader.GetOrdinal(MJ_SKAOIMG);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row["CD_KAISYA"] = kaisyaCd;
                            row["CD_TENPO"] = tenpoCd;
                            row["CD_RTT"] = rttId;
                            row[MJ_SKAOIMG] = reader.GetString(cdSkaoimg);
                            dt.Rows.Add(row);
                        }
                    }
                }
                cmd.Connection.Close();
            }

            return dt;
        }

        /// <summary>
        /// 留意事項取得
        /// </summary>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public DataTable GetNotes(string kaisyaCd, string tenpoCd, int cstmrCd)
        {
            DataTable dt = new DataTable();

            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L012M.CD_KAISYA,
                        L012M.CD_TENPO,
                        L012M.CD_CSTMR,
                        L012M.MJ_RYUUI
                      FROM
                        TVWL012M L012M
                      WHERE
                            L012M.CD_KAISYA = :kaisyaCd
                        AND L012M.CD_TENPO  = :tenpoCd
                        AND L012M.CD_CSTMR  = :cstmrCd";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":cstmrCd", cstmrCd));

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        dt.Columns.Add(new DataColumn("CD_KAISYA", typeof(string)));
                        dt.Columns.Add(new DataColumn("CD_TENPO", typeof(string)));
                        dt.Columns.Add(new DataColumn(CD_CSTMR, typeof(int)));
                        dt.Columns.Add(new DataColumn(MJ_RYUUI, typeof(string)));

                        var safeStringReader = GenSafeReader<string>(reader, reader.GetString);
                        var safeIntReader = GenSafeReader<int>(reader, reader.GetInt32);
                        var safeDateTimeReader = GenSafeReader<DateTime>(reader, reader.GetDateTime);

                        var mjRyuui = reader.GetOrdinal(MJ_RYUUI);

                        while (reader.Read())
                        {
                            var row = dt.NewRow();
                            row["CD_KAISYA"] = kaisyaCd;
                            row["CD_TENPO"] = tenpoCd;
                            row[CD_CSTMR] = cstmrCd;
                            row[MJ_RYUUI] = reader.GetString(mjRyuui);
                            dt.Rows.Add(row);
                        }
                    }
                }
                cmd.Connection.Close();
            }

            return dt;
        }

        /// <summary>
        /// チップ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        /// <remarks>論理削除</remarks>
        public int DeleteChip(string kaisyaCd, string tenpoCd, int rttId, int chipNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      UPDATE
                        TVWL310T
                      SET
                        KB_DELETE = :kbDelete,
                        DT_KOSIN = :now,
                        CD_KSNSYA = :funcId,
                        CD_KSNKINO = :userId
                      WHERE
                            TVWL310T.CD_KAISYA = :cdKaisya
                        AND TVWL310T.CD_TENPO  = :cdTenpo
                        AND TVWL310T.CD_RTT    = :rttId
                        AND TVWL310T.NO_RCHIP  = :chipNo";

                cmd.Parameters.Add(new OracleParameter(":now", DateTime.Now));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId.Split('@')[0]));
                cmd.Parameters.Add(new OracleParameter(":funcId", "SC9L30302"));

                cmd.Parameters.Add(new OracleParameter(":cdKaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":cdTenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":chipNo", chipNo));
                cmd.Parameters.Add(new OracleParameter(":kbDelete", L3Constant.DB.KB_DELETE.DELETE));

                DbTransaction txn = null;
                int count = 0;
                Connection.Open();
                try
                {
                    txn = Connection.BeginTransaction();
                    cmd.Transaction = txn;

                    count = cmd.ExecuteNonQuery();
                    txn.Commit();
                }
                catch (Exception ex)
                {
                    if (txn != null)
                        txn.Rollback();
                }
                Connection.Close();
                return count;
            }
        }
    }
}

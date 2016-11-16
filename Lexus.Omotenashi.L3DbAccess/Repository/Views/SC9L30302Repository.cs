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
                Fill(dt, cmd);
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
        public const string MJ_SKAOIMG = "MJ_SKAOIMG";      // 顔写真パス
        public const string KJ_KYYOBIT1 = "KJ_KYYOBIT1"; 
        public const string KJ_KYAYOBI1 = "KJ_KYAYOBI1";
        public const string KJ_KYYOBIT2 = "KJ_KYYOBIT2";
        public const string KJ_KYAYOBI2 = "KJ_KYAYOBI2";
        public const string MJ_RTMEMO = "MJ_RTMEMO";        // 来店メモ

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
            public int CD_RTT { get; set; }
            public int CD_TABLENO { get; set; }
            public int NO_RCHIP { get; set; }
            public string KB_RCHIP { get; set; }
            public string KB_TSIJI { get; set; }
            public string KB_THUYO { get; set; }
            public DateTime DT_UKETSIKE { get; set; }
            public int NO_NOSEIRI { get; set; }
            public int CD_CSTMR { get; set; }
            public string KN_MEIGISEI { get; set; }
            public string KN_MEIGIMEI { get; set; }
            public string MJ_SYASYU { get; set; }
            public string MJ_COLOR { get; set; }
            public string CD_MOKUTEKI { get; set; }
            public string MJ_MOKUTEKI { get; set; }
            public string TM_MODORI { get; set; }
            public string CD_KAOTUTI { get; set; }
            public string MJ_SKAOIMG { get; set; }
            public DateTime DT_TEICYA { get; set; }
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
                        L310T.CD_TABLENO,
                        L310T.NO_RCHIP,
                        L310T.CD_CSTMR,
                        L310T.KB_RCHIP,
                        L310T.KB_TSIJI,
                        L310T.KB_DELETE,

                        L301T.CD_RTT,
                        L301T.KB_THUYO,
                        
                        L225T.CD_RTT,
                        L225T.DT_UKETSIKE,
                        L225T.NO_NOSEIRI,
                        L225T.CD_CSTMR,
                        L225T.KN_MEIGISEI,
                        L225T.KN_MEIGIMEI,
                        L225T.KJ_KYYOBIT1,
                        L225T.KJ_KYAYOBI1,
                        L225T.KJ_KYYOBIT2,
                        L225T.KJ_KYAYOBI2,
                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.CD_MOKUTEKI,
                        L225T.MJ_MOKUTEKI,
                        L225T.CD_TODOID,
                        L225T.FG_RYUUI,
                        L225T.FG_TOKUBETU,
                        L225T.FG_TANJYOBI,
                        L225T.TM_MODORI,
                        L225T.CD_OUTAISC,

                        L222M.CD_SYAIN,
                        L222M.KJ_SYAINMEI,
                        
                        L010T.CD_CSTMR,
                        L010T.KB_SEX,
                        L010T.MJ_SKAOIMG,
                        L010T.MJ_RTMEMO
                      FROM
                        TVWL010T L010T,
                        TVWL310T L310T,
                        TVWL301T L301T,
                        TVWL222M L222M,
                        TVWL225T L225T,
                        TVWL226T L226T,
                        TVWL227T L227T
                      WHERE
                            L310T.CD_RTT     = :rttId
                        AND L310T.CD_KAISYA  = :kaisyaCd
                        AND L310T.CD_TENPO   = :tenpoCd
                        AND L310T.NO_RCHIP   = :chipNo
                        AND L310T.KB_DELETE  = :kbDelete
                        AND L310T.CD_RTT     = L301T.CD_RTT(+)
                        AND L310T.CD_RTT     = L225T.CD_RTT(+)
                        AND L310T.CD_CSTMR   = L010T.CD_CSTMR(+)
                        AND L225T.CD_OUTAISC = L222M.CD_SYAIN(+)";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":chipNo", chipNo));
                cmd.Parameters.Add(new OracleParameter(":kbDelete", L3Constant.DB.KB_DELETE.NO_DELETE));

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
            DataTable dt = new DataTable();
            DateTime today = DateTime.Now;

            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L222M.CD_KAISYA,
                        L222M.CD_TENPO,
                        L222M.CD_SYAIN,
                        L222M.KJ_SYAINMEI,
                        T2.DT_SCHEDULE,
                        T2.DT_SCHESTAT,
                        T2.DT_SCHEEND,
                        T2.KB_SCHEDULE,
                        T2.MJ_SCHEDULE
                      FROM
                        TVWL222M L222M,
                        (SELECT
                          L222M.CD_KAISYA,
                          L222M.CD_TENPO,
                          L222M.CD_SYAIN,
                          L222M.KJ_SYAINMEI,
                          L311T.CD_KAISYA,
                          L311T.CD_TENPO,
                          L311T.DT_SCHEDULE,
                          L311T.DT_SCHESTAT,
                          L311T.DT_SCHEEND,
                          L311T.KB_SCHEDULE,
                          L311T.MJ_SCHEDULE,
                          T1.MAX_SEQ_NO
                        FROM
                          TVWL222M L222M,
                          TVWL311T L311T,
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
                               L222M.CD_KAISYA            = :kaisyaCd
                           AND L222M.CD_TENPO             = :tenpoCd
                           AND L222M.CD_SYAIN             = L311T.CD_SYAIN(+)
                           AND L311T.NO_SEQ               = T1.MAX_SEQ_NO
                           AND TO_DATE(L311T.DT_SCHEDULE) = TO_DATE(:today)) T2
                       WHERE
                         L222M.CD_SYAIN = T2.CD_SYAIN(+)";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":today", today));

                Fill(dt, cmd);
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

                int count = 0;
                count = ExecuteNonQuery(cmd);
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
                count = ExecuteNonQuery(cmd);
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

                using (var reader = ExecuteReader(cmd))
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

                Fill(dt, cmd);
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

                int count = 0;
                count = ExecuteNonQuery(cmd);
                return count;
            }
        }
    }
}

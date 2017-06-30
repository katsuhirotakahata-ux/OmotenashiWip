using System.Data;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30328Repository _SC9L30328 = null;
        public ISC9L30328Repository SC9L30328
        {
            get { return _SC9L30328 ?? (_SC9L30328 = DbProxy<ISC9L30328Repository>.Create(new SC9L30328Repository(this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30328Repository : L3BaseRepository, ISC9L30328Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30328Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 最大収容組数表示区分の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>最大収容組数表示区分の値</returns>
        public SC9L30328_DISPCAPA_DTO GetKbDispcapa(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 店内利用状況詳細(SC9L30328)
                SELECT
                  KB_DISPCAPA
                FROM
                  TVWL301M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_TAREA  = :CD_TAREA";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_TAREA", tAreaCd);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            var dto = new SC9L30328_DISPCAPA_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// テーブル人数の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブル人数の値</returns>
        public SC9L30328_NOPEOPLE_DTO GetNoPeople(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 店内利用状況詳細(SC9L30328)
                SELECT
                  NO_PEOPLE
                FROM
                  TVWL302M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_TAREA  = :CD_TAREA
                GROUP BY
                    NO_PEOPLE";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_TAREA", tAreaCd);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            var dto = new SC9L30328_NOPEOPLE_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        public int UpdateKbManseki(TenpoAreaM_DTO dto)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 店内利用状況詳細(SC9L30328)
                UPDATE
                  TVWL301M
                SET
                  KB_MANSEKI    = :KB_MANSEKI,
                  DT_KOSIN      = SYSTIMESTAMP,
                  CD_KSNSYA     = :CD_KSNSYA,
                  CD_KSNKINO    = :CD_KSNKINO
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_TAREA  = :CD_TAREA";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_TAREA", dto.CdTarea);

            cmd.Add(":KB_MANSEKI", dto.KbManseki);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            int ret = this.ExecuteNonQuery(cmd);

            return ret;
        }

        #endregion

    }
}

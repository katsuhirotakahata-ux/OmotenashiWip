using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30403Repository _SC9L30403 = null;
        public ISC9L30403Repository SC9L30403
        {
            get { return _SC9L30403 ?? (_SC9L30403 = new SC9L30403Repository(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30403Repository : L3BaseRepository, ISC9L30403Repository
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30403";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30403Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 駐車不可台数情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>駐車不可台数取得DTOリスト</returns>
        public List<SC9L30403_DTO> GetNuDisableInfo(string kaisyaCd, string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車不可台数設定(SC9L30403)
                SELECT
                  CD_PAREA,
                  MJ_PANAMEP,
                  NU_CAPACITY,
                  NU_DISABLE
                FROM
                  TVWL306M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO = :CD_TENPO
                ORDER BY
                  NU_PAREAORD";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);

            DataTable dt = new DataTable();
            Fill(dt, cmd);

            List<SC9L30403_DTO> list = new List<SC9L30403_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30403_DTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 駐車不可台数の更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="pareaCd">駐車エリアコード</param>
        /// <param name="disableNumber">駐車不可台数</param>
        public void UpdatePAreaM(string kaisyaCd, string tenpoCd, string pareaCd, int disableNumber)
        {
            var cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車不可台数設定画面(SC9L30403)
                UPDATE
                  TVWL306M
                SET
                  NU_DISABLE      = :NU_DISABLE,
                  DT_KOSIN        = SYSTIMESTAMP,
                  CD_KSNSYA       = :CD_KSNSYA,
                  CD_KSNKINO      = :CD_KSNKINO
                WHERE
                      CD_KAISYA   = :CD_KAISYA
                  AND CD_TENPO    = :CD_TENPO
                  AND CD_PAREA    = :CD_PAREA
                  AND NU_DISABLE <> :NU_DISABLE";

            cmd.Add(":NU_DISABLE", disableNumber);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", FUNC_ID);

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_PAREA", pareaCd);
            
            ExecuteNonQuery(cmd);
        }
        #endregion
    }
}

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
        private ISC9L30405Repository _SC9L30405 = null;
        public ISC9L30405Repository SC9L30405
        {
            get { return _SC9L30405 ?? (_SC9L30405 = new SC9L30405Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30405Repository : L3BaseRepository, ISC9L30405Repository
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30405";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30405Repository(L3DbAccessContext context)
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
        /// <param name="NoNoseiri">登録NO整理番号</param>
        /// <returns>取得リスト</returns>
        public List<SC9L30405_DTO> GetViechleInfo(string kaisyaCd, string tenpoCd, string NoNoseiri)
        {
            var cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 車両検索結果一覧(SC9L30405)
                SELECT
                  CD_VCL,
                  KJ_RIKUSIM,
                  KB_NOSYASYU,
                  CD_NOGYOTAI,
                  NO_NOSEIRI,
                  KJ_OKYAKUM,
                  MJ_SYASYU,
                  MJ_COLOR
                FROM
                  TVWL225T
                WHERE
                      CD_KAISYA  = :CD_KAISYA
                  AND CD_TENPO   = :CD_TENPO
                  AND NO_NOSEIRI = :NO_NOSEIRI";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":NO_NOSEIRI", NoNoseiri);

            DataTable dt = new DataTable();
            Fill(dt, cmd);

            List<SC9L30405_DTO> list = new List<SC9L30405_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30405_DTO>(list, dt);

            return list;
        }
        #endregion
    }
}

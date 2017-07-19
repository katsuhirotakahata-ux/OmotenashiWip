using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30909Repository _IC9L30909 = null;
        public IC9L30909Repository IC9L30909
        {
            get { return _IC9L30909 ?? (_IC9L30909 = new IC9L30909Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30909_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30909Repository : BaseRepository, IIC9L30909Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30909Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 洗車拭上実績登録する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="statusCd">ステータスコード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        public int UpdateCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string statusCd, string syainCd)
        {
            int result = 0;
            return result;
        }

        #endregion
    }
}

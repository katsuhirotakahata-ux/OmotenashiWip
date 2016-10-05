using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IFのデータアクセスクラス
    /// </summary>
    class IC9L20134Repository : BaseRepository, IIC9L20134Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20134Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// お出迎え担当スタッフ情報を更新
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <param name="welcomeStaffName">お出迎えスタッフ名</param>
        /// <returns></returns>
        public int UpdateWelcomeStaffInfo(decimal notifyVisitId, string welcomeStaffCode, string welcomeStaffName) 
        {
            return 0;
        }
        #endregion
    }
}

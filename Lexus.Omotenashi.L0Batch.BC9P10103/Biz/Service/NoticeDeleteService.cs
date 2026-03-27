using Lexus.Omotenashi.BC9L09903.Repository.DTO;
using Lexus.Omotenashi.BC9L09903Biz.Models;
using Lexus.Omotenashi.BC9P10103Biz.Interface;
using Lexus.Omotenashi.BC9P10103DbAccess;
using Lexus.Omotenashi.Common.MVCUtil;
using System.Collections.Generic;

namespace Lexus.Omotenashi.BC9P10103Biz.Service
{
    #region サービスコンテキスト
    public partial class BC9P10103ServiceContext : BaseServiceContext
    {
        private INoticeDeleteService _NoticeDeleteService = null;
        public INoticeDeleteService NoticeDeleteService
        {
            get { return _NoticeDeleteService ?? (_NoticeDeleteService = new NoticeDeleteService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9P10103Biz.Service
{
    public class NoticeDeleteService : BaseService<BC9P10103ServiceContext, BC9P10103DbAccessContext>, INoticeDeleteService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public NoticeDeleteService(BC9P10103ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 対象の通知コード取得
        /// </summary>
        /// <param name="days">経過日数</param>
        /// <returns>終了コード</returns>
        public List<string> GetCdTuti(string days)
        {

            // 対象の通知コードを取得する
            List<string> target = DbContext.NoticeDelete.GetCdTuti(days);

            return target;
        }

        /// <summary>
        ///  通知情報テーブルデータを削除
        /// </summary>
        /// <param name="days">経過日数</param>
        public void DeleteTable(string days)
        {
            // もしコネクションが閉じている場合はオープンする
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }

            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    DbContext.NoticeDelete.DeleteTVWL701T(days);
                    DbContext.NoticeDelete.DeleteTVWL704T();
                    DbContext.NoticeDelete.DeleteTVWL706T();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}

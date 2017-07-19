using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SyameiService : BaseService<L0ServiceContext, L0DbAccessContext>, ISyameiService
    {

        #region コンストラクタ
        public SyameiService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// 車名情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// </sammary>
        public List<SyameiModel> GetSyamei(string kaisyaCd)
        {
            // kaisyaCd, tenpoCd, gmblockCdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            
            // DBアクセス層の呼び出し
            DataTable syameiList = this.DbContext.Syamei.GetSyamei(kaisyaCd);

            // レコード件数分モデルに格納する
            List<SyameiModel> list = new List<SyameiModel>();
            foreach (DataRow item in syameiList.Rows)
            {
                SyameiModel SyameiModel = new SyameiModel
                {
                    carName = item["KJ_SYAMEKNJ"].ToString(),
                    carGrade = item["KN_MEISYOU"].ToString(),
                    carColor = item["KN_HINMEI"].ToString()
                };
                list.Add(SyameiModel);
            }

            return list;
        }
        #endregion
    }
}

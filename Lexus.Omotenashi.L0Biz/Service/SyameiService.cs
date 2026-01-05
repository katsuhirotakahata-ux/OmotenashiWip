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
using Lexus.Omotenashi.Common.Util;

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
        public List<SyameiModel> GetSyamei(string kaisyaCd, string tenpoCd)
        {
            // kaisyaCd, tenpoCd, gmblockCdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }

            // レクサスか判定
            // おもてなし-1004 y.abe 2019/06/04 START
            //bool isLexus = IsLexus(kaisyaCd, tenpoCd);
            bool isLexus = this.ServiceContext.StoreTypeService.IsLexus(kaisyaCd, tenpoCd, this.ServiceContext.HanbaitenCd);
            // おもてなし-1004 y.abe 2019/06/04 END

            // DBアクセス層の呼び出し
            DataTable syameiList = this.DbContext.Syamei.GetSyamei(kaisyaCd, isLexus);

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

        #region 非公開関数
        // おもてなし-1004 y.abe 2019/06/04 START
        ///// <summary>
        ///// レクサス店か判定する
        ///// </summary>
        ///// <param name="cdKaisya">会社コード</param>
        ///// <param name="cdTenpo">店舗コード</param>
        ///// <returns>True:レクサス店 False:レクサス店以外</returns>
        //private bool IsLexus(string cdKaisya, string cdTenpo)
        //{
        //    try
        //    {
        //        TBV0201MDTO dto = this.DbContext.Syamei.GetKyotuTenpoDb(cdKaisya, cdTenpo);

        //        if (dto == null) return false;

        //        if (!string.IsNullOrWhiteSpace(dto.CdLexhan) && dto.KbDuoTenpo == "6")
        //        {
        //            return true;
        //        }

        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        // 例外発生時、引数の情報とエラー内容をログに出力
        //        Log.Error(string.Format("SyameiService.IsLexus Param cdKaisya:{0} cdTenpo:{1}", cdKaisya, cdTenpo));
        //        Log.Error(ex.Message);
        //        Log.Error(ex.StackTrace);

        //        throw;
        //    }
        //}
        // おもてなし-1004 y.abe 2019/06/04 END
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.MC9L30343Biz.Models;
using Lexus.Omotenashi.MC9L30343Biz.Interface;
using Lexus.Omotenashi.MC9L30343Biz.Service;
using Lexus.Omotenashi.MC9L30343DbAccess;
using Lexus.Omotenashi.MC9L30343.Repository.DTO;

namespace Lexus.Omotenashi.MC9L30343Biz.Service
{
    #region サービスコンテキスト
    public partial class MC9L30343ServiceContext : BaseServiceContext
    {
        private ITenpoOutRegistrationService _TenpoOut = null;
        public ITenpoOutRegistrationService TenpoOut
        {
            get { return _TenpoOut ?? (_TenpoOut = new TenpoOutRegistrationService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.MC9L30343Biz.Service
{
    public class TenpoOutRegistrationService : BaseService<MC9L30343ServiceContext, MC9L30343DbAccessContext>, ITenpoOutRegistrationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TenpoOutRegistrationService(MC9L30343ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        //private readonly string FUNC_ID = "MC9L30901";

        #endregion
        /// <summary>
        /// 退店リスト取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="execDateTime">処理日時</param>
        /// <param name="tenpoOutDateTime">退店日時</param>
        /// <returns>終了コード</returns>
        public MC9L30343Model GetTaitenCstmr(string kaisyaCd, string tenpoCd)
        {

            // モデル初期化
            MC9L30343Model model = new MC9L30343Model();

            // 退店対象のリストを取得する
            List<MC9L30343DTO> target = DbContext.TenpoOut.GetTaitenCstmr(kaisyaCd, tenpoCd);


            // 退店処理開始
            for (int i = 0; i < target.Count; i++)
            {
                MC9L30343Cstmr cstmr = new MC9L30343Cstmr();
                cstmr.cdRtt = target[i].cdRtt;
                cstmr.kbChip = target[i].kbChip;
                cstmr.noChip = target[i].noChip;
                cstmr.cstmrId = target[i].cstmrId;
                model.list.Add(cstmr);
            }

            return model;
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="execDateTime">処理日時</param>
        /// <param name="tenpoOutDateTime">退店日時</param>
        /// <returns>終了コード</returns>
        public int SetTaiten(string cdKaisya, string cdTenpo, MC9L30343Cstmr cstmr)
        {
            // 退店登録
            return this.DbContext.TenpoOut.SetTaiten(cdKaisya, cdTenpo, cstmr.cdRtt, cstmr.kbChip, cstmr.noChip);
        }

        /// <summary>
        /// TVWL307Tのデータを削除
        /// </summary>
        public void DeleteTVWL307T()
        {
            this.DbContext.TenpoOut.DeleteTVWL307T();
        }

        /// <summary>
        /// TVWL313Tのデータを削除
        /// </summary>
        public void DeleteTVWL313T()
        {
            this.DbContext.TenpoOut.DeleteTVWL313T();
        }

        /// <summary>
        /// TVWL318Tのデータを削除
        /// </summary>
        public void DeleteTVWL318T()
        {
            this.DbContext.TenpoOut.DeleteTVWL318T();
        }

        /// <summary>
        /// TVWL021Tのデータを削除
        /// </summary>
        public void DeleteTVWL021T()
        {
            this.DbContext.TenpoOut.DeleteTVWL021T();
        }

        /// <summary>
        /// TVWL022Tのデータを削除
        /// </summary>
        public void DeleteTVWL022T()
        {
            this.DbContext.TenpoOut.DeleteTVWL022T();
        }

        /// <summary>
        /// TVWL310Tのデータを削除
        /// </summary>
        public void DeleteTVWL310T()
        {
            this.DbContext.TenpoOut.DeleteTVWL310T();
        }

        /// <summary>
        /// 最終来店日登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>終了コード</returns>
        public int SetLraiten(string cdKaisya, string cdTenpo)
        {
            List<string> cstmrIdList =this.DbContext.TenpoOut.GetCstmrIdList(cdKaisya, cdTenpo);
            if (cstmrIdList != null && cstmrIdList.Count > 0) { 
                return this.DbContext.TenpoOut.UpdateLraiten(cdKaisya,cstmrIdList);
            }
            return 0;
        }
    }
}

using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09818Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09818Service
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09818Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 来店目的を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public L09818_MokutekiDate GetMokutekiMasterDisp(string cdKaisya, string cdTenpo)
        {
            List<SC9L09818_DTO> DTOMokuteki = this.DbContext.SC9L09818.GetMokutekiMaster(cdKaisya, cdTenpo);

            // データをモデルに詰める
            L09818_MokutekiDate actionList = new L09818_MokutekiDate();

            actionList.SetRepository(DTOMokuteki);

            return actionList;
        }



        #region 
        /// <summary>
        /// 来店目的マスタへ登録する
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="mokutekiList">更新する来店目的情報のリスト</param>
        /// <returns>表示来店目的マスタリスト</returns>
        public void SetMokuteki(string cdKaisya, string cdTenpo, List<SC9L09818ModelMokuteki> mokutekiList)
        {

            // もしコネクションが閉じている場合はオープンする
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }

            // トランザクション開始
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    // 来店目的コードが100以上の来店目的を削除
                    DbContext.SC9L09818.DeleteMokutekiMaster(cdKaisya, cdTenpo, transaction);

                    List<SC9L09818DTO_TVWL221M> dto = new List<SC9L09818DTO_TVWL221M>();

                    foreach (var item in mokutekiList)
                    {
                        // 来店目的コードが100以上の場合DTOにセットする
                        if (int.Parse(item.cdMokuteki) > 99)
                        {
                            dto.Add(new SC9L09818DTO_TVWL221M()
                            {
                                cdKaisya = cdKaisya,
                                cdTenpo = cdTenpo,
                                cdMokuteki = item.cdMokuteki,
                                mjMokuteki = item.mjMokuteki,
                                knMokuteki = item.knMokuteki,
                                mjRsiyo = item.mjRsiyo,
                                mjWrsiyo = item.mjWrsiyo,
                                mjSiyo = item.mjSiyo,
                                mjSrsiyo = item.mjSrsiyo,
                                dispOrder = item.dispOrder,
                                kbMemo = item.kbMemo
                            });
                        }
                        // 来店目的コードが99以下の来店目的を更新
                        else
                        {
                            DbContext.SC9L09818.UpdateMokutekiMaster(cdKaisya, cdTenpo, item.cdMokuteki, int.Parse(item.dispOrder), item.knMokuteki, transaction);
                        }
                    }

                    // 来店目的コードが100以上の来店目的を挿入
                    DbContext.SC9L09818.InsertMokutekiMaster(dto, transaction);

                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw e;
                }
            }
        }
        #endregion
    }

    #endregion
}
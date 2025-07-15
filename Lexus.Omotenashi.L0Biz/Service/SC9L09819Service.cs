using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// インカム通知設定サービス
    /// </summary>
    public class SC9L09819Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09819Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        /// <returns></returns>
        public SC9L09819Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// インカム通知設定一覧取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        public List<SC9L09819IncomeMasterList> GetIncomeMasterList(string cdKaisya, string cdTenpo, string ltcFlg)
        {
            List<SC9L09819DTO> DTOMokuteki = this.DbContext.SC9L09819.GetIncomeMaster(cdKaisya, cdTenpo, ltcFlg);

            List<SC9L09819IncomeMasterList> IncomeList = new List<SC9L09819IncomeMasterList>();
            
            if (DTOMokuteki != null && DTOMokuteki.Count > 0)
            {
                for (int i = 0; i < DTOMokuteki.Count; i++)
                {
                    SC9L09819IncomeMasterList data = new SC9L09819IncomeMasterList();
                    data.CdIncome = DTOMokuteki[i].cdIncome;
                    data.MjText = DTOMokuteki[i].mjText;
                    data.MjSiyo = DTOMokuteki[i].mjSiyo; 
                    data.Chime = DTOMokuteki[i].chime;
                    data.ChimeLtc = DTOMokuteki[i].chimeLtc ?? "";
                    data.NoticeText = DTOMokuteki[i].noticeText;
                    IncomeList.Add(data);
                }
            }

            return IncomeList;
        }

        /// <summary>
        /// インカム通知設定更新
        /// <summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <param name="funcId">機能ID</param>
        /// <param name="incomeMasterList">更新するインカム通知設定リスト</param>
        /// <returns></returns>
        public void SetIncomeMaster(string cdKaisya, string cdTenpo, string ltcFlg, string funcId, List<SC9L09819IncomeMasterList> incomeMasterList)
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
                    foreach (var item in incomeMasterList)
                    {
                        DbContext.SC9L09819.UpdateIncomeMaster(cdKaisya, cdTenpo, item.CdIncome,
                                                                 item.MjSiyo, item.Chime, item.ChimeLtc,
                                                                 item.NoticeText, funcId, ltcFlg);
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw e;
                }
            }

        }
    }
}

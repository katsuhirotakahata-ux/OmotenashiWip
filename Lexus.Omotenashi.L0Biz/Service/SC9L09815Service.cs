using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L09815_その他目的入力補助画面サービス
    /// </summary>
    public class SC9L09815Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09815Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09815Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// その他目的情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的情報リスト</returns>
        public List<SC9L09815SonotaMokuteki> GetSonotaMokutekiList(string cdKaisya, string cdTenpo)
        {
            // その他目的情報取得
            DataTable goyoumeiInfo = this.DbContext.SC9L09815.GetSonoteMokutekiInfoList(cdKaisya, cdTenpo);

            List<SC9L09815SonotaMokuteki> list = new List<SC9L09815SonotaMokuteki>();

            if (goyoumeiInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, goyoumeiInfo);
            }

            return list;
        }

        /// <summary>
        /// その他目的情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public void DeleteSonotaMokutekiInfo(string cdKaisya, string cdTenpo)
        {
            // その他目的入力補助マスタを削除
            DbContext.SC9L09815.DeleteSonotaMokutekiMaster(cdKaisya, cdTenpo);
        }

        /// <summary>
        /// その他目的情報をマスタへ作成する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">その他目的リスト</param>
        public void CreateSonotaMokutekiInfo(string cdKaisya, string cdTenpo, List<SC9L09815SonotaMokuteki> targetList)
        {
            if (targetList == null)
            {
                return;
            }

            bool isCreate = false;
            targetList = targetList.OrderByDescending(o => o.CdSMokuteki).ToList();
            foreach (var item in targetList)
            {
                isCreate = false;
                if (string.IsNullOrWhiteSpace(item.CdSMokuteki))
                {
                    // 新規追加の場合
                    isCreate = true;
                }

                if (isCreate)
                {
                    // その他目的コード作成
                    string cdSMokuteki = DbContext.SC9L09815.GetCdSMokuteki(cdKaisya, cdTenpo);
                    DbContext.SC9L09815.CreateSonotaMokutekiMaster(cdKaisya, cdTenpo, cdSMokuteki, item.MjText, item.MjValue, item.CdSort);
                }
                else
                {
                    // 更新
                    DbContext.SC9L09815.CreateSonotaMokutekiMaster(cdKaisya, cdTenpo, item.CdSMokuteki, item.MjText, item.MjValue, item.CdSort);
                }
            }
        }
        #endregion

        #region 非公開関数

        #endregion
    }
}

using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class GetRiyouHanbaitenMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetRiyouHanbaitenMasterService
    {
        public GetRiyouHanbaitenMasterService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 利用販売店テーブルから設定値を取得する。
        /// </summary>
        /// <param name="key">取得対象カラム</param>
        /// <returns>設定値</returns>
        public Dictionary<string, object> GetConfigValue(string key)
        {
            Log.Info(string.Format(MethodBase.GetCurrentMethod().Name, "取得開始. HanbaitenCd:{0}, key:{1}", this.ServiceContext.HanbaitenCd, key));
            try
            {
                //利用販売店マスタ取得
                DataTable date = this.DbContext.GetRiyouHanbaitenMasterRepository.Get_TVWL049M_key(key);

                //設定値の存在チェック
                if (date == null)
                {
                    throw new Exception(string.Format(MethodBase.GetCurrentMethod().Name, "設定値存在エラー"));
                }

                //設定値を返す
                var result = new Dictionary<string, object>();
                foreach (DataColumn col in date.Columns)
                {
                    result[col.ColumnName] = date.Rows[0][col];
                }
                Log.Info(string.Format(MethodBase.GetCurrentMethod().Name, "取得終了. HanbaitenCd:{0}, key:{1}", this.ServiceContext.HanbaitenCd, key));
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(string.Format(MethodBase.GetCurrentMethod().Name, "取得失敗. HanbaitenCd:{0}, key:{1}", this.ServiceContext.HanbaitenCd, key + ex.Message));
                throw;
            }

        }

        /// <summary>
        /// 利用店舗マスタから店舗コードを取得
        /// </summary>
        /// <returns>店舗コード</returns>
        public string[] GetConfigTenpoValue()
        {
            Log.Info(string.Format(MethodBase.GetCurrentMethod().Name, "取得開始. HanbaitenCd:{0}, key:{1}", this.ServiceContext.HanbaitenCd));
            try
            {
                //利用販売店マスタ取得
                var date = this.DbContext.GetRiyouHanbaitenMasterRepository.Get_TVWL050M_Tenpo();

                //店舗コードの存在チェック
                if (date.Rows.Count == 0)
                {
                    throw new Exception(string.Format(MethodBase.GetCurrentMethod().Name, "店舗コード存在エラー"));
                }

                var result = date.AsEnumerable()
                  .Select(r => r.Field<string>("CD_TENPO"))
                  .Where(s => !string.IsNullOrEmpty(s))
                  .ToArray();

                //設定値を返す
                Log.Info(string.Format(MethodBase.GetCurrentMethod().Name, "取得終了. HanbaitenCd:{0}", this.ServiceContext.HanbaitenCd));
                return result;

            }
            catch (Exception ex)
            {
                Log.Error(string.Format(MethodBase.GetCurrentMethod().Name, "取得失敗. HanbaitenCd:{0}, key:{1}", this.ServiceContext.HanbaitenCd + ex.Message));
                throw;
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909Biz;
using Lexus.Omotenashi.BC9L09909Biz.Models;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909Common.MVCUtil;
using Lexus.Omotenashi.BC9L09909Common.Util;
using Lexus.Omotenashi.BC9L09909Biz.Interface;
using Lexus.Omotenashi.BC9L09909Biz.Service;
using Lexus.Omotenashi.BC9L09909DBAccess;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09909Biz
{
    #region サービスコンテキスト
    public partial class BC9L09909ServiceContext : BaseServiceContext
    {
        private IGetSettingMasterService _SettingMaster = null;
        public IGetSettingMasterService SettingMaster
        {
            get { return _SettingMaster ?? (_SettingMaster = BizProxy<IGetSettingMasterService>.Create(new GetSettingMasterService(this))); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09909Biz.Service
{
    public class GetSettingMasterService : BaseService<BC9L09909ServiceContext, BC9L09909DbAccessContext>, IGetSettingMasterService
    {
        // 店舗コードの項目長定義
        const int tenpoItemLength = 3;
        const int settingValueMaxLength = 20;

        #region コンストラクタ
        public GetSettingMasterService(BC9L09909ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// 設定値マスタより業務ブロック単位の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// </sammary>
        public List<SettingMasterModel> GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd)
        {
            // kaisyaCd, tenpoCd, gmblockCdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(gmblockCd))
            {
                throw new ArgumentException("gmblockCd");
            }
            // 店舗コード桁合わせ
            string changedTenpoCd = tenpoCd.PadRight(tenpoItemLength);

            // DBアクセス層の呼び出し
            var settingmasterList = this.DbContext.SettingMaster.GetSettingMaster(kaisyaCd, changedTenpoCd, gmblockCd);

            // レコード件数分モデルに格納する
            List<SettingMasterModel> list = new List<SettingMasterModel>();
            foreach (SettingMasterDTO dto in settingmasterList)
            {
                SettingMasterModel SettingMasterModel = new SettingMasterModel
                {
                    SettingCode = dto.SettingCode,
                    SettingKey = dto.SettingKey,
                    SettingValue = dto.SettingValue
                };
                list.Add(SettingMasterModel);
            }
            return list;
        }
        /// <sammary>
        /// 設定値マスタより一意の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// </sammary>
        public SettingMasterModel GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd)
        {
            // kaisyaCd, tenpoCd, gmblockCdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(gmblockCd))
            {
                throw new ArgumentException("gmblockCd");
            }
            // 店舗コード桁合わせ
            string changedTenpoCd = tenpoCd.PadRight(tenpoItemLength);

            // DBアクセス層の呼び出し
            var dto = this.DbContext.SettingMaster.GetSettingMaster(kaisyaCd, changedTenpoCd, gmblockCd, settingCd);

            // 検索結果がない場合はnullを返す
            if (dto == null)
            {
                return null;
            }
            SettingMasterModel settingMaster = new SettingMasterModel
            {
                SettingCode = dto.SettingCode,
                SettingKey = dto.SettingKey,
                SettingValue = dto.SettingValue
            };
            return settingMaster;
        }

        /// <sammary>
        /// 設定値マスタより一意の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// <param name="settingValue">設定値</param>
        /// </sammary>
        public int SetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd, string settingValue)
        {
            // kaisyaCd, tenpoCd, gmblockCdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("parameter err (kaisyaCd)");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("parameter err (tenpoCd)");
            }
            if (String.IsNullOrEmpty(gmblockCd))
            {
                throw new ArgumentException("parameter err (gmblockCd)");
            }
            if (String.IsNullOrEmpty(settingCd))
            {
                throw new ArgumentException("parameter err (settingCd)");
            }
            if (settingValue.Length > settingValueMaxLength)
            {
                throw new ArgumentException("parameter err (settingValue Length Err)");
            }
            // 店舗コード桁合わせ
            string changedTenpoCd = tenpoCd.PadRight(tenpoItemLength);

            // 設定値の更新
            int returnCode = 0;
            int upcnt = this.DbContext.SettingMaster.SetSettingMaster(kaisyaCd, changedTenpoCd, gmblockCd, settingCd, settingValue);
            if (upcnt == 0) 
            {
                returnCode = -1;   // 更新エラー(更新０件)
            }
            else if (upcnt > 1)
            {
                returnCode = -2;   // 更新エラー(複数更新)
            }

            return returnCode;
        }
        #endregion
    }
}

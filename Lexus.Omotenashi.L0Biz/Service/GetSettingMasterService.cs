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
    public class GetSettingMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetSettingMasterService
    {
        #region コンストラクタ
        public GetSettingMasterService(L0ServiceContext serviceContext)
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
            // kaisyaCd, tenpoCd, gmblockCd, settingCdいずれかがNULLあるいは空白の場合、例外処理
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
            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(3);

            // DBアクセス層の呼び出し
            var settingmasterList = this.DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCode, gmblockCd);

            List<SettingMasterModel> list = new List<SettingMasterModel>();

            //レコード件数分モデルに格納する
            foreach (SettingMasterDTO dto in settingmasterList)
            {
                SettingMasterModel SettingMasterModel = new SettingMasterModel
                {
                    CdSetting = dto.CdSetting,
                    MjSetting = dto.MjSetting,
                    MjSetvalue = dto.MjSetvalue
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
            // kaisyaCd, tenpoCd, gmblockCd, settingCdいずれかがNULLあるいは空白の場合、例外処理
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
            if (String.IsNullOrEmpty(settingCd))
            {
                throw new ArgumentException("settingCd");
            }
            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(3);

            // DBアクセス層の呼び出し
            var dto = this.DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCode, gmblockCd, settingCd);

            SettingMasterModel settingmaster = new SettingMasterModel
            {
                CdSetting = dto.CdSetting,
                MjSetting = dto.MjSetting,
                MjSetvalue = dto.MjSetvalue
            };
            return settingmaster;
        }
        #endregion
    }
}

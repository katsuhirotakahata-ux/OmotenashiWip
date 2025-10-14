using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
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
    /// SC9L09802_表示時間設定
    /// </summary>
    public class SC9L09802Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09802Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09802Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 設定単位区分
        /// </summary>
        public static class UnitClass
        {
            /// <summary>
            /// 1:秒
            /// </summary>
            public const string seconds = "1";

            /// <summary>
            /// 2:分
            /// </summary>
            public const string Minute = "2";

            /// <summary>
            /// 3:時間
            /// </summary>
            public const string hour = "3";
        }

        /// <summary>
        /// 設定単位区分名称
        /// </summary>
        public static class UnitClassName
        {
            /// <summary>
            /// 秒
            /// </summary>
            public const string seconds = "秒";

            /// <summary>
            /// 分
            /// </summary>
            public const string Minute = "分";

            /// <summary>
            /// 時間
            /// </summary>
            public const string hour = "時間";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 設定値一覧情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>設定値一覧</returns>
        public List<SC9L09802SettingListInfo> GetSettingListInfo(string cdKaisya, string cdTenpo)
        {
            // 設定値一覧情報を取得
            DataTable settingListInfo = this.DbContext.SC9L09802.GetSettingListInfo(cdKaisya, cdTenpo);

            List<SC9L09802SettingListInfo> list = new List<SC9L09802SettingListInfo>();

            if (settingListInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, settingListInfo);
                //顔写真の保存期間が変更できなくなる
                list = list.Where(item => !(item.CdGmblock.Equals("L02") && item.CdSetting.Equals("0010"))).ToList();
            }

            // 変換後設定値
            long setValue = 0L;
            
            foreach (var item in list)
            {                
                // 設定値を数値に変換(変換できない場合は0を設定)
                long.TryParse(item.MjSetvalue, out setValue);
                item.MjSetvalue = setValue.ToString();

                // 設定単位区分を名称に変換
                item.kbUnitName = ConvertUnitName(item.KbUnit);
            }

            return list;
        }

        /// <summary>
        /// 設定値マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">更新対象のリスト</param>
        public void UpdateSettingMaster(string cdKaisya, string cdTenpo, List<SC9L09802SettingMaster> targetList)
        {
            if (targetList == null)
            {
                return;
            }

            // 変換後設定値
            int setValue = 0;

            foreach (var item in targetList)
            {
                // 設定値を数値に変換(変換できない場合は0を設定)
                int.TryParse(item.MjSetvalue, out setValue);
                item.MjSetvalue = setValue.ToString();

                // 更新
                DbContext.SC9L09802.UpdateSettingMaster(cdKaisya, cdTenpo, item.CdGmblock, item.CdSetting, item.MjSetvalue);
            }
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 設定単位区分を名称に変換
        /// </summary>
        /// <param name="kbUnit">設定単位区分</param>
        /// <returns></returns>
        private string ConvertUnitName(string kbUnit)
        {
            switch (kbUnit)
            {
                case UnitClass.seconds:
                    return UnitClassName.seconds;

                case UnitClass.Minute:
                    return UnitClassName.Minute;

                case UnitClass.hour:

                    return UnitClassName.hour;
                default:
                    return string.Empty;
            }
        }

        #endregion
    }
}

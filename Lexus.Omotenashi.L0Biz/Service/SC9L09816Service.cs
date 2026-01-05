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
    /// SC9L09816_来店目的(SMB)表示設定画面サービス
    /// </summary>
    public class SC9L09816Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09816Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09816Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店目的(SMB)情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">店舗コード</param>
        /// <returns>来店目的(SMB)情報リスト</returns>
        public List<SC9L09816SmbRaitenMokuteki> GetRaitenMokutekiList(string cdKaisya, string cdTenpo, string cdHanbaiten)
        {
            var dataList = new List<SC9L09816SmbRaitenMokuteki>();

            // レクサス店フラグの取得
            bool isLexus = ServiceContext.StoreTypeService.IsLexus(cdKaisya, cdTenpo, cdHanbaiten);

            // 来店目的(SMB)情報取得
            List<VisitPurposeInfoDTO> raitenMokutekiDto = this.DbContext.SC9L09816.GetRaitenMokutekiInfoList(cdKaisya, cdTenpo, isLexus);

            dataList = setSmbRaitenMokutekiList(raitenMokutekiDto);


            return dataList;
        }

        /// <summary>
        /// 来店目的名称変換マスタに情報をマスタへ作成する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">来店目的(SMB)情報リスト</param>
        public void resistrationRaitenMokutekiInfo(string cdKaisya, string cdTenpo, List<SC9L09816SmbRaitenMokuteki> targetList)
        {
            // 来店目的名称変換マスタを削除
            DeleteRaitenMokutekiHenkanInfo(cdKaisya, cdTenpo);

            if (targetList == null)
            {
                return;
            }

            foreach (var item in targetList)
            {

                //来店目的名称変換マスタを作成
                CreateRaitenMokutekiInfo(cdKaisya, cdTenpo, item.NoSyohin, item.MJMokuA, item.MjMokuP, item.CdTeitensb, item.KbDuo, item.MjKategrme);
                
            }

        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// 来店目的(SMB)情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>来店目的(SMB)情報リスト</returns>
        private List<SC9L09816SmbRaitenMokuteki> setSmbRaitenMokutekiList(List<VisitPurposeInfoDTO> smbRaitenMokutekiDto)
        {
            var smbRaitenMokutekiList = new List<SC9L09816SmbRaitenMokuteki>();

            foreach (var dto in smbRaitenMokutekiDto)
            {

                smbRaitenMokutekiList.Add(new SC9L09816SmbRaitenMokuteki()
                {
                    // サービスカテゴリコード
                    CdSvkategr = dto.CdSvkategr,
                    // カテゴリ名称
                    MjKategrme = dto.MjKategrme,
                    // SMB商品番号
                    NoSyohin = dto.NoSyohin,
                    // SMB商品名
                    KjSyohinm = dto.KjSyohinm,
                    // 定点整備コード
                    CdTeitensb = dto.CdTeitensb,
                    // DUO区分
                    KbDuo = dto.KbDuo,
                    // 整備名称
                    KjSeibimei = dto.KjSeibimei,
                    // 通知用来店目的名称(PCモニタ)
                    MjMokuP = string.IsNullOrEmpty(dto.MjMokuP) ? dto.MjKategrme : dto.MjMokuP,
                    // 通知用来店目的名称(AppleWatch)
                    MJMokuA = string.IsNullOrEmpty(dto.MJMokuA) ? dto.MjKategrme : dto.MJMokuA
                });
        
            }

            return smbRaitenMokutekiList;
        }


        /// <summary>
        /// 来店目的名称変換マスタの情報を削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        private void DeleteRaitenMokutekiHenkanInfo(string cdKaisya, string cdTenpo)
        {
            // 来店目的名称変換マスタを削除
            DbContext.SC9L09816.DeleteRaitenMokutekiHenkanMaster(cdKaisya, cdTenpo);
        }

        /// <summary>
        /// 来店目的名称変換マスタに情報をマスタへ作成する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="noSyohin">SMB商品番号</param>
        /// <param name="mJMokuA">通知用来店目的名称(AppleWatch)</param>
        /// <param name="mjMokuP">通知用来店目的名称(PCモニタ)</param>
        /// <param name="cdTeitensb">定点整備コード</param>
        /// <param name="kbDuo">DUO区分</param>
        /// <param name="cdSyain">社員コード</param>
        private void CreateRaitenMokutekiInfo(string cdKaisya, string cdTenpo, string noSyohin, string mJMokuA, string mjMokuP, string cdTeitensb, string kbDuo , string mjKategrme)
        {
            //通知用来店目的名称(AppleWatch)が空の場合、カテゴリー名称を最大バイト数以下の文字列にする
            if (string.IsNullOrWhiteSpace(mJMokuA))
            {
                mJMokuA = RoundDownByteString(mjKategrme,10);
            }

            //通知用来店目的名称(PCモニタ)が空の場合、カテゴリー名称を最大バイト数以下の文字列にする
            if (string.IsNullOrWhiteSpace(mjMokuP))
            {
                mjMokuP = RoundDownByteString(mjKategrme, 16);
            }

            // 来店目的名称変換マスタ作成
            DbContext.SC9L09816.CreateRaitenMokutekiHenkanMaster(cdKaisya, cdTenpo, noSyohin, mJMokuA, mjMokuP, cdTeitensb, kbDuo);

        }



        /// <summary>
        /// 文字列を指定バイト数以下に切り捨てる
        /// </summary>
        /// <param name="strValue"></param>
        /// <param name="maxByte"></param>
        private string RoundDownByteString(string strValue, int maxByte)
        {
            var resultString = strValue;

            if (Encoding.GetEncoding("Shift_JIS").GetByteCount(strValue) <= maxByte)
            {
                return resultString;
            }
            else
            {
                do
                {
                    strValue = strValue.Substring(0, strValue.Length);
                }
                while ((Encoding.GetEncoding("Shift_JIS").GetByteCount(strValue) <= maxByte));
            
            }

            return resultString;
        }

        #endregion
    }
}

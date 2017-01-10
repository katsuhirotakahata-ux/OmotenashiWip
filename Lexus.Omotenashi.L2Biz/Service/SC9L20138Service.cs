using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20138_スタッフ連絡先管理画面サービス
    /// </summary>
    public class SC9L20138Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20138Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20138Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        /// <summary>
        /// 検索タイプ:0：削除
        /// </summary>
        private const string SEARCH_TYPE_DEL = "0";

        /// <summary>
        /// 検索タイプ:1：非通知
        /// </summary>
        private const string SEARCH_TYPE_NON = "1";

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20138Model GetInitData(string kaisyaCd, string tenpoCd)
        {
            return SearchDetail(kaisyaCd, tenpoCd, "");
        }

        /// <summary>
        /// 【共通処理】スタッフ連絡先情報エリア更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="name">氏名</param>
        /// <returns></returns>
        public SC9L20138Model SearchDetail(string kaisyaCd, string tenpoCd, string name)
        {
            SC9L20138Model model = new SC9L20138Model();

            //スタッフ連絡先情報を取得する
            List<SC9L20138Detail> dto = new List<SC9L20138Detail>();
            DataTable detail = this.DbContext.SC9L20138Repository.GetStaffInfoList(kaisyaCd, tenpoCd, name);
            CommonUtil.SetDTOListValueFromDataTable(dto, detail);
            model.Detail = dto;

            //役職リスト情報を取得
            List<SC9L20138Master> YakuSyokuList = new List<SC9L20138Master>();
            DataTable YakuSyokuDt = this.DbContext.SC9L20138Repository.GetYakuSyokuList(kaisyaCd, tenpoCd);
            CommonUtil.SetDTOListValueFromDataTable(YakuSyokuList, YakuSyokuDt);
            model.YakuSyokuList = YakuSyokuList;

            //ペアSCリストを取得
            List<SC9L20138Master> PeaSyainList = new List<SC9L20138Master>();
            DataTable PeaSyainDt = this.DbContext.SC9L20138Repository.GetPeaSyainList(kaisyaCd, tenpoCd);
            CommonUtil.SetDTOListValueFromDataTable(PeaSyainList, PeaSyainDt);
            model.PeaSyainList = PeaSyainList;

            return model;
        }
 
        /// <summary>
        /// スタッフマスタを更新する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <param name="mjMail">ﾒｰﾙｱﾄﾞﾚｽ</param>
        /// <param name="cdPeasyain">ペア社員</param>
        /// <param name="cdYakusyoku">役職</param>
        /// <param name="kbKmailumu">休日メール送信有無区分</param>
        /// <returns>処理結果</returns>
        public int UpdateStaffInfo(string kaisyaCd, string tenpoCd, string syainCd, string mjMail, string cdPeasyain, string cdYakusyoku, string kbKmailumu)
        {
            return this.DbContext.SC9L20138Repository.UpdateStaffInfo(kaisyaCd, tenpoCd, syainCd, mjMail, cdPeasyain, cdYakusyoku, kbKmailumu);
        }
        #endregion

        #region 非公開関数


        #endregion
    }
}

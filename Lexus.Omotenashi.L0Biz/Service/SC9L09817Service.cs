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
using static Lexus.Omotenashi.Common.Constant.L0Constant;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L09817_CSVログ出力画面サービス
    /// </summary>
    public class SC9L09817Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09817Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09817Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// CSV出力ログリスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <param name="cdSyuturyoku">出力ユーザー</param>
        /// <param name="kbBunrui">分類</param>
        /// 
        /// <returns>CSV出力ログリスト</returns>
        public List<SC9L09817CsvOutputLog> GetCsvOutputLogList(string cdKaisya, string cdTenpo, string ddSyuturyokuSt, string ddSyuturyokuEd, string cdSyuturyoku, string[] kbBunrui)
        {
            var dataList = new List<SC9L09817CsvOutputLog>();

            // CSV出力ログ取得
            List<TVWL046TDTO> csvOutputLogDto = this.DbContext.SC9L09817.GetCsvOutputLog(cdKaisya, cdTenpo, ddSyuturyokuSt, ddSyuturyokuEd, cdSyuturyoku, kbBunrui);

            foreach (var dto in csvOutputLogDto)
            {
                // 値変換処理
                if (dto.KbBunrui.Trim() == L0Constant.TVWL046TConst.KbBunrui.YoyakuIchiran)
                {
                    dto.KbBunrui = "予約一覧";
                }
                else if (dto.KbBunrui.Trim() == L0Constant.TVWL046TConst.KbBunrui.raitenGraphYoteiItiran)
                {
                    dto.KbBunrui = "来店グラフ_予定一覧";
                }
                else if (dto.KbBunrui.Trim() == L0Constant.TVWL046TConst.KbBunrui.raitenGraphJissekiItiran)
                {
                    dto.KbBunrui = "来店グラフ_実績一覧";
                }
                dataList.Add(new SC9L09817CsvOutputLog()
                {
                    DtSyuturyoku = dto.DtSyuturyoku,
                    CdSyuturyoku = dto.CdSyuturyoku,
                    KbBunrui = dto.KbBunrui,
                    DdSyuturyokuSt = dto.DdSyuturyokuSt,
                    DdSyuturyokuEd = dto.DdSyuturyokuEd,
                });
            }

            return dataList;
        }

        #endregion

        #region 非公開関数

        #endregion
    }
}

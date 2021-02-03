using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ISC9L09803Repository
    {
        /// <summary>
        /// スタッフ行動マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        List<SC9L09803DTO> GetActionMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 特定の行動をしているスタッフの情報を変更
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        int CancelScStaffAction(string cdKaisya, string cdTenpo, List<string> infoc);

        /// <summary>
        /// スタッフ設定マスタ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        int DeleteActionMaster(string cdKaisya, string cdTenpo);
    }
}

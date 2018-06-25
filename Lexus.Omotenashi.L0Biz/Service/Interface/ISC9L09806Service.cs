using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09806_メモ設定画面サービス
    /// </summary>
    public interface ISC9L09806Service
    {
        /// <summary>
        /// メモ情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メモ情報リスト</returns>
        List<SC9L09806MemoInformation> GetMemoInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// メモ情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void DeleteMemoInfo(string cdKaisya, string cdTenpo, List<SC9L09806MemoInformation> targetList);

        /// <summary>
        /// メモ情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void CreateAndUpdateMemoInfo(string cdKaisya, string cdTenpo, List<SC9L09806MemoInformation> targetList);
    }
}

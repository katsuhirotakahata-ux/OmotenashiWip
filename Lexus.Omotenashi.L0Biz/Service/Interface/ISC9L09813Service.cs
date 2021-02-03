using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ISC9L09813Service
    {
        /// <summary>
        /// エリア情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<SC9L09813ModelArea> GetAreas(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報の更新日時の最大日時を取得する
        /// </summary>
        /// <param name="areas"></param>
        /// <returns></returns>
        string GetAreaLastUpdated(string cdKaisya, string cdTenpo);

        /// <summary>
        /// フロア情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<SC9L09813ModelFloor> GetFloors(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報を専有しているかチェックする
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="lastUpdate"></param>
        /// <returns></returns>
        bool IsExclusiveAreas(string cdKaisya, string cdTenpo, string lastUpdate);

        /// <summary>
        /// エリア情報を登録・更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="areas"></param>
        /// <returns></returns>
        bool SetAreas(string cdKaisya, string cdTenpo, List<SC9L09813ModelArea> areas);
    }
}

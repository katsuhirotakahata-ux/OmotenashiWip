using System.Collections.Generic;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ISC9L09813Repository
    {
        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<SC9L09813DTO_AREA> GetAreas(string cdKaisya, string cdTenpo);

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<SC9L09813DTO_FLOOR> GetFloors(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報の最終更新日時を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        string GetAreaLastUpdated(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報を削除する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="tx"></param>
        void DeleteAreas(string cdKaisya, string cdTenpo, DbTransaction tx);

        /// <summary>
        /// エリア情報を挿入する
        /// </summary>
        /// <param name="dto"></param>
        void InsertArea(SC9L09813DTO_TVWL301M dto, DbTransaction tx);
    }
}

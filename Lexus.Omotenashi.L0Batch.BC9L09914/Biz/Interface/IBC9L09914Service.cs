using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09914Biz.Models;
using Lexus.Omotenashi.BC9L09914DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09914Biz.Interface
{
    public interface IBC9L09914Service
    {
        /// 予約・来店データを取得する
        /// </summary>
        /// <returns>連携データ</returns>
         string GetCsvData();

        /// <summary>
        /// CSVファイルをアプロードする
        /// </summary>
        /// <param name="blobName">ファイル名</param>
        /// <param name="filePath">ファイルパス</param>
        void Upload(string blobName, string filePath);


    }
}

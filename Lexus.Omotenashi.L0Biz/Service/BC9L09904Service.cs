using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Api;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 顧客車両取込サービス
    /// </summary>
    class BC9L09904Service : BaseService<L0ServiceContext, L0DbAccessContext>, IBC9L09904Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09904Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 取込処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="procCnt">取込件数</param>
        /// <param name="url">来店通知IFURL</param>
        public void ProcImport(string cdKaisya, string cdTenpo, string cdHanbaiten, string importCnt, string url)
        {
            // 顧客車両取込ワークより取込対象データを取得
            List<TVWL099WDTO> targetList = this.DbContext.BC9L09904.GetImportTarget(cdKaisya, cdTenpo, int.Parse(importCnt));

            Log.Info(string.Format("対象件数 {0}件", targetList.Count));

            foreach (var targetDto in targetList)
            {
                try
                {

                    // 来店通知IFの実行
                    var caller = new WebServiceCaller<IC9L20101RequestXml, IC9L20101ResponseXml>();

                    var request = new IC9L20101RequestXml();

                    // Headerクラスに値をセット
                    request.Head = new IC9L20101RequestXml.RootHead()
                    {
                        TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                    };

                    // Detailクラス生成
                    request.Detail = new IC9L20101RequestXml.RootDetail()
                    {
                        DdKenchi = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                        CdKaisya = cdKaisya,
                        CdTenpo = cdTenpo,
                        CdHanbaitn = cdHanbaiten,
                        CdKamera = "1",
                        NoRikush = targetDto.kjRikusim.Trim(),
                        NoSyasyu = targetDto.kbNosyasyu.Trim(),
                        NoGyotai = targetDto.cdNogyotai.Trim(),
                        NoSeiri = targetDto.noNoseiri.Trim(),
                        KbSyasyu = "1",
                        KbInOut = "1",
                        VclPicNm = "a.png"
                    };

                    var response = caller.Send("BC9L09904", url, request);

                    if (response.Detail.ResultCode != "0")
                    {
                        OutputErrorData("来店通知IF失敗", targetDto);
                        Log.Error("結果コード:" + response.Detail.ResultCode + " メッセージ:" + response.Detail.Message);
                        continue;
                    }

                    // おもてなし_顧客基本、おもてなし_車両基本を取得
                    BC9L09904OmotenashiDTO omotenashiDto
                        = this.DbContext.BC9L09904.GetOmotenashiInfo(cdKaisya, cdTenpo, targetDto.kjRikusim, targetDto.kbNosyasyu, targetDto.cdNogyotai, targetDto.noNoseiri);

                    // お好み情報を更新
                    if (!string.IsNullOrWhiteSpace(targetDto.mjOkonomi))
                    {
                        this.DbContext.BC9L09904.UpdateMjRtMemo(omotenashiDto.CdCstmr, targetDto.mjOkonomi);
                    }
                    
                     // お客様名情報を更新
                    if (string.IsNullOrWhiteSpace(omotenashiDto.CdDcstmr))
                    {
                        this.DbContext.BC9L09904.UpdateOkyakumei(omotenashiDto.CdCstmr, targetDto.knOkyakuse, targetDto.knOkyakume, targetDto.kjOkyakum);
                    }
                     
                     // 車名を更新
                    if (string.IsNullOrWhiteSpace(omotenashiDto.CdDcstmr))
                    {
                        this.DbContext.BC9L09904.UpdateMjSyamei(omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjSyamei);
                    }
                    
                    // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi START
                    // 留意事項追加
                    if (!string.IsNullOrWhiteSpace(targetDto.mjRyuui1))
                    {
                        this.DbContext.BC9L09904.CreateRyuui(cdKaisya, cdTenpo, omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjRyuui1);
                    }

                    if (!string.IsNullOrWhiteSpace(targetDto.mjRyuui2))
                    {
                        this.DbContext.BC9L09904.CreateRyuui(cdKaisya, cdTenpo, omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjRyuui2);
                    }

                    if (!string.IsNullOrWhiteSpace(targetDto.mjRyuui3))
                    {
                        this.DbContext.BC9L09904.CreateRyuui(cdKaisya, cdTenpo, omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjRyuui3);
                    }

                    if (!string.IsNullOrWhiteSpace(targetDto.mjRyuui4))
                    {
                        this.DbContext.BC9L09904.CreateRyuui(cdKaisya, cdTenpo, omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjRyuui4);
                    }

                    if (!string.IsNullOrWhiteSpace(targetDto.mjRyuui5))
                    {
                        this.DbContext.BC9L09904.CreateRyuui(cdKaisya, cdTenpo, omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.mjRyuui5);
                    }
                    // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi END


                    // 顧客車両取込ワークを更新
                    this.DbContext.BC9L09904.UpdateImportDone(omotenashiDto.CdVcl, omotenashiDto.CdCstmr, targetDto.cdKaisya, targetDto.cdTenpo, targetDto.cdRnban);

                }
                catch (Exception ex)
                {
                    OutputErrorData("取込失敗", targetDto);
                    Log.Error(ex);
                }
            }
        }

        /// <summary>
        /// エラーを起こしたデータを出力する
        /// </summary>
        /// <param name="errorContents">エラー内容</param>
        /// <param name="obj">データ</param>
        private void OutputErrorData(string errorContents, TVWL099WDTO dto) {
            // 全パラメータをログに出力
            var inputParam = new StringBuilder();
            inputParam.Append(errorContents + " 顧客車両取込ワークデータ - ");
            PropertyInfo[] infoArray = dto.GetType().GetProperties();
            foreach (PropertyInfo info in infoArray)
            {
                inputParam.Append("[" + info.Name + ":" + info.GetValue(dto, null) + "]");
            }
            Log.Error(inputParam.ToString());
        }
    }
}

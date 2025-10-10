using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class KeyTagLabelService : BaseService<L0ServiceContext, L0DbAccessContext>, IKeyTagLabelService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public KeyTagLabelService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 鍵タグを印刷します。
        /// </summary>
        /// <remarks>
        /// 新規お客様の場合は印刷しません。
        /// </remarks>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="isAsync">非同期で処理するか否か。省略時は非同期で処理する</param>
        public void Print(string kaisyaCd, string tenpoCd, decimal rttCd, bool isAsync = true)
        {
            if (isAsync)
            {
                Task.Run(() =>
                {
                    L0ServiceContext context = new L0ServiceContext(this.ProgramId, this.ServiceContext);
                    context.KeyTagLabelService.Print(kaisyaCd, tenpoCd, rttCd, false);
                });
                return;
            }

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));

            if (string.IsNullOrEmpty(kaisyaCd))
            {
                Log.Error("会社コードが未入力");
                return;
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                Log.Error("店舗コードが未入力");
                return;
            }
            if (rttCd == 0)
            {
                Log.Error("来店通知IDが未入力");
                return;
            }

            if (IsEnable(kaisyaCd, tenpoCd) == false)
            {
                // 印刷しない
                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return;
            }

            var dto = DbContext.KeyTagLabel.GetKagiTag(rttCd);
            if (dto == null)
            {
                Log.Error(string.Format("来店通知ID {0} のデータが存在しない", rttCd));
                return;
            }

            if (IsPrintableCar(dto) == false)
            {
                // 印刷しない
                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return;
            }

            if (dto.FgNew == L2Constant.TVWL225TConst.FG_NEW.New &&
                IsPrintableNewCustomer(kaisyaCd, tenpoCd) == false)
            {
                // 新規お客様の場合は印刷しない
                Log.Trace(string.Format("来店通知ID {0} は新規お客様なので印刷しない", rttCd));
                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return;
            }

            string printerName = GetPrinterName(kaisyaCd, tenpoCd, dto);
            if (string.IsNullOrEmpty(printerName))
            {
                return;
            }

            try
            {
                LocalReport report = new LocalReport();
                //QRCode印刷フラグ
                bool isQRCodePrint = IsQRCodePrint(kaisyaCd, tenpoCd);
                report.ReportEmbeddedResource = null;
                if (isQRCodePrint)
                {                                        
                    report.ReportEmbeddedResource = "Lexus.Omotenashi.L0Biz.Reports.KeyTagLabelQRCodeReport.rdlc";
                }
                else
                {
                    report.ReportEmbeddedResource = "Lexus.Omotenashi.L0Biz.Reports.KeyTagLabelReport.rdlc";
                }
                report.DataSources.Add(CreateReportDataSource(dto, isQRCodePrint));

                using (PrintWorker pw = new PrintWorker())
                {
                    pw.PrinterName = printerName;
                    pw.Export(report, isQRCodePrint);
                    pw.Print();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        /// <summary>
        /// 鍵タグラベルにQRコードの印刷を行うか判定します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private bool IsQRCodePrint(string kaisyaCd, string tenpoCd)
        {
            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0048");
            if (sm != null && sm.SettingValue == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 鍵タグラベル印刷を行うか判定します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private bool IsEnable(string kaisyaCd, string tenpoCd)
        {
            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0012");
            if (sm != null && sm.SettingValue == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 印刷対象の車両か判定します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private bool IsPrintableCar(KeyTagDTO dto)
        {
            if (dto.KbRtt != L2Constant.TVWL225TConst.KB_RTT.NotificationTarget)
            {
                // 通知対象以外は印刷しない
                return false;
            }

            if (L2Constant.TVWL225TConst.CD_UKEST.BeforeCompReceptionRange.Contains(dto.CdUkest) == false)
            {
                // 受付完了前でなければ印刷しない
                return false;
            }

            return true;
        }

        /// <summary>
        /// 新規お客様の印刷を行うか判定します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private bool IsPrintableNewCustomer(string kaisyaCd, string tenpoCd)
        {
            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0015");
            if (sm != null && sm.SettingValue == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 鍵タグラベル打ち分けモードがゲートカメラ打ち分けモードかを判定します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private bool IsGateCameraMode(string kaisyaCd, string tenpoCd)
        {
            // 設定値マスタより、鍵タグラベル打ち分けモードを取得する。
            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0019");
            if ((sm != null) && (sm.SettingValue == "1"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// プリンター名を取得します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private string GetPrinterName(string kaisyaCd, string tenpoCd, KeyTagDTO dto)
        {
            string name = null;

            if (IsGateCameraMode(kaisyaCd, tenpoCd))
            {
                if (!string.IsNullOrEmpty(dto.CdGCamera))
                {
                    // ゲートカメラ打ち分けモードの場合
                    name = DbContext.KeyTagLabel.GetPrinterName(kaisyaCd, tenpoCd, dto.CdGCamera);
                    if (string.IsNullOrEmpty(name))
                    {
                        Log.Error(string.Format("ゲートコード[{0}]のプリンターが設定されていません", dto.CdGCamera.Trim()));
                    }
                }
                else
                {
                    Log.Error("ゲートカメラコードが未入力");
                }
            }
            else
            {
                // サービス打ち分けモードの場合
                if (IsService(dto))
                {
                    // サービス用のプリンタ名取得
                    var sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0014");
                    if ((sm == null) || (string.IsNullOrEmpty(sm.SettingValue)))
                    {
                        Log.Error("サービス用のプリンターが設定されていません");
                    }
                    else
                    {
                        name = sm.SettingValue;
                    }
                }
                else
                {
                    // サービス以外用のプリンタ名取得
                    var sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0013");
                    if ((sm == null) || (string.IsNullOrEmpty(sm.SettingValue)))
                    {
                        Log.Error("サービス以外用のプリンターが設定されていません");
                    }
                    else
                    {
                        name = sm.SettingValue;
                    }
                }
            }

            return name;
        }

        /// <summary>
        /// サービスか判定します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private bool IsService(KeyTagDTO dto)
        {
            if (dto.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
            {
                return true;
            }
            if (!string.IsNullOrEmpty(dto.CdUmokutekiAll))
            {
                foreach (var mokutekiCd in dto.CdUmokutekiAll.Split(','))
                {
                    if (mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// レポートに表示するデータソースを生成します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private ReportDataSource CreateReportDataSource(KeyTagDTO dto, bool isQRCodePrint)
        {
            List<KeyTagLabelModel> list = new List<KeyTagLabelModel>();
            KeyTagLabelModel model = new KeyTagLabelModel();
            list.Add(model);
            string okyakuNm = dto.KnOKyakume == null ? string.Empty : dto.KnOKyakume.Trim();
            string MjRtmokuteki= string.Empty;
            string MjSyasyu = string.Empty;
            if (dto.FgNew == L2Constant.TVWL225TConst.FG_NEW.New)
            {
                // 新規お客様の場合、名前・車種・予約は空欄
                model.KjOkyakum = string.Empty;
                model.MjSyasyu = string.Empty;
                model.MjRtmokuteki = string.Empty;
                okyakuNm= string.Empty;
            }
            else
            {
                model.KjOkyakum = TruncateString(dto.KjOkyakum, 18, true);
                model.MjSyasyu = TruncateString(dto.MjSyasyu, 6);
                if (!string.IsNullOrEmpty(dto.MjRtmokuteki))
                {
                    model.MjRtmokuteki = TruncateString(dto.MjRtmokuteki, 16);
                }
                else
                {
                    model.MjRtmokuteki = "予約なし";
                }
                MjRtmokuteki = model.MjRtmokuteki;
                MjSyasyu=model.MjSyasyu;
            }

            model.NoSeiri = dto.NoSeiri;
            string MjRaitenDate = " ";
            string MjRaitenTime = " ";
            if (dto.DtKenti != DateTime.MinValue)
            {
                model.MjRaitenDate = dto.DtKenti.ToString("M/d");
                model.MjRaitenTime = dto.DtKenti.ToString("H:mm");
                MjRaitenDate = model.MjRaitenDate;
                MjRaitenTime=model.MjRaitenTime;
            }

            //QRCode印刷する場合、QRCode情報を埋め込む
            if (isQRCodePrint)
            {
                //QRCodeのサイズを設定する(25:車両整理番号、コンマとお客様名字ｶﾅのビット数、4:QRCodeの1モジュールを4pxで表示すること)
                int barCodeSize = 25 * 4;

                //QRコード設定
                var qrCodeWriter = new ZXing.BarcodeWriter
                {
                    Format = ZXing.BarcodeFormat.QR_CODE,
                    //QRコードオプション設定
                    Options = new ZXing.QrCode.QrCodeEncodingOptions
                    {
                        Height = barCodeSize,
                        Width = barCodeSize,
                        CharacterSet = "Shift_JIS",
                        Margin = 0,
                        NoPadding = true
                    }
                };

                // base64 エンコード
                Encoding utfEnc = Encoding.GetEncoding("UTF-8");
                
                string QRCodeInfo = Convert.ToBase64String(utfEnc.GetBytes(dto.NoSeiri + "," + dto.KnOkyakuse + "," + okyakuNm + "," + MjSyasyu + "," + MjRaitenDate + "," + MjRaitenTime + "," + MjRtmokuteki));

                //「車両登録No(下4桁)+顧客苗字+顧客名前+車種+来店日+来店時間+予約内容」をQRコードに書き込む            
                using (Bitmap bmp = new Bitmap(qrCodeWriter.Write(QRCodeInfo)))
                {
                    ImageConverter imgCon = new ImageConverter();
                    model.QRCode = (byte[])imgCon.ConvertTo(bmp, typeof(byte[]));
                }
            }

            return new ReportDataSource("KeyTagLabel", list);
        }

        /// <summary>
        /// 半角判定で利用するエンコード
        /// </summary>
        static Encoding sjisEnc = Encoding.GetEncoding("Shift_JIS");

        /// <summary>
        /// 半角か判定します。
        /// </summary>
        /// <param name="str">判定する文字列</param>
        /// <returns>半角の場合はtrue</returns>
        static private bool IsHankaku(string str)
        {
            int num = sjisEnc.GetByteCount(str);
            return num == str.Length;
        }

        /// <summary>
        /// 文字を指定した文字数で切り捨てます。
        /// </summary>
        /// <param name="orgString">元の文字列</param>
        /// <param name="maxLength">半角の最大文字数</param>
        /// <param name="ellipsis">省略記号を表示するか否か</param>
        /// <returns></returns>
        private string TruncateString(string orgString, int maxLength, bool ellipsis = false)
        {
            if (string.IsNullOrEmpty(orgString))
            {
                return string.Empty;
            }

            string s = string.Empty;
            int len = 0;
            int ellipsisSize = ellipsis ? 2 : 0;
            for (int i = 0; i < orgString.Length; i++)
            {
                len += IsHankaku(orgString.Substring(i, 1)) ? 1 : 2;
                if (len + ellipsisSize <= maxLength)
                {
                    // 省略記号を含めて収まる場合は文字追加
                    s += orgString.Substring(i, 1);
                }
                if (len > maxLength)
                {
                    // 最大文字数を超えたので収まる文字列を戻す
                    if (ellipsis)
                    {
                        return s + "…";
                    }
                    else
                    {
                        return s;
                    }
                }
            }
            return orgString;
        }


        /// <summary>
        /// 年月日、時間の文字列から DateTime を取得します。
        /// </summary>
        /// <param name="date"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        private DateTime GetDateTime(string date, string time)
        {
            if (date == null || date.Length < 8 || time == null || time.Length < 4)
            {
                return DateTime.MinValue;
            }

            string s = string.Format("{0}/{1}/{2} {3}:{4}",
                date.Substring(0, 4), date.Substring(4, 2), date.Substring(6, 2),
                time.Substring(0, 2), time.Substring(2, 2));
            DateTime dt;
            if (DateTime.TryParse(s, out dt))
            {
                return dt;
            }
            else
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// カンマで分割し、エンコードされているカンマを元に戻します。
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        private List<string> SplitCanma(string values)
        {
            return values.Split(',').Select(s => s.Replace("&#44;", ",")).ToList();
        }

        /// <summary>
        /// 印刷処理を行うクラス
        /// </summary>
        private class PrintWorker : IDisposable
        {
            /// <summary>
            /// コンストラクタ
            /// </summary>
            public PrintWorker()
            {
            }

            /// <summary>
            /// リソースの開放
            /// </summary>
            public void Dispose()
            {
                if (m_streams != null)
                {
                    foreach (Stream stream in m_streams)
                    {
                        stream.Close();
                    }
                    m_streams = null;
                }
            }

            /// <summary>
            /// プリンター名
            /// </summary>
            public string PrinterName { get; set; }

            /// <summary>
            /// 印刷中のページ番号
            /// </summary>
            private int m_currentPageIndex;

            /// <summary>
            /// 印刷するページの画像を保存するストリーム
            /// </summary>
            private IList<Stream> m_streams;

            /// <summary>
            /// レポートの各ページの画像を保存するストリームを生成します。
            /// </summary>
            /// <param name="name"></param>
            /// <param name="fileNameExtension"></param>
            /// <param name="encoding"></param>
            /// <param name="mimeType"></param>
            /// <param name="willSeek"></param>
            /// <returns></returns>
            private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
            {
                Stream stream = new MemoryStream();
                m_streams.Add(stream);
                return stream;
            }

            /// <summary>
            /// EMF（拡張メタファイル）としてエクスポートします。
            /// </summary>
            /// <param name="report"></param>
            public void Export(LocalReport report, bool isQRCodePrint)
            {
                string deviceInfo = string.Empty;

                if (isQRCodePrint)
                {
                    deviceInfo =
                  @"<DeviceInfo>
                        <OutputFormat>EMF</OutputFormat>
                        <PageWidth>53mm</PageWidth>
                        <PageHeight>70mm</PageHeight>
                        <MarginTop>0mm</MarginTop>
                        <MarginLeft>2.5mm</MarginLeft>
                        <MarginRight>2.5mm</MarginRight>
                        <MarginBottom>0mm</MarginBottom>
                    </DeviceInfo>";
                }
                else
                {
                    deviceInfo =
                     @"<DeviceInfo>
                        <OutputFormat>EMF</OutputFormat>
                        <PageWidth>53mm</PageWidth>
                        <PageHeight>40mm</PageHeight>
                        <MarginTop>0mm</MarginTop>
                        <MarginLeft>2.5mm</MarginLeft>
                        <MarginRight>2.5mm</MarginRight>
                        <MarginBottom>0mm</MarginBottom>
                    </DeviceInfo>";
                }

                Warning[] warnings;
                m_streams = new List<Stream>();
                report.Render("Image", deviceInfo, CreateStream, out warnings);
                foreach (Stream stream in m_streams)
                {
                    stream.Position = 0;
                }
            }

            /// <summary>
            /// ページの印刷を行います。
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="ev"></param>
            private void PrintPage(object sender, PrintPageEventArgs ev)
            {
                // ページの描画イメージを生成
                Metafile pageImage = new Metafile(m_streams[m_currentPageIndex]);

                // マージン調整
                Rectangle adjustedRect = new Rectangle(
                    ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                    ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                    ev.PageBounds.Width,
                    ev.PageBounds.Height);

                // 背景描画
                ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

                // レポート描画
                ev.Graphics.DrawImage(pageImage, adjustedRect);

                // ページ終了判定
                m_currentPageIndex++;
                ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
            }

            /// <summary>
            /// 印刷を行います。
            /// </summary>
            public void Print()
            {
                if (m_streams == null || m_streams.Count == 0)
                {
                    throw new InvalidOperationException("印刷するデータが存在しません。");
                }
               
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrinterSettings.PrinterName = PrinterName;
                if (!printDoc.PrinterSettings.IsValid)
                {
                    throw new InvalidOperationException("プリンター[" + PrinterName + "]が存在しません");
                }

                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }
    }
}

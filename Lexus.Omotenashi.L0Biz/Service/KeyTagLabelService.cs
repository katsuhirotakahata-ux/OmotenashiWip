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
                    L0ServiceContext context = new L0ServiceContext(this.ProgramId);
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

            if (dto.FgNew == L2Constant.TVWL225TConst.FG_NEW.New)
            {
                // 新規お客様の場合は印刷しない
                Log.Trace(string.Format("来店通知ID {0} は新規お客様なので印刷しない", rttCd));
                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return;
            }

            string printerName = GetPrinterName(kaisyaCd, tenpoCd, dto);
            if (string.IsNullOrEmpty(printerName))
            {
                Log.Error("プリンターが設定されていません");
                return;
            }

            try
            {
                LocalReport report = new LocalReport();
                report.ReportEmbeddedResource = "Lexus.Omotenashi.L0Biz.Reports.KeyTagLabelReport.rdlc";
                report.DataSources.Add(CreateReportDataSource(dto));

                using (PrintWorker pw = new PrintWorker())
                {
                    pw.PrinterName = printerName;
                    pw.Export(report);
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
        /// プリンター名を取得します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private string GetPrinterName(string kaisyaCd, string tenpoCd, KeyTagDTO dto)
        {
            SettingMasterModel sm = null;
            if (IsService(dto))
            {
                // サービス用のプリンタ名取得
                sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0014");
            }
            else
            {
                // サービス以外用のプリンタ名取得
                sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0013");
            }

            if (sm != null)
            {
                return sm.SettingValue;
            }

            return null;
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
        private ReportDataSource CreateReportDataSource(KeyTagDTO dto)
        {
            List<KeyTagLabelModel> list = new List<KeyTagLabelModel>();
            KeyTagLabelModel model = new KeyTagLabelModel();
            list.Add(model);

            if (!string.IsNullOrEmpty(dto.KjSiyom))
            {
                model.KjOkyakum = dto.KjSiyom;
            }
            else
            {
                model.KjOkyakum = dto.KjOkyakum;
            }

            model.MjSyasyu = dto.MjSyasyu;
            model.NoSeiri = dto.NoSeiri;

            model.MjRtmokuteki = dto.MjRtmokuteki;

            if (dto.KbUMatiGaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait)
            {
                model.MjMatiGaisyutu = "待ち";
            }
            else if (dto.KbUMatiGaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut)
            {
                model.MjMatiGaisyutu = "外出";
            }
            else
            {
                model.MjMatiGaisyutu = "待ち・外出";
            }

            // 来店時間、戻り時間
            if (dto.DtKenti != DateTime.MinValue)
            {
                model.MjRaiten = dto.DtKenti.ToString("HH:mm");
            }
            var dtModori = GetDateTime(dto.DdUmodori, dto.TmUmodori);
            if (dtModori != DateTime.MinValue)
            {
                if (dto.DtKenti.Date == dtModori.Date)
                {
                    model.MjModori = dtModori.ToString("HH:mm");
                }
                else
                {
                    model.MjModori = dtModori.ToString("MM/dd HH:mm");
                }
            }

            // 留意事項
            if (!string.IsNullOrEmpty(dto.MjRyuui))
            {
                int cnt = 1;
                foreach (var value in SplitCanma(dto.MjRyuui))
                {
                    switch (cnt)
                    {
                        case 1:
                            model.MjRyuui1 = value;
                            break;

                        case 2:
                            model.MjRyuui2 = value;
                            break;

                        case 3:
                            model.MjRyuui3 = value;
                            break;

                        case 4:
                            model.MjRyuui4 = value;
                            break;
                    }
                    cnt++;
                    if (cnt > 4)
                    {
                        break;
                    }
                }
            }

            // ご用命
            if (!string.IsNullOrEmpty(dto.MjSntagyme))
            {
                int cnt = 1;
                foreach (var value in SplitCanma(dto.MjSntagyme))
                {
                    switch (cnt)
                    {
                        case 1:
                            model.MjGoyomei1 = value;
                            break;

                        case 2:
                            model.MjGoyomei2 = value;
                            break;

                        case 3:
                            model.MjGoyomei3 = value;
                            break;

                        case 4:
                            model.MjGoyomei4 = value;
                            break;
                    }
                    cnt++;
                    if (cnt > 4)
                    {
                        break;
                    }
                }
            }

            return new ReportDataSource("KeyTagLabel", list);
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
            public void Export(LocalReport report)
            {
                string deviceInfo =
                  @"<DeviceInfo>
                        <OutputFormat>EMF</OutputFormat>
                        <PageWidth>53mm</PageWidth>
                        <PageHeight>90mm</PageHeight>
                        <MarginTop>1.5mm</MarginTop>
                        <MarginLeft>1.5mm</MarginLeft>
                        <MarginRight>1.5mm</MarginRight>
                        <MarginBottom>1.5mm</MarginBottom>
                    </DeviceInfo>";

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

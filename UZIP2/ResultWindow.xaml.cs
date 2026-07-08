using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;


namespace UZIP2
{
    /// <summary>
    /// ResultWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ResultWindow : Window
    {
        public RichBoxEdit RichEdit;
        public string FilePath;
        public string OutPath;
        public ResultWindow()
        {
            InitializeComponent();
            this.Topmost = USetting.WindowOnTop;
            FilePath = Path.GetDirectoryName(USetting.FileList[0]) + "\\";
            RichEdit = new RichBoxEdit(BResults);

        }

        private void BClose_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void BClose_MouseEnter(object sender, MouseEventArgs e)
        {
            BClose.Foreground = Brushes.Red;
        }

        private void BClose_MouseLeave(object sender, MouseEventArgs e)
        {
            BClose.Foreground = Brushes.Black;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }
        // 用于输出压缩成果的程序，
        public void OutCompressResult(List<string> ls, List<string> lf, List<string> deletedFiles = null)
        {
            OutPath = UCmdPathHelp.UCompressPath();
            string g = "-\n";
            RichEdit.Clear();
            RichEdit.AddText("文件目录 " + FilePath + "\n");

            RichEdit.AddText("输出目录 " + OutPath + "\n");
            RichEdit.AddText(g);
            RichEdit.AddText("文件总计 " + (ls.Count) + "个\n");
            RichEdit.AddText(g);
            if (ls.Count > 0) RichEdit.AddText("压缩成功 " + ls.Count + "个  ", Brushes.Green);
            if (lf.Count > 0) RichEdit.AddText("压缩失败 " + lf.Count + "个\n", Brushes.Red);
            else RichEdit.AddText("\n");
            RichEdit.AddText(g);

            if (ls.Count > 0)
            {
                RichEdit.AddText("压缩成功的文件\n", Brushes.Green);
                // 成功列表输出
                foreach (string f in ls)
                {
                    RichEdit.AddText("✔ " + Path.GetFileName(f) + "\n", Brushes.Green);
                }
                RichEdit.AddText(g);
            }
            if (lf.Count > 0)
            {
                RichEdit.AddText("压缩失败的文件\n", Brushes.Red);
                foreach (string f in lf)
                {
                    RichEdit.AddText("✖ " + Path.GetFileName(f) + "\n", Brushes.Red);
                }
                RichEdit.AddText(g);
            }
            AppendDeletedFiles(deletedFiles);
        }
        // 用于输出压缩成果的程序(压为一个)
        public void OutCompressAloneResult(bool isOk, List<string> deletedFiles = null)
        {
            OutPath = UCmdPathHelp.UCompressPath();
            string g = "-\n";
            RichEdit.Clear();
            RichEdit.AddText("文件目录 " + FilePath + "\n");
            RichEdit.AddText("输出目录 " + OutPath + "\n");
            RichEdit.AddText(g);
            if (isOk)
                RichEdit.AddText("所有文件已成功压缩为一个档案\n ", Brushes.Green);
            else
                RichEdit.AddText("压缩失败或可能有错误\n请检查文件是否被其他程序占用\n ", Brushes.Green);
            AppendDeletedFiles(deletedFiles);
        }

        private void AppendDeletedFiles(List<string> deletedFiles)
        {
            if (deletedFiles == null || deletedFiles.Count == 0) return;
            string g = "-\n";
            RichEdit.AddText(g);
            RichEdit.AddText("已删除原文件 " + deletedFiles.Count + " 个\n", Brushes.Green);
            foreach (string f in deletedFiles)
                RichEdit.AddText("✔ " + f + "\n", Brushes.Green);
        }

        // 用于输出解压成果的程序
        public void OutExtractResult(List<string> ls, List<string> lf, List<string> pl)
        {
            OutPath = UCmdPathHelp.UExtractPath();
            string g = "-\n";
            string del = USetting.DeleteFinishFile ? "，原文件已删除\n" : "\n";

            RichEdit.Clear();
            RichEdit.AddText("文件目录 " + FilePath + "\n");
            RichEdit.AddText("输出目录 " + OutPath + "\n");
            RichEdit.AddText(g);

            RichEdit.AddText("文件总计 " + (ls.Count + lf.Count) + "个\n");
            if (ls.Count > 0) RichEdit.AddText("解压成功 " + ls.Count + "个  ", Brushes.Green);
            if (lf.Count > 0) RichEdit.AddText("解压失败 " + lf.Count + "个\n", Brushes.Red);
            else RichEdit.AddText("\n");

            RichEdit.AddText(g);

            if (ls.Count > 0)
            {
                RichEdit.AddText("解压成功的文件" + del, Brushes.Green);
                // 成功列表输出
                foreach (var item in ls.Zip(pl, (f, p) => new { File = f, Password = p }))
                {
                    // 打印文件名和对应的解压密码 如果没密码则打印无密码
                    RichEdit.AddText($"✔ {Path.GetFileName(item.File)}\n" + $"{(string.IsNullOrEmpty(item.Password) ? "（该文件无密码）" : $"（解压密码：{item.Password}）")}\n\n", Brushes.Green);
                }
                RichEdit.AddText(g);
            }
            if (lf.Count > 0)
            {
                RichEdit.AddText("解压失败的文件\n", Brushes.Red);
                foreach (string f in lf)
                {
                    RichEdit.AddText("✖ " + Path.GetFileName(f) + "\n", Brushes.Red);
                }
                RichEdit.AddText(g);
            }


        }

        //  用于打开输出目录
        private void OpenOutPath_Click(object sender, RoutedEventArgs e)
        {
            Process.Start("explorer.exe", OutPath);
        }
        //  用于打开输入目录
        private void OpenFilePath_Click(object sender, RoutedEventArgs e)
        {
            Process.Start("explorer.exe", FilePath);
        }
    }
}

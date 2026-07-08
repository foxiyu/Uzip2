using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Documents;
using System.Windows.Media;
using MSVB = Microsoft.VisualBasic.FileIO;

namespace UZIP2
{
    static class UTool
    {
        //检测路径是否可用，即使不存在
        public static bool CheckPath(string path)
        {
            // 检查路径是否为空
            if (path == null) return false;
            // 检测是否包含盘符和冒号
            try
            {
                if (!System.IO.Path.IsPathRooted(path)) return false;
            }
            catch
            {
                return false; // 使用了非法字符<>|会抛出错误
            }
            // 检测是否使用了非法字符<>|过不了上层,所以没放这 
            char[] invalidChars = { '*', '?', '\"', '/' };
            foreach (char c in invalidChars)
            {
                if (path.IndexOf(c) != -1) return false;
            }
            // 冒号:出现在其他位置
            if (path.Substring(2).IndexOf(':') != -1) return false;
            // 两层斜杠\\
            if (path.Contains("\\\\")) return false;
            return true;
        }

        // 路径补完，如果路径不带最后的\就补上一个
        public static string CompletionPath(string path)
        {
            if (path.Substring(path.Length - 1) == "\\") return path;
            return path + "\\";
        }

        // 使用分割标识符，切割字符串，用于从文件名提取密码
        public static string SplitString(string f, string s)
        {
            string p = f;

            int n1 = p.IndexOf(s);
            int n2 = -1;
            if (n1 >= 0)
            {
                p = p.Remove(0, n1 + s.Length);
                n2 = p.LastIndexOf(s);
                if (n2 >= 0)
                {
                    p = p.Remove(n2);
                }
            }
            else
            {
                p = null;
            }
            return p;
        }

        // 分割字符串并清除空字符
        public static string[] Split(string s)
        {
            // 字符串为空 返回空
            if (s == "" || s == null) return null;
            // 清理所有空格,空白
            s = Regex.Replace(s, @"\s", "");
            // 清理重复的;;;
            string ss = null;
            do
            {
                ss = s;
                s = s.Replace(";;", ";");
            } while (s != ss);
            // 再次审查
            if (s == "") return null;
            // 删除字符串的分号结尾
            if (s.Substring(s.Length - 1, 1) == ";")
                s = s.Substring(0, s.Length - 1);
            // 再次审查
            if (s == "") return null;
            // 分割字符串
            return s.Split(';');

        }

        // 随机密码生成器
        public static string GetRandomString(int length, bool useNum = true
            , bool useLow = true, bool useUpp = true, bool useSpe = false, string custom = "")
        {
            byte[] b = new byte[4];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(b);
            Random r = new Random(BitConverter.ToInt32(b, 0));
            string s = null, str = custom;
            if (useNum == true) { str += "0123456789"; }
            if (useLow == true) { str += "abcdefghijklmnopqrstuvwxyz"; }
            if (useUpp == true) { str += "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; }
            if (useSpe == true) { str += "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~"; }
            for (int i = 0; i < length; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }

        // 自定义压缩密码允许的符号（与随机密码特殊字符集一致）
        public const string CustomizePasswordSpecialChars = "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";

        // 过滤自定义密码中的控制字符（支持中文等 Unicode）
        public static string SanitizeCustomizePassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return password;
            var sb = new StringBuilder(password.Length);
            foreach (char c in password)
            {
                if (!char.IsControl(c))
                    sb.Append(c);
            }
            return sb.ToString();
        }

        public static string GetCustomizePassword(int passwordMode)
        {
            string pwd;
            switch ((SetPasswords)passwordMode)
            {
                case SetPasswords.Customize1: pwd = SanitizeCustomizePassword(USetting.CustomizePassword1); break;
                case SetPasswords.Customize2: pwd = SanitizeCustomizePassword(USetting.CustomizePassword2); break;
                case SetPasswords.Customize3: pwd = SanitizeCustomizePassword(USetting.CustomizePassword3); break;
                case SetPasswords.Customize4: pwd = SanitizeCustomizePassword(USetting.CustomizePassword4); break;
                case SetPasswords.Customize5: pwd = SanitizeCustomizePassword(USetting.CustomizePassword5); break;
                default: return null;
            }
            return string.IsNullOrWhiteSpace(pwd) ? null : pwd;
        }

        public static List<string> GetCustomizePasswords()
        {
            var list = new List<string>();
            var seen = new HashSet<string>();
            foreach (var raw in new[]
            {
                USetting.CustomizePassword1, USetting.CustomizePassword2, USetting.CustomizePassword3,
                USetting.CustomizePassword4, USetting.CustomizePassword5
            })
            {
                string p = SanitizeCustomizePassword(raw);
                if (USetting.TrimSpace && p != null) p = p.Trim();
                if (string.IsNullOrWhiteSpace(p)) continue;
                if (!seen.Add(p)) continue;
                list.Add(p);
            }
            return list;
        }

        public static List<Regex> BuildFilterRegexes(string[] patterns)
        {
            var regexes = new List<Regex>();
            if (patterns == null) return regexes;
            foreach (var p in patterns)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                string escaped = Regex.Escape(p.Trim());
                string regex = "^" + escaped.Replace("\\*", ".*").Replace("\\?", ".") + "$";
                regexes.Add(new Regex(regex, RegexOptions.IgnoreCase));
            }
            return regexes;
        }

        public static bool IsFileNameExcluded(string fileName, List<Regex> excludeRegexes)
        {
            if (excludeRegexes == null || excludeRegexes.Count == 0) return false;
            return excludeRegexes.Any(r => r.IsMatch(fileName));
        }

        // 压缩过滤：路径下无可压内容时跳过（避免生成空压缩包）
        public static bool ShouldSkipCompress(string path, string[] excludeFilters)
        {
            if (!File.Exists(path) && !Directory.Exists(path)) return true;
            var regexes = BuildFilterRegexes(excludeFilters);
            if (regexes.Count == 0) return false;
            if (File.Exists(path))
                return IsFileNameExcluded(Path.GetFileName(path), regexes);
            foreach (var file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
            {
                if (!IsFileNameExcluded(Path.GetFileName(file), regexes))
                    return false;
            }
            return true;
        }

        // 压缩后删除：仅删除已压入包内的文件，保留过滤排除项，返回已删除路径列表
        public static List<string> DeleteCompressedSources(string path, string[] excludeFilters, bool toRecycle)
        {
            var deleted = new List<string>();
            if (!File.Exists(path) && !Directory.Exists(path)) return deleted;
            var regexes = BuildFilterRegexes(excludeFilters);
            if (regexes.Count == 0)
            {
                if (Directory.Exists(path))
                {
                    deleted.AddRange(Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories));
                    DeleteDirectory(path, toRecycle);
                }
                else if (File.Exists(path))
                {
                    deleted.Add(path);
                    DeleteFile(path, toRecycle);
                }
                return deleted;
            }
            if (File.Exists(path))
            {
                if (!IsFileNameExcluded(Path.GetFileName(path), regexes))
                {
                    deleted.Add(path);
                    DeleteFile(path, toRecycle);
                }
                return deleted;
            }
            foreach (var file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories).ToList())
            {
                if (!IsFileNameExcluded(Path.GetFileName(file), regexes))
                {
                    deleted.Add(file);
                    DeleteFile(file, toRecycle);
                }
            }
            DeleteEmptyDirectories(path);
            return deleted;
        }

        public static void DeleteEmptyDirectories(string root)
        {
            if (!Directory.Exists(root)) return;
            foreach (var dir in Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
            {
                try
                {
                    if (!Directory.EnumerateFileSystemEntries(dir).Any())
                        Directory.Delete(dir, false);
                }
                catch { }
            }
            try
            {
                if (!Directory.EnumerateFileSystemEntries(root).Any())
                    Directory.Delete(root, false);
            }
            catch { }
        }

        // 检查文件真实格式 未使用
        public static string RealExtension(string path)
        {
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            BinaryReader r = new BinaryReader(fs);
            string bx = " ";
            byte buffer;
            try
            {
                buffer = r.ReadByte();
                bx = buffer.ToString();
                buffer = r.ReadByte();
                bx += buffer.ToString();
            }
            catch (Exception exc)
            {
                System.Windows.MessageBox.Show("出现异常 " + exc.Message);
            }
            r.Close();
            fs.Close();
            //真实的文件类型
            switch (bx)
            {
                case "8297": return ".rar";
                case "8075": return ".zip";
                case "55122": return ".7z";
                case "6690": return ".bz2";
                case "31139": return ".gz";
                case "30125": return ".lzh";
                case "4950": return ".tar";
                case "7783": return ".wim";
                case "25355": return ".xz";
                case "00": return ".iso";
                default: return null;
            }
        }

        // 检查文件字符串后缀
        public static bool CanExtract(string fPath)
        {
            string extension = Path.GetExtension(fPath).ToLower();
            switch (extension)
            {
                // 压缩和解压
                case ".zip":
                case ".bz2":
                case ".gz":
                case ".tar":
                case ".wim":
                case ".7z":
                case ".xz":
                // 仅解压
                case ".zipx":
                case ".rar":
                case ".arj":
                case ".cab":
                case ".chm":
                case ".cpio":
                case ".deb":
                case ".dmg":
                case ".fat":
                case ".hfs":
                case ".iso":
                case ".lzh":
                case ".lzma":
                case ".mbr":
                case ".msi":
                case ".nsis":
                case ".ntfs":
                case ".rpm":
                // 分卷
                case ".001":
                    return true;
                case "": return false;
                default: return false;

            }
        }
        // 传入一个路径，检查是否存在，如存在，并返回加料的新路径
        public static string MoveFolderHelp(string sPath, string sName)
        {
            string oPath = sPath;
            int sNum = 1;
            while (File.Exists(oPath))
            {
                oPath = Path.GetDirectoryName(sPath) + "\\" + Path.GetFileNameWithoutExtension(sPath)
                    + sName + (sNum / 10 < 1 ? "0" + sNum : "" + sNum) + Path.GetExtension(sPath);
                sNum++;
            }
            return oPath;

        }


        // 移动文件
        public static void MoveFolder(string sourcePath, string destPath, string coverMode = null)
        {
            if (Directory.Exists(sourcePath))
            {
                if (!Directory.Exists(destPath))
                {
                    //目标目录不存在则创建  
                    try
                    {
                        Directory.CreateDirectory(destPath);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("创建目标目录失败：" + ex.Message);
                    }
                }
                //获得源文件下所有文件  
                List<string> files = new List<string>(Directory.GetFiles(sourcePath));
                files.ForEach(c =>
                {
                    string destFile = Path.Combine(new string[] { destPath, Path.GetFileName(c) });
                    // 移动文件，检查文件是否存在，确定覆盖模式
                    if (File.Exists(destFile))
                    {
                        if (coverMode == CoverMode.Pass || coverMode == null)
                        {

                        }
                        if (coverMode == CoverMode.Cover)
                        {
                            File.Delete(destFile);
                            File.Move(c, destFile);
                        }
                        if (coverMode == CoverMode.RenameNew)
                        {
                            File.Move(c, MoveFolderHelp(destFile, "-New"));
                        }
                        if (coverMode == CoverMode.RenameOld)
                        {
                            File.Move(destFile, MoveFolderHelp(destFile, "-Old"));
                            File.Move(c, destFile);
                        }
                    }
                    else
                    {
                        File.Move(c, destFile);
                    }

                });
                //获得源文件下所有目录文件  
                List<string> folders = new List<string>(Directory.GetDirectories(sourcePath));

                folders.ForEach(c =>
                {
                    string destDir = Path.Combine(new string[] { destPath, Path.GetFileName(c) });
                    //Directory.Move必须要在同一个根目录下移动才有效，不能在不同卷中移动。  
                    //Directory.Move(c, destDir);  

                    //采用递归的方法实现  
                    MoveFolder(c, destDir, coverMode);
                });
            }
        }

        // 查找目录中符合单一通配符格式的文件（递归）
        public static List<string> FindFile(string sourcePath, string ffilter)
        {
            List<String> fList = new List<string>();
            FindFileHelp(sourcePath, ffilter, fList);
            return fList;
        }
        // 一次遍历目录，匹配多个通配符 pattern（如 *.txt;*.url），返回符合任一项的完整路径列表
        public static List<string> FindFilesByPatterns(string sourcePath, string[] patterns)
        {
            if (patterns == null || patterns.Length == 0) return new List<string>();
            var list = new List<string>();
            var regexes = new List<Regex>();
            foreach (var p in patterns)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                string escaped = Regex.Escape(p);
                string regex = "^" + escaped.Replace("\\*", ".*").Replace("\\?", ".") + "$";
                regexes.Add(new Regex(regex, RegexOptions.IgnoreCase));
            }
            if (regexes.Count == 0) return list;
            FindFilesByPatternsHelp(CompletionPath(sourcePath), regexes, list);
            return list;
        }
        static void FindFilesByPatternsHelp(string dirPath, List<Regex> regexes, List<string> result)
        {
            DirectoryInfo dir = new DirectoryInfo(dirPath);
            foreach (FileInfo f in dir.GetFiles("*", SearchOption.TopDirectoryOnly))
            {
                if (regexes.Any(r => r.IsMatch(f.Name)))
                    result.Add(Path.Combine(dir.FullName, f.Name));
            }
            foreach (DirectoryInfo d in dir.GetDirectories())
                FindFilesByPatternsHelp(Path.Combine(dir.FullName, d.Name), regexes, result);
        }
        static void FindFileHelp(string sourcePath, string ffilter, List<string> flist)
        {
            // 规整目录后斜杠
            string sSourcePath = UTool.CompletionPath(sourcePath);

            //在指定目录及子目录下查找文件,在list中列出子目录及文件
            DirectoryInfo dir = new DirectoryInfo(sSourcePath);
            DirectoryInfo[] dirSub = dir.GetDirectories();
            //查找文件,返回文件
            foreach (FileInfo f in dir.GetFiles(ffilter, SearchOption.TopDirectoryOnly)) //查找文件
            {
                flist.Add(dir + f.ToString());
            }
            //查找子目录，并递归
            foreach (DirectoryInfo d in dirSub)//查找子目录
            {
                FindFileHelp(dir + d.ToString(), ffilter, flist);
            }
        }

        // 删除文件或文件夹
        //public static void DeleteFileOrDirectory(string f, bool recycle = false)
        //{

        //    if (File.Exists(f))
        //    {
        //        DeleteFile(f, recycle);
        //    }
        //    else if (Directory.Exists(f))
        //    {
        //        DeleteDirectory(f, recycle);

        //    }


        //}

        // 删除文件
        public static void DeleteFile(string f, bool recycle = false)
        {
            if (recycle)
                MSVB.FileSystem.DeleteFile(f, MSVB.UIOption.OnlyErrorDialogs, MSVB.RecycleOption.SendToRecycleBin);
            else
                File.Delete(f);
        }

        // 删除文件夹
        public static void DeleteDirectory(string f, bool recycle = false)
        {
            if (recycle)
                MSVB.FileSystem.DeleteDirectory(f, MSVB.UIOption.OnlyErrorDialogs, MSVB.RecycleOption.SendToRecycleBin);
            else
                (new DirectoryInfo(f)).Delete(true);
        }

    }

    // 获取文件扩展名
    public class VolumesFile
    {
        string _extension; // 不带点
        string _extension2; // 带点
        string _zipType; // 压缩类型
        bool _volumes = false; // 是否是卷文件
        string _forder; // 卷文件所在目录
        public string FileName; // 文件名
        int _s;
        public VolumesFile(string filePath)
        {
            // 文件一级后缀
            _extension = Path.GetExtension(filePath).ToLower();
            // 文件所在目录
            _forder = Path.GetDirectoryName(filePath) + "\\";
            // 提取文件名
            FileName = Path.GetFileNameWithoutExtension(filePath);

            // 判断分卷信息，提取二级后缀，更正压缩类型，更新文件名
            if (_extension.Length > 3)
            {
                // .part1.rar
                if (_extension == ".rar")
                {
                    _zipType = "rar";
                    // 提取二级后缀
                    _extension2 = Path.GetExtension(FileName).ToLower();
                    // 检查二级后缀
                    if (_extension2.Length > 5)
                    {
                        if (_extension2.Substring(0, 5) == ".part")
                        {
                            _volumes = true;
                            // 重新提取文件名
                            FileName = Path.GetFileNameWithoutExtension(FileName);
                        }
                    }
                    return;
                }
                // .zip
                if (_extension == ".zip")
                {
                    _zipType = "zip-zip";
                    return;
                }
                // .z01
                if (_extension.Substring(0, 2) == ".z")
                {
                    // 检查后缀
                    if (int.TryParse(_extension.Remove(0, 2), out _s))
                    {
                        _zipType = "zip-z";
                        _volumes = true;
                    }
                    return;
                }
                // zipx
                if (_extension == ".zipx")
                {
                    _zipType = "zipx";
                    return;
                }
                // zip.001 7z.001 判断是否可以转换为整型 再判断第二级后缀
                if (int.TryParse(_extension.Remove(0, 1), out _s))
                {
                    // 提取二级后缀
                    _extension2 = Path.GetExtension(FileName).ToLower();

                    switch (_extension2)
                    {
                        case ".zip": _zipType = "zip"; _volumes = true; break;
                        case ".bz2": _zipType = "bz2"; _volumes = true; break;
                        case ".gz": _zipType = "gz"; _volumes = true; break;
                        case ".tar": _zipType = "tar"; _volumes = true; break;
                        case ".wim": _zipType = "wim"; _volumes = true; break;
                        case ".7z": _zipType = "7z"; _volumes = true; break;
                        case ".xz": _zipType = "xz"; _volumes = true; break;
                    }
                    // 重新提取文件名
                    if (_volumes) FileName = Path.GetFileNameWithoutExtension(FileName);
                    return;
                }
            }
        }
        // 获取主分卷
        public string GetMainVolumes()
        {
            // 把任意子卷映射为“可启动解压的主卷文件名”
            // 例如 .z01 -> .zip, .part3.rar -> .part1.rar
            if (_zipType == null) return null;

            switch (_zipType)
            {
                case "zip-zip": return null;
                case "zip-z": return _forder + FileName + ".zip";
                case "zip": return _forder + FileName + ".zip.001";
                case "bz2": return _forder + FileName + ".bz2.001";
                case "gz": return _forder + FileName + ".gz.001";
                case "tar": return _forder + FileName + ".tar.001";
                case "wim": return _forder + FileName + ".wim.001";
                case "7z": return _forder + FileName + ".7z.001";
                case "xz": return _forder + FileName + ".xz.001";
                case "rar": return _forder + FileName + ".part1.rar";
            }
            return null;
        }
        // 是否为分卷
        public bool IsVolumes()
        {
            //if(ZipType == "rar")
            return _volumes;
        }
        // 删除分卷文件
        public void DeleteVolumesFile()
        {
            bool go = false;
            int num = 1;
            if (_zipType == null) return;
            switch (_zipType)
            {
                case "zip-zip":
                case "zip-z":
                    {
                        DeleteFile(_forder + FileName + ".zip");
                        do
                        {
                            go = DeleteFile(_forder + FileName + ".z" + num.ToString().PadLeft(2, '0'));
                            num++;
                        } while (go);
                        break;
                    }
                case "zipx":
                    {
                        DeleteFile(_forder + FileName + ".zipx");
                        do
                        {
                            go = DeleteFile(_forder + FileName + ".zx" + num.ToString().PadLeft(2, '0'));
                            num++;
                        } while (go);
                        break;
                    }
                case "rar":
                    {
                        do
                        {
                            go = DeleteFile(_forder + FileName + ".part" + num + ".rar");
                            num++;
                        } while (go);
                        break;
                    }
                case "zip":
                    {
                        DeleteFile(_forder + FileName + ".zip");
                        do
                        {
                            go = DeleteFile(_forder + FileName + ".z" + num.ToString().PadLeft(2, '0'));
                            num++;
                        } while (go);
                        break;
                    }
                case "bz2":
                case "gz":
                case "tar":
                case "wim":
                case "7z":
                    {
                        DeleteFile(_forder + FileName + ".7z");
                        do
                        {
                            go = DeleteFile(_forder + FileName + ".7z." + num.ToString().PadLeft(3, '0'));
                            num++;
                        } while (go);
                        break;
                    }
                case "xz":
                    {
                        do
                        {
                            go = DeleteFile(_forder + FileName + _extension2 + "." + num.ToString().PadLeft(3, '0'));

                            num++;
                        } while (go);
                        break;
                    }
            }
        }
        // 删除文件，不存在则跳过
        private bool DeleteFile(string f)
        {
            if (File.Exists(f))
            {
                //File.Delete(f);
                UTool.DeleteFile(f, USetting.DeleteToRecycle);
                Console.WriteLine(@"-------------删除的文件: " + f);
                return true;
            }
            return false;
        }
    }
    // 7z/Bandizip 路径及解压、压缩输出路径；带静态缓存，配置变更后需调 InvalidatePathCache
    public static class UCmdPathHelp
    {
        static readonly object _pathCacheLock = new object();
        static string _cached7zPath;
        static string _cachedBandizipPath;
        static string _cachedExtractBasePath;
        static string _cachedCompressBasePath;

        // 清空路径缓存，使下次 Get/UExtract/UCompress 按当前配置重新计算
        public static void InvalidatePathCache()
        {
            lock (_pathCacheLock)
            {
                _cached7zPath = _cachedBandizipPath = _cachedExtractBasePath = _cachedCompressBasePath = null;
            }
        }

        // 返回 7z/7zr 可执行文件路径，优先使用用户自定义路径
        public static string Get7ZParh()
        {
            lock (_pathCacheLock)
            {
                if (_cached7zPath != null) return _cached7zPath;
                if (!string.IsNullOrEmpty(USetting.Customize7ZPath) && File.Exists(USetting.Customize7ZPath))
                    _cached7zPath = USetting.Customize7ZPath;
                else
                    _cached7zPath = USetting.BasePath + "7-Zip\\7zr.exe";
                return _cached7zPath;
            }
        }

        // 返回 Bandizip 可执行文件路径
        public static string GetBandzipParh()
        {
            lock (_pathCacheLock)
            {
                if (_cachedBandizipPath != null) return _cachedBandizipPath;
                _cachedBandizipPath = USetting.BasePath + "Bandizip\\bz.exe";
                return _cachedBandizipPath;
            }
        }

        // 返回带引号的解压路径，供命令行使用
        public static string GetExtractPath(string file = null)
        {
            return "\"" + UExtractPath(file) + "\"";
        }

        // 返回解压输出路径：无 file 时返回基础目录（可缓存）；有 file 时在基础目录下建 UZipTemp_ 子目录并返回
        public static string UExtractPath(string file = null)
        {
            string basePath;
            lock (_pathCacheLock)
            {
                if (_cachedExtractBasePath != null)
                    basePath = _cachedExtractBasePath;
                else
                {
                    string path = null;
                    if (USetting.ExtractOutMode != (int)ExtractPath.Browse)
                    {
                        switch (USetting.ExtractOutMode)
                        {
                            case (int)ExtractPath.File: path = Path.GetDirectoryName(USetting.FileList[0]) + "\\"; break;
                            case (int)ExtractPath.Customize1: path = USetting.CustomizeFolderPath1; break;
                            case (int)ExtractPath.Customize2: path = USetting.CustomizeFolderPath2; break;
                            case (int)ExtractPath.Customize3: path = USetting.CustomizeFolderPath3; break;
                            case (int)ExtractPath.Customize4: path = USetting.CustomizeFolderPath4; break;
                            case (int)ExtractPath.Customize5: path = USetting.CustomizeFolderPath5; break;
                            case (int)ExtractPath.Customize6: path = USetting.CustomizeFolderPath6; break;
                            case (int)ExtractPath.Customize7: path = USetting.CustomizeFolderPath7; break;
                            case (int)ExtractPath.Customize8: path = USetting.CustomizeFolderPath8; break;
                        }
                    }
                    else path = USetting.LastExtractPath;
                    _cachedExtractBasePath = UTool.CompletionPath(path);
                    basePath = _cachedExtractBasePath;
                }
            }
            if (file == null) return basePath;
            string fullPath = basePath + "UZipTemp_" + Path.GetFileNameWithoutExtension(file);
            if (!Directory.Exists(fullPath))
            {
                var tempDir = Directory.CreateDirectory(fullPath);
                tempDir.Attributes |= FileAttributes.Hidden;
            }
            return UTool.CompletionPath(fullPath);
        }

        // 返回压缩输出目录（带尾斜杠），不存在则创建
        public static string UCompressPath()
        {
            lock (_pathCacheLock)
            {
                if (_cachedCompressBasePath != null) return _cachedCompressBasePath;
                string path = null;
                if (USetting.CompressOutMode == (int)CompressPath.File)
                    path = Path.GetDirectoryName(USetting.FileList[0]);
                if (USetting.CompressOutMode == (int)CompressPath.Browse)
                    path = USetting.LastCompressPath;
                if (path == null) return null;
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                _cachedCompressBasePath = UTool.CompletionPath(path);
                return _cachedCompressBasePath;
            }
        }

        // 返回带引号的压缩输出路径，供命令行使用
        public static string GetCompressPath()
        {
            return "\"" + UCompressPath() + "\"";
        }
    }

    // 命令行操作
    public class UCmd
    {
        public sealed class CommandResult
        {
            public int ExitCode { get; set; } = -1;
            public string Output { get; set; } = "";
            public bool TimedOut { get; set; }
            public bool Canceled { get; set; }
        }

        Process _p = new Process();
        // 7zip程序目录
        string _z7Path = "";
        // Bandzip程序目录
        string _bandizipPath = "";
        // 输出目录
        string _outPath = "";
        // 压缩覆盖模式
        string _eCover = null;
        // 压缩级别
        string _cLevel = null;
        // 压缩文件格式
        string _cType = null;

        // 记录输出的文件
        private string _ofPath = null;
        public string GetOutFilePath()
        {
            return _ofPath;
        }

        // true 表示压缩 false 表示解压
        public UCmd(bool isExtract)
        {
            //设置要启动的应用程序
            _p.StartInfo.FileName = "cmd.exe";
            //是否使用操作系统shell启动
            _p.StartInfo.UseShellExecute = false;
            // 接受来自调用程序的输入信息
            _p.StartInfo.RedirectStandardInput = true;
            // 输出信息
            _p.StartInfo.RedirectStandardOutput = true;
            // 重定向标准错误输出
            _p.StartInfo.RedirectStandardError = true;
            //不显示程序窗口
            _p.StartInfo.CreateNoWindow = false;
            // 确定7Z目录
            _z7Path = UCmdPathHelp.Get7ZParh();
            // 确定Bandzip目录
            _bandizipPath = UCmdPathHelp.GetBandzipParh();
            // 根据工作模式 初始化对象
            if (isExtract)
            {
                // 确定解压输出目录
                _outPath = UCmdPathHelp.GetExtractPath();
                // 解压覆盖模式
                _eCover = USetting.ExtractCoverMode;
            }
            else
            {
                // 确定压缩输出目录
                _outPath = UCmdPathHelp.GetCompressPath();
                // 压缩级别
                _cLevel = USetting.CompressLevel.ToString();
                // 压缩类型
                switch (USetting.CompressType)
                {
                    case (int)CompressTypes.Zip: _cType = ".zip"; break;
                    case (int)CompressTypes.Zip7: _cType = ".7z"; break;
                }
            }
        }

        // 测试密码
        public CommandResult TestFile(string filePath, string password = null)
        {
            return TestFile(filePath, password, null);
        }

        public CommandResult TestFile(string filePath, string password, Func<bool> cancelRequested)
        {
            Console.WriteLine("当前密码："+password);
            // 使用 t（test）命令做“无落地校验”，用于快速筛选正确密码
            // 判断是否使用Bandzip模式
            string strInput;
            string safePassword = EscapePasswordArg(password);
            if (USetting.Bc == true)
            {
                if (password != null)
                {
                    strInput = $"\"{_bandizipPath}\" t -p:\"{safePassword}\" \"{filePath}\"";
                }
                else
                {
                    strInput = $"\"{_bandizipPath}\" t \"{filePath}\"";
                }
            }
            else
            {
                if (password != null)
                    strInput = $"\"{_z7Path}\" t \"{filePath}\" -p\"{safePassword}\"";
                else
                    strInput = $"\"{_z7Path}\" t \"{filePath}\"";
            }
            return TestCmd(strInput, cancelRequested);
        }

        // 解压文件，在新文件夹中
        public CommandResult ExtractFileNewForder(string filePath, string tempDir, string password = null)
        {
            // 始终解到临时目录，主流程再根据设置进行移动/重命名/覆盖处理
            // 判断是否使用Bandzip模式
            string strInput;
            string safePassword = EscapePasswordArg(password);
            if (USetting.Bc == true)
            {
                if (_eCover == "-aot")
                {
                    if (password != null)
                        strInput = $"\"{_bandizipPath}\" x -aou -o:\"{tempDir}\" -p:\"{safePassword}\" \"{filePath}\"";
                    else
                        strInput = $"\"{_bandizipPath}\" x -aou -o:\"{tempDir}\" \"{filePath}\"";
                }
                else
                {
                    if (password != null)
                        strInput = $"\"{_bandizipPath}\" x {_eCover} -o:\"{tempDir}\" -p:\"{safePassword}\" \"{filePath}\"";
                    else
                        strInput = $"\"{_bandizipPath}\" x {_eCover} -o:\"{tempDir}\" \"{filePath}\"";
                }
            }
            else
            {
                // 7z
                if (password != null)
                    strInput = $"\"{_z7Path}\" x {_eCover} \"{filePath}\" -o\"{tempDir}\" -p\"{safePassword}\"";
                else
                    strInput = $"\"{_z7Path}\" x {_eCover} \"{filePath}\" -o\"{tempDir}\"";
            }
            // 启动CMD程序并读取结果
            return TestCmd(strInput, null);
        }
        // 压缩文件
        public CommandResult CompressFile(string filePath, string password = null,
            string[] filter = null, bool hidecontent = false, string sign = null)
        {
            // 拼接输出文件
            string outFilePath = "";
            string outFileName = Path.GetFileNameWithoutExtension(filePath);
            // 在文件名藏入密码
            string signPw = "";
            if (sign != null && !string.IsNullOrEmpty(password)) signPw = sign + password;

            // 查看文件名是否包含-new
            int n = outFileName.IndexOf("-New");
            if (n > 0)
            {
                outFileName = outFileName.Remove(n);
            }
            int outFileNum = 0;
            // 检查输出文件是否存在
            do
            {
                outFilePath = _outPath.Substring(1, _outPath.Length - 2) + outFileName + (outFileNum == 0 ? "" : "-New" + outFileNum) + signPw + _cType;
                outFileNum++;
            } while (File.Exists(outFilePath));
            // 储存当前输出的目录
            _ofPath = outFilePath;
            // 判断是否使用Bandzip模式
            string strInput;
            if (USetting.Bc == true)
            {
                // 压缩等级
                string cLevel = !string.IsNullOrEmpty(_cLevel) ? $"-l:{_cLevel} " : "";
                string cleanOutPath = outFilePath?.Replace("\"", "") ?? "";
                string cleanFilePath = filePath?.Replace("\"", "") ?? "";
                if (!string.IsNullOrEmpty(password))
                {
                    strInput = $"\"{_bandizipPath}\" a {cLevel}-p:\"{EscapePasswordArg(password)}\" \"{cleanOutPath}\" \"{cleanFilePath}\"";
                }
                else
                {
                    strInput = $"\"{_bandizipPath}\" a {cLevel}\"{cleanOutPath}\" \"{cleanFilePath}\"";
                }
            }
            else
            {
                // 压缩等级
                string cLevel = !string.IsNullOrEmpty(_cLevel) ? $"-mx{_cLevel}" : "";
                if (!string.IsNullOrEmpty(password))
                {
                    strInput = $"\"{_z7Path}\" a \"{outFilePath}\" \"{filePath}\" {cLevel} -p\"{EscapePasswordArg(password)}\"";
                }
                else
                {
                    strInput = $"\"{_z7Path}\" a \"{outFilePath}\" {cLevel} \"{filePath}\"";
                }
            }
            // 判断是否需要隐藏文件内容 仅限7z 并且不是Bandzip模式
            if (USetting.Bc != true && hidecontent && _cType == ".7z")
            {
                strInput = strInput + " -mhe";
            }
            // 拼接过滤字符串 并且不是Bandzip模式
            if (USetting.Bc != true && filter != null && filter.Length > 0)
            {
                foreach (string fil in filter)
                {
                    strInput = strInput + " -xr!" + EscapeFilterArg(fil);
                }
            }
            // 启动CMD程序并读取结果
            return Cmd(strInput);
        }

        // 压缩若干文件 Bandzip模式没有写
        //public string CompressFile(string[] fileList, string password = null,
        //    string[] filter = null, bool hidecontent = false, string sign = null)
        //{
        //    // 拼接输出文件
        //    string outFileForder = Path.GetFileNameWithoutExtension(Path.GetDirectoryName(fileList[0]));
        //    if (outFileForder == "")
        //    {
        //        outFileForder = "NewArchive";
        //    }

        //    // 在文件名藏入密码
        //    string signPw = "";
        //    if (sign != null && password != null) signPw = sign + password;

        //    // 拼接输出文件
        //    string outFilePath = "";
        //    int outFileNum = 0;
        //    // 检查输出文件是否存在
        //    do
        //    {
        //        outFilePath = _outPath.Substring(1, _outPath.Length - 2) + outFileForder +
        //            (outFileNum == 0 ? "" : "-New" + outFileNum) + signPw + _cType;
        //        outFileNum++;
        //    } while (File.Exists(outFilePath));
        //    // 储存当前输出的目录
        //    _ofPath = outFilePath;
        //    // 格式化输出目录
        //    outFilePath = "\"" + outFilePath + "\"";

        //    // 拼接输入文件串
        //    string inFilePaths = null;
        //    foreach (string s in fileList)
        //    {
        //        inFilePaths = inFilePaths + " \"" + s + "\"";
        //    }
        //    // 拼接压缩用字符串 
        //    string strInput = _z7Path + " a " + outFilePath + inFilePaths;
        //    // 加入密码
        //    if (password != null) strInput += " -p\"" + password.Replace("\"", "\\\"") + "\"";
        //    // 判断是否需要隐藏文件内容 仅限7z
        //    if (hidecontent && _cType == ".7z")
        //    {
        //        strInput = strInput + " -mhe";
        //    }

        //    // 添加过滤字符串
        //    // 拼接过滤字符串
        //    if (filter != null && filter.Length > 0)
        //    {
        //        foreach (string fil in filter)
        //        {
        //            strInput = strInput + " -xr!" + fil;
        //        }
        //    }

        //    // 启动CMD程序并读取结果
        //    string strOutPut = Cmd(strInput);
        //    return strOutPut;
        //}

        // 压缩若干文件
        public CommandResult CompressFile(string[] fileList, string password = null,string[] filter = null, bool hidecontent = false, string sign = null)
        {
            // 生成基础输出文件名（从第一个文件的目录名获取）
            string outFileForder = Path.GetFileNameWithoutExtension(Path.GetDirectoryName(fileList[0]));
            if (string.IsNullOrEmpty(outFileForder))
            {
                outFileForder = "NewArchive";
            }

            // 在文件名中嵌入签名+密码（如果提供）
            string signPw = "";
            if (sign != null && !string.IsNullOrEmpty(password)) signPw = sign + password;

            // 生成唯一输出路径（避免文件覆盖）
            string outFilePath = "";
            int outFileNum = 0;
            do
            {
                outFilePath = _outPath.Substring(1, _outPath.Length - 2) + outFileForder +
                    (outFileNum == 0 ? "" : "-New" + outFileNum) + signPw + _cType;
                outFileNum++;
            } while (File.Exists(outFilePath));

            _ofPath = outFilePath; // 存储当前输出路径
            string quotedOutPath = "\"" + outFilePath + "\""; // 引号包裹的路径

            // 构建输入文件列表（所有路径用引号包裹）
            string inFilePaths = string.Join(" ", fileList.Select(s => $"\"{s}\""));

            string strInput; // 最终构建的命令字符串

            // 根据设置选择压缩工具（Bandizip或7-Zip）
            if (USetting.Bc)
            {
                // BANDIZIP模式 - 使用Bandizip特有的命令行语法
                string cLevel = !string.IsNullOrEmpty(_cLevel) ? $"-l:{_cLevel} " : "";

                strInput = $"\"{_bandizipPath}\" a {cLevel}";
                if (!string.IsNullOrEmpty(password))
                    strInput += $"-p:\"{EscapePasswordArg(password)}\" ";
                strInput += $"{quotedOutPath} {inFilePaths}";
            }
            else
            {
                // 7-ZIP模式 - 使用7-Zip的命令行语法
                string cLevel = !string.IsNullOrEmpty(_cLevel) ? $"-mx{_cLevel}" : "";

                // 基础命令结构：工具路径 + 操作命令 + 输出路径 + 输入文件 + 压缩等级
                strInput = $"\"{_z7Path}\" a {quotedOutPath} {inFilePaths} {cLevel}";

                // 7-Zip密码格式：-p"password"（无冒号）
                if (!string.IsNullOrEmpty(password))
                    strInput += $" -p\"{EscapePasswordArg(password)}\"";

                // 7-Zip专属特性：文件内容加密（仅限.7z格式）
                if (hidecontent && _cType == ".7z")
                    strInput += " -mhe";

                // 7-Zip专属特性：文件过滤
                if (filter != null && filter.Length > 0)
                    strInput += string.Concat(filter.Select(f => $" -xr!{EscapeFilterArg(f)}"));
            }

            // 执行命令并返回结果
            return Cmd(strInput);
        }

        public static bool IsOk(CommandResult result)
        {
            if (result == null) return false;
            if (result.Canceled || result.TimedOut) return false;
            return result.ExitCode == 0;
        }

        // 基于退出码无法稳定区分“密码错误”和“非压缩文件”，默认不提前判定为非压缩包
        public static bool IsNot(CommandResult result)
        {
            return false;
        }

        // 返回是否分卷
        public static bool IsVolumes(string s)
        {
            // 依赖 7z 输出中的 Volumes 字段做分卷识别
            // 排除RAR单卷
            if (s.Contains("Volumes = 1")) return false;
            // 正常分卷检查
            if (s.Contains("Volumes =")) return true;
            return false;
        }

        // 执行主进程
        private CommandResult Cmd(string strInput)
        {
            return TestCmd(strInput, null);
        }

        // 使用系统命令终止进程树（适用于Windows）

        private static void KillProcessTree(int pid)
        {
            if (pid <= 0) return;
            try
            {
                using (var killer = new Process())
                {
                    killer.StartInfo.FileName = "cmd.exe";
                    killer.StartInfo.Arguments = $"/C taskkill /T /F /PID {pid}";
                    killer.StartInfo.CreateNoWindow = true;
                    killer.StartInfo.UseShellExecute = false;
                    killer.Start();
                    killer.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"终止进程树失败: {ex.Message}");
            }
        }

        // 执行主进程
        private CommandResult TestCmd(string strInput, Func<bool> cancelRequested)
        {
            StringBuilder outputBuilder = new StringBuilder();
            object outputLock = new object();
            Console.WriteLine(@"------当前命令：" + strInput);
            int processKilled = 0; // 0 未终止，1 已终止
            bool processStarted = false;
            bool canceled = false;
            int exitCode = -1;

            ProcessStartInfo startInfo;
            if (TrySplitExecutableCommand(strInput, out string exePath, out string exeArgs))
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = exeArgs,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    RedirectStandardInput = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.GetEncoding(936)
                };
            }
            else
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/C \"{strInput}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    RedirectStandardInput = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.GetEncoding(936)
                };
            }

            var process = new Process { StartInfo = startInfo };

            DataReceivedEventHandler outputHandler = (sender, e) =>
            {
                if (string.IsNullOrEmpty(e.Data) || Volatile.Read(ref processKilled) == 1) return;

                Console.WriteLine(@"-------------处理输出数据Output: " + e.Data);
                lock (outputLock)
                {
                    outputBuilder.AppendLine(e.Data);
                }

                if (e.Data.IndexOf("Enter password", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // 一旦检测到交互式密码提示，立即杀进程树，避免命令卡住
                    // 上层会把该输出当做“密码不匹配/需要密码”继续走下一候选密码
                    try
                    {
                        if (!process.HasExited)
                        {
                            KillProcessTree(process.Id); // 自定义方法终止进程树
                            Interlocked.Exchange(ref processKilled, 1);

                            // 停止接收后续输出
                            process.CancelOutputRead();
                            process.CancelErrorRead();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"终止进程错误: {ex.Message}");
                    }
                }
            };

            process.OutputDataReceived += outputHandler;
            process.ErrorDataReceived += outputHandler;

            try
            {
                processStarted = process.Start();
                if (!processStarted)
                {
                    return new CommandResult
                    {
                        ExitCode = -1,
                        Output = outputBuilder.ToString(),
                        TimedOut = false,
                        Canceled = false
                    };
                }
                process.StandardInput.Close(); // 关闭输入流
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                while (!process.WaitForExit(100))
                {
                    if (cancelRequested != null && cancelRequested())
                    {
                        KillProcessTree(process.Id);
                        Interlocked.Exchange(ref processKilled, 1);
                        canceled = true;
                        break;
                    }
                }
                exitCode = process.ExitCode;
                process.WaitForExit(); // 等待异步输出事件完全回收
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生异常: {ex.Message}");
            } finally
            {
                // 兜底清理：确保子进程树被回收，防止残留 7z/cmd 进程
                if (processStarted)
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            KillProcessTree(process.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"清理进程失败: {ex.Message}");
                    }
                }
            }

            return new CommandResult
            {
                ExitCode = exitCode,
                Output = outputBuilder.ToString(),
                TimedOut = false,
                Canceled = canceled
            };
        }

        // 从 "exe路径" 参数... 拆出可执行文件，直接启动以避免 cmd 改写密码中的 %& 等字符
        private static bool TrySplitExecutableCommand(string strInput, out string fileName, out string arguments)
        {
            fileName = null;
            arguments = null;
            if (string.IsNullOrWhiteSpace(strInput)) return false;
            string s = strInput.TrimStart();
            if (s.Length < 3 || s[0] != '"') return false;
            int endQuote = s.IndexOf('"', 1);
            if (endQuote <= 1) return false;
            fileName = s.Substring(1, endQuote - 1);
            arguments = endQuote + 1 < s.Length ? s.Substring(endQuote + 1).TrimStart() : string.Empty;
            return true;
        }

        private static string EscapePasswordArg(string password)
        {
            if (password == null) return null;
            return password.Replace("\"", "\\\"");
        }

        private static string EscapeFilterArg(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter)) return "";
            return filter.Replace("\"", "\\\"");
        }

    }



    public class RichBoxEdit
    {
        System.Windows.Controls.RichTextBox _richBox;
        Run _r = null;
        Paragraph _para = null;
        //para.Inlines.Add(r);
        //richtxtbox.Document.Blocks.Clear();
        //richtxtbox.Document.Blocks.Add(para);
        public RichBoxEdit(System.Windows.Controls.RichTextBox rtbox)
        {
            _richBox = rtbox;
            //r = new Run();
            _para = new Paragraph();
        }

        public void AddText(string s)
        {
            AddText(s, Brushes.DimGray);
        }
        public void AddText(string s, SolidColorBrush bForeground)
        {
            _r = new Run();
            _r.Text = s;
            _r.Foreground = bForeground;

            _para.Inlines.Add(_r);
            _richBox.Document.Blocks.Add(_para);
        }

        public void Clear()
        {
            _para.Inlines.Clear();
            _richBox.Document.Blocks.Clear();
        }
        //public string GetText()
        //{
        //    TextRange range = new TextRange(_richBox.Document.ContentStart, _richBox.Document.ContentEnd);
        //    return range.Text;
        //}
        // 保存为文件 ，未测试
        // 详见
        // https://blog.csdn.net/hanwb2010/article/details/17165103

        //public void SaveFile(string filename)
        //{
        //    if (string.IsNullOrEmpty(filename))
        //    {
        //        throw new ArgumentNullException();
        //    }
        //    using (FileStream stream = File.OpenWrite(filename))
        //    {
        //        TextRange dTextRange = new TextRange(_richBox.Document.ContentStart, _richBox.Document.ContentEnd);
        //        string dataFormat = System.Windows.DataFormats.Text;
        //        string ext = Path.GetExtension(filename);
        //        if (String.Compare(ext, ".rtf", true) == 0)
        //        {
        //            dataFormat = System.Windows.DataFormats.Rtf;
        //        }
        //        dTextRange.Save(stream, dataFormat);
        //    }
        //}
    }


    public class CompressResultToTxt
    {
        string _txt;
        FileStream _fs;
        StreamWriter _sw;
        public CompressResultToTxt(string txtPath)
        {
            _txt = txtPath;
            if (!File.Exists(txtPath))
            {
                File.Create(txtPath).Close();
            }
            _fs = new FileStream(txtPath, FileMode.Append);
            _sw = new StreamWriter(_fs);
        }
        public void Write(string filepath, string password = null)
        {
            string t = DateTime.Now.ToString();
            string f = Path.GetFileName(filepath);
            string p = null;
            if (password == null || password == "") p = "-";
            else p = password;
            WriteLine(t + "    文件名称：" + f + "    解压密码：" + p + "\n输出目录：" + filepath + "\n");
        }
        public void WriteDeleted(IEnumerable<string> files)
        {
            if (files == null) return;
            foreach (string f in files)
                WriteLine("已删除原文件：" + f);
        }
        private void WriteLine(string s)
        {
            _sw.WriteLine(s);
            _sw.Flush();
        }
        public void Close()
        {

            _sw.Close();
            _fs.Close();
        }
        public static void OpenLog(string txtfile)
        {
            Process.Start("notepad.exe", txtfile);
        }
    }

}

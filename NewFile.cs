using System;
using System.IO;
using SevenZip;
using System.Linq;

public static void Decompress7zFiles(string sourceFilePath, string destinationFolderPath, string password)
{
    // 检查目标文件夹是否存在，不存在则创建
    if (!Directory.Exists(destinationFolderPath))
    {
        Directory.CreateDirectory(destinationFolderPath);
    }

    // 解压文件
    using (var archive = SevenZipArchive.Open(sourceFilePath, password))
    {
        var entries = archive.Entries.Where(e => !e.IsDirectory); // 只提取文件

        foreach (var entry in entries)
        {
            string extractedFilePath = Path.Combine(destinationFolderPath, entry.Name);
            entry.ExtractToFile(extractedFilePath, true); // 提取文件，覆盖已存在的文件

            // 如果提取出的是7z文件，则递归调用此方法
            if (entry.Name.EndsWith(".7z", StringComparison.OrdinalIgnoreCase))
            {
                Decompress7zFiles(extractedFilePath, destinationFolderPath, password);
            }
            else if (Directory.GetParent(destinationFolderPath).FullName != Directory.GetCurrentDirectory()) // 检查是否为顶层目录
            {
                // 如果不是7z文件并且不在顶层目录，则移动到上一层目录
                string moveDestination = Path.Combine(Directory.GetParent(destinationFolderPath).FullName, entry.Name);
                File.Move(extractedFilePath, moveDestination);
            }
        }
    }

    // 删除已经解压的7z文件
    File.Delete(sourceFilePath);
}
namespace UZIP2
{
    public static class ULanguage
    {
        // 菜单提示
        public static string MenuAutoTip = "如拖入压缩格式将执行解压\n拖入其他格式等将执行压缩\n（支持多层解压）";
        public static string MenuExtractTip = "如拖入压缩格式将执行解压缩\n拖入其他将不执行任何操作";
        public static string MenuCompressTip = "拖入的任何格式都将执行压缩\n即使是压缩 (禁止套娃!)";
        public static string MenuCollectionTip = "开启密码收集模式\n其中：左键贴入密码，右键显示菜单";

        // 关闭提示
        public static string CloseCuttonTip = "「左键」关闭UZip2应用\n「右键」强制结束进程";
        public static string CloseSetupTip = "请先关闭设置面板\n「右键」强制结束进程";
        public static string ClosePasswordManagementTip = "请先关闭密码管理面板\n「右键」强制结束进程";

        // 最小化窗口提示
        public static string MinimizeTip = "「点击」最小化程序";

        // 选择软件的工作模式
        public static string SelectMode = "请选择软件工作模式";

        // 贴入密码满时提示
        public static string PastePasswordTip = "密码纸已经满了，写不下更多密码了！";

        // 贴入密码提示
        public static string PasswordCollection = "「左键」贴入密码\n「右键」管理密码";

        // 解压目录不可用"
        public static string ExtractToDirectoryNotAvailable = "您选择的 \"解压到\" 目录不可用";

        // 设置应用参数
        public static string SetupApplicationParameters = "设置应用参数";

        // 文件的解压位置
        public static string ExtractPath = "文件解压位置";

        // 同名文件处理方式
        public static string SameNameFileHandling = "同名文件处理方式";

        // 7z程序提示
        public static string MenuCollection7Zip = "使用您安装的7Zip程序\n默认提供：\n7-Zip 25.00 X64";

        // 7z.exe路径提示
        public static string zPathTip = "选择您的7z.exe或者7zr.exe文件\n为空默认使用程序提供的7zr.exe\n[双击]可以唤出文件选择";




        // 密码空格提示
        public static string PasswordCollectionSpaceTip = "点击贴入密码纸时\n密码前后的空格将被去除";

        // 使用热键贴入密码提示
        public static string PasswordCollectionHotKeyTip = "使用热键贴入密码。\n注意，会覆盖剪切板的内容！";

        // 设置热键
        public static string MenuCollectionHotKey = "设置热键";

        // "仅解压模式时\n尝试解压未知格式的文件"
        public static string MenuCollectionUnknownFormat = "仅解压模式时\n尝试解压未知格式的文件";

        // 密码标识符
        public  static string MenuCollectionPasswordIdentifier = "使用标识符从文件名中提取密码\n分卷压缩文件无效\n请在右侧输入密码标识符";

        // 提取密码 标识符示例
        public static string MenuCollectionPasswordIdentifierExample = "例:以#为标识符\n文件名#密码.zip\n 文件名#密码#(1).zip";
        // 密码标识符
        public static string MenuCollectionPasswordIdentifierSeparator = "密码标识符，用以分割密码\n省略则为空格\n例如:文件名 密码.zip";
        // "将密码写入到文件名\n将使用右侧标识符"
        public static string MenuCollectionPasswordIdentifierWrite = "将密码写入到文件名\n将使用右侧标识符";

        // 置顶提示
        public static string MenuCollectionTopmost = "UZip2始终置其他窗口之上";

        // Bandizip模式提示
        public static string MenuCollectionBandizip = "使用BandiZip模式 , 7Z配置将失效\n默认使用当前目录下的Bandizip！";

        // Debug模式提示
        public static string MenuCollectionDebug = "传说中的Debug模式\n你居然找到了！";

        // 双击选择
        public static string MenuCollectionDoubleClick = "双击选择 或 输入粘贴\n不存在的目录将被创建";

        // 软件模式
        // 自动模式
        public static string MenuCollectionAutoMode = "「自动模式」\n拖拽文件自动压缩/解压";
        // 仅解压
        public static string MenuCollectionExtractMode = "「仅解压」\n拖拽压缩档案开始解压";
        // 仅压缩
        public static string MenuCollectionCompressMode = "「仅压缩」\n拖拽文件/目录开始压缩";

        // 管理所有密码
        public static string MenuCollectionPasswordManagement = "管理所有密码";

        // 解压成功后删除原文件\n解压失败不会有任何操作
        public static string MenuCollectionDeleteOriginalFile = "解压成功后删除原文件\n解压失败不会有任何操作";

        // 压缩档案内有多个文件\n且没有根文件夹时\n创建新文件夹容纳所有文件
        public static string MenuCollectionCreateNewFolder = "压缩档案内有多个文件\n且没有根文件夹时\n创建新文件夹容纳所有文件";

        // 使用独立窗口显示结果
        public static string MenuCollectionShowResultWindow = "使用独立窗口显示结果\n默认在主窗口显示结果";

        // 不解压文件名包含以下关键字的文件\n不使用务必留空
        public static string MenuCollectionNotExtractFile = "不解压文件名包含以下关键字的文件\n不使用务必留空";

        // 使用英文分号分隔关键词\n例: *.url;*.htm;*广告*
        public static string MenuCollectionNotExtractFileKeywords = "使用英文分号分隔关键词\n例: *.url;*.htm;*广告*";

        // 剪切板内没有密码可以贴入
        public static string MenuCollectionClipboardEmpty = "剪切板内没有密码可以贴入";

        // 7Z程序路径有误不会被保存
        public static string MenuCollection7ZipPathError = "7Z程序路径有误不会被保存";

        // 非可用目录，不会被保存
        public static string MenuCollectionDirectoryError = "非可用目录，不会被保存";

        // 左键其他位置或回车确定输入
        public static string MenuCollectionDoubleClickOrEnter = "左键其他位置或回车确定输入";

        // 自定义位置1\n右键重命名标签
        public static string CustomLocation1 = "自定义位置1\n右键重命名标签";
        // 自定义位置2\n右键重命名标签
        public static string CustomLocation2 = "自定义位置2\n右键重命名标签";
        // 自定义位置3\n右键重命名标签
        public static string CustomLocation3 = "自定义位置3\n右键重命名标签";
        // 自定义位置4\n右键重命名标签
        public static string CustomLocation4 = "自定义位置4\n右键重命名标签";
        // 自定义位置5\n右键重命名标签
        public static string CustomLocation5 = "自定义位置5\n右键重命名标签";
        // 自定义位置6\n右键重命名标签
        public static string CustomLocation6 = "自定义位置6\n右键重命名标签";
        // 自定义位置7\n右键重命名标签
        public static string CustomLocation7 = "自定义位置7\n右键重命名标签";
        // 自定义位置8\n右键重命名标签
        public static string CustomLocation8 = "自定义位置8\n右键重命名标签";


        // 取消修改\n所有的修改不会被保存
        public static string MenuCollectionCancel = "取消修改\n所有的修改不会被保存";

        // 保存所有的修改
        public static string MenuCollectionSave = "保存所有的修改";

        // 解压缩成功后被删除的密码纸\n关闭程序后将被清空
        public static string MenuCollectionPasswordPaper = "解压缩成功后被删除的密码纸\n关闭程序后将被清空";

        // 废纸篓\n解压缩使用过的临时密码
        public static string MenuCollectionRecycleBin = "废纸篓\n解压缩使用过的临时密码";

        // 压缩文件格式\n暂时只支持以下通用格式
        public static string MenuCollectionCompressFileFormat = "压缩文件格式\n暂时只支持以下通用格式";

        // 文件压缩级别\n从上至下，速度越慢，文件越小
        public static string MenuCollectionCompressLevel = "文件压缩级别\n从上至下，速度越慢，文件越小";

        // 文件压缩到的位置
        public static string MenuCollectionCompressTo = "文件压缩到的位置";

        // 压缩档案的密码
        public static string MenuCollectionCompressPassword = "压缩档案的密码";

        // 压缩文件日志\n查看压缩位置及其密码
        public static string MenuCollectionCompressLog = "压缩文件日志\n查看压缩位置及其密码";

        // 成功压缩后，删除原文件
        public static string MenuCollectionDeleteOriginalFileAfterCompress = "成功压缩后，删除原文件";

        // 拖入多个文件或文件夹时\n单独压缩每个文件或文件夹
        public static string MenuCollectionCompressEachFile = "拖入多个文件或文件夹时\n单独压缩每个文件或文件夹";

        // 使用英文分号分隔关键词\n例: *.txt;*.lnk;*temp*
        public static string MenuCollectionCompressKeywords = "使用英文分号分隔关键词\n例: *.txt;*.lnk;*temp*";

        // 忽略文件名包含以下关键字的文件(测试)\n不使用务必留空
        public static string MenuCollectionCompressIgnoreFile = "忽略文件名包含以下关键字的文件(测试)\n不使用务必留空";

        // 清理文件名包含以下关键字的文件\n不使用务必留空
        public static string MenuCollectionCompressCleanFile = "清理文件名包含以下关键字的文件\n不使用务必留空";

        // 自定义的压缩密码1\n支持中文、英文、数字或符号
        public static string MenuCollectionCustomPassword1 = "自定义的压缩密码1\n支持中文、英文、数字或符号";
        public static string MenuCollectionCustomPassword2 = "自定义的压缩密码2\n支持中文、英文、数字或符号";
        public static string MenuCollectionCustomPassword3 = "自定义的压缩密码3\n支持中文、英文、数字或符号";
        public static string MenuCollectionCustomPassword4 = "自定义的压缩密码4\n支持中文、英文、数字或符号";
        public static string MenuCollectionCustomPassword5 = "自定义的压缩密码5\n支持中文、英文、数字或符号";

        // 解压到压缩档案同名目录\n注意：本选项和自动创建文件夹互斥
        public static string MenuCollectionExtractToSameDirectory = "解压到压缩档案同名目录\n注意：本选项和自动创建文件夹互斥";

        // 隐藏加密压缩文件内的文件列表，\n解压前将无法看到其中包含的内容。\n（ 仅限7z格式 ）
        public static string MenuCollectionHideFileList = "隐藏加密压缩文件内的文件列表，\n解压前将无法看到其中包含的内容。\n（ 仅限7z格式 ）";



        // 主菜单选项 密码收集器
        public static string MenuCollection = "密码收集器";
        public static string PasswordCollectionTip = "左键贴入密码，右键显示菜单\n最后贴入的密码：\n";

    }
}

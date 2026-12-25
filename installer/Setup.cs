using System;
using System.IO;
using System.ComponentModel;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("Frostpunk Multiplayer – Steam 20303936")]
[assembly: AssemblyVersion("0.1.4.1")]
[assembly: AssemblyDescription("Unofficial community update for Frostpunk Multiplayer")]

static class Setup {
    const string Title = "Frostpunk Multiplayer · Steam 20303936";
    const string Archive = "Frostpunk-Multiplayer-v0.1.4.zip";
    const string Source = "https://github.com/Fitchers/Frostpunk_multiplayer/releases/download/v0.1.4/";
    const string OriginalHash = "5ed897c70a36f2437ec1c35ef6a1c7aa51ab20b19a84b86b8e6c3ba7e3b4cca7";
    const string Menu = "FrostMenuMod.dll";
    const string Launcher = "FrostpunkMultiplayerLauncher.exe";
    static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string[] Names = { "FrostBridgeNet.exe", Menu, Launcher, "README.txt",
        "SECURITY.txt", "START-RU.txt", "steam_api64.dll", "steam_appid.txt" };

    [StructLayout(LayoutKind.Sequential)]
    struct Input { public IntPtr Data; public UIntPtr Size; public int Editable; }
    [StructLayout(LayoutKind.Sequential)]
    struct Output { public IntPtr Data; public UIntPtr Size; }
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("msdelta.dll", SetLastError=true)]
    static extern bool ApplyDeltaB(long flags, Input original, Input patch, out Output result);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("msdelta.dll")]
    static extern bool DeltaFree(IntPtr pointer);
#if PACKAGE
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("msdelta.dll", SetLastError=true)]
    static extern bool CreateDeltaB(long kind, long set, long reset, Input original, Input target,
        Input sourceOptions, Input targetOptions, Input options, IntPtr time, uint hash, out Output result);
#endif
    static byte[] Delta(byte[] original, byte[] other) {
        GCHandle a = GCHandle.Alloc(original, GCHandleType.Pinned);
        GCHandle b = GCHandle.Alloc(other, GCHandleType.Pinned);
        Output result = new Output();
        try {
            Input first = new Input { Data=a.AddrOfPinnedObject(), Size=(UIntPtr)original.Length };
            Input second = new Input { Data=b.AddrOfPinnedObject(), Size=(UIntPtr)other.Length };
#if PACKAGE
            bool ok = CreateDeltaB(1, 0, 0, first, second, new Input(), new Input(),
                new Input(), IntPtr.Zero, 0, out result);
#else
            bool ok = ApplyDeltaB(0, first, second, out result);
#endif
            if (!ok) throw new Win32Exception(Marshal.GetLastWin32Error());
            byte[] data = new byte[checked((int)result.Size.ToUInt64())];
            Marshal.Copy(result.Data, data, 0, data.Length);
            return data;
        } finally {
            if (result.Data != IntPtr.Zero) DeltaFree(result.Data);
            b.Free();
            a.Free();
        }
    }

    static string Hash(byte[] data) {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
    }
    static byte[] Read(Stream source) {
        if (source == null) throw new InvalidDataException("Нет данных для установки.");
        using (source) using (var memory = new MemoryStream()) {
            source.CopyTo(memory);
            return memory.ToArray();
        }
    }
    static byte[] Original(string file) {
        byte[] zip;
        if (File.Exists(file)) zip = File.ReadAllBytes(file);
        else {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var client = new WebClient()) {
                client.Headers[HttpRequestHeader.UserAgent] = "Frostpunk-Multiplayer-Steam-Setup/0.1.4.1";
                zip = client.DownloadData(Source + Archive);
            }
        }
        if (Hash(zip) != OriginalHash)
            throw new InvalidDataException("Контрольная сумма исходного архива не совпадает.");
        return zip;
    }
    static byte[] Extract(ZipArchive zip, string name) {
        var entry = zip.GetEntry("Frostpunk-Multiplayer-v0.1.4/" + name);
        if (entry == null) throw new InvalidDataException(name);
        return Read(entry.Open());
    }
#if PACKAGE
    static void Main(string[] args) {
        using (var zip = new ZipArchive(new MemoryStream(Original(args[0])))) {
            var manifest = new StringBuilder();
            foreach (var name in Names) {
                byte[] data = File.ReadAllBytes(Path.Combine(args[1], name));
                if (name == Menu || name == Launcher)
                    File.WriteAllBytes(name + ".delta", Delta(Extract(zip, name), data));
                else if (name != "START-RU.txt" && Hash(data) != Hash(Extract(zip, name)))
                    throw new InvalidDataException(name);
                manifest.AppendLine(Hash(data) + "  " + name);
            }
            File.WriteAllText("SHA256SUMS.txt", manifest.ToString(), Encoding.ASCII);
        }
    }
#else
    static byte[] Resource(string name) {
        return Read(Assembly.GetExecutingAssembly().GetManifestResourceStream(name));
    }
    static void Install(string folder) {
        if (Directory.Exists(folder) || File.Exists(folder))
            throw new IOException("Папка уже существует. Выберите другую папку или переместите установщик.");
        var files = new System.Collections.Generic.Dictionary<string, byte[]>();
        var manifest = Resource("SHA256SUMS.txt");
        var expected = Encoding.ASCII.GetString(manifest).Split(new[]{'\r','\n'}, StringSplitOptions.RemoveEmptyEntries);
        using (var zip = new ZipArchive(new MemoryStream(Original(Path.Combine(Root, Archive))))) {
            foreach (var name in Names) {
                var data = name == "START-RU.txt" ? Resource(name) : Extract(zip, name);
                if (name == Menu || name == Launcher) data = Delta(data, Resource(name + ".delta"));
                if (Array.IndexOf(expected, Hash(data) + "  " + name) < 0)
                    throw new InvalidDataException("Ошибка проверки " + name);
                files.Add(name, data);
            }
        }
        files.Add("SHA256SUMS.txt", manifest);
        var stage = folder + ".tmp-" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(stage);
        try {
            foreach (var pair in files)
                using (var stream = new FileStream(Path.Combine(stage, pair.Key), FileMode.CreateNew))
                    stream.Write(pair.Value, 0, pair.Value.Length);
            Directory.Move(stage, folder);
        } catch {
            foreach (var name in files.Keys) File.Delete(Path.Combine(stage,name));
            Directory.Delete(stage, false);
            throw;
        }
    }
    [STAThread]
    static int Main(string[] args) {
        bool test = args.Length == 1 && args[0] == "--test";
        string folder = Path.Combine(Root, test ? "test-output" : "Frostpunk-Multiplayer-Steam");
        try {
            if (!test && MessageBox.Show("Установить неофициальное исправление для Frostpunk 1.6.2?\n\n" +
                "Установщик получит оригинальный архив v0.1.4 с GitHub автора Fitchers или из папки рядом с установщиком. Проверенные файлы будут сохранены в новую папку\n\n" +
                folder + "\n\nФайлы игры и сохранения не меняются.", Title, MessageBoxButtons.OKCancel,
                MessageBoxIcon.Information) != DialogResult.OK) return 0;
            Install(folder);
            if (!test && MessageBox.Show("Готово. Запустите Steam, затем " + Launcher +
                " из новой папки. В игре включите оконный режим.\n\nОткрыть папку?", Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                System.Diagnostics.Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "\"" + folder + "\"");
            return 0;
        } catch (Exception ex) {
            if (test) File.WriteAllText(Path.Combine(Root, "test-error.txt"), ex.Message);
            else MessageBox.Show(ex.Message + "\n\nДля установки без сети положите рядом оригинальный " +
                Archive + " из релиза Fitchers и попробуйте снова.", Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
#endif
}

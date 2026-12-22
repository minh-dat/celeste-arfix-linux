using System;
using System.IO;
namespace CelesteARFix
{
    // Linux loader: called in Celeste.Main just before Engine.RunWithLogging (see Patcher.cs),
    // so the mod is in place before the first frame.
    public static class Boot
    {
        static readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        public static string Ms { get { return clock.ElapsedMilliseconds + "ms"; } }

        public static void Start()
        {
            clock.Start();
            try
            {
                Entry.Dir = AppDomain.CurrentDomain.BaseDirectory;
                File.WriteAllText(Path.Combine(Entry.Dir, "Celeste_ARFix.log"), "");
                Fix.Install();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("ARFix: " + e);
                try { Entry.Log(e.ToString()); } catch { }
            }
        }
    }
}

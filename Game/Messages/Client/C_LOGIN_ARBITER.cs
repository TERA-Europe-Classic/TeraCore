using System;
using System.IO;
using System.Linq;

namespace Tera.Game.Messages
{
    public enum LangEnum : UInt32
    {
        INT = 0,
        KR = 1,
        NA = 2,
        JP = 3,
        EU_GER = 4,
        EU_FR = 5,
        EU_EN = 6,
        TW = 7,
        RU = 8,
        CH = 9,
        THA = 10,
        SE = 11
    }

    public class C_LOGIN_ARBITER : ParsedMessage
    {
        internal C_LOGIN_ARBITER(TeraMessageReader reader)
            : base(reader)
        {
            reader.Skip(11);
            Language = (LangEnum)reader.ReadUInt32();
            // Classic+ fork: our sniffer hardcodes region "EUC" and our target
            // server runs TERA v100.02 (game release 10002). Upstream's 2707
            // was the original 2016 EU-Classic launch version; keeping it here
            // would make EachSkillResult / Login / SpawnNpc readers skip the
            // wrong number of bytes for every packet (v100.02 added fields at
            // 4000/4500/6200/6801/7100/7402/7900/8100/8600/9901/11001/11600 —
            // every gated read misses if ReleaseVersion sits at 2707).
            //
            // The *.patchVersion file override below still lets users force a
            // different release if they ever point Shinra at a non-Classic+
            // server.
            Version = reader.Factory.Region.Contains("C") ? 10002 : reader.ReadInt32();
            if (!Environment.GetCommandLineArgs().Contains("--toolbox"))
            {
                int versionFromFile = 0;

                string[] patchfile = Directory.GetFiles(
                    Directory.GetCurrentDirectory(),
                    "*.patchVersion"
                );

                if (patchfile.Length > 0)
                {
                    versionFromFile = Int32.Parse(Path.GetFileNameWithoutExtension(patchfile[0]));
                    if (versionFromFile > 11600 || versionFromFile < 1000)
                        throw new IOException(
                            "Wrong patch version, check *.patchVersion file name in your Shinrameter folder or delete it"
                        );
                    Version = versionFromFile;
                }

                reader.Factory.ReleaseVersion = Version;
                reader.Factory.ReloadSysMsg();
            }
        }

        public LangEnum Language { get; set; }
        public int Version { get; set; }
    }
}

using System;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeChineseFontProvider
    {
        private static readonly string[] PreferredFonts =
        {
            "STXingkai",
            "华文行楷",
            "STKaiti",
            "华文楷体",
            "KaiTi",
            "楷体"
        };

        private static Font writingFont;

        public static Font WritingFont
        {
            get
            {
                if (writingFont != null)
                {
                    return writingFont;
                }

                var installedFonts = Font.GetOSInstalledFontNames();
                for (var i = 0; i < PreferredFonts.Length; i++)
                {
                    for (var j = 0; j < installedFonts.Length; j++)
                    {
                        if (!string.Equals(PreferredFonts[i], installedFonts[j], StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        writingFont = Font.CreateDynamicFontFromOSFont(installedFonts[j], 80);
                        return writingFont;
                    }
                }

                writingFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return writingFont;
            }
        }
    }
}

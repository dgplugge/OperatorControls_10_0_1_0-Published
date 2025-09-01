//#region Assembly System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a
//// C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\System.Drawing.dll
//// Decompiled with ICSharpCode.Decompiler 7.1.0.6543
//#endregion

//using System.ComponentModel;
//using System.Diagnostics;
//using System.Drawing;
//using System.Drawing.Design;
//using System.Globalization;
//using System.Text;

//namespace System.Drawing
//{
//    //
//    // Summary:
//    //     Represents an ARGB (alpha, red, green, blue) color.
//    [Serializable]
//    [TypeConverter(typeof(ColorConverter))]
//    [DebuggerDisplay("{NameAndARGBValue}")]
//    [Editor("System.Drawing.Design.ColorEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
//    public struct Color
//    {
//        //
//        // Summary:
//        //     Represents a color that is null.
//        public static readonly Color Empty = default(Color);

//        private static short StateKnownColorValid = 1;

//        private static short StateARGBValueValid = 2;

//        private static short StateValueMask = StateARGBValueValid;

//        private static short StateNameValid = 8;

//        private static long NotDefinedValue = 0L;

//        private const int ARGBAlphaShift = 24;

//        private const int ARGBRedShift = 16;

//        private const int ARGBGreenShift = 8;

//        private const int ARGBBlueShift = 0;

//        private readonly string name;

//        private readonly long value;

//        private readonly short knownColor;

//        private readonly short state;

//        //
//        // Summary:
//        //     Gets a system-defined color.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Transparent => new Color(KnownColor.Transparent);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF0F8FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color AliceBlue => new Color(KnownColor.AliceBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFAEBD7.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color AntiqueWhite => new Color(KnownColor.AntiqueWhite);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00FFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Aqua => new Color(KnownColor.Aqua);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF7FFFD4.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Aquamarine => new Color(KnownColor.Aquamarine);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF0FFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Azure => new Color(KnownColor.Azure);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF5F5DC.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Beige => new Color(KnownColor.Beige);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFE4C4.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Bisque => new Color(KnownColor.Bisque);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF000000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Black => new Color(KnownColor.Black);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFEBCD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color BlanchedAlmond => new Color(KnownColor.BlanchedAlmond);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF0000FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Blue => new Color(KnownColor.Blue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF8A2BE2.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color BlueViolet => new Color(KnownColor.BlueViolet);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFA52A2A.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Brown => new Color(KnownColor.Brown);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDEB887.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color BurlyWood => new Color(KnownColor.BurlyWood);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF5F9EA0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color CadetBlue => new Color(KnownColor.CadetBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF7FFF00.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Chartreuse => new Color(KnownColor.Chartreuse);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFD2691E.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Chocolate => new Color(KnownColor.Chocolate);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF7F50.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Coral => new Color(KnownColor.Coral);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF6495ED.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color CornflowerBlue => new Color(KnownColor.CornflowerBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFF8DC.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Cornsilk => new Color(KnownColor.Cornsilk);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDC143C.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Crimson => new Color(KnownColor.Crimson);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00FFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Cyan => new Color(KnownColor.Cyan);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00008B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkBlue => new Color(KnownColor.DarkBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF008B8B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkCyan => new Color(KnownColor.DarkCyan);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFB8860B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkGoldenrod => new Color(KnownColor.DarkGoldenrod);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFA9A9A9.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkGray => new Color(KnownColor.DarkGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF006400.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkGreen => new Color(KnownColor.DarkGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFBDB76B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkKhaki => new Color(KnownColor.DarkKhaki);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF8B008B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkMagenta => new Color(KnownColor.DarkMagenta);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF556B2F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkOliveGreen => new Color(KnownColor.DarkOliveGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF8C00.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkOrange => new Color(KnownColor.DarkOrange);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF9932CC.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkOrchid => new Color(KnownColor.DarkOrchid);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF8B0000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkRed => new Color(KnownColor.DarkRed);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFE9967A.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkSalmon => new Color(KnownColor.DarkSalmon);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF8FBC8F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkSeaGreen => new Color(KnownColor.DarkSeaGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF483D8B.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkSlateBlue => new Color(KnownColor.DarkSlateBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF2F4F4F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkSlateGray => new Color(KnownColor.DarkSlateGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00CED1.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkTurquoise => new Color(KnownColor.DarkTurquoise);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF9400D3.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DarkViolet => new Color(KnownColor.DarkViolet);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF1493.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DeepPink => new Color(KnownColor.DeepPink);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00BFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DeepSkyBlue => new Color(KnownColor.DeepSkyBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF696969.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DimGray => new Color(KnownColor.DimGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF1E90FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color DodgerBlue => new Color(KnownColor.DodgerBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFB22222.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Firebrick => new Color(KnownColor.Firebrick);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFAF0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color FloralWhite => new Color(KnownColor.FloralWhite);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF228B22.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color ForestGreen => new Color(KnownColor.ForestGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF00FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Fuchsia => new Color(KnownColor.Fuchsia);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDCDCDC.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Gainsboro => new Color(KnownColor.Gainsboro);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF8F8FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color GhostWhite => new Color(KnownColor.GhostWhite);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFD700.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Gold => new Color(KnownColor.Gold);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDAA520.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Goldenrod => new Color(KnownColor.Goldenrod);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF808080.
//        //
//        // Returns:
//        //     A System.Drawing.Color strcture representing a system-defined color.
//        public static Color Gray => new Color(KnownColor.Gray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF008000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Green => new Color(KnownColor.Green);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFADFF2F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color GreenYellow => new Color(KnownColor.GreenYellow);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF0FFF0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Honeydew => new Color(KnownColor.Honeydew);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF69B4.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color HotPink => new Color(KnownColor.HotPink);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFCD5C5C.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color IndianRed => new Color(KnownColor.IndianRed);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF4B0082.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Indigo => new Color(KnownColor.Indigo);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFFF0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Ivory => new Color(KnownColor.Ivory);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF0E68C.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Khaki => new Color(KnownColor.Khaki);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFE6E6FA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Lavender => new Color(KnownColor.Lavender);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFF0F5.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LavenderBlush => new Color(KnownColor.LavenderBlush);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF7CFC00.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LawnGreen => new Color(KnownColor.LawnGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFACD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LemonChiffon => new Color(KnownColor.LemonChiffon);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFADD8E6.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightBlue => new Color(KnownColor.LightBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF08080.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightCoral => new Color(KnownColor.LightCoral);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFE0FFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightCyan => new Color(KnownColor.LightCyan);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFAFAD2.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightGoldenrodYellow => new Color(KnownColor.LightGoldenrodYellow);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF90EE90.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightGreen => new Color(KnownColor.LightGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFD3D3D3.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightGray => new Color(KnownColor.LightGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFB6C1.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightPink => new Color(KnownColor.LightPink);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFA07A.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightSalmon => new Color(KnownColor.LightSalmon);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF20B2AA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightSeaGreen => new Color(KnownColor.LightSeaGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF87CEFA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightSkyBlue => new Color(KnownColor.LightSkyBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF778899.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightSlateGray => new Color(KnownColor.LightSlateGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFB0C4DE.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightSteelBlue => new Color(KnownColor.LightSteelBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFFE0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LightYellow => new Color(KnownColor.LightYellow);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00FF00.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Lime => new Color(KnownColor.Lime);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF32CD32.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color LimeGreen => new Color(KnownColor.LimeGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFAF0E6.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Linen => new Color(KnownColor.Linen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF00FF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Magenta => new Color(KnownColor.Magenta);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF800000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Maroon => new Color(KnownColor.Maroon);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF66CDAA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumAquamarine => new Color(KnownColor.MediumAquamarine);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF0000CD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumBlue => new Color(KnownColor.MediumBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFBA55D3.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumOrchid => new Color(KnownColor.MediumOrchid);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF9370DB.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumPurple => new Color(KnownColor.MediumPurple);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF3CB371.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumSeaGreen => new Color(KnownColor.MediumSeaGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF7B68EE.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumSlateBlue => new Color(KnownColor.MediumSlateBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00FA9A.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumSpringGreen => new Color(KnownColor.MediumSpringGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF48D1CC.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumTurquoise => new Color(KnownColor.MediumTurquoise);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFC71585.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MediumVioletRed => new Color(KnownColor.MediumVioletRed);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF191970.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MidnightBlue => new Color(KnownColor.MidnightBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF5FFFA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MintCream => new Color(KnownColor.MintCream);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFE4E1.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color MistyRose => new Color(KnownColor.MistyRose);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFE4B5.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Moccasin => new Color(KnownColor.Moccasin);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFDEAD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color NavajoWhite => new Color(KnownColor.NavajoWhite);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF000080.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Navy => new Color(KnownColor.Navy);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFDF5E6.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color OldLace => new Color(KnownColor.OldLace);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF808000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Olive => new Color(KnownColor.Olive);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF6B8E23.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color OliveDrab => new Color(KnownColor.OliveDrab);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFA500.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Orange => new Color(KnownColor.Orange);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF4500.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color OrangeRed => new Color(KnownColor.OrangeRed);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDA70D6.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Orchid => new Color(KnownColor.Orchid);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFEEE8AA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PaleGoldenrod => new Color(KnownColor.PaleGoldenrod);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF98FB98.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PaleGreen => new Color(KnownColor.PaleGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFAFEEEE.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PaleTurquoise => new Color(KnownColor.PaleTurquoise);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDB7093.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PaleVioletRed => new Color(KnownColor.PaleVioletRed);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFEFD5.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PapayaWhip => new Color(KnownColor.PapayaWhip);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFDAB9.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PeachPuff => new Color(KnownColor.PeachPuff);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFCD853F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Peru => new Color(KnownColor.Peru);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFC0CB.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Pink => new Color(KnownColor.Pink);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFDDA0DD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Plum => new Color(KnownColor.Plum);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFB0E0E6.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color PowderBlue => new Color(KnownColor.PowderBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF800080.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Purple => new Color(KnownColor.Purple);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF0000.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Red => new Color(KnownColor.Red);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFBC8F8F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color RosyBrown => new Color(KnownColor.RosyBrown);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF4169E1.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color RoyalBlue => new Color(KnownColor.RoyalBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF8B4513.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SaddleBrown => new Color(KnownColor.SaddleBrown);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFA8072.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Salmon => new Color(KnownColor.Salmon);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF4A460.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SandyBrown => new Color(KnownColor.SandyBrown);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF2E8B57.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SeaGreen => new Color(KnownColor.SeaGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFF5EE.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SeaShell => new Color(KnownColor.SeaShell);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFA0522D.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Sienna => new Color(KnownColor.Sienna);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFC0C0C0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Silver => new Color(KnownColor.Silver);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF87CEEB.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SkyBlue => new Color(KnownColor.SkyBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF6A5ACD.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SlateBlue => new Color(KnownColor.SlateBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF708090.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SlateGray => new Color(KnownColor.SlateGray);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFAFA.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Snow => new Color(KnownColor.Snow);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF00FF7F.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SpringGreen => new Color(KnownColor.SpringGreen);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF4682B4.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color SteelBlue => new Color(KnownColor.SteelBlue);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFD2B48C.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Tan => new Color(KnownColor.Tan);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF008080.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Teal => new Color(KnownColor.Teal);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFD8BFD8.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Thistle => new Color(KnownColor.Thistle);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFF6347.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Tomato => new Color(KnownColor.Tomato);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF40E0D0.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Turquoise => new Color(KnownColor.Turquoise);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFEE82EE.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Violet => new Color(KnownColor.Violet);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF5DEB3.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Wheat => new Color(KnownColor.Wheat);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFFFF.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color White => new Color(KnownColor.White);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFF5F5F5.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color WhiteSmoke => new Color(KnownColor.WhiteSmoke);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FFFFFF00.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color Yellow => new Color(KnownColor.Yellow);

//        //
//        // Summary:
//        //     Gets a system-defined color that has an ARGB value of #FF9ACD32.
//        //
//        // Returns:
//        //     A System.Drawing.Color representing a system-defined color.
//        public static Color YellowGreen => new Color(KnownColor.YellowGreen);

//        //
//        // Summary:
//        //     Gets the red component value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     The red component value of this System.Drawing.Color.
//        public byte R => (byte)((Value >> 16) & 0xFF);

//        //
//        // Summary:
//        //     Gets the green component value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     The green component value of this System.Drawing.Color.
//        public byte G => (byte)((Value >> 8) & 0xFF);

//        //
//        // Summary:
//        //     Gets the blue component value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     The blue component value of this System.Drawing.Color.
//        public byte B => (byte)(Value & 0xFF);

//        //
//        // Summary:
//        //     Gets the alpha component value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     The alpha component value of this System.Drawing.Color.
//        public byte A => (byte)((Value >> 24) & 0xFF);

//        //
//        // Summary:
//        //     Gets a value indicating whether this System.Drawing.Color structure is a predefined
//        //     color. Predefined colors are represented by the elements of the System.Drawing.KnownColor
//        //     enumeration.
//        //
//        // Returns:
//        //     true if this System.Drawing.Color was created from a predefined color by using
//        //     either the System.Drawing.Color.FromName(System.String) method or the System.Drawing.Color.FromKnownColor(System.Drawing.KnownColor)
//        //     method; otherwise, false.
//        public bool IsKnownColor => (state & StateKnownColorValid) != 0;

//        //
//        // Summary:
//        //     Specifies whether this System.Drawing.Color structure is uninitialized.
//        //
//        // Returns:
//        //     This property returns true if this color is uninitialized; otherwise, false.
//        public bool IsEmpty => state == 0;

//        //
//        // Summary:
//        //     Gets a value indicating whether this System.Drawing.Color structure is a named
//        //     color or a member of the System.Drawing.KnownColor enumeration.
//        //
//        // Returns:
//        //     true if this System.Drawing.Color was created by using either the System.Drawing.Color.FromName(System.String)
//        //     method or the System.Drawing.Color.FromKnownColor(System.Drawing.KnownColor)
//        //     method; otherwise, false.
//        public bool IsNamedColor
//        {
//            get
//            {
//                if ((state & StateNameValid) == 0)
//                {
//                    return IsKnownColor;
//                }

//                return true;
//            }
//        }

//        //
//        // Summary:
//        //     Gets a value indicating whether this System.Drawing.Color structure is a system
//        //     color. A system color is a color that is used in a Windows display element. System
//        //     colors are represented by elements of the System.Drawing.KnownColor enumeration.
//        //
//        // Returns:
//        //     true if this System.Drawing.Color was created from a system color by using either
//        //     the System.Drawing.Color.FromName(System.String) method or the System.Drawing.Color.FromKnownColor(System.Drawing.KnownColor)
//        //     method; otherwise, false.
//        public bool IsSystemColor
//        {
//            get
//            {
//                if (IsKnownColor)
//                {
//                    if (knownColor > 26)
//                    {
//                        return knownColor > 167;
//                    }

//                    return true;
//                }

//                return false;
//            }
//        }

//        private string NameAndARGBValue => string.Format(CultureInfo.CurrentCulture, "{{Name={0}, ARGB=({1}, {2}, {3}, {4})}}", Name, A, R, G, B);

//        //
//        // Summary:
//        //     Gets the name of this System.Drawing.Color.
//        //
//        // Returns:
//        //     The name of this System.Drawing.Color.
//        public string Name
//        {
//            get
//            {
//                if ((state & StateNameValid) != 0)
//                {
//                    return name;
//                }

//                if (IsKnownColor)
//                {
//                    string text = KnownColorTable.KnownColorToName((KnownColor)this.knownColor);
//                    if (text != null)
//                    {
//                        return text;
//                    }

//                    KnownColor knownColor = (KnownColor)this.knownColor;
//                    return knownColor.ToString();
//                }

//                return Convert.ToString(value, 16);
//            }
//        }

//        private long Value
//        {
//            get
//            {
//                if ((state & StateValueMask) != 0)
//                {
//                    return value;
//                }

//                if (IsKnownColor)
//                {
//                    return KnownColorTable.KnownColorToArgb((KnownColor)knownColor);
//                }

//                return NotDefinedValue;
//            }
//        }

//        internal Color(KnownColor knownColor)
//        {
//            value = 0L;
//            state = StateKnownColorValid;
//            name = null;
//            this.knownColor = (short)knownColor;
//        }

//        private Color(long value, short state, string name, KnownColor knownColor)
//        {
//            this.value = value;
//            this.state = state;
//            this.name = name;
//            this.knownColor = (short)knownColor;
//        }

//        private static void CheckByte(int value, string name)
//        {
//            if (value < 0 || value > 255)
//            {
//                throw new ArgumentException(SR.GetString("InvalidEx2BoundArgument", name, value, 0, 255));
//            }
//        }

//        private static long MakeArgb(byte alpha, byte red, byte green, byte blue)
//        {
//            return (long)(uint)((red << 16) | (green << 8) | blue | (alpha << 24)) & 0xFFFFFFFFL;
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from a 32-bit ARGB value.
//        //
//        // Parameters:
//        //   argb:
//        //     A value specifying the 32-bit ARGB value.
//        //
//        // Returns:
//        //     The System.Drawing.Color structure that this method creates.
//        public static Color FromArgb(int argb)
//        {
//            return new Color(argb & 0xFFFFFFFFu, StateARGBValueValid, null, (KnownColor)0);
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from the four ARGB component (alpha,
//        //     red, green, and blue) values. Although this method allows a 32-bit value to be
//        //     passed for each component, the value of each component is limited to 8 bits.
//        //
//        // Parameters:
//        //   alpha:
//        //     The alpha component. Valid values are 0 through 255.
//        //
//        //   red:
//        //     The red component. Valid values are 0 through 255.
//        //
//        //   green:
//        //     The green component. Valid values are 0 through 255.
//        //
//        //   blue:
//        //     The blue component. Valid values are 0 through 255.
//        //
//        // Returns:
//        //     The System.Drawing.Color that this method creates.
//        //
//        // Exceptions:
//        //   T:System.ArgumentException:
//        //     alpha, red, green, or blue is less than 0 or greater than 255.
//        public static Color FromArgb(int alpha, int red, int green, int blue)
//        {
//            CheckByte(alpha, "alpha");
//            CheckByte(red, "red");
//            CheckByte(green, "green");
//            CheckByte(blue, "blue");
//            return new Color(MakeArgb((byte)alpha, (byte)red, (byte)green, (byte)blue), StateARGBValueValid, null, (KnownColor)0);
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from the specified System.Drawing.Color
//        //     structure, but with the new specified alpha value. Although this method allows
//        //     a 32-bit value to be passed for the alpha value, the value is limited to 8 bits.
//        //
//        // Parameters:
//        //   alpha:
//        //     The alpha value for the new System.Drawing.Color. Valid values are 0 through
//        //     255.
//        //
//        //   baseColor:
//        //     The System.Drawing.Color from which to create the new System.Drawing.Color.
//        //
//        // Returns:
//        //     The System.Drawing.Color that this method creates.
//        //
//        // Exceptions:
//        //   T:System.ArgumentException:
//        //     alpha is less than 0 or greater than 255.
//        public static Color FromArgb(int alpha, Color baseColor)
//        {
//            CheckByte(alpha, "alpha");
//            return new Color(MakeArgb((byte)alpha, baseColor.R, baseColor.G, baseColor.B), StateARGBValueValid, null, (KnownColor)0);
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from the specified 8-bit color values
//        //     (red, green, and blue). The alpha value is implicitly 255 (fully opaque). Although
//        //     this method allows a 32-bit value to be passed for each color component, the
//        //     value of each component is limited to 8 bits.
//        //
//        // Parameters:
//        //   red:
//        //     The red component value for the new System.Drawing.Color. Valid values are 0
//        //     through 255.
//        //
//        //   green:
//        //     The green component value for the new System.Drawing.Color. Valid values are
//        //     0 through 255.
//        //
//        //   blue:
//        //     The blue component value for the new System.Drawing.Color. Valid values are 0
//        //     through 255.
//        //
//        // Returns:
//        //     The System.Drawing.Color that this method creates.
//        //
//        // Exceptions:
//        //   T:System.ArgumentException:
//        //     red, green, or blue is less than 0 or greater than 255.
//        public static Color FromArgb(int red, int green, int blue)
//        {
//            return FromArgb(255, red, green, blue);
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from the specified predefined color.
//        //
//        // Parameters:
//        //   color:
//        //     An element of the System.Drawing.KnownColor enumeration.
//        //
//        // Returns:
//        //     The System.Drawing.Color that this method creates.
//        public static Color FromKnownColor(KnownColor color)
//        {
//            if (!ClientUtils.IsEnumValid(color, (int)color, 1, 174))
//            {
//                return FromName(color.ToString());
//            }

//            return new Color(color);
//        }

//        //
//        // Summary:
//        //     Creates a System.Drawing.Color structure from the specified name of a predefined
//        //     color.
//        //
//        // Parameters:
//        //   name:
//        //     A string that is the name of a predefined color. Valid names are the same as
//        //     the names of the elements of the System.Drawing.KnownColor enumeration.
//        //
//        // Returns:
//        //     The System.Drawing.Color that this method creates.
//        public static Color FromName(string name)
//        {
//            object namedColor = ColorConverter.GetNamedColor(name);
//            if (namedColor != null)
//            {
//                return (Color)namedColor;
//            }

//            return new Color(NotDefinedValue, StateNameValid, name, (KnownColor)0);
//        }

//        //
//        // Summary:
//        //     Gets the hue-saturation-lightness (HSL) lightness value for this System.Drawing.Color
//        //     structure.
//        //
//        // Returns:
//        //     The lightness of this System.Drawing.Color. The lightness ranges from 0.0 through
//        //     1.0, where 0.0 represents black and 1.0 represents white.
//        public float GetBrightness()
//        {
//            float num = (float)(int)R / 255f;
//            float num2 = (float)(int)G / 255f;
//            float num3 = (float)(int)B / 255f;
//            float num4 = num;
//            float num5 = num;
//            if (num2 > num4)
//            {
//                num4 = num2;
//            }

//            if (num3 > num4)
//            {
//                num4 = num3;
//            }

//            if (num2 < num5)
//            {
//                num5 = num2;
//            }

//            if (num3 < num5)
//            {
//                num5 = num3;
//            }

//            return (num4 + num5) / 2f;
//        }

//        //
//        // Summary:
//        //     Gets the hue-saturation-lightness (HSL) hue value, in degrees, for this System.Drawing.Color
//        //     structure.
//        //
//        // Returns:
//        //     The hue, in degrees, of this System.Drawing.Color. The hue is measured in degrees,
//        //     ranging from 0.0 through 360.0, in HSL color space.
//        public float GetHue()
//        {
//            if (R == G && G == B)
//            {
//                return 0f;
//            }

//            float num = (float)(int)R / 255f;
//            float num2 = (float)(int)G / 255f;
//            float num3 = (float)(int)B / 255f;
//            float num4 = 0f;
//            float num5 = num;
//            float num6 = num;
//            if (num2 > num5)
//            {
//                num5 = num2;
//            }

//            if (num3 > num5)
//            {
//                num5 = num3;
//            }

//            if (num2 < num6)
//            {
//                num6 = num2;
//            }

//            if (num3 < num6)
//            {
//                num6 = num3;
//            }

//            float num7 = num5 - num6;
//            if (num == num5)
//            {
//                num4 = (num2 - num3) / num7;
//            }
//            else if (num2 == num5)
//            {
//                num4 = 2f + (num3 - num) / num7;
//            }
//            else if (num3 == num5)
//            {
//                num4 = 4f + (num - num2) / num7;
//            }

//            num4 *= 60f;
//            if (num4 < 0f)
//            {
//                num4 += 360f;
//            }

//            return num4;
//        }

//        //
//        // Summary:
//        //     Gets the hue-saturation-lightness (HSL) saturation value for this System.Drawing.Color
//        //     structure.
//        //
//        // Returns:
//        //     The saturation of this System.Drawing.Color. The saturation ranges from 0.0 through
//        //     1.0, where 0.0 is grayscale and 1.0 is the most saturated.
//        public float GetSaturation()
//        {
//            float num = (float)(int)R / 255f;
//            float num2 = (float)(int)G / 255f;
//            float num3 = (float)(int)B / 255f;
//            float result = 0f;
//            float num4 = num;
//            float num5 = num;
//            if (num2 > num4)
//            {
//                num4 = num2;
//            }

//            if (num3 > num4)
//            {
//                num4 = num3;
//            }

//            if (num2 < num5)
//            {
//                num5 = num2;
//            }

//            if (num3 < num5)
//            {
//                num5 = num3;
//            }

//            if (num4 != num5)
//            {
//                float num6 = (num4 + num5) / 2f;
//                result = ((!((double)num6 <= 0.5)) ? ((num4 - num5) / (2f - num4 - num5)) : ((num4 - num5) / (num4 + num5)));
//            }

//            return result;
//        }

//        //
//        // Summary:
//        //     Gets the 32-bit ARGB value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     The 32-bit ARGB value of this System.Drawing.Color.
//        public int ToArgb()
//        {
//            return (int)Value;
//        }

//        //
//        // Summary:
//        //     Gets the System.Drawing.KnownColor value of this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     An element of the System.Drawing.KnownColor enumeration, if the System.Drawing.Color
//        //     is created from a predefined color by using either the System.Drawing.Color.FromName(System.String)
//        //     method or the System.Drawing.Color.FromKnownColor(System.Drawing.KnownColor)
//        //     method; otherwise, 0.
//        public KnownColor ToKnownColor()
//        {
//            return (KnownColor)knownColor;
//        }

//        //
//        // Summary:
//        //     Converts this System.Drawing.Color structure to a human-readable string.
//        //
//        // Returns:
//        //     A string that is the name of this System.Drawing.Color, if the System.Drawing.Color
//        //     is created from a predefined color by using either the System.Drawing.Color.FromName(System.String)
//        //     method or the System.Drawing.Color.FromKnownColor(System.Drawing.KnownColor)
//        //     method; otherwise, a string that consists of the ARGB component names and their
//        //     values.
//        public override string ToString()
//        {
//            StringBuilder stringBuilder = new StringBuilder(32);
//            stringBuilder.Append(GetType().Name);
//            stringBuilder.Append(" [");
//            if ((state & StateNameValid) != 0)
//            {
//                stringBuilder.Append(Name);
//            }
//            else if ((state & StateKnownColorValid) != 0)
//            {
//                stringBuilder.Append(Name);
//            }
//            else if ((state & StateValueMask) != 0)
//            {
//                stringBuilder.Append("A=");
//                stringBuilder.Append(A);
//                stringBuilder.Append(", R=");
//                stringBuilder.Append(R);
//                stringBuilder.Append(", G=");
//                stringBuilder.Append(G);
//                stringBuilder.Append(", B=");
//                stringBuilder.Append(B);
//            }
//            else
//            {
//                stringBuilder.Append("Empty");
//            }

//            stringBuilder.Append("]");
//            return stringBuilder.ToString();
//        }

//        //
//        // Summary:
//        //     Tests whether two specified System.Drawing.Color structures are equivalent.
//        //
//        // Parameters:
//        //   left:
//        //     The System.Drawing.Color that is to the left of the equality operator.
//        //
//        //   right:
//        //     The System.Drawing.Color that is to the right of the equality operator.
//        //
//        // Returns:
//        //     true if the two System.Drawing.Color structures are equal; otherwise, false.
//        public static bool operator ==(Color left, Color right)
//        {
//            if (left.value == right.value && left.state == right.state && left.knownColor == right.knownColor)
//            {
//                if (left.name == right.name)
//                {
//                    return true;
//                }

//                if (left.name == null || right.name == null)
//                {
//                    return false;
//                }

//                return left.name.Equals(right.name);
//            }

//            return false;
//        }

//        //
//        // Summary:
//        //     Tests whether two specified System.Drawing.Color structures are different.
//        //
//        // Parameters:
//        //   left:
//        //     The System.Drawing.Color that is to the left of the inequality operator.
//        //
//        //   right:
//        //     The System.Drawing.Color that is to the right of the inequality operator.
//        //
//        // Returns:
//        //     true if the two System.Drawing.Color structures are different; otherwise, false.
//        public static bool operator !=(Color left, Color right)
//        {
//            return !(left == right);
//        }

//        //
//        // Summary:
//        //     Tests whether the specified object is a System.Drawing.Color structure and is
//        //     equivalent to this System.Drawing.Color structure.
//        //
//        // Parameters:
//        //   obj:
//        //     The object to test.
//        //
//        // Returns:
//        //     true if obj is a System.Drawing.Color structure equivalent to this System.Drawing.Color
//        //     structure; otherwise, false.
//        public override bool Equals(object obj)
//        {
//            if (obj is Color)
//            {
//                Color color = (Color)obj;
//                if (value == color.value && state == color.state && knownColor == color.knownColor)
//                {
//                    if (name == color.name)
//                    {
//                        return true;
//                    }

//                    if (name == null || color.name == null)
//                    {
//                        return false;
//                    }

//                    return name.Equals(name);
//                }
//            }

//            return false;
//        }

//        //
//        // Summary:
//        //     Returns a hash code for this System.Drawing.Color structure.
//        //
//        // Returns:
//        //     An integer value that specifies the hash code for this System.Drawing.Color.
//        public override int GetHashCode()
//        {
//            return value.GetHashCode() ^ state.GetHashCode() ^ knownColor.GetHashCode();
//        }
//    }
//}
//#if false // Decompilation log
//'12' items in cache
//------------------
//Resolve: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
//Found single assembly: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
//Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\mscorlib.dll'
//------------------
//Resolve: 'System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
//Found single assembly: 'System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
//Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\System.dll'
//------------------
//Resolve: 'System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
//Could not find by name: 'System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
//#endif

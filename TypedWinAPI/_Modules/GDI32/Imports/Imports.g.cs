


#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDI32;

/// <summary>
/// API imports from <![CDATA[gdi32.dll]]>
/// </summary>
public static unsafe partial class GDI32
{
	public const string LibName = "gdi32.dll";

	#region #[0] [Live-Cycle]

	#region #[1] [Create]

		#region #[Import] [CreateCompatibleDC]

		/// <summary>
		/// <![CDATA[CreateCompatibleDC]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] If null, creates a memory DC compatible with the current screen.</param>

		[DllImport(LibName, EntryPoint = "CreateCompatibleDC", ExactSpelling = true)]
		public static extern DeviceContextHandle CreateCompatibleDC(
			DeviceContextHandle hdc
		);

		#endregion

		#region #[Import] [CreateCompatibleBitmap]

		/// <summary>
		/// <![CDATA[CreateCompatibleBitmap]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="cx">[Value] </param>
		/// <param name="cy">[Value] </param>

		[DllImport(LibName, EntryPoint = "CreateCompatibleBitmap", ExactSpelling = true)]
		public static extern BitmapHandle CreateCompatibleBitmap(
			DeviceContextHandle hdc,
			int cx,
			int cy
		);

		#endregion

		#region #[Import] [CreateSolidBrush]

		/// <summary>
		/// <![CDATA[CreateSolidBrush]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="crColor">[Value] </param>

		[DllImport(LibName, EntryPoint = "CreateSolidBrush", ExactSpelling = true)]
		public static extern BrushHandle CreateSolidBrush(
			ColorRGBX32 crColor
		);

		#endregion

		#region #[Import] [CreateHatchBrush]

		/// <summary>
		/// <![CDATA[CreateHatchBrush]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="iHatch">[Value] </param>
		/// <param name="color">[Value] </param>

		[DllImport(LibName, EntryPoint = "CreateHatchBrush", ExactSpelling = true)]
		public static extern BrushHandle CreateHatchBrush(
			HatchStyle iHatch,
			ColorRGBX32 color
		);

		#endregion

		#region #[Import] [CreatePen]

		/// <summary>
		/// <![CDATA[CreatePen]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="fnPenStyle">[Value] </param>
		/// <param name="nWidth">[Value] 0 creates a 1-pixel cosmetic pen regardless of transformations.</param>
		/// <param name="crColor">[Value] </param>

		[DllImport(LibName, EntryPoint = "CreatePen", ExactSpelling = true)]
		public static extern PenHandle CreatePen(
			PenStyles fnPenStyle,
			int nWidth,
			ColorRGBX32 crColor
		);

		#endregion

		#region #[Import] [CreateFontW]

		/// <summary>
		/// <![CDATA[CreateFontW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="nHeight">[Value] </param>
		/// <param name="nWidth">[Value] </param>
		/// <param name="nEscapement">[Value] </param>
		/// <param name="nOrientation">[Value] </param>
		/// <param name="fnWeight">[Value] </param>
		/// <param name="fdwItalic">[Value] </param>
		/// <param name="fdwUnderline">[Value] </param>
		/// <param name="fdwStrikeOut">[Value] </param>
		/// <param name="fdwCharSet">[Value] </param>
		/// <param name="fdwOutputPrecision">[Value] </param>
		/// <param name="fdwClipPrecision">[Value] </param>
		/// <param name="fdwQuality">[Value] </param>
		/// <param name="fdwPitchAndFamily">[Value] </param>
		/// <param name="lpszFace">[String] [Utf16] [Optional] [In] Null-terminated. Max 32 chars including null terminator.</param>

		[DllImport(LibName, EntryPoint = "CreateFontW", ExactSpelling = true)]
		public static extern FontHandle CreateFontW(
			int nHeight,
			int nWidth,
			int nEscapement,
			int nOrientation,
			FontWeight fnWeight,
			byte fdwItalic,
			byte fdwUnderline,
			byte fdwStrikeOut,
			FontCharacterSet fdwCharSet,
			FontOutputPrecision fdwOutputPrecision,
			FontClipPrecision fdwClipPrecision,
			FontQuality fdwQuality,
			FontPitchAndFamily fdwPitchAndFamily,
			char* lpszFace
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateFontW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="nHeight">[Value] </param>
		/// <param name="nWidth">[Value] </param>
		/// <param name="nEscapement">[Value] </param>
		/// <param name="nOrientation">[Value] </param>
		/// <param name="fnWeight">[Value] </param>
		/// <param name="fdwItalic">[Value] </param>
		/// <param name="fdwUnderline">[Value] </param>
		/// <param name="fdwStrikeOut">[Value] </param>
		/// <param name="fdwCharSet">[Value] </param>
		/// <param name="fdwOutputPrecision">[Value] </param>
		/// <param name="fdwClipPrecision">[Value] </param>
		/// <param name="fdwQuality">[Value] </param>
		/// <param name="fdwPitchAndFamily">[Value] </param>
		/// <param name="lpszFace">[String] [Utf16] [Optional] [In] Null-terminated. Max 32 chars including null terminator.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FontHandle CreateFontW(
			int nHeight,
			int nWidth,
			int nEscapement,
			int nOrientation,
			FontWeight fnWeight,
			byte fdwItalic,
			byte fdwUnderline,
			byte fdwStrikeOut,
			FontCharacterSet fdwCharSet,
			FontOutputPrecision fdwOutputPrecision,
			FontClipPrecision fdwClipPrecision,
			FontQuality fdwQuality,
			FontPitchAndFamily fdwPitchAndFamily,
			scoped ReadOnlySpan<char> lpszFace
		)
		{
			fixed (char* fixed_lpszFace = lpszFace)
				return CreateFontW(
					nHeight,
					nWidth,
					nEscapement,
					nOrientation,
					fnWeight,
					fdwItalic,
					fdwUnderline,
					fdwStrikeOut,
					fdwCharSet,
					fdwOutputPrecision,
					fdwClipPrecision,
					fdwQuality,
					fdwPitchAndFamily,
					fixed_lpszFace
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Delete]

		#region #[Import] [DeleteObject]

		/// <summary>
		/// Fails if the object is currently selected into a DC.
		/// </summary>
		/// <param name="ho">[Value] </param>

		[DllImport(LibName, EntryPoint = "DeleteObject", ExactSpelling = true)]
		public static extern Bool32 DeleteObject(
			GDIObjectHandle ho
		);

		#endregion

		#region #[Import] [DeleteDC]

		/// <summary>
		/// Do not use for DCs obtained via GetDC; use ReleaseDC instead.
		/// </summary>
		/// <param name="hdc">[Value] </param>

		[DllImport(LibName, EntryPoint = "DeleteDC", ExactSpelling = true)]
		public static extern Bool32 DeleteDC(
			DeviceContextHandle hdc
		);

		#endregion

	#endregion

	#region #[1] [Object select & get stock]

		#region #[Import] [SelectObject]

		/// <summary>
		/// Returns the previously selected object, or HGDI_ERROR (-1) on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="h">[Value] </param>

		[DllImport(LibName, EntryPoint = "SelectObject", ExactSpelling = true)]
		public static extern GDIObjectHandle SelectObject(
			DeviceContextHandle hdc,
			GDIObjectHandle h
		);

		#endregion

		#region #[Import] [GetStockObject]

		/// <summary>
		/// Stock objects do not need to be deleted with DeleteObject.
		/// </summary>
		/// <param name="i">[Value] </param>

		[DllImport(LibName, EntryPoint = "GetStockObject", ExactSpelling = true)]
		public static extern GDIObjectHandle GetStockObject(
			StockObject i
		);

		#endregion

	#endregion

	#region #[1] [Save and restore DC]

		#region #[Import] [SaveDC]

		/// <summary>
		/// Returns saved state ID (positive), or 0 on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>

		[DllImport(LibName, EntryPoint = "SaveDC", ExactSpelling = true)]
		public static extern int SaveDC(
			DeviceContextHandle hdc
		);

		#endregion

		#region #[Import] [RestoreDC]

		/// <summary>
		/// <![CDATA[RestoreDC]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="nSavedDC">[Value] Positive ID from SaveDC, or negative relative offset (-1 restores the most recent state).</param>

		[DllImport(LibName, EntryPoint = "RestoreDC", ExactSpelling = true)]
		public static extern Bool32 RestoreDC(
			DeviceContextHandle hdc,
			int nSavedDC
		);

		#endregion

	#endregion

	#endregion

	#region #[0] [Clipping and Regions]

		#region #[Import] [CreateRectRgn]

		/// <summary>
		/// <![CDATA[CreateRectRgn]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="x1">[Value] </param>
		/// <param name="y1">[Value] </param>
		/// <param name="x2">[Value] </param>
		/// <param name="y2">[Value] </param>

		[DllImport(LibName, EntryPoint = "CreateRectRgn", ExactSpelling = true)]
		public static extern RegionHandle CreateRectRgn(
			int x1,
			int y1,
			int x2,
			int y2
		);

		#endregion

		#region #[Import] [SelectClipRgn]

		/// <summary>
		/// <![CDATA[SelectClipRgn]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="hrgn">[Value] If null, removes the current clipping region.</param>

		[DllImport(LibName, EntryPoint = "SelectClipRgn", ExactSpelling = true)]
		public static extern RegionType SelectClipRgn(
			DeviceContextHandle hdc,
			RegionHandle hrgn
		);

		#endregion

		#region #[Import] [CombineRgn]

		/// <summary>
		/// <![CDATA[CombineRgn]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hrgnDest">[Value] </param>
		/// <param name="hrgnSrc1">[Value] </param>
		/// <param name="hrgnSrc2">[Value] Ignored when iMode is RGN_COPY.</param>
		/// <param name="iMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "CombineRgn", ExactSpelling = true)]
		public static extern RegionType CombineRgn(
			RegionHandle hrgnDest,
			RegionHandle hrgnSrc1,
			RegionHandle hrgnSrc2,
			RegionCombineMode iMode
		);

		#endregion

	#endregion

	#region #[0] [Draw]

	#region #[1] [Settings]

		#region #[Import] [SetBkMode]

		/// <summary>
		/// <![CDATA[SetBkMode]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="mode">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetBkMode", ExactSpelling = true)]
		public static extern BackgroundMode SetBkMode(
			DeviceContextHandle hdc,
			BackgroundMode mode
		);

		#endregion

		#region #[Import] [SetBkColor]

		/// <summary>
		/// Returns previous color, or CLR_INVALID (0xFFFFFFFF) on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="color">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetBkColor", ExactSpelling = true)]
		public static extern ColorRGBX32 SetBkColor(
			DeviceContextHandle hdc,
			ColorRGBX32 color
		);

		#endregion

		#region #[Import] [SetDCBrushColor]

		/// <summary>
		/// Requires DC_BRUSH to be selected. Returns CLR_INVALID on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="color">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetDCBrushColor", ExactSpelling = true)]
		public static extern ColorRGBX32 SetDCBrushColor(
			DeviceContextHandle hdc,
			ColorRGBX32 color
		);

		#endregion

		#region #[Import] [SetDCPenColor]

		/// <summary>
		/// Requires DC_PEN to be selected. Returns CLR_INVALID on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="color">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetDCPenColor", ExactSpelling = true)]
		public static extern ColorRGBX32 SetDCPenColor(
			DeviceContextHandle hdc,
			ColorRGBX32 color
		);

		#endregion

		#region #[Import] [MoveToEx]

		/// <summary>
		/// <![CDATA[MoveToEx]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="lpPoint">[Pointer] [Optional] [Out] Receives the previous current position.</param>

		[DllImport(LibName, EntryPoint = "MoveToEx", ExactSpelling = true)]
		public static extern Bool32 MoveToEx(
			DeviceContextHandle hdc,
			int x,
			int y,
			Point32* lpPoint
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[MoveToEx]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="lpPoint">[Pointer] [Optional] [Out] Receives the previous current position.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 MoveToEx(
			DeviceContextHandle hdc,
			int x,
			int y,
			scoped out Point32 lpPoint
		)
		{
			Unsafe.SkipInit(out lpPoint);

			fixed (Point32* fixed_lpPoint = &lpPoint)
				return MoveToEx(
					hdc,
					x,
					y,
					fixed_lpPoint
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Primitives]

		#region #[Import] [LineTo]

		/// <summary>
		/// <![CDATA[LineTo]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>

		[DllImport(LibName, EntryPoint = "LineTo", ExactSpelling = true)]
		public static extern Bool32 LineTo(
			DeviceContextHandle hdc,
			int x,
			int y
		);

		#endregion

		#region #[Import] [Rectangle]

		/// <summary>
		/// <![CDATA[Rectangle]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="left">[Value] </param>
		/// <param name="top">[Value] </param>
		/// <param name="right">[Value] </param>
		/// <param name="bottom">[Value] </param>

		[DllImport(LibName, EntryPoint = "Rectangle", ExactSpelling = true)]
		public static extern Bool32 Rectangle(
			DeviceContextHandle hdc,
			int left,
			int top,
			int right,
			int bottom
		);

		#endregion

		#region #[Import] [Ellipse]

		/// <summary>
		/// <![CDATA[Ellipse]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="left">[Value] </param>
		/// <param name="top">[Value] </param>
		/// <param name="right">[Value] </param>
		/// <param name="bottom">[Value] </param>

		[DllImport(LibName, EntryPoint = "Ellipse", ExactSpelling = true)]
		public static extern Bool32 Ellipse(
			DeviceContextHandle hdc,
			int left,
			int top,
			int right,
			int bottom
		);

		#endregion

		#region #[Import] [RoundRect]

		/// <summary>
		/// <![CDATA[RoundRect]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="left">[Value] </param>
		/// <param name="top">[Value] </param>
		/// <param name="right">[Value] </param>
		/// <param name="bottom">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "RoundRect", ExactSpelling = true)]
		public static extern Bool32 RoundRect(
			DeviceContextHandle hdc,
			int left,
			int top,
			int right,
			int bottom,
			int width,
			int height
		);

		#endregion

		#region #[Import] [Polygon]

		/// <summary>
		/// <![CDATA[Polygon]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="apt">[Array] [In] </param>
		/// <param name="cpt">[Value] Must be >= 2.</param>

		[DllImport(LibName, EntryPoint = "Polygon", ExactSpelling = true)]
		public static extern Bool32 Polygon(
			DeviceContextHandle hdc,
			Point32* apt,
			int cpt
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[Polygon]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="apt">[Array] [In] </param>
		/// <param name="cpt">[Value] Must be >= 2.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 Polygon(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<Point32> apt,
			int cpt
		)
		{
			fixed (Point32* fixed_apt = apt)
				return Polygon(
					hdc,
					fixed_apt,
					cpt
				);
		}

		#endregion

		#endregion

		#region #[Import] [Polyline]

		/// <summary>
		/// <![CDATA[Polyline]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="apt">[Array] [In] </param>
		/// <param name="cpt">[Value] Must be >= 2.</param>

		[DllImport(LibName, EntryPoint = "Polyline", ExactSpelling = true)]
		public static extern Bool32 Polyline(
			DeviceContextHandle hdc,
			Point32* apt,
			int cpt
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[Polyline]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="apt">[Array] [In] </param>
		/// <param name="cpt">[Value] Must be >= 2.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 Polyline(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<Point32> apt,
			int cpt
		)
		{
			fixed (Point32* fixed_apt = apt)
				return Polyline(
					hdc,
					fixed_apt,
					cpt
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Text]

		#region #[Import] [SetTextColor]

		/// <summary>
		/// Returns previous color, or CLR_INVALID (0xFFFFFFFF) on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="crColor">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetTextColor", ExactSpelling = true)]
		public static extern ColorRGBX32 SetTextColor(
			DeviceContextHandle hdc,
			ColorRGBX32 crColor
		);

		#endregion

		#region #[Import] [TextOutW]

		/// <summary>
		/// <![CDATA[TextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>

		[DllImport(LibName, EntryPoint = "TextOutW", ExactSpelling = true)]
		public static extern Bool32 TextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			char* lpString,
			int len
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[TextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			scoped ReadOnlySpan<char> lpString,
			int len
		)
		{
			fixed (char* fixed_lpString = lpString)
				return TextOutW(
					hdc,
					x,
					y,
					fixed_lpString,
					len
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetTextExtentPoint32W]

		/// <summary>
		/// <![CDATA[GetTextExtentPoint32W]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>
		/// <param name="lpSize">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GetTextExtentPoint32W", ExactSpelling = true)]
		public static extern Bool32 GetTextExtentPoint32W(
			DeviceContextHandle hdc,
			char* lpString,
			int len,
			Size32* lpSize
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetTextExtentPoint32W]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>
		/// <param name="lpSize">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetTextExtentPoint32W(
			DeviceContextHandle hdc,
			char* lpString,
			int len,
			scoped out Size32 lpSize
		)
		{
			Unsafe.SkipInit(out lpSize);

			fixed (Size32* fixed_lpSize = &lpSize)
				return GetTextExtentPoint32W(
					hdc,
					lpString,
					len,
					fixed_lpSize
				);
		}
		/// <summary>
		/// <![CDATA[GetTextExtentPoint32W]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>
		/// <param name="lpSize">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetTextExtentPoint32W(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<char> lpString,
			int len,
			Size32* lpSize
		)
		{
			fixed (char* fixed_lpString = lpString)
				return GetTextExtentPoint32W(
					hdc,
					fixed_lpString,
					len,
					lpSize
				);
		}
		/// <summary>
		/// <![CDATA[GetTextExtentPoint32W]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="lpString">[String] [Utf16] [In] Does not need to be null-terminated; length is specified by len.</param>
		/// <param name="len">[Value] </param>
		/// <param name="lpSize">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetTextExtentPoint32W(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<char> lpString,
			int len,
			scoped out Size32 lpSize
		)
		{
			Unsafe.SkipInit(out lpSize);

			fixed (char* fixed_lpString = lpString)
			fixed (Size32* fixed_lpSize = &lpSize)
				return GetTextExtentPoint32W(
					hdc,
					fixed_lpString,
					len,
					fixed_lpSize
				);
		}

		#endregion

		#endregion

		#region #[Import] [ExtTextOutW]

		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[DllImport(LibName, EntryPoint = "ExtTextOutW", ExactSpelling = true)]
		public static extern Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			Rectangle32* lprect,
			char* lpString,
			uint c,
			int* lpDx
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			Rectangle32* lprect,
			char* lpString,
			uint c,
			scoped ReadOnlySpan<int> lpDx
		)
		{
			fixed (int* fixed_lpDx = lpDx)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					lprect,
					lpString,
					c,
					fixed_lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			Rectangle32* lprect,
			scoped ReadOnlySpan<char> lpString,
			uint c,
			int* lpDx
		)
		{
			fixed (char* fixed_lpString = lpString)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					lprect,
					fixed_lpString,
					c,
					lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			Rectangle32* lprect,
			scoped ReadOnlySpan<char> lpString,
			uint c,
			scoped ReadOnlySpan<int> lpDx
		)
		{
			fixed (char* fixed_lpString = lpString)
			fixed (int* fixed_lpDx = lpDx)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					lprect,
					fixed_lpString,
					c,
					fixed_lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			scoped in Rectangle32 lprect,
			char* lpString,
			uint c,
			int* lpDx
		)
		{
			fixed (Rectangle32* fixed_lprect = &lprect)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					fixed_lprect,
					lpString,
					c,
					lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			scoped in Rectangle32 lprect,
			char* lpString,
			uint c,
			scoped ReadOnlySpan<int> lpDx
		)
		{
			fixed (Rectangle32* fixed_lprect = &lprect)
			fixed (int* fixed_lpDx = lpDx)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					fixed_lprect,
					lpString,
					c,
					fixed_lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			scoped in Rectangle32 lprect,
			scoped ReadOnlySpan<char> lpString,
			uint c,
			int* lpDx
		)
		{
			fixed (Rectangle32* fixed_lprect = &lprect)
			fixed (char* fixed_lpString = lpString)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					fixed_lprect,
					fixed_lpString,
					c,
					lpDx
				);
		}
		/// <summary>
		/// <![CDATA[ExtTextOutW]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="options">[Value] </param>
		/// <param name="lprect">[Pointer] [Optional] [In] </param>
		/// <param name="lpString">[String] [Utf16] [Optional] [In] Does not need to be null-terminated; length is specified by c.</param>
		/// <param name="c">[Value] </param>
		/// <param name="lpDx">[Array] [Optional] [In] Optional intercharacter spacing array.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ExtTextOutW(
			DeviceContextHandle hdc,
			int x,
			int y,
			ExtendedTextOutOptions options,
			scoped in Rectangle32 lprect,
			scoped ReadOnlySpan<char> lpString,
			uint c,
			scoped ReadOnlySpan<int> lpDx
		)
		{
			fixed (Rectangle32* fixed_lprect = &lprect)
			fixed (char* fixed_lpString = lpString)
			fixed (int* fixed_lpDx = lpDx)
				return ExtTextOutW(
					hdc,
					x,
					y,
					options,
					fixed_lprect,
					fixed_lpString,
					c,
					fixed_lpDx
				);
		}

		#endregion

		#endregion

		#region #[Import] [SetTextAlign]

		/// <summary>
		/// Returns previous alignment flags, or GDI_ERROR (0xFFFFFFFF) on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="align">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetTextAlign", ExactSpelling = true)]
		public static extern uint SetTextAlign(
			DeviceContextHandle hdc,
			TextAlignmentFlags align
		);

		#endregion

	#endregion

	#region #[1] [Images]

		#region #[Import] [BitBlt]


		/// <summary>
		/// <![CDATA[BitBlt]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdcDest">[Value] </param>
		/// <param name="xDest">[Value] </param>
		/// <param name="yDest">[Value] </param>
		/// <param name="w">[Value] </param>
		/// <param name="h">[Value] </param>
		/// <param name="hdcSource">[Value] </param>
		/// <param name="xSrc">[Value] </param>
		/// <param name="ySrc">[Value] </param>
		/// <param name="rop">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 BitBlt(
			DeviceContextHandle hdcDest,
			int xDest,
			int yDest,
			int w,
			int h,
			DeviceContextHandle hdcSource,
			int xSrc,
			int ySrc,
			TernaryRasterOperations rop
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__BitBlt(
					hdcDest,
					xDest,
					yDest,
					w,
					h,
					hdcSource,
					xSrc,
					ySrc,
					rop
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "BitBlt", ExactSpelling = true)]
			static extern Bool32 __BitBlt(
				DeviceContextHandle hdcDest,
				int xDest,
				int yDest,
				int w,
				int h,
				DeviceContextHandle hdcSource,
				int xSrc,
				int ySrc,
				TernaryRasterOperations rop
			);
		}

		#endregion

		#region #[Import] [PatBlt]

		/// <summary>
		/// <![CDATA[PatBlt]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="w">[Value] </param>
		/// <param name="h">[Value] </param>
		/// <param name="rop">[Value] </param>

		[DllImport(LibName, EntryPoint = "PatBlt", ExactSpelling = true)]
		public static extern Bool32 PatBlt(
			DeviceContextHandle hdc,
			int x,
			int y,
			int w,
			int h,
			TernaryRasterOperations rop
		);

		#endregion

		#region #[Import] [CreateDIBSection]


		/// <summary>
		/// <![CDATA[CreateDIBSection]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] Used only when iUsage is DIB_PAL_COLORS.</param>
		/// <param name="pbmi">[Pointer] [In] </param>
		/// <param name="iUsage">[Value] </param>
		/// <param name="ppvBits">[Pointer] [Optional] [Out] Receives pointer to the DIB bit values.</param>
		/// <param name="hSection">[Value] Optional file-mapping object handle.</param>
		/// <param name="dwOffset">[Value] Ignored if hSection is null. Must be a multiple of sizeof(uint).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BitmapHandle CreateDIBSection(
			DeviceContextHandle hdc,
			BitmapInfoHeader* pbmi,
			DibColorUsage iUsage,
			byte** ppvBits,
			Handle hSection,
			uint dwOffset
		)
		{
			int __lastError;
            BitmapHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateDIBSection(
					hdc,
					pbmi,
					iUsage,
					ppvBits,
					hSection,
					dwOffset
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateDIBSection", ExactSpelling = true)]
			static extern BitmapHandle __CreateDIBSection(
				DeviceContextHandle hdc,
				BitmapInfoHeader* pbmi,
				DibColorUsage iUsage,
				byte** ppvBits,
				Handle hSection,
				uint dwOffset
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateDIBSection]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] Used only when iUsage is DIB_PAL_COLORS.</param>
		/// <param name="pbmi">[Pointer] [In] </param>
		/// <param name="iUsage">[Value] </param>
		/// <param name="ppvBits">[Pointer] [Optional] [Out] Receives pointer to the DIB bit values.</param>
		/// <param name="hSection">[Value] Optional file-mapping object handle.</param>
		/// <param name="dwOffset">[Value] Ignored if hSection is null. Must be a multiple of sizeof(uint).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BitmapHandle CreateDIBSection(
			DeviceContextHandle hdc,
			BitmapInfoHeader* pbmi,
			DibColorUsage iUsage,
			scoped out byte* ppvBits,
			Handle hSection,
			uint dwOffset
		)
		{
			ppvBits = null; //Instead of Unsafe.SkipInit(out ppvBits) cause generic can't be pointer type.

			fixed (byte** fixed_ppvBits = &ppvBits)
				return CreateDIBSection(
					hdc,
					pbmi,
					iUsage,
					fixed_ppvBits,
					hSection,
					dwOffset
				);
		}
		/// <summary>
		/// <![CDATA[CreateDIBSection]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] Used only when iUsage is DIB_PAL_COLORS.</param>
		/// <param name="pbmi">[Pointer] [In] </param>
		/// <param name="iUsage">[Value] </param>
		/// <param name="ppvBits">[Pointer] [Optional] [Out] Receives pointer to the DIB bit values.</param>
		/// <param name="hSection">[Value] Optional file-mapping object handle.</param>
		/// <param name="dwOffset">[Value] Ignored if hSection is null. Must be a multiple of sizeof(uint).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BitmapHandle CreateDIBSection(
			DeviceContextHandle hdc,
			scoped in BitmapInfoHeader pbmi,
			DibColorUsage iUsage,
			byte** ppvBits,
			Handle hSection,
			uint dwOffset
		)
		{
			fixed (BitmapInfoHeader* fixed_pbmi = &pbmi)
				return CreateDIBSection(
					hdc,
					fixed_pbmi,
					iUsage,
					ppvBits,
					hSection,
					dwOffset
				);
		}
		/// <summary>
		/// <![CDATA[CreateDIBSection]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] Used only when iUsage is DIB_PAL_COLORS.</param>
		/// <param name="pbmi">[Pointer] [In] </param>
		/// <param name="iUsage">[Value] </param>
		/// <param name="ppvBits">[Pointer] [Optional] [Out] Receives pointer to the DIB bit values.</param>
		/// <param name="hSection">[Value] Optional file-mapping object handle.</param>
		/// <param name="dwOffset">[Value] Ignored if hSection is null. Must be a multiple of sizeof(uint).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BitmapHandle CreateDIBSection(
			DeviceContextHandle hdc,
			scoped in BitmapInfoHeader pbmi,
			DibColorUsage iUsage,
			scoped out byte* ppvBits,
			Handle hSection,
			uint dwOffset
		)
		{
			ppvBits = null; //Instead of Unsafe.SkipInit(out ppvBits) cause generic can't be pointer type.

			fixed (BitmapInfoHeader* fixed_pbmi = &pbmi)
			fixed (byte** fixed_ppvBits = &ppvBits)
				return CreateDIBSection(
					hdc,
					fixed_pbmi,
					iUsage,
					fixed_ppvBits,
					hSection,
					dwOffset
				);
		}

		#endregion

		#endregion

		#region #[Import] [StretchBlt]

		/// <summary>
		/// <![CDATA[StretchBlt]]> from <![CDATA[gdi32.dll]]>
		/// </summary>
		/// <param name="hdcDest">[Value] </param>
		/// <param name="xDest">[Value] </param>
		/// <param name="yDest">[Value] </param>
		/// <param name="wDest">[Value] </param>
		/// <param name="hDest">[Value] </param>
		/// <param name="hdcSrc">[Value] </param>
		/// <param name="xSrc">[Value] </param>
		/// <param name="ySrc">[Value] </param>
		/// <param name="wSrc">[Value] </param>
		/// <param name="hSrc">[Value] </param>
		/// <param name="rop">[Value] </param>

		[DllImport(LibName, EntryPoint = "StretchBlt", ExactSpelling = true)]
		public static extern Bool32 StretchBlt(
			DeviceContextHandle hdcDest,
			int xDest,
			int yDest,
			int wDest,
			int hDest,
			DeviceContextHandle hdcSrc,
			int xSrc,
			int ySrc,
			int wSrc,
			int hSrc,
			TernaryRasterOperations rop
		);

		#endregion

		#region #[Import] [SetStretchBltMode]

		/// <summary>
		/// Returns previous mode, or 0 / ERROR_INVALID_PARAMETER on failure.
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="mode">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetStretchBltMode", ExactSpelling = true)]
		public static extern int SetStretchBltMode(
			DeviceContextHandle hdc,
			BitmapStretchMode mode
		);

		#endregion

	#endregion

	#endregion
}
#nullable disable

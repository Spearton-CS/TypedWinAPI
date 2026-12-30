


#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.GDIPlus;

/// <summary>
/// API imports from <![CDATA[gdiplus.dll]]>
/// </summary>
public static unsafe partial class GDIPlus
{
	public const string LibName = "gdiplus.dll";

	#region #[0] [Init and Deinit]

		#region #[Import] [GdiplusStartup]

		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[DllImport(LibName, EntryPoint = "GdiplusStartup", ExactSpelling = true)]
		public static extern GpStatus GdiplusStartup(
			GpSessionTokenHandle* token,
			GpStartupInput* input,
			GpStartupOutput* output
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			GpSessionTokenHandle* token,
			GpStartupInput* input,
			scoped out GpStartupOutput output
		)
		{
			Unsafe.SkipInit(out output);

			fixed (GpStartupOutput* fixed_output = &output)
				return GdiplusStartup(
					token,
					input,
					fixed_output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			GpSessionTokenHandle* token,
			scoped in GpStartupInput input,
			GpStartupOutput* output
		)
		{
			fixed (GpStartupInput* fixed_input = &input)
				return GdiplusStartup(
					token,
					fixed_input,
					output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			GpSessionTokenHandle* token,
			scoped in GpStartupInput input,
			scoped out GpStartupOutput output
		)
		{
			Unsafe.SkipInit(out output);

			fixed (GpStartupInput* fixed_input = &input)
			fixed (GpStartupOutput* fixed_output = &output)
				return GdiplusStartup(
					token,
					fixed_input,
					fixed_output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			scoped out GpSessionTokenHandle token,
			GpStartupInput* input,
			GpStartupOutput* output
		)
		{
			Unsafe.SkipInit(out token);

			fixed (GpSessionTokenHandle* fixed_token = &token)
				return GdiplusStartup(
					fixed_token,
					input,
					output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			scoped out GpSessionTokenHandle token,
			GpStartupInput* input,
			scoped out GpStartupOutput output
		)
		{
			Unsafe.SkipInit(out token);

			Unsafe.SkipInit(out output);

			fixed (GpSessionTokenHandle* fixed_token = &token)
			fixed (GpStartupOutput* fixed_output = &output)
				return GdiplusStartup(
					fixed_token,
					input,
					fixed_output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			scoped out GpSessionTokenHandle token,
			scoped in GpStartupInput input,
			GpStartupOutput* output
		)
		{
			Unsafe.SkipInit(out token);

			fixed (GpSessionTokenHandle* fixed_token = &token)
			fixed (GpStartupInput* fixed_input = &input)
				return GdiplusStartup(
					fixed_token,
					fixed_input,
					output
				);
		}
		/// <summary>
		/// <![CDATA[GdiplusStartup]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Pointer] [Out] </param>
		/// <param name="input">[Pointer] [In] GdiplusVersion must be set to 1.</param>
		/// <param name="output">[Pointer] [Optional] [Out] Required only when SuppressBackgroundThread is true.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdiplusStartup(
			scoped out GpSessionTokenHandle token,
			scoped in GpStartupInput input,
			scoped out GpStartupOutput output
		)
		{
			Unsafe.SkipInit(out token);

			Unsafe.SkipInit(out output);

			fixed (GpSessionTokenHandle* fixed_token = &token)
			fixed (GpStartupInput* fixed_input = &input)
			fixed (GpStartupOutput* fixed_output = &output)
				return GdiplusStartup(
					fixed_token,
					fixed_input,
					fixed_output
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdiplusShutdown]

		/// <summary>
		/// <![CDATA[GdiplusShutdown]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="token">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdiplusShutdown", ExactSpelling = true)]
		public static extern void GdiplusShutdown(
			GpSessionTokenHandle token
		);

		#endregion

	#endregion

	#region #[0] [Live cycle]

	#region #[1] [Create]

		#region #[Import] [GdipCreateFromHDC]

		/// <summary>
		/// <![CDATA[GdipCreateFromHDC]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="graphics">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateFromHDC", ExactSpelling = true)]
		public static extern GpStatus GdipCreateFromHDC(
			DeviceContextHandle hdc,
			GpGraphicsHandle* graphics
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateFromHDC]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="graphics">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateFromHDC(
			DeviceContextHandle hdc,
			scoped out GpGraphicsHandle graphics
		)
		{
			Unsafe.SkipInit(out graphics);

			fixed (GpGraphicsHandle* fixed_graphics = &graphics)
				return GdipCreateFromHDC(
					hdc,
					fixed_graphics
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateBitmapFromHBITMAP]

		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromHBITMAP]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="hbm">[Value] </param>
		/// <param name="hpal">[Value] Optional palette handle.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateBitmapFromHBITMAP", ExactSpelling = true)]
		public static extern GpStatus GdipCreateBitmapFromHBITMAP(
			BitmapHandle hbm,
			PaletteHandle hpal,
			GpBitmapHandle* bitmap
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromHBITMAP]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="hbm">[Value] </param>
		/// <param name="hpal">[Value] Optional palette handle.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateBitmapFromHBITMAP(
			BitmapHandle hbm,
			PaletteHandle hpal,
			scoped out GpBitmapHandle bitmap
		)
		{
			Unsafe.SkipInit(out bitmap);

			fixed (GpBitmapHandle* fixed_bitmap = &bitmap)
				return GdipCreateBitmapFromHBITMAP(
					hbm,
					hpal,
					fixed_bitmap
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateBitmapFromScan0]

		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromScan0]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="stride">[Value] Must be a multiple of 4. Negative value indicates bottom-up layout.</param>
		/// <param name="format">[Value] </param>
		/// <param name="scan0">[Array] [Optional] [Escapes] [InOut] If null, GDI+ allocates the buffer. Otherwise must remain pinned for the lifetime of the bitmap.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateBitmapFromScan0", ExactSpelling = true)]
		public static extern GpStatus GdipCreateBitmapFromScan0(
			int width,
			int height,
			int stride,
			GpPixelFormat format,
			byte* scan0,
			GpBitmapHandle* bitmap
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromScan0]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="stride">[Value] Must be a multiple of 4. Negative value indicates bottom-up layout.</param>
		/// <param name="format">[Value] </param>
		/// <param name="scan0">[Array] [Optional] [Escapes] [InOut] If null, GDI+ allocates the buffer. Otherwise must remain pinned for the lifetime of the bitmap.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateBitmapFromScan0(
			int width,
			int height,
			int stride,
			GpPixelFormat format,
			byte* scan0,
			scoped out GpBitmapHandle bitmap
		)
		{
			Unsafe.SkipInit(out bitmap);

			fixed (GpBitmapHandle* fixed_bitmap = &bitmap)
				return GdipCreateBitmapFromScan0(
					width,
					height,
					stride,
					format,
					scan0,
					fixed_bitmap
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromScan0]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="stride">[Value] Must be a multiple of 4. Negative value indicates bottom-up layout.</param>
		/// <param name="format">[Value] </param>
		/// <param name="scan0">[Array] [Optional] [Escapes] [InOut] If null, GDI+ allocates the buffer. Otherwise must remain pinned for the lifetime of the bitmap.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateBitmapFromScan0(
			int width,
			int height,
			int stride,
			GpPixelFormat format,
			Span<byte> scan0,
			GpBitmapHandle* bitmap
		)
		{
			fixed (byte* fixed_scan0 = scan0)
				return GdipCreateBitmapFromScan0(
					width,
					height,
					stride,
					format,
					fixed_scan0,
					bitmap
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateBitmapFromScan0]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="stride">[Value] Must be a multiple of 4. Negative value indicates bottom-up layout.</param>
		/// <param name="format">[Value] </param>
		/// <param name="scan0">[Array] [Optional] [Escapes] [InOut] If null, GDI+ allocates the buffer. Otherwise must remain pinned for the lifetime of the bitmap.</param>
		/// <param name="bitmap">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateBitmapFromScan0(
			int width,
			int height,
			int stride,
			GpPixelFormat format,
			Span<byte> scan0,
			scoped out GpBitmapHandle bitmap
		)
		{
			Unsafe.SkipInit(out bitmap);

			fixed (byte* fixed_scan0 = scan0)
			fixed (GpBitmapHandle* fixed_bitmap = &bitmap)
				return GdipCreateBitmapFromScan0(
					width,
					height,
					stride,
					format,
					fixed_scan0,
					fixed_bitmap
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreatePen1]

		/// <summary>
		/// <![CDATA[GdipCreatePen1]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="color">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="pen">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreatePen1", ExactSpelling = true)]
		public static extern GpStatus GdipCreatePen1(
			ColorBGRA32 color,
			float width,
			GpUnit unit,
			GpPenHandle* pen
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreatePen1]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="color">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="pen">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreatePen1(
			ColorBGRA32 color,
			float width,
			GpUnit unit,
			scoped out GpPenHandle pen
		)
		{
			Unsafe.SkipInit(out pen);

			fixed (GpPenHandle* fixed_pen = &pen)
				return GdipCreatePen1(
					color,
					width,
					unit,
					fixed_pen
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateSolidFill]

		/// <summary>
		/// <![CDATA[GdipCreateSolidFill]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="color">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateSolidFill", ExactSpelling = true)]
		public static extern GpStatus GdipCreateSolidFill(
			ColorBGRA32 color,
			GpBrushHandle* brush
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateSolidFill]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="color">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateSolidFill(
			ColorBGRA32 color,
			scoped out GpBrushHandle brush
		)
		{
			Unsafe.SkipInit(out brush);

			fixed (GpBrushHandle* fixed_brush = &brush)
				return GdipCreateSolidFill(
					color,
					fixed_brush
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateLineBrush]

		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateLineBrush", ExactSpelling = true)]
		public static extern GpStatus GdipCreateLineBrush(
			Point32F* pt1,
			Point32F* pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			GpBrushHandle* brush
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			Point32F* pt1,
			Point32F* pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			scoped out GpBrushHandle brush
		)
		{
			Unsafe.SkipInit(out brush);

			fixed (GpBrushHandle* fixed_brush = &brush)
				return GdipCreateLineBrush(
					pt1,
					pt2,
					color1,
					color2,
					wrapMode,
					fixed_brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			Point32F* pt1,
			scoped in Point32F pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			GpBrushHandle* brush
		)
		{
			fixed (Point32F* fixed_pt2 = &pt2)
				return GdipCreateLineBrush(
					pt1,
					fixed_pt2,
					color1,
					color2,
					wrapMode,
					brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			Point32F* pt1,
			scoped in Point32F pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			scoped out GpBrushHandle brush
		)
		{
			Unsafe.SkipInit(out brush);

			fixed (Point32F* fixed_pt2 = &pt2)
			fixed (GpBrushHandle* fixed_brush = &brush)
				return GdipCreateLineBrush(
					pt1,
					fixed_pt2,
					color1,
					color2,
					wrapMode,
					fixed_brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			scoped in Point32F pt1,
			Point32F* pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			GpBrushHandle* brush
		)
		{
			fixed (Point32F* fixed_pt1 = &pt1)
				return GdipCreateLineBrush(
					fixed_pt1,
					pt2,
					color1,
					color2,
					wrapMode,
					brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			scoped in Point32F pt1,
			Point32F* pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			scoped out GpBrushHandle brush
		)
		{
			Unsafe.SkipInit(out brush);

			fixed (Point32F* fixed_pt1 = &pt1)
			fixed (GpBrushHandle* fixed_brush = &brush)
				return GdipCreateLineBrush(
					fixed_pt1,
					pt2,
					color1,
					color2,
					wrapMode,
					fixed_brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			scoped in Point32F pt1,
			scoped in Point32F pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			GpBrushHandle* brush
		)
		{
			fixed (Point32F* fixed_pt1 = &pt1)
			fixed (Point32F* fixed_pt2 = &pt2)
				return GdipCreateLineBrush(
					fixed_pt1,
					fixed_pt2,
					color1,
					color2,
					wrapMode,
					brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateLineBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pt1">[Pointer] [In] </param>
		/// <param name="pt2">[Pointer] [In] </param>
		/// <param name="color1">[Value] </param>
		/// <param name="color2">[Value] </param>
		/// <param name="wrapMode">[Value] </param>
		/// <param name="brush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateLineBrush(
			scoped in Point32F pt1,
			scoped in Point32F pt2,
			ColorBGRA32 color1,
			ColorBGRA32 color2,
			GpWrapMode wrapMode,
			scoped out GpBrushHandle brush
		)
		{
			Unsafe.SkipInit(out brush);

			fixed (Point32F* fixed_pt1 = &pt1)
			fixed (Point32F* fixed_pt2 = &pt2)
			fixed (GpBrushHandle* fixed_brush = &brush)
				return GdipCreateLineBrush(
					fixed_pt1,
					fixed_pt2,
					color1,
					color2,
					wrapMode,
					fixed_brush
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateFontFamilyFromName]

		/// <summary>
		/// <![CDATA[GdipCreateFontFamilyFromName]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="name">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="fontCollection">[Value] If null, searches installed system fonts.</param>
		/// <param name="fontFamily">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateFontFamilyFromName", ExactSpelling = true)]
		public static extern GpStatus GdipCreateFontFamilyFromName(
			char* name,
			GpFontCollectionHandle fontCollection,
			GpFontFamilyHandle* fontFamily
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateFontFamilyFromName]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="name">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="fontCollection">[Value] If null, searches installed system fonts.</param>
		/// <param name="fontFamily">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateFontFamilyFromName(
			char* name,
			GpFontCollectionHandle fontCollection,
			scoped out GpFontFamilyHandle fontFamily
		)
		{
			Unsafe.SkipInit(out fontFamily);

			fixed (GpFontFamilyHandle* fixed_fontFamily = &fontFamily)
				return GdipCreateFontFamilyFromName(
					name,
					fontCollection,
					fixed_fontFamily
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateFontFamilyFromName]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="name">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="fontCollection">[Value] If null, searches installed system fonts.</param>
		/// <param name="fontFamily">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateFontFamilyFromName(
			scoped ReadOnlySpan<char> name,
			GpFontCollectionHandle fontCollection,
			GpFontFamilyHandle* fontFamily
		)
		{
			fixed (char* fixed_name = name)
				return GdipCreateFontFamilyFromName(
					fixed_name,
					fontCollection,
					fontFamily
				);
		}
		/// <summary>
		/// <![CDATA[GdipCreateFontFamilyFromName]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="name">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="fontCollection">[Value] If null, searches installed system fonts.</param>
		/// <param name="fontFamily">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateFontFamilyFromName(
			scoped ReadOnlySpan<char> name,
			GpFontCollectionHandle fontCollection,
			scoped out GpFontFamilyHandle fontFamily
		)
		{
			Unsafe.SkipInit(out fontFamily);

			fixed (char* fixed_name = name)
			fixed (GpFontFamilyHandle* fixed_fontFamily = &fontFamily)
				return GdipCreateFontFamilyFromName(
					fixed_name,
					fontCollection,
					fixed_fontFamily
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateFont]

		/// <summary>
		/// <![CDATA[GdipCreateFont]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="fontFamily">[Value] </param>
		/// <param name="emSize">[Value] </param>
		/// <param name="style">[Value] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="font">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateFont", ExactSpelling = true)]
		public static extern GpStatus GdipCreateFont(
			GpFontFamilyHandle fontFamily,
			float emSize,
			GpFontStyles style,
			GpUnit unit,
			GpFontHandle* font
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateFont]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="fontFamily">[Value] </param>
		/// <param name="emSize">[Value] </param>
		/// <param name="style">[Value] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="font">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateFont(
			GpFontFamilyHandle fontFamily,
			float emSize,
			GpFontStyles style,
			GpUnit unit,
			scoped out GpFontHandle font
		)
		{
			Unsafe.SkipInit(out font);

			fixed (GpFontHandle* fixed_font = &font)
				return GdipCreateFont(
					fontFamily,
					emSize,
					style,
					unit,
					fixed_font
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreatePath]

		/// <summary>
		/// <![CDATA[GdipCreatePath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="fillMode">[Value] </param>
		/// <param name="path">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreatePath", ExactSpelling = true)]
		public static extern GpStatus GdipCreatePath(
			GpFillMode fillMode,
			GpPathHandle* path
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreatePath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="fillMode">[Value] </param>
		/// <param name="path">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreatePath(
			GpFillMode fillMode,
			scoped out GpPathHandle path
		)
		{
			Unsafe.SkipInit(out path);

			fixed (GpPathHandle* fixed_path = &path)
				return GdipCreatePath(
					fillMode,
					fixed_path
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateStringFormat]

		/// <summary>
		/// <![CDATA[GdipCreateStringFormat]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="formatAttributes">[Value] </param>
		/// <param name="language">[Value] 0 uses user default language.</param>
		/// <param name="format">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateStringFormat", ExactSpelling = true)]
		public static extern GpStatus GdipCreateStringFormat(
			GpStringFormatFlags formatAttributes,
			Kernel32.LanguageId language,
			GpStringFormatHandle* format
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateStringFormat]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="formatAttributes">[Value] </param>
		/// <param name="language">[Value] 0 uses user default language.</param>
		/// <param name="format">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateStringFormat(
			GpStringFormatFlags formatAttributes,
			Kernel32.LanguageId language,
			scoped out GpStringFormatHandle format
		)
		{
			Unsafe.SkipInit(out format);

			fixed (GpStringFormatHandle* fixed_format = &format)
				return GdipCreateStringFormat(
					formatAttributes,
					language,
					fixed_format
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipCreateMatrix]

		/// <summary>
		/// <![CDATA[GdipCreateMatrix]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="matrix">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCreateMatrix", ExactSpelling = true)]
		public static extern GpStatus GdipCreateMatrix(
			GpMatrixHandle* matrix
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCreateMatrix]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="matrix">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCreateMatrix(
			scoped out GpMatrixHandle matrix
		)
		{
			Unsafe.SkipInit(out matrix);

			fixed (GpMatrixHandle* fixed_matrix = &matrix)
				return GdipCreateMatrix(
					fixed_matrix
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Load]

		#region #[Import] [GdipLoadImageFromFile]

		/// <summary>
		/// <![CDATA[GdipLoadImageFromFile]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="filename">[String] [Utf16] [In] Null-terminated. File remains locked until GdipDisposeImage is called.</param>
		/// <param name="image">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipLoadImageFromFile", ExactSpelling = true)]
		public static extern GpStatus GdipLoadImageFromFile(
			char* filename,
			GpImageHandle* image
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipLoadImageFromFile]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="filename">[String] [Utf16] [In] Null-terminated. File remains locked until GdipDisposeImage is called.</param>
		/// <param name="image">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipLoadImageFromFile(
			char* filename,
			scoped out GpImageHandle image
		)
		{
			Unsafe.SkipInit(out image);

			fixed (GpImageHandle* fixed_image = &image)
				return GdipLoadImageFromFile(
					filename,
					fixed_image
				);
		}
		/// <summary>
		/// <![CDATA[GdipLoadImageFromFile]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="filename">[String] [Utf16] [In] Null-terminated. File remains locked until GdipDisposeImage is called.</param>
		/// <param name="image">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipLoadImageFromFile(
			scoped ReadOnlySpan<char> filename,
			GpImageHandle* image
		)
		{
			fixed (char* fixed_filename = filename)
				return GdipLoadImageFromFile(
					fixed_filename,
					image
				);
		}
		/// <summary>
		/// <![CDATA[GdipLoadImageFromFile]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="filename">[String] [Utf16] [In] Null-terminated. File remains locked until GdipDisposeImage is called.</param>
		/// <param name="image">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipLoadImageFromFile(
			scoped ReadOnlySpan<char> filename,
			scoped out GpImageHandle image
		)
		{
			Unsafe.SkipInit(out image);

			fixed (char* fixed_filename = filename)
			fixed (GpImageHandle* fixed_image = &image)
				return GdipLoadImageFromFile(
					fixed_filename,
					fixed_image
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Delete]

		#region #[Import] [GdipDeleteGraphics]

		/// <summary>
		/// <![CDATA[GdipDeleteGraphics]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteGraphics", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteGraphics(
			GpGraphicsHandle graphics
		);

		#endregion

		#region #[Import] [GdipDeletePen]

		/// <summary>
		/// <![CDATA[GdipDeletePen]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pen">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeletePen", ExactSpelling = true)]
		public static extern GpStatus GdipDeletePen(
			GpPenHandle pen
		);

		#endregion

		#region #[Import] [GdipDeleteBrush]

		/// <summary>
		/// <![CDATA[GdipDeleteBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="brush">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteBrush", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteBrush(
			GpBrushHandle brush
		);

		#endregion

		#region #[Import] [GdipDeleteFont]

		/// <summary>
		/// <![CDATA[GdipDeleteFont]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="font">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteFont", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteFont(
			GpFontHandle font
		);

		#endregion

		#region #[Import] [GdipDeleteFontFamily]

		/// <summary>
		/// <![CDATA[GdipDeleteFontFamily]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="fontFamily">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteFontFamily", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteFontFamily(
			GpFontFamilyHandle fontFamily
		);

		#endregion

		#region #[Import] [GdipDeletePath]

		/// <summary>
		/// <![CDATA[GdipDeletePath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeletePath", ExactSpelling = true)]
		public static extern GpStatus GdipDeletePath(
			GpPathHandle path
		);

		#endregion

		#region #[Import] [GdipDeleteStringFormat]

		/// <summary>
		/// <![CDATA[GdipDeleteStringFormat]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="format">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteStringFormat", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteStringFormat(
			GpStringFormatHandle format
		);

		#endregion

		#region #[Import] [GdipDeleteMatrix]

		/// <summary>
		/// <![CDATA[GdipDeleteMatrix]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="matrix">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDeleteMatrix", ExactSpelling = true)]
		public static extern GpStatus GdipDeleteMatrix(
			GpMatrixHandle matrix
		);

		#endregion

	#endregion

	#region #[1] [Dispose]

		#region #[Import] [GdipDisposeImage]

		/// <summary>
		/// <![CDATA[GdipDisposeImage]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDisposeImage", ExactSpelling = true)]
		public static extern GpStatus GdipDisposeImage(
			GpImageHandle image
		);

		#endregion

	#endregion

	#region #[1] [Clone]

		#region #[Import] [GdipCloneBrush]

		/// <summary>
		/// <![CDATA[GdipCloneBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="brush">[Value] </param>
		/// <param name="cloneBrush">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipCloneBrush", ExactSpelling = true)]
		public static extern GpStatus GdipCloneBrush(
			GpBrushHandle brush,
			GpBrushHandle* cloneBrush
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipCloneBrush]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="brush">[Value] </param>
		/// <param name="cloneBrush">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipCloneBrush(
			GpBrushHandle brush,
			scoped out GpBrushHandle cloneBrush
		)
		{
			Unsafe.SkipInit(out cloneBrush);

			fixed (GpBrushHandle* fixed_cloneBrush = &cloneBrush)
				return GdipCloneBrush(
					brush,
					fixed_cloneBrush
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipClonePen]

		/// <summary>
		/// <![CDATA[GdipClonePen]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pen">[Value] </param>
		/// <param name="clonePen">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipClonePen", ExactSpelling = true)]
		public static extern GpStatus GdipClonePen(
			GpPenHandle pen,
			GpPenHandle* clonePen
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipClonePen]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="pen">[Value] </param>
		/// <param name="clonePen">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipClonePen(
			GpPenHandle pen,
			scoped out GpPenHandle clonePen
		)
		{
			Unsafe.SkipInit(out clonePen);

			fixed (GpPenHandle* fixed_clonePen = &clonePen)
				return GdipClonePen(
					pen,
					fixed_clonePen
				);
		}

		#endregion

		#endregion

	#endregion

	#endregion

	#region #[0] [Clipping and containering]

	#region #[1] [Clip]

		#region #[Import] [GdipSetClipRectI]

		/// <summary>
		/// <![CDATA[GdipSetClipRectI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="w">[Value] </param>
		/// <param name="h">[Value] </param>
		/// <param name="combineMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetClipRectI", ExactSpelling = true)]
		public static extern GpStatus GdipSetClipRectI(
			GpGraphicsHandle graphics,
			int x,
			int y,
			int w,
			int h,
			GpCombineMode combineMode
		);

		#endregion

		#region #[Import] [GdipSetClipRect]

		/// <summary>
		/// <![CDATA[GdipSetClipRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="w">[Value] </param>
		/// <param name="h">[Value] </param>
		/// <param name="combineMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetClipRect", ExactSpelling = true)]
		public static extern GpStatus GdipSetClipRect(
			GpGraphicsHandle graphics,
			float x,
			float y,
			float w,
			float h,
			GpCombineMode combineMode
		);

		#endregion

		#region #[Import] [GdipResetClip]

		/// <summary>
		/// <![CDATA[GdipResetClip]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipResetClip", ExactSpelling = true)]
		public static extern GpStatus GdipResetClip(
			GpGraphicsHandle graphics
		);

		#endregion

		#region #[Import] [GdipSetClipPath]

		/// <summary>
		/// <![CDATA[GdipSetClipPath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="path">[Value] </param>
		/// <param name="combineMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetClipPath", ExactSpelling = true)]
		public static extern GpStatus GdipSetClipPath(
			GpGraphicsHandle graphics,
			GpPathHandle path,
			GpCombineMode combineMode
		);

		#endregion

		#region #[Import] [GdipSetClipRegion]

		/// <summary>
		/// <![CDATA[GdipSetClipRegion]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="region">[Value] </param>
		/// <param name="combineMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetClipRegion", ExactSpelling = true)]
		public static extern GpStatus GdipSetClipRegion(
			GpGraphicsHandle graphics,
			GpRegionHandle region,
			GpCombineMode combineMode
		);

		#endregion

	#endregion

	#region #[1] [Container]

		#region #[Import] [GdipBeginContainer2]

		/// <summary>
		/// <![CDATA[GdipBeginContainer2]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipBeginContainer2", ExactSpelling = true)]
		public static extern GpStatus GdipBeginContainer2(
			GpGraphicsHandle graphics,
			GpGraphicsContainer* state
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipBeginContainer2]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer2(
			GpGraphicsHandle graphics,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainer2(
					graphics,
					fixed_state
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipBeginContainerI]

		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipBeginContainerI", ExactSpelling = true)]
		public static extern GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			GpRectangle32* dstRect,
			GpRectangle32* srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			GpRectangle32* dstRect,
			GpRectangle32* srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainerI(
					graphics,
					dstRect,
					srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			GpRectangle32* dstRect,
			scoped in GpRectangle32 srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32* fixed_srcRect = &srcRect)
				return GdipBeginContainerI(
					graphics,
					dstRect,
					fixed_srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			GpRectangle32* dstRect,
			scoped in GpRectangle32 srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32* fixed_srcRect = &srcRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainerI(
					graphics,
					dstRect,
					fixed_srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32 dstRect,
			GpRectangle32* srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32* fixed_dstRect = &dstRect)
				return GdipBeginContainerI(
					graphics,
					fixed_dstRect,
					srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32 dstRect,
			GpRectangle32* srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32* fixed_dstRect = &dstRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainerI(
					graphics,
					fixed_dstRect,
					srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32 dstRect,
			scoped in GpRectangle32 srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32* fixed_dstRect = &dstRect)
			fixed (GpRectangle32* fixed_srcRect = &srcRect)
				return GdipBeginContainerI(
					graphics,
					fixed_dstRect,
					fixed_srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainerI]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainerI(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32 dstRect,
			scoped in GpRectangle32 srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32* fixed_dstRect = &dstRect)
			fixed (GpRectangle32* fixed_srcRect = &srcRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainerI(
					graphics,
					fixed_dstRect,
					fixed_srcRect,
					unit,
					fixed_state
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipBeginContainer]

		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipBeginContainer", ExactSpelling = true)]
		public static extern GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			GpRectangle32F* dstRect,
			GpRectangle32F* srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			GpRectangle32F* dstRect,
			GpRectangle32F* srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainer(
					graphics,
					dstRect,
					srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			GpRectangle32F* dstRect,
			scoped in GpRectangle32F srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32F* fixed_srcRect = &srcRect)
				return GdipBeginContainer(
					graphics,
					dstRect,
					fixed_srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			GpRectangle32F* dstRect,
			scoped in GpRectangle32F srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32F* fixed_srcRect = &srcRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainer(
					graphics,
					dstRect,
					fixed_srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32F dstRect,
			GpRectangle32F* srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32F* fixed_dstRect = &dstRect)
				return GdipBeginContainer(
					graphics,
					fixed_dstRect,
					srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32F dstRect,
			GpRectangle32F* srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32F* fixed_dstRect = &dstRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainer(
					graphics,
					fixed_dstRect,
					srcRect,
					unit,
					fixed_state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32F dstRect,
			scoped in GpRectangle32F srcRect,
			GpUnit unit,
			GpGraphicsContainer* state
		)
		{
			fixed (GpRectangle32F* fixed_dstRect = &dstRect)
			fixed (GpRectangle32F* fixed_srcRect = &srcRect)
				return GdipBeginContainer(
					graphics,
					fixed_dstRect,
					fixed_srcRect,
					unit,
					state
				);
		}
		/// <summary>
		/// <![CDATA[GdipBeginContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dstRect">[Pointer] [In] </param>
		/// <param name="srcRect">[Pointer] [In] </param>
		/// <param name="unit">[Value] </param>
		/// <param name="state">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipBeginContainer(
			GpGraphicsHandle graphics,
			scoped in GpRectangle32F dstRect,
			scoped in GpRectangle32F srcRect,
			GpUnit unit,
			scoped out GpGraphicsContainer state
		)
		{
			Unsafe.SkipInit(out state);

			fixed (GpRectangle32F* fixed_dstRect = &dstRect)
			fixed (GpRectangle32F* fixed_srcRect = &srcRect)
			fixed (GpGraphicsContainer* fixed_state = &state)
				return GdipBeginContainer(
					graphics,
					fixed_dstRect,
					fixed_srcRect,
					unit,
					fixed_state
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipEndContainer]

		/// <summary>
		/// <![CDATA[GdipEndContainer]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="state">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipEndContainer", ExactSpelling = true)]
		public static extern GpStatus GdipEndContainer(
			GpGraphicsHandle graphics,
			GpGraphicsContainer state
		);

		#endregion

	#endregion

	#endregion

	#region #[0] [Coordinates]

		#region #[Import] [GdipTranslateWorldTransform]

		/// <summary>
		/// <![CDATA[GdipTranslateWorldTransform]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="dx">[Value] </param>
		/// <param name="dy">[Value] </param>
		/// <param name="order">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipTranslateWorldTransform", ExactSpelling = true)]
		public static extern GpStatus GdipTranslateWorldTransform(
			GpGraphicsHandle graphics,
			float dx,
			float dy,
			GpMatrixOrder order
		);

		#endregion

		#region #[Import] [GdipScaleWorldTransform]

		/// <summary>
		/// <![CDATA[GdipScaleWorldTransform]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="sx">[Value] </param>
		/// <param name="sy">[Value] </param>
		/// <param name="order">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipScaleWorldTransform", ExactSpelling = true)]
		public static extern GpStatus GdipScaleWorldTransform(
			GpGraphicsHandle graphics,
			float sx,
			float sy,
			GpMatrixOrder order
		);

		#endregion

		#region #[Import] [GdipRotateWorldTransform]

		/// <summary>
		/// <![CDATA[GdipRotateWorldTransform]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="angle">[Value] Clockwise rotation in degrees.</param>
		/// <param name="order">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipRotateWorldTransform", ExactSpelling = true)]
		public static extern GpStatus GdipRotateWorldTransform(
			GpGraphicsHandle graphics,
			float angle,
			GpMatrixOrder order
		);

		#endregion

		#region #[Import] [GdipResetWorldTransform]

		/// <summary>
		/// <![CDATA[GdipResetWorldTransform]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipResetWorldTransform", ExactSpelling = true)]
		public static extern GpStatus GdipResetWorldTransform(
			GpGraphicsHandle graphics
		);

		#endregion

	#endregion

	#region #[0] [Settings]

	#region #[1] [Graphics]

		#region #[Import] [GdipSetSmoothingMode]

		/// <summary>
		/// <![CDATA[GdipSetSmoothingMode]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="smoothingMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetSmoothingMode", ExactSpelling = true)]
		public static extern GpStatus GdipSetSmoothingMode(
			GpGraphicsHandle graphics,
			GpSmoothingMode smoothingMode
		);

		#endregion

		#region #[Import] [GdipSetTextRenderingHint]

		/// <summary>
		/// <![CDATA[GdipSetTextRenderingHint]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="hint">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetTextRenderingHint", ExactSpelling = true)]
		public static extern GpStatus GdipSetTextRenderingHint(
			GpGraphicsHandle graphics,
			GpTextRenderingHint hint
		);

		#endregion

		#region #[Import] [GdipSetPixelOffsetMode]

		/// <summary>
		/// <![CDATA[GdipSetPixelOffsetMode]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pixelOffsetMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetPixelOffsetMode", ExactSpelling = true)]
		public static extern GpStatus GdipSetPixelOffsetMode(
			GpGraphicsHandle graphics,
			GpPixelOffsetMode pixelOffsetMode
		);

		#endregion

		#region #[Import] [GdipSetInterpolationMode]

		/// <summary>
		/// <![CDATA[GdipSetInterpolationMode]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="interpolationMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetInterpolationMode", ExactSpelling = true)]
		public static extern GpStatus GdipSetInterpolationMode(
			GpGraphicsHandle graphics,
			GpInterpolationMode interpolationMode
		);

		#endregion

		#region #[Import] [GdipSetWorldTransform]

		/// <summary>
		/// <![CDATA[GdipSetWorldTransform]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="matrix">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetWorldTransform", ExactSpelling = true)]
		public static extern GpStatus GdipSetWorldTransform(
			GpGraphicsHandle graphics,
			GpMatrixHandle matrix
		);

		#endregion

		#region #[Import] [GdipSetCompositingMode]

		/// <summary>
		/// <![CDATA[GdipSetCompositingMode]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="compositingMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetCompositingMode", ExactSpelling = true)]
		public static extern GpStatus GdipSetCompositingMode(
			GpGraphicsHandle graphics,
			GpCompositingMode compositingMode
		);

		#endregion

		#region #[Import] [GdipSetCompositingQuality]

		/// <summary>
		/// <![CDATA[GdipSetCompositingQuality]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="compositingQuality">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetCompositingQuality", ExactSpelling = true)]
		public static extern GpStatus GdipSetCompositingQuality(
			GpGraphicsHandle graphics,
			GpCompositingQuality compositingQuality
		);

		#endregion

		#region #[Import] [GdipSetPageUnit]

		/// <summary>
		/// <![CDATA[GdipSetPageUnit]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="unit">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetPageUnit", ExactSpelling = true)]
		public static extern GpStatus GdipSetPageUnit(
			GpGraphicsHandle graphics,
			GpUnit unit
		);

		#endregion

	#endregion

	#region #[1] [StringFormat]

		#region #[Import] [GdipSetStringFormatAlign]

		/// <summary>
		/// <![CDATA[GdipSetStringFormatAlign]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="format">[Value] </param>
		/// <param name="align">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetStringFormatAlign", ExactSpelling = true)]
		public static extern GpStatus GdipSetStringFormatAlign(
			GpStringFormatHandle format,
			GpStringAlignment align
		);

		#endregion

		#region #[Import] [GdipSetStringFormatLineAlign]

		/// <summary>
		/// <![CDATA[GdipSetStringFormatLineAlign]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="format">[Value] </param>
		/// <param name="align">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetStringFormatLineAlign", ExactSpelling = true)]
		public static extern GpStatus GdipSetStringFormatLineAlign(
			GpStringFormatHandle format,
			GpStringAlignment align
		);

		#endregion

		#region #[Import] [GdipSetStringFormatTrimming]

		/// <summary>
		/// <![CDATA[GdipSetStringFormatTrimming]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="format">[Value] </param>
		/// <param name="trimming">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetStringFormatTrimming", ExactSpelling = true)]
		public static extern GpStatus GdipSetStringFormatTrimming(
			GpStringFormatHandle format,
			GpStringTrimming trimming
		);

		#endregion

		#region #[Import] [GdipSetStringFormatHotkeyPrefix]

		/// <summary>
		/// <![CDATA[GdipSetStringFormatHotkeyPrefix]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="format">[Value] </param>
		/// <param name="hotkeyPrefix">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipSetStringFormatHotkeyPrefix", ExactSpelling = true)]
		public static extern GpStatus GdipSetStringFormatHotkeyPrefix(
			GpStringFormatHandle format,
			GpHotkeyPrefix hotkeyPrefix
		);

		#endregion

	#endregion

	#region #[1] [Image]

		#region #[Import] [GdipGetImageWidth]

		/// <summary>
		/// <![CDATA[GdipGetImageWidth]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="width">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipGetImageWidth", ExactSpelling = true)]
		public static extern GpStatus GdipGetImageWidth(
			GpImageHandle image,
			uint* width
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipGetImageWidth]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="width">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipGetImageWidth(
			GpImageHandle image,
			scoped out uint width
		)
		{
			Unsafe.SkipInit(out width);

			fixed (uint* fixed_width = &width)
				return GdipGetImageWidth(
					image,
					fixed_width
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipGetImageHeight]

		/// <summary>
		/// <![CDATA[GdipGetImageHeight]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="height">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipGetImageHeight", ExactSpelling = true)]
		public static extern GpStatus GdipGetImageHeight(
			GpImageHandle image,
			uint* height
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipGetImageHeight]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="height">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipGetImageHeight(
			GpImageHandle image,
			scoped out uint height
		)
		{
			Unsafe.SkipInit(out height);

			fixed (uint* fixed_height = &height)
				return GdipGetImageHeight(
					image,
					fixed_height
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipGetImageGraphicsContext]

		/// <summary>
		/// <![CDATA[GdipGetImageGraphicsContext]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="graphics">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipGetImageGraphicsContext", ExactSpelling = true)]
		public static extern GpStatus GdipGetImageGraphicsContext(
			GpImageHandle image,
			GpGraphicsHandle* graphics
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipGetImageGraphicsContext]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="image">[Value] </param>
		/// <param name="graphics">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipGetImageGraphicsContext(
			GpImageHandle image,
			scoped out GpGraphicsHandle graphics
		)
		{
			Unsafe.SkipInit(out graphics);

			fixed (GpGraphicsHandle* fixed_graphics = &graphics)
				return GdipGetImageGraphicsContext(
					image,
					fixed_graphics
				);
		}

		#endregion

		#endregion

	#endregion

	#endregion

	#region #[0] [Path]

		#region #[Import] [GdipAddPathLine]

		/// <summary>
		/// <![CDATA[GdipAddPathLine]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>
		/// <param name="x1">[Value] </param>
		/// <param name="y1">[Value] </param>
		/// <param name="x2">[Value] </param>
		/// <param name="y2">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipAddPathLine", ExactSpelling = true)]
		public static extern GpStatus GdipAddPathLine(
			GpPathHandle path,
			float x1,
			float y1,
			float x2,
			float y2
		);

		#endregion

		#region #[Import] [GdipClosePathFigure]

		/// <summary>
		/// <![CDATA[GdipClosePathFigure]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipClosePathFigure", ExactSpelling = true)]
		public static extern GpStatus GdipClosePathFigure(
			GpPathHandle path
		);

		#endregion

		#region #[Import] [GdipAddPathRectangle]

		/// <summary>
		/// <![CDATA[GdipAddPathRectangle]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipAddPathRectangle", ExactSpelling = true)]
		public static extern GpStatus GdipAddPathRectangle(
			GpPathHandle path,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipAddPathArc]

		/// <summary>
		/// <![CDATA[GdipAddPathArc]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="startAngle">[Value] Clockwise from X-axis, in degrees.</param>
		/// <param name="sweepAngle">[Value] In degrees.</param>

		[DllImport(LibName, EntryPoint = "GdipAddPathArc", ExactSpelling = true)]
		public static extern GpStatus GdipAddPathArc(
			GpPathHandle path,
			float x,
			float y,
			float width,
			float height,
			float startAngle,
			float sweepAngle
		);

		#endregion

		#region #[Import] [GdipAddPathBezier]

		/// <summary>
		/// <![CDATA[GdipAddPathBezier]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>
		/// <param name="x1">[Value] </param>
		/// <param name="y1">[Value] </param>
		/// <param name="x2">[Value] </param>
		/// <param name="y2">[Value] </param>
		/// <param name="x3">[Value] </param>
		/// <param name="y3">[Value] </param>
		/// <param name="x4">[Value] </param>
		/// <param name="y4">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipAddPathBezier", ExactSpelling = true)]
		public static extern GpStatus GdipAddPathBezier(
			GpPathHandle path,
			float x1,
			float y1,
			float x2,
			float y2,
			float x3,
			float y3,
			float x4,
			float y4
		);

		#endregion

		#region #[Import] [GdipAddPathEllipse]

		/// <summary>
		/// <![CDATA[GdipAddPathEllipse]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="path">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipAddPathEllipse", ExactSpelling = true)]
		public static extern GpStatus GdipAddPathEllipse(
			GpPathHandle path,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

	#endregion

	#region #[0] [Draw]

	#region #[1] [Primitives]

		#region #[Import] [GdipDrawLine]

		/// <summary>
		/// <![CDATA[GdipDrawLine]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="x1">[Value] </param>
		/// <param name="y1">[Value] </param>
		/// <param name="x2">[Value] </param>
		/// <param name="y2">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawLine", ExactSpelling = true)]
		public static extern GpStatus GdipDrawLine(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			float x1,
			float y1,
			float x2,
			float y2
		);

		#endregion

		#region #[Import] [GdipDrawRectangle]

		/// <summary>
		/// <![CDATA[GdipDrawRectangle]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawRectangle", ExactSpelling = true)]
		public static extern GpStatus GdipDrawRectangle(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipDrawPath]

		/// <summary>
		/// <![CDATA[GdipDrawPath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="path">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawPath", ExactSpelling = true)]
		public static extern GpStatus GdipDrawPath(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			GpPathHandle path
		);

		#endregion

		#region #[Import] [GdipDrawEllipse]

		/// <summary>
		/// <![CDATA[GdipDrawEllipse]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawEllipse", ExactSpelling = true)]
		public static extern GpStatus GdipDrawEllipse(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipDrawLines]

		/// <summary>
		/// <![CDATA[GdipDrawLines]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 2.</param>

		[DllImport(LibName, EntryPoint = "GdipDrawLines", ExactSpelling = true)]
		public static extern GpStatus GdipDrawLines(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			Point32F* points,
			int count
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawLines]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 2.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawLines(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			scoped ReadOnlySpan<Point32F> points,
			int count
		)
		{
			fixed (Point32F* fixed_points = points)
				return GdipDrawLines(
					graphics,
					pen,
					fixed_points,
					count
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipDrawArc]

		/// <summary>
		/// <![CDATA[GdipDrawArc]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="startAngle">[Value] Clockwise from X-axis, in degrees.</param>
		/// <param name="sweepAngle">[Value] In degrees.</param>

		[DllImport(LibName, EntryPoint = "GdipDrawArc", ExactSpelling = true)]
		public static extern GpStatus GdipDrawArc(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			float x,
			float y,
			float width,
			float height,
			float startAngle,
			float sweepAngle
		);

		#endregion

		#region #[Import] [GdipDrawBezier]

		/// <summary>
		/// <![CDATA[GdipDrawBezier]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="x1">[Value] </param>
		/// <param name="y1">[Value] </param>
		/// <param name="x2">[Value] </param>
		/// <param name="y2">[Value] </param>
		/// <param name="x3">[Value] </param>
		/// <param name="y3">[Value] </param>
		/// <param name="x4">[Value] </param>
		/// <param name="y4">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawBezier", ExactSpelling = true)]
		public static extern GpStatus GdipDrawBezier(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			float x1,
			float y1,
			float x2,
			float y2,
			float x3,
			float y3,
			float x4,
			float y4
		);

		#endregion

		#region #[Import] [GdipDrawPolygon]

		/// <summary>
		/// <![CDATA[GdipDrawPolygon]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 3.</param>

		[DllImport(LibName, EntryPoint = "GdipDrawPolygon", ExactSpelling = true)]
		public static extern GpStatus GdipDrawPolygon(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			Point32F* points,
			int count
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawPolygon]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="pen">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 3.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawPolygon(
			GpGraphicsHandle graphics,
			GpPenHandle pen,
			scoped ReadOnlySpan<Point32F> points,
			int count
		)
		{
			fixed (Point32F* fixed_points = points)
				return GdipDrawPolygon(
					graphics,
					pen,
					fixed_points,
					count
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Text]

		#region #[Import] [GdipMeasureString]

		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[DllImport(LibName, EntryPoint = "GdipMeasureString", ExactSpelling = true)]
		public static extern GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			int* linesFilled
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out linesFilled);

			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			fixed (char* fixed_text = text)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			fixed (char* fixed_text = text)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpRectangle32F* boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			int* codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					codepointsFitted,
					fixed_linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			int* linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					linesFilled
				);
		}
		/// <summary>
		/// <![CDATA[GdipMeasureString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="boundingBox">[Pointer] [Out] </param>
		/// <param name="codepointsFitted">[Pointer] [Optional] [Out] </param>
		/// <param name="linesFilled">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipMeasureString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			scoped out GpRectangle32F boundingBox,
			scoped out int codepointsFitted,
			scoped out int linesFilled
		)
		{
			Unsafe.SkipInit(out boundingBox);

			Unsafe.SkipInit(out codepointsFitted);

			Unsafe.SkipInit(out linesFilled);

			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
			fixed (GpRectangle32F* fixed_boundingBox = &boundingBox)
			fixed (int* fixed_codepointsFitted = &codepointsFitted)
			fixed (int* fixed_linesFilled = &linesFilled)
				return GdipMeasureString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					fixed_boundingBox,
					fixed_codepointsFitted,
					fixed_linesFilled
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipDrawString]

		/// <summary>
		/// <![CDATA[GdipDrawString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="brush">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawString", ExactSpelling = true)]
		public static extern GpStatus GdipDrawString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpBrushHandle brush
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="brush">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawString(
			GpGraphicsHandle graphics,
			char* text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpBrushHandle brush
		)
		{
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
				return GdipDrawString(
					graphics,
					text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipDrawString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="brush">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			GpRectangle32F* layoutRect,
			GpStringFormatHandle stringFormat,
			GpBrushHandle brush
		)
		{
			fixed (char* fixed_text = text)
				return GdipDrawString(
					graphics,
					fixed_text,
					length,
					font,
					layoutRect,
					stringFormat,
					brush
				);
		}
		/// <summary>
		/// <![CDATA[GdipDrawString]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="text">[String] [Utf16] [In] Must be null-terminated if length is -1.</param>
		/// <param name="length">[Value] -1 for null-terminated string.</param>
		/// <param name="font">[Value] </param>
		/// <param name="layoutRect">[Pointer] [In] </param>
		/// <param name="stringFormat">[Value] Optional.</param>
		/// <param name="brush">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawString(
			GpGraphicsHandle graphics,
			scoped ReadOnlySpan<char> text,
			int length,
			GpFontHandle font,
			scoped in GpRectangle32F layoutRect,
			GpStringFormatHandle stringFormat,
			GpBrushHandle brush
		)
		{
			fixed (char* fixed_text = text)
			fixed (GpRectangle32F* fixed_layoutRect = &layoutRect)
				return GdipDrawString(
					graphics,
					fixed_text,
					length,
					font,
					fixed_layoutRect,
					stringFormat,
					brush
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Images]

		#region #[Import] [GdipDrawImage]

		/// <summary>
		/// <![CDATA[GdipDrawImage]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImage", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImage(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			float x,
			float y
		);

		#endregion

		#region #[Import] [GdipDrawImageRect]

		/// <summary>
		/// <![CDATA[GdipDrawImageRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImageRect", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImageRect(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipDrawImagePoints]

		/// <summary>
		/// <![CDATA[GdipDrawImagePoints]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="destPoints">[Array] [In] Parallelogram vertices: top-left, top-right, bottom-left.</param>
		/// <param name="count">[Value] Must be 3.</param>

		[DllImport(LibName, EntryPoint = "GdipDrawImagePoints", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImagePoints(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			Point32F* destPoints,
			int count
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawImagePoints]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="destPoints">[Array] [In] Parallelogram vertices: top-left, top-right, bottom-left.</param>
		/// <param name="count">[Value] Must be 3.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawImagePoints(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			scoped ReadOnlySpan<Point32F> destPoints,
			int count
		)
		{
			fixed (Point32F* fixed_destPoints = destPoints)
				return GdipDrawImagePoints(
					graphics,
					image,
					fixed_destPoints,
					count
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipDrawImagePointRect]

		/// <summary>
		/// <![CDATA[GdipDrawImagePointRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="srcX">[Value] </param>
		/// <param name="srcY">[Value] </param>
		/// <param name="srcWidth">[Value] </param>
		/// <param name="srcHeight">[Value] </param>
		/// <param name="srcUnit">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImagePointRect", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImagePointRect(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			float x,
			float y,
			float srcX,
			float srcY,
			float srcWidth,
			float srcHeight,
			GpUnit srcUnit
		);

		#endregion

		#region #[Import] [GdipDrawImageRectRect]

		/// <summary>
		/// <![CDATA[GdipDrawImageRectRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="destX">[Value] </param>
		/// <param name="destY">[Value] </param>
		/// <param name="destWidth">[Value] </param>
		/// <param name="destHeight">[Value] </param>
		/// <param name="srcX">[Value] </param>
		/// <param name="srcY">[Value] </param>
		/// <param name="srcWidth">[Value] </param>
		/// <param name="srcHeight">[Value] </param>
		/// <param name="srcUnit">[Value] </param>
		/// <param name="imageAttributes">[Value] Optional.</param>
		/// <param name="callback">[Value] Optional abort callback.</param>
		/// <param name="callbackData">[Pointer] [Optional] [In] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImageRectRect", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImageRectRect(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			float destX,
			float destY,
			float destWidth,
			float destHeight,
			float srcX,
			float srcY,
			float srcWidth,
			float srcHeight,
			GpUnit srcUnit,
			Handle imageAttributes,
			delegate* unmanaged<void*, Bool32> callback,
			void* callbackData
		);

		#endregion

		#region #[Import] [GdipDrawImagePointsRect]

		/// <summary>
		/// <![CDATA[GdipDrawImagePointsRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="points">[Array] [In] Parallelogram vertices: top-left, top-right, bottom-left.</param>
		/// <param name="count">[Value] Must be 3.</param>
		/// <param name="srcX">[Value] </param>
		/// <param name="srcY">[Value] </param>
		/// <param name="srcWidth">[Value] </param>
		/// <param name="srcHeight">[Value] </param>
		/// <param name="srcUnit">[Value] </param>
		/// <param name="imageAttributes">[Value] Optional.</param>
		/// <param name="callback">[Value] Optional abort callback.</param>
		/// <param name="callbackData">[Pointer] [Optional] [In] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImagePointsRect", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImagePointsRect(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			Point32F* points,
			int count,
			float srcX,
			float srcY,
			float srcWidth,
			float srcHeight,
			GpUnit srcUnit,
			Handle imageAttributes,
			delegate* unmanaged<void*, Bool32> callback,
			void* callbackData
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawImagePointsRect]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="points">[Array] [In] Parallelogram vertices: top-left, top-right, bottom-left.</param>
		/// <param name="count">[Value] Must be 3.</param>
		/// <param name="srcX">[Value] </param>
		/// <param name="srcY">[Value] </param>
		/// <param name="srcWidth">[Value] </param>
		/// <param name="srcHeight">[Value] </param>
		/// <param name="srcUnit">[Value] </param>
		/// <param name="imageAttributes">[Value] Optional.</param>
		/// <param name="callback">[Value] Optional abort callback.</param>
		/// <param name="callbackData">[Pointer] [Optional] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawImagePointsRect(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			scoped ReadOnlySpan<Point32F> points,
			int count,
			float srcX,
			float srcY,
			float srcWidth,
			float srcHeight,
			GpUnit srcUnit,
			Handle imageAttributes,
			delegate* unmanaged<void*, Bool32> callback,
			void* callbackData
		)
		{
			fixed (Point32F* fixed_points = points)
				return GdipDrawImagePointsRect(
					graphics,
					image,
					fixed_points,
					count,
					srcX,
					srcY,
					srcWidth,
					srcHeight,
					srcUnit,
					imageAttributes,
					callback,
					callbackData
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipDrawImageFX]

		/// <summary>
		/// <![CDATA[GdipDrawImageFX]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="source">[Pointer] [Optional] [In] </param>
		/// <param name="matrix">[Value] Optional.</param>
		/// <param name="effect">[Value] Optional.</param>
		/// <param name="imageAttributes">[Value] Optional.</param>
		/// <param name="unit">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipDrawImageFX", ExactSpelling = true)]
		public static extern GpStatus GdipDrawImageFX(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			GpRectangle32F* source,
			GpMatrixHandle matrix,
			Handle effect,
			Handle imageAttributes,
			GpUnit unit
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipDrawImageFX]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="image">[Value] </param>
		/// <param name="source">[Pointer] [Optional] [In] </param>
		/// <param name="matrix">[Value] Optional.</param>
		/// <param name="effect">[Value] Optional.</param>
		/// <param name="imageAttributes">[Value] Optional.</param>
		/// <param name="unit">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipDrawImageFX(
			GpGraphicsHandle graphics,
			GpImageHandle image,
			scoped in GpRectangle32F source,
			GpMatrixHandle matrix,
			Handle effect,
			Handle imageAttributes,
			GpUnit unit
		)
		{
			fixed (GpRectangle32F* fixed_source = &source)
				return GdipDrawImageFX(
					graphics,
					image,
					fixed_source,
					matrix,
					effect,
					imageAttributes,
					unit
				);
		}

		#endregion

		#endregion

	#endregion

	#endregion

	#region #[0] [Fill]

		#region #[Import] [GdipGraphicsClear]

		/// <summary>
		/// <![CDATA[GdipGraphicsClear]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="color">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipGraphicsClear", ExactSpelling = true)]
		public static extern GpStatus GdipGraphicsClear(
			GpGraphicsHandle graphics,
			ColorBGRA32 color
		);

		#endregion

		#region #[Import] [GdipFillRectangle]

		/// <summary>
		/// <![CDATA[GdipFillRectangle]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipFillRectangle", ExactSpelling = true)]
		public static extern GpStatus GdipFillRectangle(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipFillPath]

		/// <summary>
		/// <![CDATA[GdipFillPath]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="path">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipFillPath", ExactSpelling = true)]
		public static extern GpStatus GdipFillPath(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			GpPathHandle path
		);

		#endregion

		#region #[Import] [GdipFillEllipse]

		/// <summary>
		/// <![CDATA[GdipFillEllipse]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipFillEllipse", ExactSpelling = true)]
		public static extern GpStatus GdipFillEllipse(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			float x,
			float y,
			float width,
			float height
		);

		#endregion

		#region #[Import] [GdipFillPolygon]

		/// <summary>
		/// <![CDATA[GdipFillPolygon]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 3.</param>
		/// <param name="fillMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GdipFillPolygon", ExactSpelling = true)]
		public static extern GpStatus GdipFillPolygon(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			Point32F* points,
			int count,
			GpFillMode fillMode
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GdipFillPolygon]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="points">[Array] [In] </param>
		/// <param name="count">[Value] Must be >= 3.</param>
		/// <param name="fillMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GpStatus GdipFillPolygon(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			scoped ReadOnlySpan<Point32F> points,
			int count,
			GpFillMode fillMode
		)
		{
			fixed (Point32F* fixed_points = points)
				return GdipFillPolygon(
					graphics,
					brush,
					fixed_points,
					count,
					fillMode
				);
		}

		#endregion

		#endregion

		#region #[Import] [GdipFillPie]

		/// <summary>
		/// <![CDATA[GdipFillPie]]> from <![CDATA[gdiplus.dll]]>
		/// </summary>
		/// <param name="graphics">[Value] </param>
		/// <param name="brush">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="startAngle">[Value] Clockwise from X-axis, in degrees.</param>
		/// <param name="sweepAngle">[Value] In degrees.</param>

		[DllImport(LibName, EntryPoint = "GdipFillPie", ExactSpelling = true)]
		public static extern GpStatus GdipFillPie(
			GpGraphicsHandle graphics,
			GpBrushHandle brush,
			float x,
			float y,
			float width,
			float height,
			float startAngle,
			float sweepAngle
		);

		#endregion

	#endregion
}
#nullable disable

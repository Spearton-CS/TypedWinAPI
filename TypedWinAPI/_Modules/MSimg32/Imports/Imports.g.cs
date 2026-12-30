


#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.MSimg32;

/// <summary>
/// API imports from <![CDATA[msimg32.dll]]>
/// </summary>
public static unsafe partial class MSimg32
{
	public const string LibName = "msimg32.dll";

	#region #[0] [Transparency & Gradients]

		#region #[Import] [AlphaBlend]

		/// <summary>
		/// <![CDATA[AlphaBlend]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdcDest">[Value] </param>
		/// <param name="xDest">[Value] </param>
		/// <param name="yDest">[Value] </param>
		/// <param name="wDest">[Value] Must be >= 0 (mirroring is not supported).</param>
		/// <param name="hDest">[Value] Must be >= 0 (mirroring is not supported).</param>
		/// <param name="hdcSrc">[Value] </param>
		/// <param name="xSrc">[Value] </param>
		/// <param name="ySrc">[Value] </param>
		/// <param name="wSrc">[Value] Must be >= 0.</param>
		/// <param name="hSrc">[Value] Must be >= 0.</param>
		/// <param name="blendFunction">[Value] </param>

		[DllImport(LibName, EntryPoint = "AlphaBlend", ExactSpelling = true)]
		public static extern Bool32 AlphaBlend(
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
			BlendFunction blendFunction
		);

		#endregion

		#region #[Import] [TransparentBlt]

		/// <summary>
		/// <![CDATA[TransparentBlt]]> from <![CDATA[msimg32.dll]]>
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
		/// <param name="crTransparent">[Value] RGB color in the source bitmap treated as transparent.</param>

		[DllImport(LibName, EntryPoint = "TransparentBlt", ExactSpelling = true)]
		public static extern Bool32 TransparentBlt(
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
			ColorRGBX32 crTransparent
		);

		#endregion

		#region #[Import] [GradientFill]

		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Array of GradientRectangle (rect modes) or GradientTriangle (triangle mode).</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[DllImport(LibName, EntryPoint = "GradientFill", ExactSpelling = true)]
		public static extern Bool32 GradientFill(
			DeviceContextHandle hdc,
			TriangleVertex* pVertex,
			uint nVertex,
			void* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_RECT_H or GRADIENT_FILL_RECT_V.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			TriangleVertex* pVertex,
			uint nVertex,
			GradientRectangle* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
				return GradientFill(
					hdc,
					pVertex,
					nVertex,
					(void*)pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_RECT_H or GRADIENT_FILL_RECT_V.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			TriangleVertex* pVertex,
			uint nVertex,
			scoped ReadOnlySpan<GradientRectangle> pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (GradientRectangle* fixed_pMesh = pMesh)
				return GradientFill(
					hdc,
					pVertex,
					nVertex,
					(void*)fixed_pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_TRIANGLE.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			TriangleVertex* pVertex,
			uint nVertex,
			GradientTriangle* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
				return GradientFill(
					hdc,
					pVertex,
					nVertex,
					(void*)pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_TRIANGLE.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			TriangleVertex* pVertex,
			uint nVertex,
			scoped ReadOnlySpan<GradientTriangle> pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (GradientTriangle* fixed_pMesh = pMesh)
				return GradientFill(
					hdc,
					pVertex,
					nVertex,
					(void*)fixed_pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Array of GradientRectangle (rect modes) or GradientTriangle (triangle mode).</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<TriangleVertex> pVertex,
			uint nVertex,
			void* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (TriangleVertex* fixed_pVertex = pVertex)
				return GradientFill(
					hdc,
					fixed_pVertex,
					nVertex,
					pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_RECT_H or GRADIENT_FILL_RECT_V.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<TriangleVertex> pVertex,
			uint nVertex,
			GradientRectangle* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (TriangleVertex* fixed_pVertex = pVertex)
				return GradientFill(
					hdc,
					fixed_pVertex,
					nVertex,
					(void*)pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_RECT_H or GRADIENT_FILL_RECT_V.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<TriangleVertex> pVertex,
			uint nVertex,
			scoped ReadOnlySpan<GradientRectangle> pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (TriangleVertex* fixed_pVertex = pVertex)
			fixed (GradientRectangle* fixed_pMesh = pMesh)
				return GradientFill(
					hdc,
					fixed_pVertex,
					nVertex,
					(void*)fixed_pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_TRIANGLE.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<TriangleVertex> pVertex,
			uint nVertex,
			GradientTriangle* pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (TriangleVertex* fixed_pVertex = pVertex)
				return GradientFill(
					hdc,
					fixed_pVertex,
					nVertex,
					(void*)pMesh,
					nMesh,
					dwMode
				);
		}
		/// <summary>
		/// <![CDATA[GradientFill]]> from <![CDATA[msimg32.dll]]>
		/// </summary>
		/// <param name="hdc">[Value] </param>
		/// <param name="pVertex">[Array] [In] </param>
		/// <param name="nVertex">[Value] </param>
		/// <param name="pMesh">[Array] [In] Used with GRADIENT_FILL_TRIANGLE.</param>
		/// <param name="nMesh">[Value] </param>
		/// <param name="dwMode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GradientFill(
			DeviceContextHandle hdc,
			scoped ReadOnlySpan<TriangleVertex> pVertex,
			uint nVertex,
			scoped ReadOnlySpan<GradientTriangle> pMesh,
			uint nMesh,
			GradientFillMode dwMode
		)
		{
			fixed (TriangleVertex* fixed_pVertex = pVertex)
			fixed (GradientTriangle* fixed_pMesh = pMesh)
				return GradientFill(
					hdc,
					fixed_pVertex,
					nVertex,
					(void*)fixed_pMesh,
					nMesh,
					dwMode
				);
		}

		#endregion

		#endregion

	#endregion
}
#nullable disable

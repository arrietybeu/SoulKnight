Shader "Hidden/ProCamera2D/TransitionsFX/Blinds"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Step ("Step", Range(0,1)) = 0
		_BackgroundColor ("Background Color", Color) = (0,0,0,1)
		_Direction ("Direction", Float) = 0
		_Blinds ("Blinds", Float) = 2
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" "PreviewType"="Plane" }
		Cull Off ZWrite Off ZTest Always Lighting Off

		Pass
		{
		CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float _Step;
			float _Direction;
			float _Blinds;
			fixed4 _BackgroundColor;

			fixed4 frag(v2f_img i) : SV_Target
			{
				float coord = (_Direction < 0.5) ? i.uv.x : i.uv.y;
				float band = frac(coord * _Blinds);
				if (band < _Step)
					return _BackgroundColor;
				return tex2D(_MainTex, i.uv);
			}
		ENDCG
		}
	}
}

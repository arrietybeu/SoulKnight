Shader "Hidden/ProCamera2D/TransitionsFX/Fade"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Step ("Step", Range(0,1)) = 0
		_BackgroundColor ("Background Color", Color) = (0,0,0,1)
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
			fixed4 _BackgroundColor;

			fixed4 frag(v2f_img i) : SV_Target
			{
				fixed4 src = tex2D(_MainTex, i.uv);
				return lerp(src, _BackgroundColor, _Step);
			}
		ENDCG
		}
	}
}

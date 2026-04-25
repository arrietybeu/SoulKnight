Shader "Hidden/ProCamera2D/Letterbox"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Top ("Top Bar", Range(0,1)) = 1
		_Bottom ("Bottom Bar", Range(0,1)) = 1
		_Color ("Base(RGB)", Color) = (1,1,1,1)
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
			float _Top;
			float _Bottom;
			fixed4 _Color;

			fixed4 frag(v2f_img i) : SV_Target
			{
				if (i.uv.y > _Top || i.uv.y < (1.0 - _Bottom))
					return _Color;
				return tex2D(_MainTex, i.uv);
			}
		ENDCG
		}
	}
}

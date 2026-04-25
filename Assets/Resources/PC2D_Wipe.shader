Shader "Hidden/ProCamera2D/TransitionsFX/Wipe"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Step ("Step", Range(0,1)) = 0
		_BackgroundColor ("Background Color", Color) = (0,0,0,1)
		_Direction ("Direction", Float) = 0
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
			fixed4 _BackgroundColor;

			fixed4 frag(v2f_img i) : SV_Target
			{
				float coord;
				if (_Direction < 0.5)         coord = i.uv.x;             // left → right
				else if (_Direction < 1.5)    coord = 1.0 - i.uv.x;       // right → left
				else if (_Direction < 2.5)    coord = i.uv.y;             // bottom → top
				else                           coord = 1.0 - i.uv.y;       // top → bottom

				if (coord < _Step)
					return _BackgroundColor;
				return tex2D(_MainTex, i.uv);
			}
		ENDCG
		}
	}
}

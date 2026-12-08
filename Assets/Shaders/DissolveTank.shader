Shader "Custom/DissolveBlendColorsOverlayTexture" {
	Properties {
		// Original texture/color properties
		_Color1 ("Color1", Color) = (1,1,1,1)
		_Color2 ("Color2", Color) = (0.5,0.5,0.5,1)
		_MaskTex ("Mask (A)", 2D) = "white" {}
		_MainTex ("Detail", 2D) = "white" {}
		_Glossiness ("Smoothness", Range(0,1)) = 0.5
		_Metallic ("Metallic", Range(0,1)) = 0.0

		// Dissolve properties
		_DissolveAmount ("Dissolve Amount", Range(0, 1)) = 0
		_ObjBottom    ("Object Bottom Y", Float) = 0
		_ObjTop       ("Object Top Y", Float) = 1
		_EdgeColor    ("Edge Color", Color) = (1, 0.3, 0, 1)
		_EdgeWidth    ("Edge Width", Range(0, 0.3)) = 0.05
		_NoiseStrength ("Noise Strength", Range(0, 0.3)) = 0.08
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow vertex:vert
		#pragma target 3.0

		sampler2D _MainTex;
		sampler2D _MaskTex;

		struct Input {
			float2 uv_MainTex;
			float3 objPos;    // object-space position (for dissolve height)
			float3 worldPos;  // world-space position (for noise)
		};

		half _Glossiness;
		half _Metallic;
		fixed4 _Color1;
		fixed4 _Color2;

		// Dissolve uniforms
		float _DissolveAmount;
		float _ObjBottom;
		float _ObjTop;
		fixed4 _EdgeColor;
		float _EdgeWidth;
		float _NoiseStrength;

		// Simple 2D noise function (hash-based, no texture required)
		float hash2D(float2 p)
		{
			return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
		}

		float smoothNoise2D(float2 p)
		{
			float2 i = floor(p);
			float2 f = frac(p);
			f = f * f * (3.0 - 2.0 * f); // smoothstep curve

			float a = hash2D(i);
			float b = hash2D(i + float2(1, 0));
			float c = hash2D(i + float2(0, 1));
			float d = hash2D(i + float2(1, 1));

			return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
		}

		void vert(inout appdata_full v, out Input o)
		{
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.objPos = v.vertex.xyz;
			o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
		}

		void surf (Input IN, inout SurfaceOutputStandard o) {
			// ---- Original surface logic ----
			// blend between two colors based on alpha of mask texture
			fixed alpha = tex2D(_MaskTex, IN.uv_MainTex).a;
			fixed3 color = lerp(_Color1.rgb, _Color2.rgb, alpha).rgb;
			// overlay detail texture
			fixed4 detail = tex2D (_MainTex, IN.uv_MainTex);
			color = lerp(color, detail.rgb, detail.a);
			o.Albedo = color;
			o.Metallic = _Metallic;
			o.Smoothness = _Glossiness;
			o.Alpha = 1;

			// ---- Dissolve logic ----
			// Normalize object-space Y to 0..1 based on script-computed bounds
			float heightRange = _ObjTop - _ObjBottom;
			float normalizedY = heightRange > 0.0001
				? saturate((IN.objPos.y - _ObjBottom) / heightRange)
				: 0.5;

			// Organic edge perturbation via world-space noise
			float noise = smoothNoise2D(IN.worldPos.xz * 5.0);
			float noiseOffset = (noise - 0.5) * _NoiseStrength;
			float dissolveValue = normalizedY + noiseOffset;

			// Clip fragments below the dissolve threshold
			clip(dissolveValue - _DissolveAmount);

			// Edge glow: bright emission at the dissolve boundary
			float edgeDist = dissolveValue - _DissolveAmount;
			float edgeGlow = 1.0 - saturate(edgeDist / _EdgeWidth);
			o.Emission = _EdgeColor.rgb * edgeGlow * _EdgeColor.a;
		}
		ENDCG
	}
	FallBack "Diffuse"
}

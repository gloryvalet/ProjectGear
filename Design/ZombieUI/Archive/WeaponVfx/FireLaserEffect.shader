Shader "ProjectGear/ZombieBattle/FireLaserEffect"
{
    Properties
    {
        _Shape ("Shape", Float) = 0
        _Age ("Age", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Shape;
            float _Age;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(appdata_base input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                half halo;
                half orange;
                half core;

                if (_Shape < .5)
                {
                    float edge = abs(uv.y * 2 - 1);
                    float pulse = .80 + .20 * sin(uv.x * 74 - _Age * 35);
                    float packet = pow(saturate(sin(uv.x * 42 - _Age * 26)), 6);
                    float tip = 1 - smoothstep(.87, 1, uv.x);
                    halo = (1 - smoothstep(.15, 1, edge)) * .64 * pulse * tip;
                    orange = (1 - smoothstep(.10, .5 + .17 * packet, edge)) * .93 * tip;
                    core = (1 - smoothstep(.075, .25, edge)) * tip * (.85 + .15 * packet);
                }
                else
                {
                    float2 offset = uv * 2 - 1;
                    float radius = length(offset);
                    float angle = atan2(offset.y, offset.x);
                    float cycle = frac(_Age * (_Shape < 1.5 ? 5.5 : 4.2));
                    float ring = 1 - smoothstep(.015, .068, abs(radius - lerp(.19, .90, cycle)));
                    float spokes = (angle + 3.14159) * 9 / 6.28318;
                    float seed = frac(sin(floor(spokes) * 51.7 + floor(_Age * 4.2)) * 1249.39);
                    float fragment = 1 - smoothstep(.04, .18, abs(frac(spokes) - lerp(.23, .77, seed)));
                    float fragmentRadius = .14 + cycle * lerp(.49, .83, seed);
                    float rays = fragment * (1 - smoothstep(.025, .15, abs(radius - fragmentRadius)));
                    float sparks = rays * smoothstep(.18, .36, radius)
                        * (1 - smoothstep(.44 + cycle * .24, .82 + cycle * .16, radius));
                    halo = (1 - smoothstep(.13, 1, radius)) * .72;
                    orange = saturate((1 - smoothstep(.10, .47, radius)) * .81
                        + (ring * .62 + sparks) * (1 - cycle));
                    core = (1 - smoothstep(.08, .32, radius)) * (.73 + .27 * (1 - cycle));
                }

                half alpha = max(max(halo, orange), core);
                half3 color = lerp(half3(1, .085, .015), half3(1, .42, .065), orange);
                color = lerp(color, half3(1, .92, .66), core);
                return half4(color * alpha, alpha);
            }
            ENDCG
        }
    }
}

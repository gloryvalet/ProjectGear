Shader "ProjectGear/ZombieBattle/GatlingAttack"
{
    Properties
    {
        _MainTex ("Painted effects", 2D) = "black" {}
        _Shape ("Layer", Float) = 0
        _Life ("Age", Float) = 0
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

            sampler2D _MainTex;
            float _Shape;
            float _Life;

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

            float Disk(float2 offset, float radius, float edge)
            {
                return 1 - smoothstep(radius - edge, radius, length(offset));
            }

            float Hash(float value)
            {
                return frac(sin(value * 51.7 + 1.37) * 1249.39);
            }

            float Flecks(float2 offset, float life, float count)
            {
                float sector = (atan2(offset.y, offset.x) + 3.14159265) * count / 6.2831853;
                float id = floor(sector);
                float seed = Hash(id);
                float spread = abs(frac(sector) - lerp(.23, .77, seed));
                float radius = .17 + life * lerp(.51, .82, Hash(id + 3));
                float dash = 1 - smoothstep(.021, lerp(.16, .058, life), abs(length(offset) - radius));
                return dash * (1 - smoothstep(.033, .15, spread)) * (1 - smoothstep(.31, 1, life));
            }

            half4 Layer(half3 tint, half coverage)
            {
                coverage = saturate(coverage);
                return half4(tint * coverage, coverage);
            }

            half4 Over(half4 front, half4 back)
            {
                return front + back * (1 - front.a);
            }

            half4 Painted(float2 uv, float2 tile, float fade)
            {
                half4 art = tex2D(_MainTex, (tile + lerp(.003, .997, saturate(uv))) * .5);
                // Fade to transparent at a tile's boundary to keep the glow off the quad edge.
                float edge = min(min(uv.x, 1 - uv.x), min(uv.y, 1 - uv.y));
                return Layer(art.rgb, art.a * fade * smoothstep(0, .035, edge));
            }

            half4 Muzzle(float2 p, float life)
            {
                float flash = 1 - smoothstep(.16, .50, life);
                float sparks = Flecks((p - float2(0, .13)) * float2(1, .92), life, 11);
                float core = Disk((p - float2(0, .12)) * float2(1.43, .78), .42, .33) * (1 - smoothstep(0, .24, life));
                float2 uv = p * .5 + .5;
                half4 result = Painted(uv, float2(0, 1), flash);
                result = Over(Layer(half3(1, .68, .16), sparks), result);
                return Over(Layer(half3(1, .98, .79), core * .89), result);
            }

            half4 Wake(float2 p, float life)
            {
                float along = (p.y + 1) * .5;
                float fade = 1 - smoothstep(0, 1, life);
                float pulse = .76 + .24 * sin(along * 25 - _Time.y * 80);
                float brightRail = (1 - smoothstep(.018, .104, abs(p.x))) * smoothstep(.22, .97, along);
                half4 streak = Painted(p * .5 + .5, float2(1, 0), fade * (.72 + .28 * pulse));
                return Over(Layer(half3(1, .79, .29), brightRail * pulse * fade * .85), streak);
            }

            half4 Contact(float2 p, float life)
            {
                float radius = length(p);
                float early = 1 - smoothstep(.08, .34, life);
                float paintedFade = 1 - smoothstep(.25, .68, life);
                float ring = (1 - smoothstep(.016, .079, abs(radius - lerp(.21, .89, life))))
                    * (1 - smoothstep(.18, .80, life));
                // Stretch the fragment fan out along the incoming ray.
                float2 fan = (p - float2(0, life * .19)) * float2(1.05, .83);
                float fragments = Flecks(fan, life, 13);
                float2 uv = p * .5 + .5;
                half4 light = Layer(half3(1, .40, .08), ring * .70);
                light = Over(Painted(uv, float2(0, 0), paintedFade), light);
                light = Over(Layer(half3(1, .76, .25), fragments), light);
                return Over(Layer(half3(1, .98, .78), Disk(p, .34, .24) * early), light);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float life = saturate(_Life);
                if (_Shape < .5) return Muzzle(p, life);
                if (_Shape < 1.5) return Painted(input.uv, float2(1, 1), 1);
                if (_Shape < 2.5) return Contact(p, life);
                return Wake(p, life);
            }
            ENDCG
        }
    }
}

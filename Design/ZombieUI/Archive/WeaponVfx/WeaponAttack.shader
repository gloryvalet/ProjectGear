Shader "ProjectGear/ZombieBattle/WeaponAttack"
{
    Properties
    {
        _Tint ("Core tint", Color) = (1, .7, .1, 1)
        _Edge ("Edge tint", Color) = (1, .2, .04, 1)
        _Style ("Weapon", Float) = 1
        _Shape ("Effect", Float) = 0
        _Life ("Time", Float) = 0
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

            half4 _Tint, _Edge;
            float _Style, _Shape, _Life;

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

            float SoftDisk(float2 p, float radius, float softness)
            {
                return 1 - smoothstep(radius - softness, radius, length(p));
            }

            float Hash(float p)
            {
                return frac(sin(p * 127.1 + 5.7) * 43758.5453);
            }

            // Stagger discrete fragments so the scatter keeps moving after the flash fades.
            float Scatter(float2 p, float life, float count, float sharpness)
            {
                float angle = atan2(p.y, p.x);
                float sector = (angle + 3.14159) * count / 6.28318;
                float index = floor(sector);
                float spread = frac(sector) - lerp(.27, .73, Hash(index + 3));
                float radius = length(p);
                float speed = lerp(.42, .91, Hash(index + 9));
                float position = .13 + speed * life;
                float dash = 1 - smoothstep(.016, .09 + .05 * life, abs(radius - position));
                return dash * (1 - smoothstep(.04, sharpness, abs(spread))) * (1 - life);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float r = length(p);
                float a = atan2(p.y, p.x);
                float halo = 0, color = 0, core = 0;
                if (_Shape < .5)
                {
                    float life = saturate(_Life);
                    float flash = 1 - smoothstep(.06, .43, life);
                    float2 front = (p - float2(0, .22)) * float2(1.22, .88);
                    float spike = pow(saturate(cos(a * 5 + .2)), 16);
                    float flare = SoftDisk(front, .42 + spike * .34, .12) * flash;
                    float shock = 1 - smoothstep(.015, .07, abs(r - lerp(.16, .79, life)));
                    halo = SoftDisk(p, .92, .81) * (1 - life) * .63;
                    color = max(flare, max(Scatter(p, life, 8, .18), shock * (1 - life) * .42));
                    core = SoftDisk(front, .28, .12) * flash;
                }
                else if (_Shape < 1.5)
                {
                    float2 head = p - float2(0, .36);
                    float age = _Life * 38;
                    float tail = saturate((p.y + 1) * .76);
                    float taper = max(.13, tail);
                    if (_Style == 1)
                    {
                        float tailY = 1 - smoothstep(.35, .61, p.y);
                        float taperWidth = lerp(.035, .27, saturate((p.y + 1) * .75));
                        float envelope = (1 - smoothstep(taperWidth, taperWidth + .31, abs(p.x))) * tail * tailY;
                        float ribbon = (1 - smoothstep(taperWidth * .44, taperWidth, abs(p.x))) * tail * tailY;
                        halo = max(envelope, SoftDisk(head * float2(1.21, 1.66), .66, .43));
                        color = max(ribbon * .83, SoftDisk(head * float2(1.85, 2.07), .45, .10));
                        core = SoftDisk(head * float2(2.55, 2.85), .40, .12);
                    }
                    else if (_Style == 2)
                    {
                        float turbulence = .11 * sin(p.y * 19 + age);
                        float smoke = SoftDisk(float2((p.x + turbulence) / taper, (p.y + .32) * .9), .73, .49) * tail;
                        float plume = SoftDisk(float2(p.x * 1.8, (p.y + .16) * 1.25), .56, .36);
                        float casing = SoftDisk(head * float2(1.65, 1.62), .56, .10);
                        halo = max(smoke * .66, casing);
                        color = max(plume, casing * .78);
                        core = max(plume * .85, SoftDisk((head - float2(-.13, .04)) * 2.7, .42, .25));
                    }
                    else if (_Style == 3)
                    {
                        float wave = sin(p.y * 12 + age) * .17;
                        halo = SoftDisk(float2((p.x + wave) / taper, (p.y - .02) * .86), .90, .60);
                        color = SoftDisk(float2((p.x + wave) * 1.28 / taper, (p.y - .13)), .76, .38);
                        core = SoftDisk(head * float2(1.85, 1.42), .62, .45);
                    }
                    else if (_Style == 4 || _Style == 5)
                    {
                        float faceted = abs(head.x) * (_Style == 4 ? 1.65 : 2.7) + abs(head.y) * 1.36;
                        halo = SoftDisk(float2(p.x * 1.14, (p.y + .12) * .78), .86, .73) * tail;
                        color = 1 - smoothstep(.46, .61, faceted);
                        core = (1 - smoothstep(.10, .33, faceted)) * (.75 + .25 * step(head.x, 0));
                        float frost = step(.79, Hash(floor((p.x + 1) * 7) + floor((p.y + 1) * 12) * 17));
                        color = max(color, frost * halo * .71);
                    }
                    else
                    {
                        float segment = (p.y + 1) * 5 + age;
                        float jitter = lerp(Hash(floor(segment)), Hash(floor(segment) + 1), frac(segment)) - .5;
                        float bolt = abs(p.x - jitter * .68);
                        halo = SoftDisk(float2(p.x, (p.y - .11) * .7), .86, .72) * tail;
                        color = (1 - smoothstep(.09, .31, bolt)) * tail * (1 - smoothstep(.56, 1, p.y));
                        core = (1 - smoothstep(.025, .10, bolt)) * tail * (1 - smoothstep(.59, .89, p.y));
                    }
                }
                else if (_Shape < 2.5)
                {
                    float life = saturate(_Life);
                    float fade = 1 - life;
                    float flash = 1 - smoothstep(.03, .31, life);
                    float r1 = lerp(.10, .91, life);
                    float ring = 1 - smoothstep(.014, .069, abs(r - r1));
                    float fragments = Scatter(p, life, _Style == 4 || _Style == 5 ? 11 : 8, .19);
                    float rays = pow(saturate(cos(a * 7 + .17)), 23) * flash;
                    halo = SoftDisk(p, .94, .83) * fade * .58;
                    color = max(max(ring * .64 * fade, fragments), rays * SoftDisk(p, .70, .55));
                    if (_Style == 3 || _Style == 2)
                    {
                        float cloud = r + .12 * sin(a * 9 + life * 7);
                        color = max(color, (1 - smoothstep(.18, .6, cloud)) * fade * .72);
                    }
                    core = SoftDisk(p, .28, .16) * flash;
                }
                else
                {
                    float edge = abs(p.y);
                    float shimmer = .76 + .24 * sin(input.uv.x * 62 - _Life * 34);
                    float packet = pow(saturate(sin(input.uv.x * 29 - _Life * 24)), 5);
                    halo = (1 - smoothstep(.10, 1, edge)) * .72 * shimmer;
                    color = (1 - smoothstep(.10, .53 + .15 * packet, edge)) * shimmer;
                    core = (1 - smoothstep(.065, .25, edge)) * (.84 + .16 * packet);
                }

                half alpha = saturate(max(max(halo, color), core));
                half3 rgb = lerp(_Edge.rgb, _Tint.rgb, saturate(color));
                rgb = lerp(rgb, lerp(_Tint.rgb, half3(1, 1, 1), .83), saturate(core));
                return half4(rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}

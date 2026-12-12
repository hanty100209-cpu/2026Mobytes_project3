// 발사체·총구 섬광 셰이더가 같이 쓰는 도트 그리기 함수들.
// 좌표는 모두 "연출 픽셀" 단위 (기본 64픽셀 = 1유닛, 캐릭터 스프라이트 한 픽셀이 2연출 픽셀).
#ifndef JCY_COMBAT_FX_COMMON_INCLUDED
#define JCY_COMBAT_FX_COMMON_INCLUDED

// 미리곱한 알파(premultiplied)로 쌓는다. rgb = 색 * 알파 누적, a = 알파 누적.
struct FxAccum
{
    half3 rgb;
    half a;
};

FxAccum FxEmpty()
{
    FxAccum acc;
    acc.rgb = 0;
    acc.a = 0;
    return acc;
}

// 일반 덮어 그리기.
void FxOver(inout FxAccum acc, half3 color, half alpha)
{
    acc.rgb = color * alpha + acc.rgb * (1.0 - alpha);
    acc.a = alpha + acc.a * (1.0 - alpha);
}

// 빛 더하기. 알파는 늘리지 않으므로 화면에 더해지는 효과가 된다.
void FxAdd(inout FxAccum acc, half3 color, half amount)
{
    acc.rgb += color * amount;
}

// 선분 위의 픽셀인지 (두께 1픽셀).
float FxSegment(float2 p, float2 a, float2 b)
{
    float2 ab = b - a;
    float t = saturate(dot(p - a, ab) / max(dot(ab, ab), 1e-5));
    float2 d = abs(p - (a + ab * t));
    // 도트 선처럼 보이도록 축 방향 거리로 판정한다.
    return (max(d.x, d.y) <= 0.5) ? 1.0 : 0.0;
}

float FxEdge(float2 p, float2 a, float2 b)
{
    return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
}

// 삼각형 안의 픽셀인지 (어느 방향으로 감겨 있어도 된다).
float FxTriangle(float2 p, float2 a, float2 b, float2 c)
{
    float e0 = FxEdge(p, a, b);
    float e1 = FxEdge(p, b, c);
    float e2 = FxEdge(p, c, a);
    bool allPositive = e0 >= 0 && e1 >= 0 && e2 >= 0;
    bool allNegative = e0 <= 0 && e1 <= 0 && e2 <= 0;
    return (allPositive || allNegative) ? 1.0 : 0.0;
}

float FxQuad(float2 p, float2 a, float2 b, float2 c, float2 d)
{
    return max(FxTriangle(p, a, b, c), FxTriangle(p, a, c, d));
}

float FxDisc(float2 p, float2 center, float radius)
{
    return (length(p - center) <= radius) ? 1.0 : 0.0;
}

// 가운데가 가장 밝고 반지름 끝에서 0이 되는 부드러운 빛.
float FxGlow(float2 p, float2 center, float radius)
{
    float d = length(p - center) / max(radius, 1e-4);
    float f = saturate(1.0 - d);
    return f * f;
}

#endif

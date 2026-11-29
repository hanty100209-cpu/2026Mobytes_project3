// =====================================================================================
//  KTH Enemy Attack FX Library  (Shader Graph Custom Function 전용)
//  - 각 EnemyFX_XXXX.shadergraph 가 Custom Function(File) 노드로 EnemyFX_XXXX 를 호출한다.
//  - 좌표: 쿼드 UV → 월드 유닛 좌표(w). 적 위치가 (0,0), +x 가 공격 대상(타워) 방향.
//    QUAD 크기/오프셋은 프리팹 파티클 크기·자식 위치와 반드시 같아야 한다.
//  - 진행도 t: 파티클 AgePercent(TEXCOORD0.z). _ManualProgress >= 0 이면 그 값(머티리얼 미리보기).
//  - 평타 문법: 짧은 길이(0.36~0.6초), 곡선 위주 실루엣(초승달·발톱·송곳니·화염),
//    적 생김새의 재질(포자, 잎, 바위, 얼음, 모래, 용암, 불꽃)을 형태로 표현.
// =====================================================================================
#ifndef KTH_ENEMYFX_LIBRARY_INCLUDED
#define KTH_ENEMYFX_LIBRARY_INCLUDED

// 에디터에서 비동기 셰이더 컴파일 중 보이는 하늘색 임시 박스를 막기 위해 동기 컴파일 요청
#pragma editor_sync_compilation

static const float EFX_PI = 3.14159265;
static const float EFX_TAU = 6.2831853;
static const float EFX_AA = 0.018;

// ---------------------------------------------------------------- 기본 연산
float EfxFill(float d)
{
    return saturate(0.5 - d / EFX_AA);
}

float EfxStroke(float d, float w)
{
    return saturate(0.5 - (abs(d) - w) / EFX_AA);
}

float EfxPhase(float t, float a, float b)
{
    return saturate((t - a) / (b - a));
}

float EfxEaseOut(float x)
{
    float u = 1.0 - x;
    return 1.0 - u * u * u;
}

float EfxEaseIn(float x)
{
    return x * x * x;
}

float EfxEaseOutBack(float x)
{
    float u = x - 1.0;
    return 1.0 + 2.7 * u * u * u + 1.7 * u * u;
}

float EfxPulse(float t, float c, float w)
{
    float x = (t - c) / w;
    return exp(-x * x);
}

float EfxHash11(float n)
{
    return frac(sin(n * 127.1 + 11.7) * 43758.5453);
}

float2 EfxRot(float2 p, float a)
{
    float c = cos(a);
    float s = sin(a);
    return float2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float EfxSectorAngle(float2 p, float n, float rot)
{
    float a = atan2(p.y, p.x) + rot;
    float sector = EFX_TAU / n;
    return (frac(a / sector + 0.5) - 0.5) * sector;
}

float2 EfxFoldSector(float2 p, float n, float rot)
{
    float r = length(p);
    float a = EfxSectorAngle(p, n, rot);
    return float2(r * cos(a), r * sin(a));
}

// 섹터(조각) 번호: 0 ~ n-1
float EfxSectorId(float2 p, float n, float rot)
{
    float a = atan2(p.y, p.x) + rot;
    return floor(frac(a / EFX_TAU + 0.5 / n) * n);
}

// 조각 단위로 랜덤 시점에 끊기며 사라짐
float EfxAlive(float id, float progress, float seed)
{
    return step(progress, EfxHash11(id + seed) * 0.8 + 0.15);
}

// ---------------------------------------------------------------- SDF 도형
float EfxSdCircle(float2 p, float r)
{
    return length(p) - r;
}

float EfxSdSegment(float2 p, float2 a, float2 b)
{
    float2 pa = p - a;
    float2 ba = b - a;
    float h = saturate(dot(pa, ba) / dot(ba, ba));
    return length(pa - ba * h);
}

float EfxSdRhombus(float2 p, float2 b)
{
    float2 q = abs(p);
    float h = clamp((b.x * (b.x - 2.0 * q.x) - b.y * (b.y - 2.0 * q.y)) / dot(b, b), -1.0, 1.0);
    float d = length(q - 0.5 * b * float2(1.0 - h, 1.0 + h));
    return d * sign(q.x * b.y + q.y * b.x - b.x * b.y);
}

// 끝이 뾰족한 가시: a → b, 시작 폭 w
float EfxSdSpike(float2 p, float2 a, float2 b, float w)
{
    float2 pa = p - a;
    float2 ba = b - a;
    float h = saturate(dot(pa, ba) / dot(ba, ba));
    return length(pa - ba * h) - w * (1.0 - h);
}

// 방사형 가시 n 개 (밑동 반폭 w, 길이 len)
float EfxSdRays(float2 p, float n, float w, float len, float rot)
{
    float2 q = EfxFoldSector(p, n, rot);
    float taper = w * saturate(1.0 - q.x / len);
    return max(abs(q.y) - taper, max(q.x - len, -q.x));
}

// 잎사귀(양끝이 뾰족한 타원): 중심 c, 방향 ang, 반길이 len, 반폭 wid
float EfxSdLeaf(float2 p, float2 c, float ang, float len, float wid)
{
    float2 q = EfxRot(p - c, -ang);
    float ell = (length(q / float2(len, wid)) - 1.0) * wid;
    float rho = EfxSdRhombus(q, float2(len, wid * 1.25));
    return max(ell, rho);
}

// ---------------------------------------------------------------- 곡선 스트로크
// 원호 스트로크: 중심 c, 반지름 r, 각도 a0 → a1 (라디안, ±π 를 넘지 않게).
// head/tail(0~1) 사이 구간만 보인다. 양끝이 가늘어지는 초승달 굵기.
float EfxArc(float2 p, float2 c, float r, float a0, float a1, float w, float head, float tail)
{
    float2 q = p - c;
    float u = (atan2(q.y, q.x) - a0) / (a1 - a0);
    float vis = saturate((head - u) / 0.03 + 0.5) * saturate((u - tail) / 0.03 + 0.5) * step(0.001, head);
    float inside = step(0.0, u) * step(u, 1.0);
    float taper = sin(saturate(u) * EFX_PI);
    float d = abs(length(q) - r) - w * (0.12 + 0.88 * taper);
    return EfxFill(d) * vis * inside;
}

// 엄니형 원호: 시작은 굵고 끝(a1)으로 갈수록 뾰족
float EfxTusk(float2 p, float2 c, float r, float a0, float a1, float w, float head, float tail)
{
    float2 q = p - c;
    float u = (atan2(q.y, q.x) - a0) / (a1 - a0);
    float vis = saturate((head - u) / 0.03 + 0.5) * saturate((u - tail) / 0.03 + 0.5) * step(0.001, head);
    float inside = step(0.0, u) * step(u, 1.0);
    float d = abs(length(q) - r) - w * (1.0 - 0.9 * saturate(u));
    return EfxFill(d) * vis * inside;
}

// 화염 발톱: 원호 굵기가 톱니처럼 흔들린다 (UV 왜곡)
float EfxFlameArc(float2 p, float2 c, float r, float a0, float a1, float w, float head, float tail, float t)
{
    float2 q = p - c;
    float u = (atan2(q.y, q.x) - a0) / (a1 - a0);
    float vis = saturate((head - u) / 0.03 + 0.5) * saturate((u - tail) / 0.03 + 0.5) * step(0.001, head);
    float inside = step(0.0, u) * step(u, 1.0);
    float taper = 0.15 + 0.85 * sin(saturate(u) * EFX_PI);
    float tri = 1.0 - abs(frac(u * 7.0 - t * 5.0) - 0.5) * 2.0;
    float rr = length(q) - r;
    float d = max(-rr - w * 0.6 * taper, rr - w * taper * (0.5 + 1.6 * tri * tri));
    return EfxFill(d) * vis * inside;
}

// 직선 발톱 자국: a → b 로 그려지고 tail 로 걷힌다
float EfxClaw(float2 p, float2 a, float2 b, float w, float head, float tail)
{
    float2 pa = p - a;
    float2 ba = b - a;
    float h = saturate(dot(pa, ba) / dot(ba, ba));
    float vis = saturate((head - h) / 0.04 + 0.5) * saturate((h - tail) / 0.04 + 0.5) * step(0.001, head);
    float d = length(pa - ba * h) - w * (0.1 + 0.9 * sin(h * EFX_PI));
    return EfxFill(d) * vis;
}

// 튀는 입자(포자·파편·불씨): o 에서 i 번째 방향으로 퍼짐. s = 0~1 진행, k = 반지름 배율
float EfxBit(float2 p, float2 o, float i, float n, float spread, float dist, float rad, float s, float k)
{
    float ang = -spread + 2.0 * spread * (i + 0.5) / n + (EfxHash11(i * 3.1) - 0.5) * 0.35;
    float far = dist * (0.65 + 0.35 * EfxHash11(i * 7.7)) * EfxEaseOut(s);
    float2 c = o + float2(cos(ang), sin(ang)) * far;
    float r = rad * k * (1.0 - s * 0.85);
    return EfxFill(EfxSdCircle(p - c, r)) * step(0.001, s) * step(s, 0.999);
}

// 확산 링: 중심 c, 반지름 r0 → r1, 굵기 w → 0
float EfxRing(float2 p, float2 c, float r0, float r1, float w, float s)
{
    float r = r0 + (r1 - r0) * EfxEaseOut(s);
    return EfxStroke(EfxSdCircle(p - c, r), w * (1.0 - s)) * step(0.001, s) * step(s, 0.999);
}

// ---------------------------------------------------------------- 합성
// body = 몸통(ColorA), hot = 밝은 코어(ColorB), rim = 어두운 외곽선, dark = 어두운 면
float4 EfxCompose(float body, float hot, float rim, float dark, float4 colA, float4 colB)
{
    float3 c = colA.rgb * 0.18;
    c = lerp(c, colA.rgb * 0.06, saturate(dark));
    c = lerp(c, colA.rgb, saturate(max(body, hot)));
    c = lerp(c, colB.rgb, saturate(hot));
    float a = saturate(max(max(body, hot), max(rim * 0.6, dark * 0.85)));
    return float4(c, a);
}

// =====================================================================================
//  1001 버섯 · 포자 박치기  "Spore Bonk"   QUAD 1.8 x 1.4  OFFSET (0.55, 0)
//  머리 박치기 초승달 → 충돌 링 → 빨간 갓 색 포자 6개가 부풀었다 사그라듦
// =====================================================================================
float4 FX_1001(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.4) + float2(0.55, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.28));
    float tail = EfxEaseIn(EfxPhase(t, 0.18, 0.6));
    float arc = EfxArc(w, float2(0.12, 0.0), 0.5, -1.05, 1.05, 0.08, head, tail);
    float arcHot = EfxArc(w, float2(0.12, 0.0), 0.5, -1.05, 1.05, 0.03, head, tail);
    float arcRim = EfxArc(w, float2(0.12, 0.0), 0.5, -1.05, 1.05, 0.11, head, tail);
    float ring = EfxRing(w, float2(0.66, 0.0), 0.06, 0.4, 0.04, EfxPhase(t, 0.22, 0.62));
    float s = EfxPhase(t, 0.24, 0.95);
    float2 o = float2(0.62, 0.0);
    float sp = max(max(EfxBit(w, o, 0.0, 6.0, 2.0, 0.5, 0.075, s, 1.0), EfxBit(w, o, 1.0, 6.0, 2.0, 0.5, 0.075, s, 1.0)), max(EfxBit(w, o, 2.0, 6.0, 2.0, 0.5, 0.075, s, 1.0), EfxBit(w, o, 3.0, 6.0, 2.0, 0.5, 0.075, s, 1.0)));
    sp = max(sp, max(EfxBit(w, o, 4.0, 6.0, 2.0, 0.5, 0.075, s, 1.0), EfxBit(w, o, 5.0, 6.0, 2.0, 0.5, 0.075, s, 1.0)));
    float spHot = max(max(EfxBit(w, o, 0.0, 6.0, 2.0, 0.5, 0.075, s, 0.45), EfxBit(w, o, 2.0, 6.0, 2.0, 0.5, 0.075, s, 0.45)), EfxBit(w, o, 4.0, 6.0, 2.0, 0.5, 0.075, s, 0.45));
    float flash = EfxPulse(t, 0.26, 0.05) * EfxFill(EfxSdCircle(w - o, 0.17));
    return EfxCompose(max(arc, max(ring, sp)), max(max(arcHot, spHot), flash), arcRim, 0.0, colA, colB);
}

// =====================================================================================
//  1002 새싹 · 잎 채찍  "Leaf Whip"   QUAD 1.8 x 1.4  OFFSET (0.55, 0)
//  가는 덩굴 채찍이 위→앞으로 휘감고, 잎 2장이 회전하며 날아간다
// =====================================================================================
float4 FX_1002(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.4) + float2(0.55, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.3));
    float tail = EfxEaseIn(EfxPhase(t, 0.15, 0.55));
    float whip = EfxArc(w, float2(0.08, 0.08), 0.6, 1.3, -1.0, 0.05, head, tail);
    float whipHot = EfxArc(w, float2(0.08, 0.08), 0.6, 1.3, -1.0, 0.018, head, tail);
    float whipRim = EfxArc(w, float2(0.08, 0.08), 0.6, 1.3, -1.0, 0.075, head, tail);
    float s = EfxPhase(t, 0.18, 0.85);
    float m = EfxEaseOut(s);
    float lv = step(0.001, s) * step(s, 0.999);
    float sz = 1.0 - s * 0.7;
    float l1 = EfxFill(EfxSdLeaf(w, float2(0.45 + 0.55 * m, 0.02 + 0.2 * m), 0.4 + s * 5.0, 0.15 * sz, 0.06 * sz)) * lv;
    float l2 = EfxFill(EfxSdLeaf(w, float2(0.45 + 0.5 * m, -0.02 - 0.18 * m), -0.5 - s * 4.0, 0.13 * sz, 0.05 * sz)) * lv;
    float vein1 = EfxStroke(EfxRot(w - float2(0.45 + 0.55 * m, 0.02 + 0.2 * m), -(0.4 + s * 5.0)).y, 0.008) * l1;
    float vein2 = EfxStroke(EfxRot(w - float2(0.45 + 0.5 * m, -0.02 - 0.18 * m), 0.5 + s * 4.0).y, 0.008) * l2;
    float flash = EfxPulse(t, 0.27, 0.05) * EfxFill(EfxSdCircle(w - float2(0.63, -0.1), 0.12));
    return EfxCompose(max(whip, max(l1, l2)), max(max(whipHot, max(vein1, vein2)), flash), whipRim, 0.0, colA, colB);
}

// =====================================================================================
//  1003 이끼 골렘 · 바위 내려치기  "Boulder Smash"   QUAD 2.2 x 2.0  OFFSET (0.7, 0)
//  묵직한 주먹 궤적 → 충격 섬광 + 두꺼운 링 → 바위 파편 5개와 균열 4줄
// =====================================================================================
float4 FX_1003(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 2.0) + float2(0.7, 0.0);
    float2 o = float2(0.8, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.22));
    float tail = EfxEaseIn(EfxPhase(t, 0.14, 0.42));
    float fist = EfxArc(w, float2(0.05, -0.1), 0.78, 1.45, -0.05, 0.1, head, tail);
    float fistHot = EfxArc(w, float2(0.05, -0.1), 0.78, 1.45, -0.05, 0.035, head, tail);
    float fistRim = EfxArc(w, float2(0.05, -0.1), 0.78, 1.45, -0.05, 0.14, head, tail);
    float hit = EfxPhase(t, 0.2, 0.7);
    float ring = EfxRing(w, o, 0.12, 0.58, 0.075, hit);
    float flash = EfxPulse(t, 0.23, 0.05) * EfxFill(EfxSdCircle(w - o, 0.26));
    float2 q = w - o;
    float crackDraw = EfxEaseOut(EfxPhase(t, 0.21, 0.32));
    float crackFade = EfxPhase(t, 0.5, 0.85);
    float2 cq = EfxFoldSector(q, 5.0, 0.3);
    float crack = EfxFill(max(abs(cq.y) - 0.022 * saturate(1.0 - cq.x / 0.55), max(cq.x - 0.55 * crackDraw, 0.12 - cq.x))) * (1.0 - crackFade) * step(0.001, crackDraw);
    float s = EfxPhase(t, 0.22, 0.9);
    float rk = 0.0;
    float2 c0 = o + EfxRot(float2(0.55 * EfxEaseOut(s), 0.0), 1.25);
    float2 c1 = o + EfxRot(float2(0.5 * EfxEaseOut(s), 0.0), 0.45);
    float2 c2 = o + EfxRot(float2(0.6 * EfxEaseOut(s), 0.0), -0.3);
    float2 c3 = o + EfxRot(float2(0.45 * EfxEaseOut(s), 0.0), -1.1);
    float2 c4 = o + EfxRot(float2(0.5 * EfxEaseOut(s), 0.0), 2.3);
    float rs = 0.075 * (1.0 - s * 0.6);
    rk = max(rk, EfxFill(EfxSdRhombus(EfxRot(w - c0, s * 6.0), float2(rs, rs * 0.75))));
    rk = max(rk, EfxFill(EfxSdRhombus(EfxRot(w - c1, -s * 5.0), float2(rs * 0.8, rs * 0.6))));
    rk = max(rk, EfxFill(EfxSdRhombus(EfxRot(w - c2, s * 7.0), float2(rs * 1.1, rs * 0.8))));
    rk = max(rk, EfxFill(EfxSdRhombus(EfxRot(w - c3, -s * 6.0), float2(rs * 0.9, rs * 0.7))));
    rk = max(rk, EfxFill(EfxSdRhombus(EfxRot(w - c4, s * 4.0), float2(rs * 0.7, rs * 0.55))));
    rk = rk * step(0.001, s) * step(s, 0.999);
    float body = max(max(fist, ring), max(crack, rk));
    return EfxCompose(body, max(flash, fistHot), max(fistRim, rk), 0.0, colA, colB);
}

// =====================================================================================
//  1004 서리 늑대 · 서리 발톱  "Frost Claw"   QUAD 1.8 x 1.5  OFFSET (0.55, 0)
//  세 줄 발톱 자국이 대각선으로 차례로 그어지고 끝에 얼음 반짝임
// =====================================================================================
float4 FX_1004(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.5) + float2(0.55, 0.0);
    float2 a = float2(0.32, 0.42);
    float2 b = float2(0.88, -0.38);
    float2 n = float2(0.16, 0.11);
    float tail0 = EfxEaseIn(EfxPhase(t, 0.3, 0.75));
    float h0 = EfxEaseOut(EfxPhase(t, 0.0, 0.2));
    float h1 = EfxEaseOut(EfxPhase(t, 0.05, 0.25));
    float h2 = EfxEaseOut(EfxPhase(t, 0.1, 0.3));
    float c0 = EfxClaw(w, a - n, b - n, 0.05, h0, tail0);
    float c1 = EfxClaw(w, a, b, 0.06, h1, tail0);
    float c2 = EfxClaw(w, a + n, b + n, 0.05, h2, tail0);
    float k0 = EfxClaw(w, a - n, b - n, 0.017, h0, tail0);
    float k1 = EfxClaw(w, a, b, 0.02, h1, tail0);
    float k2 = EfxClaw(w, a + n, b + n, 0.017, h2, tail0);
    float r0 = EfxClaw(w, a - n, b - n, 0.075, h0, tail0);
    float r1 = EfxClaw(w, a, b, 0.085, h1, tail0);
    float r2 = EfxClaw(w, a + n, b + n, 0.075, h2, tail0);
    float sp = EfxPhase(t, 0.22, 0.65);
    float star = EfxFill(EfxSdRays(w - float2(0.66, 0.0), 4.0, 0.05, 0.08 + 0.2 * sin(sp * EFX_PI), 0.785)) * step(0.001, sp) * step(sp, 0.999);
    float flash = EfxPulse(t, 0.25, 0.05) * EfxFill(EfxSdCircle(w - float2(0.62, 0.0), 0.13));
    float body = max(max(c0, c1), max(c2, star));
    float hot = max(max(k0, k1), max(k2, max(flash, star * 0.7)));
    return EfxCompose(body, hot, max(max(r0, r1), r2), 0.0, colA, colB);
}

// =====================================================================================
//  1005 서리 토끼 · 깡총 발차기  "Hop Kick"   QUAD 1.6 x 1.3  OFFSET (0.5, 0)
//  작은 초승달 발차기 → 4각 눈송이 반짝임 + 눈가루 3개
// =====================================================================================
float4 FX_1005(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.6, 1.3) + float2(0.5, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.25));
    float tail = EfxEaseIn(EfxPhase(t, 0.15, 0.55));
    float kick = EfxArc(w, float2(0.12, 0.0), 0.36, -1.3, 1.15, 0.06, head, tail);
    float kickHot = EfxArc(w, float2(0.12, 0.0), 0.36, -1.3, 1.15, 0.022, head, tail);
    float kickRim = EfxArc(w, float2(0.12, 0.0), 0.36, -1.3, 1.15, 0.085, head, tail);
    float sp = EfxPhase(t, 0.18, 0.7);
    float2 sc = float2(0.55, 0.02);
    float star = EfxFill(EfxSdRays(w - sc, 4.0, 0.045, 0.06 + 0.2 * sin(sp * EFX_PI), 0.0)) * step(0.001, sp) * step(sp, 0.999);
    float star2 = EfxFill(EfxSdRays(w - sc, 4.0, 0.03, 0.04 + 0.11 * sin(sp * EFX_PI), 0.785)) * step(0.001, sp) * step(sp, 0.999);
    float s = EfxPhase(t, 0.22, 0.9);
    float snow = max(max(EfxBit(w, sc, 0.0, 3.0, 1.0, 0.35, 0.04, s, 1.0), EfxBit(w, sc, 1.0, 3.0, 1.0, 0.35, 0.04, s, 1.0)), EfxBit(w, sc, 2.0, 3.0, 1.0, 0.35, 0.04, s, 1.0));
    return EfxCompose(max(max(kick, star2), snow), max(max(kickHot, star), snow * 0.6), kickRim, 0.0, colA, colB);
}

// 1006 보조: 얼음 주먹 한 방 (섬광 + 링 + 얼음 가시 6개가 자라났다 조각나며 사라짐)
float EfxIcePunchBody(float2 p, float2 c, float s, float seed)
{
    float2 q = p - c;
    float ring = EfxRing(p, c, 0.05, 0.34, 0.045, s);
    float grow = EfxEaseOut(saturate(s * 2.5));
    float fade = EfxPhase(s, 0.45, 1.0);
    float shards = EfxFill(EfxSdRays(q, 6.0, 0.05, 0.1 + 0.24 * grow, seed)) * EfxAlive(EfxSectorId(q, 6.0, seed), fade, seed) * (1.0 - fade) * step(0.001, s) * step(s, 0.999);
    return max(ring, shards);
}

float EfxIcePunchHot(float2 p, float2 c, float s)
{
    return EfxPulse(s, 0.08, 0.1) * EfxFill(EfxSdCircle(p - c, 0.16)) * step(0.001, s);
}

// =====================================================================================
//  1006 예티 · 빙하 주먹  "Glacier Punch"   QUAD 2.2 x 2.0  OFFSET (0.7, 0)
//  얼음 주먹이 위·아래로 번갈아 두 번 꽂히고, 각각 얼음 가시가 방사형으로 솟는다
// =====================================================================================
float4 FX_1006(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 2.0) + float2(0.7, 0.0);
    float2 p1 = float2(0.78, 0.3);
    float2 p2 = float2(0.78, -0.3);
    float s1 = EfxPhase(t, 0.04, 0.56);
    float s2 = EfxPhase(t, 0.28, 0.82);
    float trail1 = EfxClaw(w, float2(0.2, 0.42), p1, 0.07, EfxEaseOut(EfxPhase(t, 0.0, 0.1)), EfxEaseIn(EfxPhase(t, 0.08, 0.25)));
    float trail2 = EfxClaw(w, float2(0.2, -0.42), p2, 0.07, EfxEaseOut(EfxPhase(t, 0.26, 0.36)), EfxEaseIn(EfxPhase(t, 0.34, 0.5)));
    float body = max(max(EfxIcePunchBody(w, p1, s1, 0.2), EfxIcePunchBody(w, p2, s2, 0.7)), max(trail1, trail2));
    float hot = max(EfxIcePunchHot(w, p1, s1), EfxIcePunchHot(w, p2, s2));
    return EfxCompose(body, hot, 0.0, 0.0, colA, colB);
}

// =====================================================================================
//  1007 사막 창병 · 태양 창  "Sun Spear"   QUAD 2.2 x 1.2  OFFSET (0.75, 0)
//  창이 튀어나가 찌르고(창날 마름모), 창끝에 금빛 충격 초승달이 퍼진 뒤 창대가 뒤에서부터 걷힌다
// =====================================================================================
float4 FX_1007(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 1.2) + float2(0.75, 0.0);
    float thrust = EfxEaseOutBack(EfxPhase(t, 0.0, 0.24));
    float tipX = 0.15 + 0.72 * thrust;
    float backX = lerp(tipX - 0.65, tipX - 0.05, EfxEaseIn(EfxPhase(t, 0.42, 0.85)));
    float alive = step(0.001, t) * (1.0 - EfxPhase(t, 0.8, 0.95));
    float shaft = EfxFill(EfxSdSegment(w, float2(backX, 0.0), float2(tipX - 0.08, 0.0)) - 0.022) * alive;
    float shaftHot = EfxFill(EfxSdSegment(w, float2(backX, 0.0), float2(tipX - 0.08, 0.0)) - 0.008) * alive;
    float blade = EfxFill(EfxSdRhombus(w - float2(tipX - 0.04, 0.0), float2(0.15, 0.06))) * alive;
    float bladeRim = EfxFill(EfxSdRhombus(w - float2(tipX - 0.04, 0.0), float2(0.19, 0.085))) * alive;
    float sh = EfxPhase(t, 0.2, 0.62);
    float shock = EfxArc(w, float2(0.62 + 0.1 * EfxEaseOut(sh), 0.0), 0.18 + 0.16 * EfxEaseOut(sh), -1.25, 1.25, 0.05 * (1.0 - sh), step(0.001, sh), 0.0) * step(sh, 0.999);
    float flash = EfxPulse(t, 0.23, 0.05) * EfxFill(EfxSdCircle(w - float2(0.9, 0.0), 0.15));
    return EfxCompose(max(max(shaft, blade), shock), max(max(shaftHot, flash), blade * 0.5), bladeRim, 0.0, colA, colB);
}

// =====================================================================================
//  1008 보라 가고일 · 그림자 물기  "Shadow Bite"   QUAD 1.8 x 1.5  OFFSET (0.55, 0)
//  위·아래 턱(초승달)과 송곳니가 닫히며 어두운 물림 자국을 남기고, 보라색 방울이 튄다
// =====================================================================================
float4 FX_1008(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.5) + float2(0.55, 0.0);
    float2 c = float2(0.62, 0.0);
    float close = EfxEaseIn(EfxPhase(t, 0.0, 0.26));
    float g = 0.3 * (1.0 - close);
    float on = step(0.001, t) * (1.0 - EfxPhase(t, 0.55, 0.8));
    float up = EfxArc(w, c + float2(0.0, g), 0.27, 0.3, 2.84, 0.05, 1.0, 0.0) * on;
    float dn = EfxArc(w, c - float2(0.0, g), 0.27, -0.3, -2.84, 0.05, 1.0, 0.0) * on;
    float upRim = EfxArc(w, c + float2(0.0, g), 0.27, 0.3, 2.84, 0.075, 1.0, 0.0) * on;
    float dnRim = EfxArc(w, c - float2(0.0, g), 0.27, -0.3, -2.84, 0.075, 1.0, 0.0) * on;
    float f1 = EfxFill(EfxSdSpike(w, c + float2(-0.13, g + 0.17), c + float2(-0.1, g - 0.06), 0.045));
    float f2 = EfxFill(EfxSdSpike(w, c + float2(0.13, g + 0.17), c + float2(0.1, g - 0.06), 0.045));
    float f3 = EfxFill(EfxSdSpike(w, c + float2(-0.05, -g - 0.18), c + float2(-0.04, -g + 0.04), 0.04));
    float f4 = EfxFill(EfxSdSpike(w, c + float2(0.07, -g - 0.18), c + float2(0.06, -g + 0.04), 0.04));
    float fangs = max(max(f1, f2), max(f3, f4)) * on;
    float bite = EfxPhase(t, 0.24, 0.7);
    float dark = EfxFill(EfxSdCircle(w - c, 0.2)) * step(0.001, bite) * (1.0 - bite);
    float s = EfxPhase(t, 0.26, 0.92);
    float drops = max(max(EfxBit(w, c, 0.0, 5.0, 1.4, 0.45, 0.05, s, 1.0), EfxBit(w, c, 1.0, 5.0, 1.4, 0.45, 0.05, s, 1.0)), max(EfxBit(w, c, 2.0, 5.0, 1.4, 0.45, 0.05, s, 1.0), max(EfxBit(w, c, 3.0, 5.0, 1.4, 0.45, 0.05, s, 1.0), EfxBit(w, c, 4.0, 5.0, 1.4, 0.45, 0.05, s, 1.0))));
    float flash = EfxPulse(t, 0.27, 0.04) * EfxFill(EfxSdCircle(w - c, 0.24));
    return EfxCompose(max(max(up, dn), drops), max(fangs, flash), max(upRim, dnRim), dark, colA, colB);
}

// =====================================================================================
//  1009 모래 골렘 · 모래 내려찍기  "Sand Slam"   QUAD 2.2 x 2.0  OFFSET (0.7, 0)
//  위에서 앞으로 내려찍는 궤적 → 모래알 점선 링 + 먼지 초승달 2겹
// =====================================================================================
float4 FX_1009(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 2.0) + float2(0.7, 0.0);
    float2 o = float2(0.8, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.22));
    float tail = EfxEaseIn(EfxPhase(t, 0.14, 0.42));
    float slam = EfxArc(w, float2(0.2, 0.0), 0.6, 1.35, -0.1, 0.12, head, tail);
    float slamRim = EfxArc(w, float2(0.2, 0.0), 0.6, 1.35, -0.1, 0.16, head, tail);
    float s = EfxPhase(t, 0.2, 0.95);
    float2 q = w - o;
    float R = 0.12 + 0.62 * EfxEaseOut(s);
    float a01 = atan2(q.y, q.x) / EFX_TAU + 0.5;
    float seg = floor(a01 * 26.0);
    float grain = EfxFill(abs(length(q) - R) - 0.035 * (1.0 - s * 0.6)) * step(0.35, frac(a01 * 26.0)) * EfxAlive(seg, s, 3.0) * step(0.001, s);
    float d1 = EfxArc(w, o, 0.22 + 0.2 * EfxEaseOut(s), 1.5, -1.5, 0.06 * (1.0 - s), 1.0, EfxEaseIn(s)) * step(0.001, s);
    float d2 = EfxArc(w, o, 0.12 + 0.12 * EfxEaseOut(s), -1.6, 1.6, 0.045 * (1.0 - s), 1.0, EfxEaseIn(s)) * step(0.001, s);
    float flash = EfxPulse(t, 0.23, 0.05) * EfxFill(EfxSdCircle(q, 0.24));
    return EfxCompose(max(max(slam, grain), max(d1, d2)), max(flash, d2 * 0.7), slamRim, 0.0, colA, colB);
}

// =====================================================================================
//  1010 화염 임프 · 불씨 할퀴기  "Ember Claw"   QUAD 1.8 x 1.6  OFFSET (0.55, 0)
//  불꽃 톱니 가장자리를 가진 발톱 두 줄이 교차하고, 불씨 4개가 앞으로 튄다
// =====================================================================================
float4 FX_1010(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.6) + float2(0.55, 0.0);
    float tail = EfxEaseIn(EfxPhase(t, 0.22, 0.65));
    float h1 = EfxEaseOut(EfxPhase(t, 0.0, 0.2));
    float h2 = EfxEaseOut(EfxPhase(t, 0.08, 0.28));
    float s1 = EfxFlameArc(w, float2(0.05, -0.3), 0.75, 1.35, 0.05, 0.075, h1, tail, t);
    float s2 = EfxFlameArc(w, float2(0.05, 0.3), 0.75, -1.35, -0.05, 0.075, h2, tail, t);
    float k1 = EfxArc(w, float2(0.05, -0.3), 0.75, 1.35, 0.05, 0.022, h1, tail);
    float k2 = EfxArc(w, float2(0.05, 0.3), 0.75, -1.35, -0.05, 0.022, h2, tail);
    float s = EfxPhase(t, 0.2, 0.92);
    float2 o = float2(0.68, 0.0);
    float em = max(max(EfxBit(w, o, 0.0, 4.0, 0.9, 0.45, 0.045, s, 1.0), EfxBit(w, o, 1.0, 4.0, 0.9, 0.45, 0.045, s, 1.0)), max(EfxBit(w, o, 2.0, 4.0, 0.9, 0.45, 0.045, s, 1.0), EfxBit(w, o, 3.0, 4.0, 0.9, 0.45, 0.045, s, 1.0)));
    float flash = EfxPulse(t, 0.24, 0.05) * EfxFill(EfxSdCircle(w - o, 0.14));
    return EfxCompose(max(max(s1, s2), em), max(max(k1, k2), max(flash, em * 0.6)), 0.0, 0.0, colA, colB);
}

// =====================================================================================
//  1011 불 전갈 · 꼬리 독침  "Tail Sting"   QUAD 1.8 x 1.6  OFFSET (0.5, 0)
//  꼬리가 위로 크게 휘어 넘어오며 그려지고, 끝의 독침이 꽂히며 작은 불꽃 별이 터진다
// =====================================================================================
float4 FX_1011(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.6) + float2(0.5, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.26));
    float tail = EfxEaseIn(EfxPhase(t, 0.3, 0.7));
    float tl = EfxTusk(w, float2(0.18, 0.02), 0.42, 2.6, 0.12, 0.075, head, tail);
    float tlHot = EfxTusk(w, float2(0.18, 0.02), 0.42, 2.6, 0.12, 0.025, head, tail);
    float tlRim = EfxTusk(w, float2(0.18, 0.02), 0.42, 2.6, 0.12, 0.1, head, tail);
    float st = EfxPhase(t, 0.2, 0.6);
    float stingOn = step(0.001, st) * (1.0 - EfxPhase(t, 0.55, 0.75));
    float sting = EfxFill(EfxSdSpike(w, float2(0.58, 0.08), float2(0.58 + 0.2 * EfxEaseOut(st), -0.02), 0.045)) * stingOn;
    float bp = EfxPhase(t, 0.24, 0.7);
    float burst = EfxFill(EfxSdRays(w - float2(0.8, -0.03), 5.0, 0.045, 0.05 + 0.2 * sin(bp * EFX_PI), 0.3)) * step(0.001, bp) * step(bp, 0.999);
    float ring = EfxRing(w, float2(0.8, -0.03), 0.04, 0.26, 0.03, bp);
    return EfxCompose(max(max(tl, sting), max(burst, ring)), max(max(tlHot, sting * 0.6), burst * 0.6), tlRim, 0.0, colA, colB);
}

// =====================================================================================
//  1012 용암 게 · 용암 집게  "Magma Pinch"   QUAD 2.2 x 2.0  OFFSET (0.7, 0)
//  양쪽 집게가 가위처럼 닫히고(어두운 바위 외곽), 닫힌 지점에서 용암 방울이 튄다
// =====================================================================================
float4 FX_1012(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 2.0) + float2(0.7, 0.0);
    float2 tip = float2(0.86, 0.0);
    float open = 1.0 - EfxEaseIn(EfxPhase(t, 0.0, 0.26));
    float on = step(0.001, t) * (1.0 - EfxPhase(t, 0.55, 0.8));
    float2 pu = float2(0.3, 0.22);
    float2 pd = float2(0.3, -0.22);
    float2 wu = EfxRot(w - pu, -0.55 * open) + pu;
    float2 wd = EfxRot(w - pd, 0.55 * open) + pd;
    float up = EfxTusk(wu, float2(0.58, -0.12), 0.38, 2.4, 0.3, 0.085, 1.0, 0.0) * on;
    float dn = EfxTusk(wd, float2(0.58, 0.12), 0.38, -2.4, -0.3, 0.085, 1.0, 0.0) * on;
    float upHot = EfxTusk(wu, float2(0.58, -0.12), 0.38, 2.4, 0.3, 0.03, 1.0, 0.0) * on;
    float dnHot = EfxTusk(wd, float2(0.58, 0.12), 0.38, -2.4, -0.3, 0.03, 1.0, 0.0) * on;
    float upRim = EfxTusk(wu, float2(0.58, -0.12), 0.38, 2.4, 0.3, 0.12, 1.0, 0.0) * on;
    float dnRim = EfxTusk(wd, float2(0.58, 0.12), 0.38, -2.4, -0.3, 0.12, 1.0, 0.0) * on;
    float s = EfxPhase(t, 0.26, 0.95);
    float drops = max(max(EfxBit(w, tip, 0.0, 5.0, 1.3, 0.5, 0.07, s, 1.0), EfxBit(w, tip, 1.0, 5.0, 1.3, 0.5, 0.07, s, 1.0)), max(EfxBit(w, tip, 2.0, 5.0, 1.3, 0.5, 0.07, s, 1.0), max(EfxBit(w, tip, 3.0, 5.0, 1.3, 0.5, 0.07, s, 1.0), EfxBit(w, tip, 4.0, 5.0, 1.3, 0.5, 0.07, s, 1.0))));
    float dropsHot = max(EfxBit(w, tip, 1.0, 5.0, 1.3, 0.5, 0.07, s, 0.45), EfxBit(w, tip, 3.0, 5.0, 1.3, 0.5, 0.07, s, 0.45));
    float ring = EfxRing(w, tip, 0.06, 0.38, 0.045, EfxPhase(t, 0.25, 0.65));
    float flash = EfxPulse(t, 0.27, 0.05) * EfxFill(EfxSdCircle(w - tip, 0.2));
    return EfxCompose(max(max(up, dn), max(drops, ring)), max(max(upHot, dnHot), max(dropsHot, flash)), max(upRim, dnRim), 0.0, colA, colB);
}

// =====================================================================================
//  1013 고목 사슴 (보스) · 뿌리 채찍  "Root Lash"   QUAD 3.0 x 2.8  OFFSET (0.95, 0)
//  가시 돋친 굵은 뿌리 채찍이 위→아래로 크게 휘두르고, 충돌 지점에서 잎 6장이 폭발한다
// =====================================================================================
float4 FX_1013(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.8) + float2(0.95, 0.0);
    float2 c = float2(0.2, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.3));
    float tail = EfxEaseIn(EfxPhase(t, 0.22, 0.62));
    float lash = EfxArc(w, c, 0.92, 1.35, -1.35, 0.12, head, tail);
    float lashHot = EfxArc(w, c, 0.92, 1.35, -1.35, 0.035, head, tail);
    float lashRim = EfxArc(w, c, 0.92, 1.35, -1.35, 0.16, head, tail);
    float2 tq = EfxFoldSector(w - c, 22.0, 0.0);
    float thornShape = EfxFill(EfxSdSpike(tq, float2(0.98, 0.0), float2(1.16, 0.0), 0.05));
    float thorn = thornShape * saturate(EfxArc(w, c, 1.0, 1.35, -1.35, 0.25, head, tail) * 4.0);
    float2 o = float2(1.15, 0.0);
    float s = EfxPhase(t, 0.28, 0.95);
    float m = EfxEaseOut(s);
    float lv = step(0.001, s) * step(s, 0.999);
    float sz = 1.0 - s * 0.7;
    float leaves = 0.0;
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.6 * m, 0.0), 1.4), 1.4 + s * 3.0, 0.16 * sz, 0.06 * sz)));
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.65 * m, 0.0), 0.75), 0.75 - s * 3.0, 0.15 * sz, 0.055 * sz)));
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.7 * m, 0.0), 0.1), 0.1 + s * 4.0, 0.17 * sz, 0.06 * sz)));
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.62 * m, 0.0), -0.6), -0.6 - s * 3.0, 0.15 * sz, 0.055 * sz)));
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.58 * m, 0.0), -1.3), -1.3 + s * 3.5, 0.16 * sz, 0.06 * sz)));
    leaves = max(leaves, EfxFill(EfxSdLeaf(w, o + EfxRot(float2(0.45 * m, 0.0), 2.3), 2.3 - s * 3.0, 0.13 * sz, 0.05 * sz)));
    leaves = leaves * lv;
    float ring = EfxRing(w, o, 0.1, 0.62, 0.06, EfxPhase(t, 0.28, 0.75));
    float flash = EfxPulse(t, 0.31, 0.05) * EfxFill(EfxSdCircle(w - o, 0.3));
    return EfxCompose(max(max(lash, thorn), max(leaves, ring)), max(lashHot, flash), max(lashRim, thorn), 0.0, colA, colB);
}

// =====================================================================================
//  1014 서리 매머드 (보스) · 엄니 지진  "Tusk Quake"   QUAD 3.0 x 2.8  OFFSET (0.95, 0)
//  위·아래 두 엄니가 안쪽으로 쓸어 모이고, 충돌 지점에 얼음 고드름 8개가 솟았다 산산조각
// =====================================================================================
float4 FX_1014(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.8) + float2(0.95, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.28));
    float tail = EfxEaseIn(EfxPhase(t, 0.24, 0.6));
    float t1 = EfxTusk(w, float2(0.55, -0.35), 0.72, 2.3, 0.45, 0.13, head, tail);
    float t2 = EfxTusk(w, float2(0.55, 0.35), 0.72, -2.3, -0.45, 0.13, head, tail);
    float h1 = EfxTusk(w, float2(0.55, -0.35), 0.72, 2.3, 0.45, 0.045, head, tail);
    float h2 = EfxTusk(w, float2(0.55, 0.35), 0.72, -2.3, -0.45, 0.045, head, tail);
    float r1 = EfxTusk(w, float2(0.55, -0.35), 0.72, 2.3, 0.45, 0.17, head, tail);
    float r2 = EfxTusk(w, float2(0.55, 0.35), 0.72, -2.3, -0.45, 0.17, head, tail);
    float2 o = float2(1.2, 0.0);
    float2 q = w - o;
    float s = EfxPhase(t, 0.28, 0.98);
    float grow = EfxEaseOutBack(saturate(s * 2.2));
    float shatter = EfxPhase(s, 0.45, 1.0);
    float ice = EfxFill(EfxSdRays(q, 8.0, 0.075, 0.12 + 0.42 * grow, 0.2)) * EfxAlive(EfxSectorId(q, 8.0, 0.2), shatter, 5.0) * (1.0 - shatter) * step(0.001, s) * step(s, 0.999);
    float iceHot = EfxFill(EfxSdRays(q, 8.0, 0.03, 0.08 + 0.3 * grow, 0.2)) * EfxAlive(EfxSectorId(q, 8.0, 0.2), shatter, 5.0) * (1.0 - shatter) * step(0.001, s) * step(s, 0.999);
    float ring = EfxRing(w, o, 0.1, 0.75, 0.06, EfxPhase(t, 0.28, 0.8));
    float flash = EfxPulse(t, 0.31, 0.05) * EfxFill(EfxSdCircle(q, 0.3));
    return EfxCompose(max(max(t1, t2), max(ice, ring)), max(max(h1, h2), max(iceHot, flash)), max(r1, r2), 0.0, colA, colB);
}

// =====================================================================================
//  1015 스핑크스 (보스) · 파라오의 할퀴기  "Pharaoh Swipe"   QUAD 3.0 x 2.8  OFFSET (0.95, 0)
//  금빛 발톱 세 줄이 동심원 궤적으로 쓸고, 충돌 지점에 태양 원반과 광선 12개가 떠올랐다 흩어진다
// =====================================================================================
float4 FX_1015(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.8) + float2(0.95, 0.0);
    float2 c = float2(0.05, 0.0);
    float tail = EfxEaseIn(EfxPhase(t, 0.22, 0.6));
    float h0 = EfxEaseOut(EfxPhase(t, 0.0, 0.24));
    float h1 = EfxEaseOut(EfxPhase(t, 0.04, 0.28));
    float h2 = EfxEaseOut(EfxPhase(t, 0.08, 0.32));
    float a0 = EfxArc(w, c, 0.78, 1.15, -1.15, 0.065, h0, tail);
    float a1 = EfxArc(w, c, 0.96, 1.15, -1.15, 0.075, h1, tail);
    float a2 = EfxArc(w, c, 1.14, 1.15, -1.15, 0.065, h2, tail);
    float k0 = EfxArc(w, c, 0.78, 1.15, -1.15, 0.022, h0, tail);
    float k1 = EfxArc(w, c, 0.96, 1.15, -1.15, 0.026, h1, tail);
    float k2 = EfxArc(w, c, 1.14, 1.15, -1.15, 0.022, h2, tail);
    float2 o = float2(1.2, 0.0);
    float2 q = w - o;
    float s = EfxPhase(t, 0.28, 0.98);
    float grow = EfxEaseOutBack(saturate(s * 2.0));
    float fade = EfxPhase(s, 0.4, 0.85);
    float on = step(0.001, s) * step(s, 0.999);
    float disk = EfxFill(EfxSdCircle(q, 0.17 * grow)) * (1.0 - fade) * on;
    float halo = EfxStroke(EfxSdCircle(q, 0.3 * grow), 0.025) * (1.0 - fade) * on;
    float rays = EfxFill(max(EfxSdRays(q, 12.0, 0.045, 0.62 * grow, s * 0.8), 0.36 * grow - length(q))) * EfxAlive(EfxSectorId(q, 12.0, s * 0.8), fade, 9.0) * on;
    float dark = EfxStroke(EfxSdCircle(q, 0.235 * grow), 0.03) * (1.0 - fade) * on;
    return EfxCompose(max(max(a0, a1), max(a2, max(halo, rays))), max(max(k0, k1), max(k2, disk)), 0.0, dark, colA, colB);
}

// =====================================================================================
//  1016 레드 드래곤 (보스) · 지옥불 숨결  "Inferno Maw"   QUAD 3.2 x 2.4  OFFSET (1.1, 0)
//  입 앞에서 원뿔형 화염이 뻗어 나가며(극좌표 UV 왜곡으로 혀 모양 불꽃), 뿌리부터 꺼진다
// =====================================================================================
float4 FX_1016(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.2, 2.4) + float2(1.1, 0.0);
    float2 q = w - float2(0.2, 0.0);
    float r = length(q);
    float a = atan2(q.y, q.x);
    float front = 1.95 * EfxEaseOut(EfxPhase(t, 0.0, 0.32));
    float back = 1.95 * EfxEaseIn(EfxPhase(t, 0.45, 0.95));
    float wav = 0.07 * sin(r * 13.0 - t * 38.0) * saturate(r * 1.5);
    float spread = 0.1 + 0.36 * saturate(r / 1.6);
    float edge = front - 0.12 * abs(sin(a * 9.0 + t * 25.0));
    float cone = EfxFill((abs(a + wav) - spread) * max(r, 0.05)) * EfxFill(r - edge) * EfxFill(back - r) * step(0.0, q.x);
    float core = EfxFill((abs(a + wav * 0.6) - spread * 0.38) * max(r, 0.05)) * EfxFill(r - edge * 0.92) * EfxFill(back + 0.15 - r) * step(0.0, q.x);
    float rim = EfxFill((abs(a + wav) - spread - 0.06) * max(r, 0.05)) * EfxFill(r - edge - 0.06) * EfxFill(back - 0.06 - r) * step(0.0, q.x);
    float flash = EfxPulse(t, 0.06, 0.06) * EfxFill(EfxSdCircle(q, 0.2));
    float fadeOut = 1.0 - EfxPhase(t, 0.72, 0.95);
    return EfxCompose(cone * fadeOut, max(core * fadeOut, flash), rim * fadeOut, 0.0, colA, colB);
}

// ---------------------------------------------------------------- Shader Graph 진입점
#define ENEMYFX_ENTRY(ID) \
void EnemyFX_##ID##_float(float4 UV, float4 ColorA, float4 ColorB, float Intensity, float ManualProgress, out float3 Color, out float Alpha) \
{ \
    float t = ManualProgress >= 0.0 ? saturate(ManualProgress) : saturate(UV.z); \
    float4 r = FX_##ID(UV.xy, t, ColorA, ColorB); \
    Color = r.rgb * Intensity; \
    Alpha = saturate(r.a) * saturate((1.0 - t) * 12.0); \
} \
void EnemyFX_##ID##_half(half4 UV, half4 ColorA, half4 ColorB, half Intensity, half ManualProgress, out half3 Color, out half Alpha) \
{ \
    float t = ManualProgress >= 0.0 ? saturate(ManualProgress) : saturate(UV.z); \
    float4 r = FX_##ID(UV.xy, t, ColorA, ColorB); \
    Color = (half3)(r.rgb * Intensity); \
    Alpha = (half)(saturate(r.a) * saturate((1.0 - t) * 12.0)); \
}

ENEMYFX_ENTRY(1001)
ENEMYFX_ENTRY(1002)
ENEMYFX_ENTRY(1003)
ENEMYFX_ENTRY(1004)
ENEMYFX_ENTRY(1005)
ENEMYFX_ENTRY(1006)
ENEMYFX_ENTRY(1007)
ENEMYFX_ENTRY(1008)
ENEMYFX_ENTRY(1009)
ENEMYFX_ENTRY(1010)
ENEMYFX_ENTRY(1011)
ENEMYFX_ENTRY(1012)
ENEMYFX_ENTRY(1013)
ENEMYFX_ENTRY(1014)
ENEMYFX_ENTRY(1015)
ENEMYFX_ENTRY(1016)

#endif // KTH_ENEMYFX_LIBRARY_INCLUDED

// =====================================================================================
//  KTH Enemy Attack FX Library  (Shader Graph Custom Function 전용)
//  - 각 EnemyFX_XXXX.shadergraph 가 Custom Function(File) 노드로 EnemyFX_XXXX 를 호출한다.
//  - 좌표: 쿼드 UV → 월드 유닛 좌표(w). 적 위치가 (0,0), +x 가 공격 대상(타워) 방향.
//    QUAD 크기/오프셋은 프리팹 파티클 크기·자식 위치와 반드시 같아야 한다.
//  - 진행도 t: 파티클 AgePercent(TEXCOORD0.z). _ManualProgress >= 0 이면 그 값(머티리얼 미리보기).
//  - v2 (적 에셋 교체 대응): Franuka 몬스터 팩 기반 신규 적 16종에 맞춰 평타를 전부 새로 설계.
//    평타 문법은 유지 — 짧은 길이(0.36~0.7초), 곡선 위주 실루엣, 적의 무기/신체/재질을 형태로 표현.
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

// ---------------------------------------------------------------- v2 추가 헬퍼
// 부드러운 합집합 (끈적한 액체 덩어리)
float EfxSmin(float a, float b, float k)
{
    float h = saturate(0.5 + 0.5 * (b - a) / k);
    return lerp(b, a, h) - k * h * (1.0 - h);
}

// 타원 근사 SDF
float EfxSdEllipse(float2 p, float2 r)
{
    r = max(r, float2(0.001, 0.001));
    return (length(p / r) - 1.0) * min(r.x, r.y);
}

// 1D 값 노이즈 (0~1)
float EfxNoise(float x)
{
    float i = floor(x);
    float f = frac(x);
    float u = f * f * (3.0 - 2.0 * f);
    return lerp(EfxHash11(i), EfxHash11(i + 1.0), u);
}

// 2D 셀 해시 (0~1)
float EfxHash21(float2 c)
{
    return EfxHash11(c.x * 17.13 + c.y * 31.71);
}

// 사인 물결 리본: x0 → x1 구간, 진폭 amp, 주파수 freq, 위상 ph, 굵기 w (양끝이 가늘어짐)
float EfxWave(float2 p, float x0, float x1, float amp, float freq, float ph, float w)
{
    float y = amp * sin(p.x * freq + ph);
    float g = amp * freq * cos(p.x * freq + ph);
    float d = abs(p.y - y) / sqrt(1.0 + g * g);
    float u = saturate((p.x - x0) / max(x1 - x0, 0.001));
    float taper = sin(u * EFX_PI);
    float m = saturate((p.x - x0) / 0.02 + 0.5) * saturate((x1 - p.x) / 0.02 + 0.5) * step(0.01, x1 - x0);
    return EfxFill(d - w * (0.15 + 0.85 * taper)) * m;
}

// 앞으로 찌르는 잔상 줄기 (꼬리 → 머리, 머리가 뾰족) : 고블린 단검
float EfxJab(float2 p, float y, float t, float t0, float w)
{
    float k = EfxPhase(t, t0, t0 + 0.42);
    float head = EfxEaseOut(saturate(k * 2.4));
    float tail = EfxEaseIn(k);
    float xs = lerp(0.12, 0.84, tail);
    float xe = max(lerp(0.12, 0.84, head), xs + 0.002);
    float on = step(0.001, k) * step(k, 0.999) * step(0.02, xe - xs);
    return EfxFill(EfxSdSpike(p, float2(xs, y), float2(xe, y), w)) * on;
}

// 결정 다발: 중심 c 에서 n 갈래 결정이 자라고(grow) 조각 단위로 깨짐(shatter)
float EfxCrystal(float2 p, float2 c, float n, float wid, float len, float grow, float shatter, float seed)
{
    float2 q = p - c;
    float alive = EfxAlive(EfxSectorId(q, n, seed), shatter, seed) * (1.0 - shatter);
    return EfxFill(EfxSdRays(q, n, wid, 0.03 + len * grow, seed)) * alive * step(0.001, grow);
}

// 즉시 켜지고 빠르게 꺼지는 임팩트 섬광 (c 이전에는 0 → 미리 번지는 회색 원 방지)
float EfxHit(float t, float c, float w)
{
    float x = (t - c) / w;
    return step(c, t) * exp(-x * x);
}

// =====================================================================================
//  1001 슬라임 · 끈적 몸통박치기  "Goo Splat"   QUAD 1.8 x 1.5  OFFSET (0.55, 0)
//  늘어난 젤리 덩어리가 튀어나가 → 꽃잎 모양으로 철퍼덕 퍼지고 → 가운데부터 말라 사라짐 + 점액 방울
// =====================================================================================
float4 FX_1001(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.5) + float2(0.55, 0.0);
    float2 o = float2(0.68, 0.0);
    float fly = EfxPhase(t, 0.0, 0.22);
    float bx = lerp(0.1, 0.6, EfxEaseIn(fly));
    float sq = sin(fly * EFX_PI);
    float blobOn = step(0.001, t) * (1.0 - step(0.22, t));
    float2 br = float2(0.16 * (1.0 + 0.7 * sq), 0.16 * (1.0 - 0.3 * sq));
    float2 bp = w - float2(bx, 0.0);
    float tailBlob = EfxSdCircle(bp + float2(br.x * 1.1, 0.0), br.y * 0.55);
    float blobD = EfxSmin(EfxSdEllipse(bp, br), tailBlob, 0.06);
    float blob = EfxFill(blobD) * blobOn;
    float blobRim = EfxFill(blobD - 0.035) * blobOn;
    float blobHot = EfxFill(EfxSdEllipse(bp - float2(br.x * 0.3, br.y * 0.35), br * float2(0.3, 0.22))) * blobOn;
    float s = EfxPhase(t, 0.2, 1.0);
    float2 q = w - o;
    float a = atan2(q.y, q.x);
    float grow = EfxEaseOutBack(saturate(s * 3.2));
    float R = 0.29 * grow * (1.0 + 0.22 * sin(a * 5.0 + 1.3) + 0.12 * sin(a * 9.0 - 0.4)) * (1.0 - 0.3 * s);
    float hole = R * EfxEaseIn(EfxPhase(s, 0.3, 1.0)) * 1.05;
    float splatOn = step(0.001, s) * step(s, 0.999);
    float splat = EfxFill(length(q) - R) * (1.0 - EfxFill(length(q) - hole)) * splatOn;
    float splatRim = EfxFill(length(q) - R - 0.035) * (1.0 - EfxFill(length(q) - hole + 0.035)) * splatOn;
    float sheen = EfxFill(EfxSdEllipse(q - float2(-0.04, 0.07) * grow, float2(0.1, 0.04) * grow)) * splatOn * (1.0 - EfxPhase(s, 0.15, 0.4));
    float s2 = EfxPhase(t, 0.21, 0.9);
    float drops = 0.0;
    for (int i = 0; i < 7; i++)
    {
        drops = max(drops, EfxBit(w, o, i, 7.0, 2.7, 0.62, 0.065, s2, 1.0));
    }
    float flash = EfxHit(t, 0.21, 0.04) * EfxFill(EfxSdCircle(q, 0.22));
    float body = max(max(blob, splat), drops);
    float hot = max(max(blobHot, sheen), flash);
    return EfxCompose(body, hot, max(max(blobRim, splatRim), drops), 0.0, colA, colB);
}

// =====================================================================================
//  1002 고블린 · 녹슨 단검 난도질  "Rusty Shank"   QUAD 1.8 x 1.4  OFFSET (0.55, 0)
//  위·아래 번갈아 단검 두 번 쿡쿡 → 칼끝마다 작은 4각 섬광, 마지막에 짧은 X 긁힘
// =====================================================================================
float4 FX_1002(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.4) + float2(0.55, 0.0);
    float j1 = EfxJab(w, 0.12, t, 0.0, 0.065);
    float j2 = EfxJab(w, -0.11, t, 0.26, 0.065);
    float k1 = EfxJab(w, 0.12, t, 0.0, 0.024);
    float k2 = EfxJab(w, -0.11, t, 0.26, 0.024);
    float r1 = EfxJab(w, 0.12, t, 0.0, 0.09);
    float r2 = EfxJab(w, -0.11, t, 0.26, 0.09);
    float g1 = EfxPhase(t, 0.12, 0.42);
    float g2 = EfxPhase(t, 0.38, 0.68);
    float star1 = EfxFill(EfxSdRays(w - float2(0.82, 0.12), 4.0, 0.04, 0.04 + 0.17 * sin(g1 * EFX_PI), 0.0)) * step(0.001, g1) * step(g1, 0.999);
    float star2 = EfxFill(EfxSdRays(w - float2(0.82, -0.11), 4.0, 0.04, 0.04 + 0.17 * sin(g2 * EFX_PI), 0.785)) * step(0.001, g2) * step(g2, 0.999);
    float xs = EfxPhase(t, 0.45, 0.9);
    float xh = EfxEaseOut(saturate(xs * 2.5));
    float xt = EfxEaseIn(xs);
    float sc1 = EfxClaw(w, float2(0.56, 0.2), float2(0.86, -0.18), 0.04, xh, xt);
    float sc2 = EfxClaw(w, float2(0.56, -0.2), float2(0.86, 0.18), 0.04, EfxEaseOut(saturate(xs * 2.5 - 0.25)), xt);
    float body = max(max(j1, j2), max(sc1, sc2));
    float hot = max(max(k1, k2), max(star1, star2));
    return EfxCompose(max(body, max(star1, star2) * 0.6), hot, max(max(r1, r2), max(sc1, sc2)), 0.0, colA, colB);
}

// =====================================================================================
//  1003 메두사 · 독사 화살  "Viper Arrow"   QUAD 2.0 x 1.2  OFFSET (0.65, 0)
//  화살이 뱀처럼 꿈틀대는 독 궤적을 끌며 날아가 꽂히고 → 독 고리 + 석화 균열(어두운 면) + 독 방울
// =====================================================================================
float4 FX_1003(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.0, 1.2) + float2(0.65, 0.0);
    float2 o = float2(0.92, 0.0);
    float fl = EfxPhase(t, 0.0, 0.26);
    float hx = lerp(0.12, 0.92, EfxEaseOut(fl));
    float stuck = 1.0 - EfxPhase(t, 0.55, 0.75);
    float arrowOn = step(0.001, t) * stuck;
    float shaft = EfxFill(EfxSdSegment(w, float2(hx - 0.42, 0.0), float2(hx - 0.08, 0.0)) - 0.02) * arrowOn;
    float tip = EfxFill(EfxSdRhombus(w - float2(hx - 0.04, 0.0), float2(0.11, 0.055))) * arrowOn;
    float tipRim = EfxFill(EfxSdRhombus(w - float2(hx - 0.04, 0.0), float2(0.14, 0.075))) * arrowOn;
    float2 fq = float2(w.x - (hx - 0.42), abs(w.y));
    float fletch = EfxFill(EfxSdSpike(fq, float2(0.12, 0.0), float2(-0.03, 0.08), 0.04)) * arrowOn;
    float tail = lerp(0.1, 0.86, EfxEaseIn(EfxPhase(t, 0.12, 0.55)));
    float trailHead = hx - 0.4;
    float ph = -t * 40.0;
    float trail = EfxWave(w, tail, trailHead, 0.06, 20.0, ph, 0.045);
    float trailHot = EfxWave(w, tail, trailHead, 0.06, 20.0, ph, 0.016);
    float s = EfxPhase(t, 0.25, 0.95);
    float2 q = w - o;
    float ring = EfxRing(w, o, 0.06, 0.44, 0.05, s);
    float crackDraw = EfxEaseOut(EfxPhase(t, 0.26, 0.4));
    float crackFade = EfxPhase(t, 0.6, 0.95);
    float2 cq = EfxFoldSector(q, 6.0, 0.5);
    float cw = cq.y + 0.025 * sin(cq.x * 40.0);
    float crack = EfxFill(max(abs(cw) - 0.024 * saturate(1.0 - cq.x / 0.38), max(cq.x - 0.38 * crackDraw, 0.04 - cq.x))) * (1.0 - crackFade) * step(0.001, crackDraw);
    float stone = EfxFill(EfxSdCircle(q, 0.17 * EfxEaseOut(saturate(s * 3.0)))) * (1.0 - EfxPhase(s, 0.4, 0.9)) * step(0.001, s);
    float drops = 0.0;
    for (int i = 0; i < 5; i++)
    {
        drops = max(drops, EfxBit(w, o, i, 5.0, 2.2, 0.4, 0.05, s, 1.0));
    }
    float flash = EfxHit(t, 0.25, 0.04) * EfxFill(EfxSdCircle(q, 0.15));
    float body = max(max(max(shaft, tip), max(fletch, trail)), max(ring, drops));
    float hot = max(max(trailHot, tip * 0.55), flash);
    return EfxCompose(body, hot, max(tipRim, fletch), max(stone, crack), colA, colB);
}

// =====================================================================================
//  1013 오우거 (보스) · 대지 강타  "Earthshaker Club"   QUAD 3.0 x 2.8  OFFSET (0.95, 0)
//  굵은 몽둥이 궤적이 위에서 내려찍고 → 움푹 파인 구덩이(어두운 면) + 균열 7줄 + 흙먼지 뭉게구름 + 돌조각
// =====================================================================================
float4 FX_1013(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.8) + float2(0.95, 0.0);
    float2 o = float2(1.15, 0.0);
    float2 q = w - o;
    float head = EfxEaseIn(EfxPhase(t, 0.0, 0.24));
    float tail = EfxEaseIn(EfxPhase(t, 0.2, 0.5));
    float club = EfxTusk(w, float2(0.2, 0.0), 0.98, 0.05, 1.5, 0.2, 1.0 - tail, 1.0 - head);
    float clubHot = EfxTusk(w, float2(0.2, 0.0), 0.98, 0.05, 1.5, 0.075, 1.0 - tail, 1.0 - head);
    float clubRim = EfxTusk(w, float2(0.2, 0.0), 0.98, 0.05, 1.5, 0.26, 1.0 - tail, 1.0 - head);
    float hit = EfxPhase(t, 0.22, 1.0);
    float on = step(0.001, hit) * step(hit, 0.999);
    float crater = EfxFill(EfxSdEllipse(q, float2(0.34, 0.3) * EfxEaseOut(saturate(hit * 4.0)))) * (1.0 - EfxPhase(hit, 0.5, 1.0)) * on;
    float crackDraw = EfxEaseOut(EfxPhase(t, 0.23, 0.36));
    float crackFade = EfxPhase(t, 0.62, 0.92);
    float2 cq = EfxFoldSector(q, 7.0, 0.2);
    float cw = cq.y + 0.03 * sin(cq.x * 22.0 + 1.0);
    float crack = EfxFill(max(abs(cw) - 0.03 * saturate(1.0 - cq.x / 0.8), max(cq.x - 0.8 * crackDraw, 0.25 - cq.x))) * (1.0 - crackFade) * step(0.001, crackDraw);
    float ring = EfxRing(w, o, 0.2, 0.95, 0.09, EfxPhase(t, 0.22, 0.75));
    float ring2 = EfxRing(w, o, 0.12, 0.62, 0.05, EfxPhase(t, 0.3, 0.85));
    float dust = 0.0;
    float dustHot = 0.0;
    float ds = EfxPhase(t, 0.24, 0.9);
    for (int i = 0; i < 5; i++)
    {
        float da = i * (EFX_TAU / 5.0) + 0.6;
        float dh = EfxEaseOut(saturate(ds * 1.6));
        float dt = EfxEaseIn(ds);
        float2 dc = o + float2(cos(da), sin(da)) * 0.35;
        dust = max(dust, EfxArc(w, dc, 0.18 + 0.22 * EfxEaseOut(ds), da - 1.2, da + 1.2, 0.06, dh, dt) * step(0.001, ds));
    }
    float rs = EfxPhase(t, 0.24, 0.85);
    float rocks = 0.0;
    for (int k = 0; k < 6; k++)
    {
        float ra = k * 1.05 + 0.5;
        float2 rc = o + float2(cos(ra), sin(ra)) * (0.75 + 0.15 * EfxHash11(k * 3.7)) * EfxEaseOut(rs);
        float rr = 0.07 * (1.0 - rs * 0.6) * (0.8 + 0.4 * EfxHash11(k * 1.9));
        rocks = max(rocks, EfxFill(EfxSdRhombus(EfxRot(w - rc, rs * (5.0 + k)), float2(rr, rr * 0.75))));
    }
    rocks = rocks * step(0.001, rs) * step(rs, 0.999);
    float flash = EfxHit(t, 0.23, 0.05) * EfxFill(EfxSdCircle(q, 0.32));
    float body = max(max(club, ring), max(max(dust, ring2), rocks));
    return EfxCompose(body, max(max(clubHot, flash), dust * 0.4), max(clubRim, rocks), max(crater, crack), colA, colB);
}

// =====================================================================================
//  1004 서리 도롱뇽 · 서리 침 뱉기  "Frost Spit"   QUAD 1.8 x 1.4  OFFSET (0.55, 0)
//  얼음 침 덩어리가 서리 꼬리를 끌며 날아가 → 6갈래 눈꽃(곁가지)으로 피었다가 조각나 깨짐 + 서리 고리
// =====================================================================================
float4 FX_1004(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.4) + float2(0.55, 0.0);
    float2 o = float2(0.7, 0.0);
    float fl = EfxPhase(t, 0.0, 0.24);
    float gx = lerp(0.1, 0.7, EfxEaseOut(fl));
    float lob = 0.06 * sin(fl * EFX_PI);
    float2 gc = float2(gx, lob);
    float globOn = step(0.001, t) * (1.0 - step(0.24, t));
    float gr = 0.075 * (1.0 + 0.35 * sin(fl * EFX_PI));
    float glob = EfxFill(EfxSdCircle(w - gc, gr)) * globOn;
    float globHot = EfxFill(EfxSdCircle(w - gc - float2(0.015, 0.015), gr * 0.45)) * globOn;
    float globRim = EfxFill(EfxSdCircle(w - gc, gr + 0.03)) * globOn;
    float puffs = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float lag = (i + 1.0) * 0.07;
        float fx = EfxPhase(t, lag, 0.24 + lag);
        float2 pc = float2(lerp(0.1, 0.7, EfxEaseOut(fx)), 0.06 * sin(fx * EFX_PI));
        puffs = max(puffs, EfxFill(EfxSdCircle(w - pc, gr * (0.75 - 0.18 * i))) * step(0.001, fx) * step(fx, 0.999));
    }
    float s = EfxPhase(t, 0.22, 1.0);
    float2 q = w - o;
    float grow = EfxEaseOutBack(saturate(s * 2.6));
    float shatter = EfxPhase(s, 0.42, 1.0);
    float alive = EfxAlive(EfxSectorId(q, 6.0, 0.0), shatter, 4.0) * (1.0 - shatter) * step(0.001, s);
    float arms = EfxFill(EfxSdRays(q, 6.0, 0.055, 0.07 + 0.32 * grow, 0.0));
    float2 f = EfxFoldSector(q, 6.0, 0.0);
    float2 fb = float2(f.x, abs(f.y));
    float br1 = EfxFill(EfxSdSegment(fb, float2(0.16, 0.0) * grow, float2(0.25, 0.085) * grow) - 0.022);
    float br2 = EfxFill(EfxSdSegment(fb, float2(0.25, 0.0) * grow, float2(0.31, 0.055) * grow) - 0.017);
    float flake = max(arms, max(br1, br2)) * alive;
    float flakeHot = EfxFill(EfxSdRays(q, 6.0, 0.02, 0.05 + 0.25 * grow, 0.0)) * alive;
    float flakeRim = EfxFill(EfxSdRays(q, 6.0, 0.085, 0.1 + 0.32 * grow, 0.0)) * alive;
    float ring = EfxRing(w, o, 0.1, 0.52, 0.04, EfxPhase(t, 0.22, 0.8));
    float bits = 0.0;
    for (int k = 0; k < 6; k++)
    {
        bits = max(bits, EfxBit(w, o, k, 6.0, 3.0, 0.48, 0.03, EfxPhase(t, 0.3, 1.0), 1.0));
    }
    float flash = EfxHit(t, 0.22, 0.04) * EfxFill(EfxSdCircle(q, 0.17));
    float body = max(max(glob, puffs), max(max(flake, ring), bits));
    float hot = max(max(globHot, flakeHot), max(flash, bits * 0.6));
    return EfxCompose(body, hot, max(globRim, flakeRim), 0.0, colA, colB);
}

// =====================================================================================
//  1005 겨울 마녀 · 혹한의 숨결  "Chill Breath"   QUAD 1.8 x 1.6  OFFSET (0.5, 0)
//  부채꼴로 퍼지는 물결 바람 리본 3줄 + 흩날리는 눈송이 → 끝에서 서리 소용돌이가 말려 사라짐
// =====================================================================================
float4 FX_1005(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.6) + float2(0.5, 0.0);
    float2 o = float2(0.82, 0.0);
    float gust = 0.0;
    float gustHot = 0.0;
    float gustRim = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float yo = (i - 1.0) * 0.2;
        float t0 = abs(i - 1.0) * 0.07;
        float hd = lerp(0.08, 1.05, EfxEaseOut(EfxPhase(t, t0, t0 + 0.38)));
        float tl = lerp(0.08, 1.05, EfxEaseIn(EfxPhase(t, t0 + 0.14, t0 + 0.68)));
        float2 p = float2(w.x, w.y - yo * (0.35 + 0.75 * w.x));
        float ph = -t * 26.0 + i * 2.1;
        gust = max(gust, EfxWave(p, tl, hd, 0.05, 13.0, ph, 0.045));
        gustHot = max(gustHot, EfxWave(p, tl, hd, 0.05, 13.0, ph, 0.016));
        gustRim = max(gustRim, EfxWave(p, tl, hd, 0.05, 13.0, ph, 0.07));
    }
    float sw = EfxPhase(t, 0.3, 0.9);
    float swHead = EfxEaseOut(saturate(sw * 1.8));
    float swTail = EfxEaseIn(sw);
    float swirl = EfxArc(w, o, 0.17 - 0.07 * sw, -2.6, 2.6, 0.05, swHead, swTail);
    float swirlIn = EfxArc(w, o, 0.09 - 0.04 * sw, 2.6, -2.2, 0.035, swHead, swTail);
    float flakes = 0.0;
    for (int k = 0; k < 5; k++)
    {
        float fs = EfxPhase(t, 0.05 + k * 0.05, 0.75 + k * 0.05);
        float ang = (EfxHash11(k * 4.3) - 0.5) * 1.1;
        float2 fc = float2(0.15, 0.0) + float2(cos(ang), sin(ang)) * (0.95 * EfxEaseOut(fs));
        float2 fq = EfxRot(w - fc, fs * 6.0 + k);
        flakes = max(flakes, EfxFill(EfxSdRays(fq, 4.0, 0.022, 0.05 * (1.0 - fs * 0.5), 0.0)) * step(0.001, fs) * step(fs, 0.999));
    }
    float body = max(max(gust, swirl), max(swirlIn, flakes));
    float hot = max(max(gustHot, flakes * 0.7), max(swirl, swirlIn) * 0.35);
    return EfxCompose(body, hot, gustRim, 0.0, colA, colB);
}

// =====================================================================================
//  1006 얼음 골렘 · 빙결 돌출  "Glacier Spikes"   QUAD 2.2 x 1.6  OFFSET (0.75, 0)
//  바닥을 따라 금이 달려가며 얼음 결정 3다발이 차례로 솟고(EaseOutBack) → 마지막 다발에서 충격 링, 조각나 깨짐
// =====================================================================================
float4 FX_1006(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 1.6) + float2(0.75, 0.0);
    float run = EfxEaseOut(EfxPhase(t, 0.0, 0.3));
    float runFade = EfxPhase(t, 0.55, 0.85);
    float fy = 0.035 * sin(w.x * 17.0) + 0.02 * sin(w.x * 41.0);
    float fis = EfxFill(max(abs(w.y - fy) - 0.022, max(w.x - (0.12 + 0.95 * run), 0.12 - w.x))) * (1.0 - runFade) * step(0.001, run);
    float cry = 0.0;
    float cryHot = 0.0;
    float cryRim = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float cx = 0.38 + i * 0.29;
        float t0 = 0.05 + i * 0.08;
        float g = EfxEaseOutBack(EfxPhase(t, t0, t0 + 0.2));
        float sh = EfxPhase(t, t0 + 0.34, t0 + 0.62);
        float sc = 0.75 + 0.25 * i;
        float2 cc = float2(cx, 0.035 * sin(cx * 17.0) + 0.02 * sin(cx * 41.0));
        float seed = 0.4 + i * 0.9;
        cry = max(cry, EfxCrystal(w, cc, 5.0, 0.11 * sc, 0.32 * sc, g, sh, seed));
        cryHot = max(cryHot, EfxCrystal(w, cc, 5.0, 0.04 * sc, 0.24 * sc, g, sh, seed));
        cryRim = max(cryRim, EfxCrystal(w, cc, 5.0, 0.15 * sc, 0.36 * sc, g, sh, seed));
    }
    float2 o = float2(0.96, 0.0);
    float ring = EfxRing(w, o, 0.1, 0.5, 0.05, EfxPhase(t, 0.26, 0.8));
    float bits = 0.0;
    for (int k = 0; k < 6; k++)
    {
        bits = max(bits, EfxBit(w, o, k, 6.0, 3.1, 0.5, 0.035, EfxPhase(t, 0.45, 1.0), 1.0));
    }
    float flash = EfxHit(t, 0.25, 0.05) * EfxFill(EfxSdCircle(w - o, 0.2));
    float body = max(max(fis, cry), max(ring, bits));
    return EfxCompose(body, max(max(cryHot, flash), bits * 0.5), max(cryRim, fis), 0.0, colA, colB);
}

// =====================================================================================
//  1014 서리 거인 (보스) · 서리 도끼 내려찍기  "Rime Cleaver"   QUAD 3.0 x 2.8  OFFSET (0.95, 0)
//  넓은 도끼날 반월 궤적 → 착지점에서 앞으로 갈라지는 얼음 균열 + 양옆으로 번갈아 솟는 고드름 → 서리 노바 링
// =====================================================================================
float4 FX_1014(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.8) + float2(0.95, 0.0);
    float2 o = float2(1.0, 0.0);
    float head = EfxEaseIn(EfxPhase(t, 0.0, 0.22));
    float tail = EfxEaseIn(EfxPhase(t, 0.18, 0.48));
    float axe = EfxArc(w, float2(0.15, 0.0), 0.88, -0.1, 1.55, 0.17, 1.0 - tail, 1.0 - head);
    float axeHot = EfxArc(w, float2(0.15, 0.0), 0.88, -0.1, 1.55, 0.06, 1.0 - tail, 1.0 - head);
    float axeRim = EfxArc(w, float2(0.15, 0.0), 0.88, -0.1, 1.55, 0.23, 1.0 - tail, 1.0 - head);
    float edge = EfxArc(w, float2(0.15, 0.0), 1.02, -0.1, 1.55, 0.03, 1.0 - tail, 1.0 - head);
    float run = EfxEaseOut(EfxPhase(t, 0.22, 0.42));
    float runFade = EfxPhase(t, 0.62, 0.92);
    float x0 = 0.85;
    float x1 = x0 + 1.1 * run;
    float fy = 0.03 * sin(w.x * 15.0);
    float fis = EfxFill(max(abs(w.y - fy) - 0.03 * saturate((x1 - w.x) * 3.0), max(w.x - x1, x0 - w.x))) * (1.0 - runFade) * step(0.001, run);
    float cell = floor((w.x - x0) / 0.19);
    float lx = (frac((w.x - x0) / 0.19) - 0.5) * 0.19;
    float side = step(0.5, frac(cell * 0.5)) * 2.0 - 1.0;
    float cellX = x0 + (cell + 0.5) * 0.19;
    float rise = EfxEaseOutBack(saturate((x1 - cellX) / 0.18)) * step(0.0, cell) * step(cell, 5.0);
    float shatter = EfxPhase(t, 0.55, 0.95);
    float spikeLen = (0.26 + 0.1 * EfxHash11(cell + 3.0)) * rise * (1.0 - 0.3 * cell / 5.0);
    float2 sp = float2(lx, w.y - fy);
    float spike = EfxFill(EfxSdSpike(sp, float2(0.0, 0.0), float2(0.02 * side, side * max(spikeLen, 0.002)), 0.085)) * step(0.001, rise) * EfxAlive(cell, shatter, 2.0) * (1.0 - shatter);
    float spikeHot = EfxFill(EfxSdSpike(sp, float2(0.0, 0.0), float2(0.02 * side, side * max(spikeLen * 0.8, 0.002)), 0.03)) * step(0.001, rise) * EfxAlive(cell, shatter, 2.0) * (1.0 - shatter);
    float nova = EfxRing(w, o, 0.15, 0.95, 0.07, EfxPhase(t, 0.22, 0.8));
    float flash = EfxHit(t, 0.22, 0.05) * EfxFill(EfxSdCircle(w - o, 0.3));
    float body = max(max(axe, fis), max(spike, nova));
    float hot = max(max(axeHot, edge), max(spikeHot, flash));
    return EfxCompose(body, hot, max(axeRim, spike), 0.0, colA, colB);
}

// =====================================================================================
//  1007 박쥐 · 초음파 물기  "Screech Bite"   QUAD 1.7 x 1.4  OFFSET (0.5, 0)
//  입에서 초음파 호(弧) 3겹이 차례로 퍼져 나가고 → 위·아래 송곳니가 콕 박혀 두 개의 물린 자국 + 핏방울
// =====================================================================================
float4 FX_1007(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.7, 1.4) + float2(0.5, 0.0);
    float2 m = w - float2(0.05, 0.0);
    float rr = length(m);
    float aa = abs(atan2(m.y, m.x));
    float waves = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float ws = EfxPhase(t, i * 0.09, i * 0.09 + 0.45);
        float r = 0.14 + 0.62 * EfxEaseOut(ws);
        float spread = 0.55 + 0.25 * ws;
        float amask = saturate((spread - aa) / 0.08);
        waves = max(waves, EfxStroke(rr - r, 0.05 * (1.0 - 0.7 * ws)) * amask * step(0.001, ws) * step(ws, 0.999));
    }
    float2 o = float2(0.7, 0.0);
    float bite = EfxPhase(t, 0.18, 0.42);
    float close = EfxEaseIn(bite);
    float on = step(0.001, bite) * (1.0 - EfxPhase(t, 0.5, 0.65));
    float gap = 0.2 - 0.14 * close;
    float2 fq = float2(abs(w.x - o.x), abs(w.y - o.y));
    float fang = EfxFill(EfxSdSpike(fq, float2(0.06, gap + 0.12), float2(0.06, gap - 0.02), 0.05)) * on;
    float fangRim = EfxFill(EfxSdSpike(fq, float2(0.06, gap + 0.14), float2(0.06, gap - 0.04), 0.075)) * on;
    float ps = EfxPhase(t, 0.4, 1.0);
    float pOn = step(0.001, ps) * step(ps, 0.999);
    float holes = EfxFill(EfxSdCircle(fq - float2(0.06, 0.06), 0.035 * (1.0 - 0.5 * ps))) * pOn;
    float holeRim = EfxFill(EfxSdCircle(fq - float2(0.06, 0.06), 0.06 * (1.0 - 0.5 * ps))) * pOn;
    float drops = 0.0;
    for (int k = 0; k < 4; k++)
    {
        drops = max(drops, EfxBit(w, o, k, 4.0, 1.2, 0.3, 0.035, EfxPhase(t, 0.4, 0.95), 1.0));
    }
    float flash = EfxHit(t, 0.4, 0.04) * EfxFill(EfxSdCircle(w - o, 0.16));
    float body = max(max(waves, fang), drops);
    return EfxCompose(body, max(max(fang * 0.5, flash), waves * 0.35), max(fangRim, holeRim), holes, colA, colB);
}

// =====================================================================================
//  1008 블레미에 · 가슴 아가리  "Chest Maw"   QUAD 1.8 x 1.6  OFFSET (0.55, 0)
//  몸통에 달린 넓은 입: 톱니 이빨 두 줄이 어두운 아가리를 물고 닫힘 → 와작! 방사 집중선 + 부스러기
// =====================================================================================
float4 FX_1008(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.8, 1.6) + float2(0.55, 0.0);
    float2 o = float2(0.66, 0.0);
    float2 q = w - o;
    float close = EfxEaseIn(EfxPhase(t, 0.0, 0.26));
    float bounce = 0.03 * sin(EfxPhase(t, 0.26, 0.42) * EFX_PI);
    float g = 0.26 * (1.0 - close) + bounce;
    float on = step(0.001, t) * (1.0 - EfxPhase(t, 0.5, 0.72));
    float curve = 0.9 * q.x * q.x;
    float tri = abs(frac(q.x * 7.0 + 0.5) - 0.5) * 2.0;
    float yu = q.y + curve;
    float yd = -(q.y + curve);
    float inner = g + 0.075 * tri;
    float halfW = 0.36;
    float endCap = abs(q.x) - halfW;
    float upD = max(max(inner - yu, yu - (g + 0.17)), endCap);
    float dnD = max(max(inner - yd, yd - (g + 0.17)), endCap);
    float jaws = EfxFill(min(upD, dnD)) * on;
    float jawRim = EfxFill(min(upD, dnD) - 0.035) * on;
    float teethHot = EfxFill(max(max(inner - yu, yu - (g + 0.07)), endCap + 0.03)) * on;
    float teethHot2 = EfxFill(max(max(inner - yd, yd - (g + 0.07)), endCap + 0.03)) * on;
    float maw = EfxFill(EfxSdEllipse(float2(q.x, q.y + curve), float2(halfW * 0.95, g + 0.04))) * on * (1.0 - step(0.3, t));
    float s = EfxPhase(t, 0.26, 0.8);
    float sOn = step(0.001, s) * step(s, 0.999);
    float2 rq = EfxFoldSector(q, 8.0, 0.39);
    float r0 = 0.3 + 0.18 * EfxEaseOut(s);
    float speed = EfxFill(max(abs(rq.y) - 0.022 * (1.0 - s), max(rq.x - (r0 + 0.16 * (1.0 - s)), r0 - rq.x))) * sOn;
    float crumbs = 0.0;
    for (int i = 0; i < 6; i++)
    {
        crumbs = max(crumbs, EfxBit(w, o, i, 6.0, 3.1, 0.42, 0.04, EfxPhase(t, 0.27, 0.95), 1.0));
    }
    float flash = EfxHit(t, 0.26, 0.05) * EfxFill(EfxSdEllipse(q, float2(0.32, 0.12)));
    float body = max(max(jaws, speed), crumbs);
    float hot = max(max(teethHot, teethHot2) * 0.8, flash);
    return EfxCompose(body, hot, jawRim, maw, colA, colB);
}

// =====================================================================================
//  1009 뱀파이어 · 진홍 망토 베기 + 흡혈  "Crimson Drain"   QUAD 2.0 x 1.8  OFFSET (0.65, 0)
//  망토 그림자(어두운 면)를 끄는 굵은 핏빛 초승달 베기 → 베인 자리의 핏방울 6개가 곡선을 그리며 뱀파이어에게 빨려 돌아옴
// =====================================================================================
float4 FX_1009(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.0, 1.8) + float2(0.65, 0.0);
    float2 c = float2(0.1, 0.0);
    float head = EfxEaseOut(EfxPhase(t, 0.0, 0.26));
    float tail = EfxEaseIn(EfxPhase(t, 0.16, 0.5));
    float slash = EfxArc(w, c, 0.66, 1.3, -1.3, 0.11, head, tail);
    float slashHot = EfxArc(w, c, 0.66, 1.3, -1.3, 0.035, head, tail);
    float slashRim = EfxArc(w, c, 0.66, 1.3, -1.3, 0.145, head, tail);
    float shade = EfxArc(w, c - float2(0.07, 0.0), 0.56, 1.3, -1.3, 0.13, EfxEaseOut(EfxPhase(t, 0.03, 0.3)), EfxEaseIn(EfxPhase(t, 0.2, 0.56)));
    float2 o = float2(0.74, 0.0);
    float s = EfxPhase(t, 0.24, 1.0);
    float burst = EfxEaseOut(saturate(s * 3.5));
    float bk = EfxPhase(s, 0.22, 0.85);
    float back = bk * bk * (3.0 - 2.0 * bk);
    float drops = 0.0;
    float dropsHot = 0.0;
    for (int i = 0; i < 6; i++)
    {
        float ang = -1.25 + i * 0.5 + (EfxHash11(i * 3.3) - 0.5) * 0.3;
        float2 pOut = o + float2(cos(ang), sin(ang)) * (0.2 + 0.08 * EfxHash11(i * 1.7)) * burst;
        float2 home = float2(0.12, 0.0);
        float2 mid = lerp(pOut, home, back);
        float2 bend = float2(0.0, sin(back * EFX_PI) * (i - 2.5) * 0.06);
        float2 pc = mid + bend;
        float r = 0.065 * (1.0 - 0.5 * back);
        float2 dirv = pOut - home;
        float2 tq = EfxRot(w - pc, -atan2(-dirv.y, -dirv.x));
        float drop = EfxFill(EfxSdSpike(tq, float2(0.0, 0.0), float2(-r * (1.0 + 3.0 * back), 0.0), r));
        drops = max(drops, drop * step(0.001, s) * step(s, 0.999));
        dropsHot = max(dropsHot, EfxFill(EfxSdCircle(w - pc - float2(r * 0.25, r * 0.25), r * 0.35)) * step(0.001, s) * step(s, 0.999));
    }
    float flash = EfxHit(t, 0.24, 0.05) * EfxFill(EfxSdCircle(w - o, 0.18));
    return EfxCompose(max(slash, drops), max(max(slashHot, dropsHot), flash), slashRim, shade * 0.85, colA, colB);
}

// =====================================================================================
//  1015 만티코어 주교 (보스) · 성스러운 꼬리 가시  "Sanctified Spines"   QUAD 3.0 x 2.4  OFFSET (0.95, 0)
//  꼬리 가시 3발이 부채꼴로 연달아 날아가 꽂히고 → 꽂힌 곳마다 금빛 십자 섬광 + 중앙에 묵주 구슬 후광이 돌다 흩어짐
// =====================================================================================
float4 FX_1015(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.4) + float2(0.95, 0.0);
    float2 base = float2(0.2, 0.0);
    float spines = 0.0;
    float spinesHot = 0.0;
    float spinesRim = 0.0;
    float trails = 0.0;
    float flares = 0.0;
    for (int k = 0; k < 3; k++)
    {
        float ang = (k - 1.0) * 0.4;
        float2 dir = float2(cos(ang), sin(ang));
        float t0 = abs(k - 1.0) * 0.06;
        float fl = EfxPhase(t, t0, t0 + 0.26);
        float d = 0.3 + 0.95 * EfxEaseOut(fl);
        float2 tip = base + dir * d;
        float2 tl = base + dir * (d - 0.3);
        float on = step(0.001, fl) * (1.0 - EfxPhase(t, 0.62, 0.8));
        spines = max(spines, EfxFill(EfxSdSpike(w, tl, tip, 0.05)) * on);
        spinesHot = max(spinesHot, EfxFill(EfxSdSpike(w, tl + dir * 0.06, tip, 0.018)) * on);
        spinesRim = max(spinesRim, EfxFill(EfxSdSpike(w, tl - dir * 0.03, tip + dir * 0.03, 0.08)) * on);
        float tr = EfxFill(EfxSdSegment(w, base + dir * 0.3, tl) - 0.012 * (1.0 - fl)) * step(0.001, fl) * step(fl, 0.999);
        trails = max(trails, tr);
        float g = EfxPhase(t, t0 + 0.24, t0 + 0.6);
        float2 land = base + dir * 1.25;
        float gOn = step(0.001, g) * step(g, 0.999);
        float crs = EfxFill(EfxSdRays(w - land, 4.0, 0.045, 0.06 + 0.26 * sin(g * EFX_PI), 0.0)) * gOn;
        float ring = EfxRing(w, land, 0.04, 0.26, 0.03, g);
        flares = max(flares, max(crs, ring));
    }
    float2 o = float2(1.32, 0.0);
    float hs = EfxPhase(t, 0.3, 1.0);
    float hOn = step(0.001, hs) * step(hs, 0.999);
    float hr = 0.5 * EfxEaseOutBack(saturate(hs * 2.5));
    float hf = EfxPhase(hs, 0.45, 1.0);
    float halo = EfxStroke(EfxSdCircle(w - o, hr), 0.022 * (1.0 - hf)) * hOn;
    float2 bq = EfxFoldSector(w - o, 10.0, hs * 2.0);
    float beads = EfxFill(EfxSdCircle(bq - float2(hr, 0.0), 0.045 * (1.0 - hf))) * EfxAlive(EfxSectorId(w - o, 10.0, hs * 2.0), hf, 7.0) * hOn;
    float flash = EfxHit(t, 0.28, 0.035) * EfxFill(EfxSdCircle(w - o, 0.2));
    float body = max(max(spines, trails), max(flares, max(halo, beads)));
    float hot = max(max(spinesHot, flares * 0.6), max(beads * 0.5, flash));
    return EfxCompose(body, hot, spinesRim, 0.0, colA, colB);
}

// =====================================================================================
//  1010 임프 · 지옥 삼지창 찌르기  "Hellfork Jab"   QUAD 1.8 x 1.4  OFFSET (0.55, 0)
//  작은 삼지창이 튀어나가(EaseOutBack) 찌르고 → 세 갈래 끝마다 불꽃이 팡 터지고 불씨가 튐 → 창이 뒤로 빠짐
// =====================================================================================
float4 FX_1010(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = ((uv - 0.5) * float2(1.8, 1.4) + float2(0.55, 0.0)) / 1.25;
    float tipX = 0.22 + 0.55 * EfxEaseOutBack(EfxPhase(t, 0.0, 0.22)) - 0.25 * EfxEaseIn(EfxPhase(t, 0.45, 0.75));
    float on = step(0.001, t) * (1.0 - EfxPhase(t, 0.6, 0.78));
    float bx = tipX - 0.2;
    float2 fq = float2(w.x, abs(w.y));
    float mid = EfxSdSpike(w, float2(bx, 0.0), float2(tipX, 0.0), 0.04);
    float sideP = EfxSdSpike(fq, float2(bx, 0.1), float2(tipX - 0.05, 0.1), 0.035);
    float bar = EfxSdSegment(w, float2(bx, -0.11), float2(bx, 0.11)) - 0.026;
    float shaft = EfxSdSegment(w, float2(bx - 0.4, 0.0), float2(bx, 0.0)) - 0.02;
    float hook = EfxSdSegment(fq, float2(bx, 0.1), float2(bx + 0.02, 0.11)) - 0.03;
    float forkD = min(min(mid, sideP), min(min(bar, shaft), hook));
    float fork = EfxFill(forkD) * on;
    float forkRim = EfxFill(forkD - 0.035) * on;
    float forkHot = EfxFill(min(EfxSdSpike(w, float2(bx, 0.0), float2(tipX, 0.0), 0.014), EfxSdSpike(fq, float2(bx, 0.1), float2(tipX - 0.05, 0.1), 0.012))) * on;
    float ps = EfxPhase(t, 0.18, 0.6);
    float pOn = step(0.001, ps) * step(ps, 0.999);
    float pops = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float py = (i - 1.0) * 0.1;
        float2 pc = float2(0.79 - abs(i - 1.0) * 0.05 + 0.04, py);
        float fr = EfxSdRays(w - pc, 5.0, 0.05, 0.05 + 0.15 * sin(ps * EFX_PI), i * 1.3 + ps * 3.0);
        pops = max(pops, EfxFill(min(fr, EfxSdCircle(w - pc, 0.06 * sin(ps * EFX_PI)))) * pOn);
    }
    float2 o = float2(0.82, 0.0);
    float em = 0.0;
    for (int k = 0; k < 5; k++)
    {
        em = max(em, EfxBit(w, o, k, 5.0, 1.4, 0.45, 0.04, EfxPhase(t, 0.2, 0.95), 1.0));
    }
    float flash = EfxHit(t, 0.2, 0.05) * EfxFill(EfxSdCircle(w - o, 0.15));
    float body = max(max(fork, pops), em);
    float hot = max(max(forkHot, pops * 0.55), max(flash, em * 0.6));
    return EfxCompose(body, hot, forkRim, 0.0, colA, colB);
}

// =====================================================================================
//  1011 이프리트 · 화염 장타  "Cinder Palm"   QUAD 1.9 x 1.7  OFFSET (0.55, 0)
//  양옆에서 불꽃 소용돌이 두 줄기가 휘감아 모이고 → 일렁이는 화염구가 부풀며 터짐 → 안쪽부터 타 들어가며 연기 고리(어두운 면)
// =====================================================================================
float4 FX_1011(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.9, 1.7) + float2(0.55, 0.0);
    float2 o = float2(0.66, 0.0);
    float2 q = w - o;
    float sh = EfxEaseOut(EfxPhase(t, 0.0, 0.24));
    float st = EfxEaseIn(EfxPhase(t, 0.12, 0.42));
    float sw1 = EfxFlameArc(w, o + float2(-0.12, 0.0), 0.4, 2.7, 0.2, 0.07, sh, st, t);
    float sw2 = EfxFlameArc(w, o + float2(-0.12, 0.0), 0.4, -2.7, -0.2, 0.07, sh, st, t);
    float k1 = EfxArc(w, o + float2(-0.12, 0.0), 0.4, 2.7, 0.2, 0.022, sh, st);
    float k2 = EfxArc(w, o + float2(-0.12, 0.0), 0.4, -2.7, -0.2, 0.022, sh, st);
    float s = EfxPhase(t, 0.16, 1.0);
    float sOn = step(0.001, s) * step(s, 0.999);
    float a = atan2(q.y, q.x);
    float n = 0.5 + 0.25 * sin(a * 5.0 + t * 22.0) + 0.25 * sin(a * 9.0 - t * 31.0);
    float R = 0.3 * EfxEaseOutBack(saturate(s * 2.8)) * (1.0 - 0.3 * EfxEaseIn(s));
    float edgeR = R * (0.82 + 0.38 * n);
    float hole = edgeR * EfxEaseIn(EfxPhase(s, 0.3, 1.0));
    float ball = EfxFill(length(q) - edgeR) * (1.0 - EfxFill(length(q) - hole)) * sOn;
    float core = EfxFill(length(q) - R * (0.45 + 0.12 * n)) * (1.0 - EfxPhase(s, 0.2, 0.5)) * sOn;
    float ballRim = EfxFill(length(q) - edgeR - 0.04) * (1.0 - EfxFill(length(q) - hole + 0.03)) * sOn;
    float smoke = EfxRing(w, o, 0.18, 0.5, 0.06, EfxPhase(t, 0.45, 1.0));
    float em = 0.0;
    for (int i = 0; i < 6; i++)
    {
        em = max(em, EfxBit(w, o, i, 6.0, 3.1, 0.55, 0.035, EfxPhase(t, 0.3, 1.0), 1.0));
    }
    float flash = EfxHit(t, 0.18, 0.05) * EfxFill(EfxSdCircle(q, 0.2));
    float body = max(max(max(sw1, sw2), ball), em);
    float hot = max(max(max(k1, k2), core), max(flash, em * 0.6));
    return EfxCompose(body, hot, ballRim, smoke * 0.7, colA, colB);
}

// =====================================================================================
//  1012 레드 드래곤 · 작열 발톱  "Searing Rake"   QUAD 2.2 x 1.9  OFFSET (0.7, 0)
//  세 줄 발톱이 대각선으로 연달아 할퀴고 → 상처가 흰빛→주황→검은 굳은 용암으로 식으며 갈라짐 + 불꽃 혀 3개
// =====================================================================================
float4 FX_1012(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.2, 1.9) + float2(0.7, 0.0);
    float2 nrm = float2(0.17, 0.11);
    float fade = 1.0 - EfxPhase(t, 0.78, 0.98);
    float cool = EfxPhase(t, 0.3, 0.7);
    float h0 = EfxEaseOut(EfxPhase(t, 0.0, 0.18));
    float h1 = EfxEaseOut(EfxPhase(t, 0.05, 0.23));
    float h2 = EfxEaseOut(EfxPhase(t, 0.1, 0.28));
    float g0 = EfxFlameArc(w, float2(1.3, 1.0) - nrm, 1.25, -2.55, -1.75, 0.075, h0, 0.0, t);
    float g1 = EfxFlameArc(w, float2(1.3, 1.0), 1.25, -2.55, -1.75, 0.09, h1, 0.0, t);
    float g2 = EfxFlameArc(w, float2(1.3, 1.0) + nrm, 1.25, -2.55, -1.75, 0.075, h2, 0.0, t);
    float gash = max(max(g0, g1), g2) * fade;
    float c0 = EfxArc(w, float2(1.3, 1.0) - nrm, 1.25, -2.55, -1.75, 0.025, h0, 0.0);
    float c1 = EfxArc(w, float2(1.3, 1.0), 1.25, -2.55, -1.75, 0.03, h1, 0.0);
    float c2 = EfxArc(w, float2(1.3, 1.0) + nrm, 1.25, -2.55, -1.75, 0.025, h2, 0.0);
    float gashCore = max(max(c0, c1), c2) * fade;
    float r0 = EfxArc(w, float2(1.3, 1.0) - nrm, 1.25, -2.55, -1.75, 0.105, h0, 0.0);
    float r1 = EfxArc(w, float2(1.3, 1.0), 1.25, -2.55, -1.75, 0.12, h1, 0.0);
    float r2 = EfxArc(w, float2(1.3, 1.0) + nrm, 1.25, -2.55, -1.75, 0.105, h2, 0.0);
    float gashRim = max(max(r0, r1), r2) * fade;
    float crust = gash * cool;
    float vein = gashCore * step(0.55, frac(w.x * 7.0 + w.y * 5.0)) * cool;
    float2 o = float2(0.74, 0.0);
    float fs = EfxPhase(t, 0.2, 0.75);
    float fOn = step(0.001, fs) * step(fs, 0.999);
    float tongues = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float2 fc = o + float2(0.05 + 0.1 * i, -0.25 + 0.25 * i) + float2(0.25, 0.0) * EfxEaseOut(fs);
        float fh = 0.22 * sin(fs * EFX_PI);
        float2 fq2 = w - fc;
        float wob = 0.03 * sin(fq2.x * 30.0 - t * 40.0 + i);
        tongues = max(tongues, EfxFill(EfxSdSpike(float2(fq2.x, fq2.y + wob), float2(-0.05, 0.0), float2(fh, 0.0), 0.06)) * fOn);
    }
    float flash = EfxHit(t, 0.2, 0.05) * EfxFill(EfxSdCircle(w - o, 0.2));
    float body = max(gash * (1.0 - cool), tongues);
    float hot = max(max(gashCore * (1.0 - cool), vein), max(flash, tongues * 0.5));
    return EfxCompose(body, hot, gashRim, crust * 0.9, colA, colB);
}

// =====================================================================================
//  1016 고대 흑룡 (보스) · 부식 산성 숨결  "Corrosive Breath"   QUAD 3.2 x 2.4  OFFSET (1.1, 0)
//  일렁이는 원뿔형 산성 숨결 속에 거품이 끓어오르고 → 뿌리부터 꺼진 뒤 바닥에 산성 웅덩이(어두운 면)가 지글거리다 사라짐
// =====================================================================================
float4 FX_1016(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.2, 2.4) + float2(1.1, 0.0);
    float2 q = w - float2(0.2, 0.0);
    float r = length(q);
    float a = atan2(q.y, q.x);
    float front = 1.95 * EfxEaseOut(EfxPhase(t, 0.0, 0.28));
    float back = 1.95 * EfxEaseIn(EfxPhase(t, 0.36, 0.72));
    float wav = 0.06 * sin(r * 11.0 - t * 34.0) * saturate(r * 1.5);
    float spread = 0.12 + 0.34 * saturate(r / 1.6);
    float edge = front - 0.1 * abs(sin(a * 7.0 + t * 21.0));
    float fwd = step(0.0, q.x);
    float cone = EfxFill((abs(a + wav) - spread) * max(r, 0.05)) * EfxFill(r - edge) * EfxFill(back - r) * fwd;
    float core = EfxFill((abs(a + wav * 0.6) - spread * 0.22) * max(r, 0.05)) * EfxFill(r - edge * 0.9) * EfxFill(back + 0.15 - r) * fwd;
    float rim = EfxFill((abs(a + wav) - spread - 0.06) * max(r, 0.05)) * EfxFill(r - edge - 0.06) * EfxFill(back - 0.06 - r) * fwd;
    float2 cellP = q * 5.0;
    float2 cid = floor(cellP);
    float h = EfxHash21(cid);
    float2 cf = frac(cellP) - 0.5 - (float2(EfxHash11(h * 13.0), EfxHash11(h * 29.0)) - 0.5) * 0.4;
    float bl = frac(t * 2.2 + h);
    float bubR = (0.1 + 0.16 * h) * bl;
    float bubbles = EfxFill(length(cf) - bubR) * step(0.3, h) * cone * step(0.25, r);
    float fadeOut = 1.0 - EfxPhase(t, 0.62, 0.8);
    float ps = EfxPhase(t, 0.3, 1.0);
    float pOn = step(0.001, ps) * step(ps, 0.999);
    float pools = 0.0;
    float poolEdge = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float2 pc = float2(1.15 + 0.3 * i, (i - 1.0) * 0.26 + 0.04);
        float pr = (0.16 + 0.05 * i) * EfxEaseOut(saturate(ps * 3.0)) * (1.0 - EfxEaseIn(ps) * 0.6);
        float pa = atan2(w.y - pc.y, w.x - pc.x);
        float pd = EfxSdEllipse(w - pc, float2(pr * 1.3, pr)) - 0.02 * sin(pa * 5.0 + i);
        pools = max(pools, EfxFill(pd) * pOn);
        poolEdge = max(poolEdge, EfxStroke(pd, 0.012) * pOn);
    }
    float fizz = 0.0;
    for (int k = 0; k < 6; k++)
    {
        float fl = frac(t * 3.0 + k * 0.37);
        float2 fc = float2(1.15 + 0.3 * (k - 3.0 * floor(k / 3.0)), 0.0) + (float2(EfxHash11(k * 5.3), EfxHash11(k * 9.1)) - 0.5) * 0.3;
        fizz = max(fizz, EfxStroke(length(w - fc) - 0.05 * fl, 0.012 * (1.0 - fl)) * pOn * (1.0 - ps));
    }
    float body = max(cone * fadeOut * (1.0 - bubbles), max(max(pools * 0.6, poolEdge), fizz));
    float hot = core * fadeOut * (1.0 - bubbles);
    return EfxCompose(body, hot, rim * fadeOut, bubbles * fadeOut, colA, colB);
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

// =====================================================================================
//  KTH Skill FX Library  (Shader Graph Custom Function 전용)
//  - 각 SG_SkillFX_XXXX.shadergraph 가 Custom Function(File) 노드로 SkillFX_XXXX 를 호출한다.
//  - 좌표: 쿼드 UV → 월드 유닛 좌표(w). 시전 유닛(또는 대상) 위치가 (0,0).
//    QUAD 크기/오프셋은 SkillFxRebuilder.cs 의 Spec 표와 반드시 같아야 한다.
//  - 진행도 t: 파티클 AgePercent(TEXCOORD0.z). _ManualProgress >= 0 이면 그 값(머티리얼 미리보기).
//  - 출력: 스트레이트 컬러(HDR 가능) + 알파. 4단계 타임라인(시작/전개/정점/소멸)을 함수마다 명시.
//  - 공통 문법(평타와 구분):  직선·다각형 실루엣 / 2톤 외곽선(어두운 림 + 밝은 코어) /
//    시작 시 '그려지는' 라인 / 정점의 단일 화이트 플래시 프레임 / 세그먼트 단위 기하학적 소멸.
// =====================================================================================
#ifndef KTH_SKILLFX_LIBRARY_INCLUDED
#define KTH_SKILLFX_LIBRARY_INCLUDED

// 에디터에서 비동기 셰이더 컴파일 중 보이는 하늘색 임시 박스를 막기 위해 동기 컴파일 요청
#pragma editor_sync_compilation

static const float SFX_PI = 3.14159265;
static const float SFX_TAU = 6.2831853;
static const float SFX_AA = 0.022;

// ---------------------------------------------------------------- 기본 연산
float SfxFill(float d)
{
    return saturate(0.5 - d / SFX_AA);
}

float SfxStroke(float d, float w)
{
    return saturate(0.5 - (abs(d) - w) / SFX_AA);
}

// SDF 림 발광 (2D 빌보드용 Fresnel 대체: 외곽에서 바깥으로 지수 감쇠)
float SfxRim(float d, float k)
{
    return exp(-abs(d) * k);
}

float SfxPhase(float t, float a, float b)
{
    return saturate((t - a) / (b - a));
}

float SfxEaseOut(float x)
{
    float u = 1.0 - x;
    return 1.0 - u * u * u;
}

float SfxEaseIn(float x)
{
    return x * x * x;
}

float SfxEaseOutBack(float x)
{
    float u = x - 1.0;
    return 1.0 + 2.7 * u * u * u + 1.7 * u * u;
}

// 정점 플래시: 지정 시점에서 짧게 1 → 0
float SfxPulse(float t, float c, float w)
{
    float x = (t - c) / w;
    return exp(-x * x);
}

float SfxHash11(float n)
{
    return frac(sin(n * 127.1 + 11.7) * 43758.5453);
}

float2 SfxRot(float2 p, float a)
{
    float c = cos(a);
    float s = sin(a);
    return float2(c * p.x - s * p.y, s * p.x + c * p.y);
}

// Polar Coordinates: (반지름, 각도 0~1)
float2 SfxToPolar(float2 p)
{
    return float2(length(p), atan2(p.y, p.x) / SFX_TAU + 0.5);
}

// 각도 방향 그리기(draw-on): 0→1 진행에 따라 a01 < progress 인 부분만 보인다
float SfxSweep(float a01, float progress)
{
    return saturate((progress - a01) / 0.02 + 0.5) * step(0.001, progress);
}

// 세그먼트 단위 소멸: 세그먼트마다 랜덤 시점에 뚝 끊기며 사라짐 (노이즈 텍스처 없이 깔끔하게)
float SfxSegmentAlive(float id, float progress, float seed)
{
    return step(progress, SfxHash11(id + seed) * 0.85 + 0.1);
}

// 극좌표 각도 반복(대칭 도형)용: 가장 가까운 축과의 각도 차
float SfxSectorAngle(float2 p, float n, float rot)
{
    float a = atan2(p.y, p.x) + rot;
    float sector = SFX_TAU / n;
    return (frac(a / sector + 0.5) - 0.5) * sector;
}

// p 를 가장 가까운 n-방향 축 좌표계로 접는다 (x = 축 방향, y = 수직)
float2 SfxFoldSector(float2 p, float n, float rot)
{
    float r = length(p);
    float a = SfxSectorAngle(p, n, rot);
    return float2(r * cos(a), r * sin(a));
}

// ---------------------------------------------------------------- SDF 도형
float SfxSdCircle(float2 p, float r)
{
    return length(p) - r;
}

float SfxSdBox(float2 p, float2 b)
{
    float2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float SfxSdSegment(float2 p, float2 a, float2 b)
{
    float2 pa = p - a;
    float2 ba = b - a;
    float h = saturate(dot(pa, ba) / dot(ba, ba));
    return length(pa - ba * h);
}

// 평평한 면이 위/아래인 정육각형 (r = 내접 반지름)
float SfxSdHexagon(float2 p, float r)
{
    float2 q = abs(p);
    float k = min(dot(float2(-0.866025404, 0.5), q), 0.0);
    q = q - 2.0 * k * float2(-0.866025404, 0.5);
    q = q - float2(clamp(q.x, -0.577350269 * r, 0.577350269 * r), r);
    return length(q) * sign(q.y);
}

// 마름모 (b = 반폭, 반높이)
float SfxSdRhombus(float2 p, float2 b)
{
    float2 q = abs(p);
    float h = clamp((b.x * (b.x - 2.0 * q.x) - b.y * (b.y - 2.0 * q.y)) / dot(b, b), -1.0, 1.0);
    float d = length(q - 0.5 * b * float2(1.0 - h, 1.0 + h));
    return d * sign(q.x * b.y + q.y * b.x - b.x * b.y);
}

// 위를 향한 정삼각형 (r = 외접 반지름 근사)
float SfxSdTriangle(float2 p, float r)
{
    float k = 1.7320508;
    float2 q = float2(abs(p.x) - r, p.y + r / k);
    float2 alt = float2(q.x - k * q.y, -k * q.x - q.y) * 0.5;
    q = lerp(q, alt, step(0.0, q.x + k * q.y));
    q = float2(q.x - clamp(q.x, -2.0 * r, 0.0), q.y);
    return -length(q) * sign(q.y);
}

// 끝이 뾰족한 가시: a → b 방향, 시작 폭 w (끝으로 갈수록 0)
float SfxSdSpike(float2 p, float2 a, float2 b, float w)
{
    float2 pa = p - a;
    float2 ba = b - a;
    float h = saturate(dot(pa, ba) / dot(ba, ba));
    return length(pa - ba * h) - w * (1.0 - h);
}

// 쉐브론 ">" (끝점 tip, 팔 길이 len, 벌어짐 spread)
float SfxSdChevron(float2 p, float2 tip, float len, float spread)
{
    float2 a = tip + float2(-len, spread);
    float2 b = tip + float2(-len, -spread);
    return min(SfxSdSegment(p, a, tip), SfxSdSegment(p, b, tip));
}

// 방사형 뾰족 광선 (polar): n 개, 길이 len, 밑동 반폭 w
float SfxSdRays(float2 p, float n, float w, float len, float rot)
{
    float2 q = SfxFoldSector(p, n, rot);
    float taper = w * saturate(1.0 - q.x / len);
    return max(abs(q.y) - taper, max(q.x - len, -q.x));
}

// ---------------------------------------------------------------- 합성
// body = 에너지 몸통(ColorA), hot = 화이트 코어(ColorB), rim = 어두운 외곽 림, dark = 어두운 면(일식 등)
float4 SfxCompose(float body, float hot, float rim, float dark, float4 colA, float4 colB)
{
    float3 c = colA.rgb * 0.16;
    c = lerp(c, colA.rgb * 0.05, saturate(dark));
    c = lerp(c, colA.rgb, saturate(body));
    c = lerp(c, colB.rgb, saturate(hot));
    float a = saturate(max(max(body, hot), max(rim * 0.7, dark * 0.85)));
    return float4(c, a);
}

// =====================================================================================
//  2001 로웬 · 방패 밀치기  —  "Bulwark Ram"   QUAD 3.6 x 2.2  OFFSET (1.2, 0)  Local
//  시작: 육각 방패 외곽선이 각도 방향으로 그려짐 / 전개: 방패가 EaseOutBack으로 돌진(잔상 2겹)
//  정점: 전면에 수직 충격 판 + 가로 충격선 / 소멸: 6조각 세그먼트가 바깥으로 밀리며 끊겨 사라짐
// =====================================================================================
float4 FX_2001(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.6, 2.2) + float2(1.2, 0.0);
    float draw = SfxEaseOut(SfxPhase(t, 0.0, 0.2));
    float push = SfxEaseOutBack(SfxPhase(t, 0.18, 0.42));
    float hit = SfxPhase(t, 0.36, 0.7);
    float split = SfxEaseOut(SfxPhase(t, 0.55, 1.0));
    float flash = SfxPulse(t, 0.42, 0.05);

    float cx = lerp(0.3, 1.55, push);
    float2 hp = SfxRot(w - float2(cx, 0.0), 0.5235988);
    float2 pol = SfxToPolar(hp);
    float seg = floor(pol.y * 6.0);
    float segA = (seg + 0.5) / 6.0 * SFX_TAU - SFX_PI;
    float2 sp = hp - float2(cos(segA), sin(segA)) * split * 0.5;
    float alive = SfxSegmentAlive(seg, split, 3.0);

    float hexD = SfxSdHexagon(sp, 0.48);
    float outline = SfxStroke(hexD, 0.04) * lerp(SfxSweep(pol.y, draw), 1.0, step(0.2, t));
    float inner = SfxStroke(SfxSdHexagon(sp, 0.3), 0.015) * step(0.18, t);
    float plate = SfxFill(hexD) * 0.32 * step(0.18, t);
    float rim = SfxStroke(hexD - 0.09, 0.03) * step(0.18, t);

    float g1 = SfxStroke(SfxSdHexagon(SfxRot(w - float2(cx - 0.32, 0.0), 0.5235988), 0.46), 0.015);
    float g2 = SfxStroke(SfxSdHexagon(SfxRot(w - float2(cx - 0.62, 0.0), 0.5235988), 0.44), 0.012);
    float ghosts = (g1 * 0.6 + g2 * 0.35) * SfxPhase(t, 0.18, 0.24) * (1.0 - SfxPhase(t, 0.36, 0.5));

    float fx = cx + 0.62;
    float bar = SfxFill(SfxSdBox(w - float2(fx, 0.0), float2(0.04 * (1.0 - hit) + 0.008, 1.0 * SfxEaseOut(hit)))) * step(0.36, t) * (1.0 - hit);
    float dashY = (frac(w.y * 2.2 + 0.5) - 0.5) / 2.2;
    float dashLen = 0.15 + 0.55 * SfxEaseOut(hit);
    float dash = SfxFill(SfxSdBox(float2(w.x - fx - 0.2 - dashLen * 0.5, dashY), float2(dashLen * 0.5, 0.012))) * step(abs(w.y), 0.8) * step(0.36, t) * (1.0 - hit);

    float shield = (max(max(outline, inner), plate) + ghosts) * alive;
    float hot = max(outline * max(flash, 0.35) * alive, max(bar, dash));
    return SfxCompose(max(shield, dash * 0.6), hot, rim * alive, 0.0, colA, colB);
}

// =====================================================================================
//  2002 스칼렛 · 찌르기  —  "Piercing Lance"   QUAD 4.0 x 1.2  OFFSET (1.6, 0)  Local
//  시작: 두 가이드 라인이 대상 지점으로 수렴 / 전개: 가늘고 긴 마름모 창이 순간 전진
//  정점: 대상 지점 X자 관통 마크 + 플래시 / 소멸: 창이 뒤에서부터 걷히며 코어 라인이 점선으로 끊김
// =====================================================================================
float4 FX_2002(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(4.0, 1.2) + float2(1.6, 0.0);
    float guide = SfxEaseOut(SfxPhase(t, 0.0, 0.18));
    float thrust = SfxEaseOut(SfxPhase(t, 0.16, 0.3));
    float mark = SfxPhase(t, 0.28, 0.6);
    float retract = SfxEaseIn(SfxPhase(t, 0.42, 0.95));
    float flash = SfxPulse(t, 0.31, 0.05);
    float tx = 2.0;

    float2 ge = float2(lerp(0.1, tx, guide), 0.0);
    float guides = (SfxStroke(SfxSdSegment(w, float2(0.1, 0.32), ge + float2(0.0, 0.32 * (1.0 - guide))), 0.006)
                  + SfxStroke(SfxSdSegment(w, float2(0.1, -0.32), ge - float2(0.0, 0.32 * (1.0 - guide))), 0.006)) * (1.0 - SfxPhase(t, 0.16, 0.3));

    float len = lerp(0.2, 3.3, thrust);
    float back = lerp(0.05, len, retract);
    float lanceD = SfxSdRhombus(w - float2(0.05 + len * 0.5, 0.0), float2(len * 0.5, 0.15 * (1.0 - retract * 0.7)));
    float visible = step(back, w.x) * step(0.16, t);
    float lance = SfxFill(lanceD) * visible;
    float rim = SfxStroke(lanceD - 0.05, 0.022) * visible;
    float dashes = lerp(1.0, step(0.45, frac(w.x * 3.0 - t * 6.0)), SfxPhase(t, 0.5, 0.7));
    float core = SfxStroke(w.y, 0.012) * step(back, w.x) * step(w.x, 0.05 + len) * dashes * step(0.16, t);

    float2 m = w - float2(tx, 0.0);
    float xs = 0.42 * SfxEaseOut(mark);
    float2 mr = SfxRot(m, 0.785398 + 0.6 * (1.0 - SfxEaseOut(mark)));
    float xmark = max(SfxFill(SfxSdBox(mr, float2(xs, 0.026))), SfxFill(SfxSdBox(mr, float2(0.026, xs)))) * step(0.28, t) * (1.0 - mark);
    float dia = SfxStroke(SfxSdRhombus(m, float2(0.16, 0.16) * (0.6 + SfxEaseOut(mark))), 0.012) * step(0.28, t) * (1.0 - mark);

    float hot = max(max(core, xmark), lance * flash);
    return SfxCompose(max(max(lance * 0.85, guides), dia), hot, rim, 0.0, colA, colB);
}

// =====================================================================================
//  2003 파인 · 삼연사  —  "Tri-Fan Volley"   QUAD 3.0 x 2.0  OFFSET (1.1, 0)  Local
//  시작: 3개 노치가 있는 조준 링 + 삼각 레티클이 스냅 / 전개: 0.12초 간격 3발 쉐브론 발사선(부채꼴)
//  정점: 3발째에 링 최대 밝기 / 소멸: 링이 3개의 호로 갈라져 회전하며 끊김
// =====================================================================================
float SfxVolleyShot(float2 w, float t, float t0, float ang)
{
    float k = SfxPhase(t, t0, t0 + 0.32);
    float2 q = SfxRot(w - float2(0.3, 0.0), -ang);
    float head = 0.45 + 2.0 * SfxEaseOut(k);
    float chev = SfxStroke(SfxSdChevron(q, float2(head, 0.0), 0.2, 0.15), 0.03);
    float streak = SfxFill(SfxSdBox(q - float2(head - 0.6, 0.0), float2(0.45, 0.012 + 0.02 * (1.0 - k))));
    return max(chev, streak * 0.8) * step(t0, t) * (1.0 - k);
}

float4 FX_2003(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 2.0) + float2(1.1, 0.0);
    float snap = SfxEaseOut(SfxPhase(t, 0.0, 0.16));
    float brk = SfxEaseOut(SfxPhase(t, 0.6, 1.0));
    float2 c = w - float2(0.3, 0.0);
    float2 pol = SfxToPolar(c);

    float ringR = lerp(0.7, 0.36, snap);
    float notch = step(0.035, abs(SfxSectorAngle(c, 3.0, 0.0 + brk * 1.2)));
    float arcId = floor(frac(pol.y + brk * 0.19) * 3.0);
    float ring = SfxStroke(SfxSdCircle(c, ringR + brk * 0.25), 0.022) * notch * SfxSegmentAlive(arcId, brk, 5.0) * snap;
    float ticks = SfxStroke(SfxSdCircle(c, ringR + 0.1), 0.05) * step(abs(SfxSectorAngle(c, 12.0, 0.0)), 0.03) * snap * (1.0 - brk);
    float tri = SfxStroke(SfxSdTriangle(SfxRot(c, 1.5707963 + (1.0 - snap) * 2.0), 0.16), 0.016) * snap * (1.0 - SfxPhase(t, 0.5, 0.75));

    float s1 = SfxVolleyShot(w, t, 0.14, 0.14);
    float s2 = SfxVolleyShot(w, t, 0.32, 0.0);
    float s3 = SfxVolleyShot(w, t, 0.5, -0.14);
    float shots = max(max(s1, s2), s3);
    float flash = max(max(SfxPulse(t, 0.15, 0.03), SfxPulse(t, 0.33, 0.03)), SfxPulse(t, 0.51, 0.03));
    float muzzle = SfxFill(SfxSdRhombus(c, float2(0.14, 0.07) * (0.5 + flash))) * flash;

    float hot = max(shots, muzzle);
    return SfxCompose(max(max(ring, ticks), tri), hot, SfxStroke(SfxSdCircle(c, ringR - 0.07), 0.015) * snap * (1.0 - brk), 0.0, colA, colB);
}

// =====================================================================================
//  2004 브라스 · 이연사  —  "Twin Rail"   QUAD 3.0 x 1.6  OFFSET (1.1, 0)  Local
//  시작: 평행 레일 2줄이 앞으로 그려짐 + 마름모 약실 / 전개: 레일마다 0.12초 간격 섬광 펄스 질주
//  정점: 두 번째 펄스 / 소멸: 레일이 중심선으로 접히며 점선화
// =====================================================================================
float4 FX_2004(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.0, 1.6) + float2(1.1, 0.0);
    float draw = SfxEaseOut(SfxPhase(t, 0.0, 0.2));
    float fold = SfxEaseIn(SfxPhase(t, 0.55, 1.0));
    float railY = 0.2 * (1.0 - fold);
    float railEnd = lerp(0.3, 2.5, draw);
    float dashes = lerp(1.0, step(0.5, frac(w.x * 4.0 + t * 3.0)), SfxPhase(t, 0.55, 0.7));
    float inRail = step(0.25, w.x) * step(w.x, railEnd) * dashes;
    float rails = max(SfxStroke(w.y - railY, 0.02), SfxStroke(w.y + railY, 0.02)) * inRail;
    float railRim = max(SfxStroke(w.y - railY, 0.05), SfxStroke(w.y + railY, 0.05)) * inRail * (1.0 - fold);

    float p1 = SfxPhase(t, 0.16, 0.42);
    float p2 = SfxPhase(t, 0.38, 0.64);
    float h1 = 0.3 + 2.4 * SfxEaseOut(p1);
    float h2 = 0.3 + 2.4 * SfxEaseOut(p2);
    float pulse1 = SfxFill(SfxSdRhombus(w - float2(h1, railY), float2(0.38, 0.075))) * step(0.16, t) * (1.0 - p1);
    float pulse2 = SfxFill(SfxSdRhombus(w - float2(h2, -railY), float2(0.38, 0.075))) * step(0.38, t) * (1.0 - p2);

    float2 c = w - float2(0.12, 0.0);
    float flash = max(SfxPulse(t, 0.17, 0.035), SfxPulse(t, 0.39, 0.035));
    float chamberD = SfxSdRhombus(c, float2(0.2, 0.3) * (1.0 - fold * 0.8));
    float chamber = SfxStroke(chamberD, 0.018) * draw;
    float chamberFill = SfxFill(chamberD) * flash;

    float hot = max(max(pulse1, pulse2), max(chamberFill, rails * 0.5));
    return SfxCompose(max(rails, chamber), hot, max(railRim * 0.5, SfxStroke(chamberD - 0.06, 0.015) * draw * (1.0 - fold)), 0.0, colA, colB);
}

// =====================================================================================
//  2005 벨 · 재촉의 종  —  "Hastening Chime"   QUAD 2.4 x 2.4  OFFSET (0, 0.2)  View
//  시작: 12눈금 시계 링이 각도 방향으로 그려짐 / 전개: 시곗바늘이 한 바퀴 질주(극좌표 각도 그라디언트 잔상)
//  정점: 링이 대상(아군)에게 수축 → 마름모 플래시 / 소멸: 눈금 세그먼트 랜덤 소멸
// =====================================================================================
float4 FX_2005(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.4, 2.4) + float2(0.0, 0.2);
    float2 c = w - float2(0.0, 0.2);
    float draw = SfxEaseOut(SfxPhase(t, 0.0, 0.2));
    float sweep = SfxEaseOut(SfxPhase(t, 0.12, 0.45));
    float shrink = SfxEaseIn(SfxPhase(t, 0.45, 0.62));
    float fade = SfxPhase(t, 0.62, 1.0);
    float flash = SfxPulse(t, 0.62, 0.05);

    float R = lerp(0.85, 0.1, shrink);
    float2 pol = SfxToPolar(SfxRot(c, -1.5707963));
    float aCW = frac(1.5 - pol.y);
    float ring = SfxStroke(SfxSdCircle(c, R), 0.022) * SfxSweep(aCW, draw);
    float tickMask = step(abs(SfxSectorAngle(c, 12.0, 0.0)), 0.025);
    float tickId = floor(frac(pol.y + 0.5 / 12.0) * 12.0);
    float ticks = SfxStroke(SfxSdCircle(c, R * 0.84), 0.06 * (1.0 - shrink)) * tickMask * SfxSweep(aCW, draw) * SfxSegmentAlive(tickId, fade, 9.0);

    float handA = sweep * SFX_TAU;
    float2 hq = SfxRot(c, handA);
    float hand = SfxFill(SfxSdSpike(hq, float2(0.0, 0.0), float2(0.0, R * 0.78), 0.035)) * step(0.12, t) * (1.0 - shrink);
    float lagA = frac(aCW - sweep + 1.0);
    float wedge = (1.0 - smoothstep(0.0, 0.28, 1.0 - lagA)) * SfxFill(SfxSdCircle(c, R * 0.78)) * 0.35 * step(0.12, t) * (1.0 - SfxPhase(t, 0.4, 0.5));

    float dia = SfxFill(SfxSdRhombus(c, float2(0.14, 0.22) * (0.4 + 1.2 * flash))) * step(0.6, t) * (1.0 - fade);
    float up = SfxStroke(SfxSdChevron(SfxRot(c - float2(0.0, 0.35 + 0.4 * fade), -1.5707963), float2(0.0, 0.0), 0.14, 0.14), 0.02) * step(0.62, t) * (1.0 - fade);

    float hot = max(max(hand, dia), max(ring * flash, up));
    return SfxCompose(max(max(ring, ticks), wedge), hot, SfxStroke(SfxSdCircle(c, R + 0.06), 0.012) * draw * (1.0 - shrink), 0.0, colA, colB);
}

// =====================================================================================
//  2006 제이드 · 비취 결계  —  "Jade Seal"   QUAD 5.8 x 5.8  OFFSET (0, 0)  View
//  시작: 육각 꼭짓점 6개 노드 팝 → 변이 노드에서 노드로 그려짐 / 전개: 내부 헥사그램(두 삼각형) 회전 정착
//  정점: 결계 면 전체 펄스 + 외곽 두께 증가 / 소멸: 12시 방향부터 시계방향 각도 와이프로 결계가 걷힘, 노드가 마지막
// =====================================================================================
float4 FX_2006(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(5.8, 5.8);
    float nodes = SfxEaseOutBack(SfxPhase(t, 0.0, 0.14));
    float edges = SfxPhase(t, 0.08, 0.3);
    float star = SfxEaseOut(SfxPhase(t, 0.22, 0.48));
    float peak = SfxPulse(t, 0.5, 0.06);
    float dis = SfxPhase(t, 0.6, 1.0);
    float2 pol = SfxToPolar(w);
    float aCW = frac(1.75 - pol.y);
    float alive = step(SfxEaseIn(dis) * 1.02, aCW);

    float hexD = SfxSdHexagon(SfxRot(w, 0.5235988), 2.2);
    float edgeLocal = frac(pol.y * 6.0 + 0.5);
    float edgeDraw = step(0.499 - edges * 0.5, abs(edgeLocal - 0.5)) * step(0.08, t);
    float outline = SfxStroke(hexD, 0.03 + 0.03 * peak) * edgeDraw;
    float inner = SfxStroke(hexD + 0.22, 0.01) * step(0.3, t);

    float2 vq = SfxFoldSector(w, 6.0, -0.5235988);
    float node = SfxFill(SfxSdRhombus(vq - float2(2.54, 0.0), float2(0.16, 0.1) * nodes)) * (1.0 - SfxPhase(t, 0.85, 1.0));

    float rs = (1.0 - star) * 1.2;
    float t1 = SfxSdTriangle(SfxRot(w, rs), 1.5);
    float t2 = SfxSdTriangle(SfxRot(w, SFX_PI - rs), 1.5);
    float gram = max(SfxStroke(t1, 0.02), SfxStroke(t2, 0.02)) * star;
    float core = SfxStroke(SfxSdCircle(w, 0.42), 0.02) * star;

    float field = SfxFill(hexD) * (0.08 + 0.35 * peak) * step(0.3, t);
    float body = max(max(outline, inner), max(gram, core)) * alive;
    float hot = max(node, (outline + gram) * peak * alive);
    return SfxCompose(max(body, field * alive), hot, SfxStroke(hexD - 0.1, 0.03) * edgeDraw * alive, 0.0, colA, colB);
}

// =====================================================================================
//  2007 더스크 · 독니 찌르기  —  "Venom Fang"   QUAD 3.2 x 2.0  OFFSET (1.2, 0)  Local
//  시작: 위/아래 두 송곳니(가시)가 벌어진 채 생성 / 전개: 대상 지점으로 집게처럼 맞물림
//  정점: 맹독 육각 각인 + 플래시 / 소멸: 점선 육각 링 3겹이 순차 확산(중독 3초 지속감), 가시 침식
// =====================================================================================
float4 FX_2007(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.2, 2.0) + float2(1.2, 0.0);
    float grow = SfxEaseOut(SfxPhase(t, 0.0, 0.18));
    float bite = SfxEaseIn(SfxPhase(t, 0.16, 0.32));
    float mark = SfxEaseOutBack(SfxPhase(t, 0.3, 0.45));
    float fade = SfxPhase(t, 0.4, 0.75);
    float flash = SfxPulse(t, 0.33, 0.04);
    float tx = 1.8;
    float2 m = w - float2(tx, 0.0);

    float2 tipU = lerp(float2(0.9, 0.62), float2(tx - 0.04, 0.05), bite);
    float2 tipD = lerp(float2(0.9, -0.62), float2(tx - 0.04, -0.05), bite);
    float2 baseU = lerp(float2(0.15, 0.3), float2(0.55, 0.45), bite);
    float2 baseD = lerp(float2(0.15, -0.3), float2(0.55, -0.45), bite);
    float fangD = min(SfxSdSpike(w, baseU, tipU, 0.12 * grow), SfxSdSpike(w, baseD, tipD, 0.12 * grow));
    float erode = step(fade * 1.6, frac(w.x * 2.5) + 0.05);
    float fang = SfxFill(fangD) * erode * step(0.001, grow);
    float fangRim = SfxStroke(fangD - 0.04, 0.016) * erode * step(0.001, grow);

    float hexD = SfxSdHexagon(SfxRot(m, 0.5235988), 0.24 * mark);
    float stamp = (SfxStroke(hexD, 0.025) + SfxFill(SfxSdCircle(m, 0.07 * mark))) * step(0.3, t) * (1.0 - SfxPhase(t, 0.7, 1.0));

    float2 pol = SfxToPolar(m);
    float dash = step(0.45, frac(pol.y * 18.0 + t * 1.5));
    float r1 = SfxPhase(t, 0.36, 0.78);
    float r2 = SfxPhase(t, 0.5, 0.92);
    float r3 = SfxPhase(t, 0.64, 1.0);
    float rings = SfxStroke(SfxSdHexagon(SfxRot(m, 0.5235988), 0.25 + 0.6 * SfxEaseOut(r1)), 0.014) * (1.0 - r1) * step(0.36, t);
    rings = max(rings, SfxStroke(SfxSdHexagon(SfxRot(m, 0.5235988), 0.25 + 0.6 * SfxEaseOut(r2)), 0.014) * (1.0 - r2) * step(0.5, t));
    rings = max(rings, SfxStroke(SfxSdHexagon(SfxRot(m, 0.5235988), 0.25 + 0.6 * SfxEaseOut(r3)), 0.014) * (1.0 - r3) * step(0.64, t));
    rings = rings * dash;

    float hot = max(stamp * max(flash, 0.4), fang * flash);
    return SfxCompose(max(max(fang, stamp), rings), hot, fangRim, 0.0, colA, colB);
}

// =====================================================================================
//  2008 코발트 · 서리꽃 결정  —  "Frost Bloom"   QUAD 4.4 x 4.4  OFFSET (0, 0)  View  (대상 위치)
//  시작: 6방향 가이드 라인 + 중심 육각 / 전개: 마름모 꽃잎 6장이 방사 성장(+곁가지)
//  정점: 화이트 플래시 + 반경 2 확산 링(스플래시 범위) / 소멸: 꽃잎이 축을 따라 둘로 갈라지며 끝에서부터 걷힘
// =====================================================================================
float4 FX_2008(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(4.4, 4.4);
    float guide = SfxEaseOut(SfxPhase(t, 0.0, 0.16));
    float grow = SfxEaseOutBack(SfxPhase(t, 0.12, 0.42));
    float peak = SfxPulse(t, 0.44, 0.05);
    float ringK = SfxEaseOut(SfxPhase(t, 0.4, 0.75));
    float shatter = SfxEaseOut(SfxPhase(t, 0.55, 0.95));

    float2 q = SfxFoldSector(w, 6.0, 0.0);
    float L = 1.15 * grow;
    float splitY = sign(q.y) * shatter * 0.12;
    float2 pq = float2(q.x, q.y - splitY);
    float wipe = step(q.x, 0.3 + (L + 0.1) * (1.0 - shatter));
    float petalD = SfxSdRhombus(pq - float2(0.25 + L * 0.5, 0.0), float2(L * 0.5 + 0.001, 0.16 * grow));
    float2 bq = float2(pq.x - (0.25 + L * 0.62), abs(pq.y));
    float2 bq2 = SfxRot(bq, -1.0471976);
    float branchD = SfxSdRhombus(bq2 - float2(0.22 * grow, 0.0), float2(0.22 * grow + 0.001, 0.05 * grow));
    float flakeD = min(petalD, branchD);
    float flake = SfxFill(flakeD) * wipe * step(0.12, t);
    float flakeCore = SfxStroke(pq.y, 0.008) * step(0.25, pq.x) * step(pq.x, 0.25 + L) * wipe * step(0.12, t);
    float rim = SfxStroke(flakeD - 0.04, 0.016) * wipe * step(0.12, t);

    float guides = SfxStroke(q.y, 0.006) * step(q.x, 1.9 * guide) * (1.0 - SfxPhase(t, 0.2, 0.4));
    float hexD = SfxSdHexagon(w, 0.22);
    float hub = (SfxStroke(hexD, 0.02) + SfxFill(hexD) * 0.4) * guide * (1.0 - shatter);
    float ring = SfxStroke(SfxSdCircle(w, 0.4 + 1.6 * ringK), 0.03 * (1.0 - ringK) + 0.004) * step(0.4, t) * (1.0 - ringK);

    float hot = max(flakeCore, max(flake * peak, ring));
    return SfxCompose(max(max(flake * 0.9, guides), hub), hot, rim, 0.0, colA, colB);
}

// =====================================================================================
//  2009 엠버 · 진격의 깃발  —  "War Banner"   QUAD 8.0 x 8.0  OFFSET (0, 0)  View
//  시작: 중앙 깃발 마름모 + 상승 쉐브론 3단 / 전개: 24눈금 분절 링이 반경 4(버프 범위)까지 확장
//  정점: 링 최외곽 도달 플래시 / 소멸: 눈금 세그먼트 랜덤 소멸, 쉐브론은 위로 빠져나감
// =====================================================================================
float4 FX_2009(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(8.0, 8.0);
    float pop = SfxEaseOutBack(SfxPhase(t, 0.0, 0.16));
    float expand = SfxEaseOut(SfxPhase(t, 0.14, 0.55));
    float peak = SfxPulse(t, 0.55, 0.05);
    float dis = SfxPhase(t, 0.6, 1.0);

    float R = 0.35 + 3.45 * expand;
    float2 pol = SfxToPolar(w);
    float seg = floor(pol.y * 24.0);
    float gap = step(0.012, abs(frac(pol.y * 24.0) - 0.5) - 0.38);
    float alive = SfxSegmentAlive(seg, dis, 2.0);
    float lead = SfxFill(SfxSdCircle(w, R)) * (1.0 - SfxFill(SfxSdCircle(w, R - 0.1 - 0.16 * (1.0 - expand)))) * (1.0 - gap) * alive;
    float ticks = SfxStroke(SfxSdCircle(w, R - 0.25), 0.1) * step(abs(SfxSectorAngle(w, 24.0, 0.0)), 0.012) * alive;
    float trail = SfxFill(SfxSdCircle(w, R)) * (1.0 - SfxFill(SfxSdCircle(w, R - 0.9))) * 0.12 * (1.0 - expand) * step(0.14, t);

    float2 c = w;
    float rise = frac(t * 2.2);
    float chev = 0.0;
    chev = max(chev, SfxStroke(SfxSdChevron(SfxRot(c - float2(0.0, -0.3 + 1.6 * frac(t * 1.6)), -1.5707963), float2(0.0, 0.0), 0.36, 0.44), 0.06) * (1.0 - frac(t * 1.6)));
    chev = max(chev, SfxStroke(SfxSdChevron(SfxRot(c - float2(0.0, -0.3 + 1.6 * frac(t * 1.6 + 0.33)), -1.5707963), float2(0.0, 0.0), 0.36, 0.44), 0.06) * (1.0 - frac(t * 1.6 + 0.33)));
    chev = max(chev, SfxStroke(SfxSdChevron(SfxRot(c - float2(0.0, -0.3 + 1.6 * frac(t * 1.6 + 0.66)), -1.5707963), float2(0.0, 0.0), 0.36, 0.44), 0.06) * (1.0 - frac(t * 1.6 + 0.66)));
    chev = chev * pop * (1.0 - dis);
    float flagD = SfxSdRhombus(c - float2(0.0, -0.8), float2(0.3, 0.48) * pop);
    float flag = (SfxStroke(flagD, 0.035) + SfxFill(flagD) * 0.3) * (1.0 - dis);

    float hot = max(lead * max(peak, 0.45), chev);
    return SfxCompose(max(max(lead, ticks), max(flag, trail)), hot, SfxStroke(SfxSdCircle(w, R + 0.1), 0.02) * (1.0 - gap) * alive * step(0.14, t), 0.0, colA, colB);
}

// =====================================================================================
//  2010 브라이어 · 증폭 물약  —  "Amplify Flask"   QUAD 8.0 x 8.0  OFFSET (0, 0)  View
//  시작: 마름모 결정 플라스크 외곽선 / 전개: 내부 액체가 평평한 수면선과 함께 차오름
//  정점: 결정 파열 → 대각 4방향 파편 + 마름모 증폭 링 3겹(간격이 점점 커짐) / 소멸: 링 점선화 후 끊김
// =====================================================================================
float4 FX_2010(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(8.0, 8.0);
    float draw = SfxEaseOut(SfxPhase(t, 0.0, 0.15));
    float fill = SfxEaseOut(SfxPhase(t, 0.1, 0.4));
    float burst = SfxPhase(t, 0.42, 1.0);
    float peak = SfxPulse(t, 0.43, 0.05);

    float2 b = float2(0.55, 0.9) * (1.0 + 0.2 * peak);
    float flaskD = SfxSdRhombus(w, b);
    float alive = 1.0 - step(0.43, t);
    float level = lerp(-0.9, 0.45, fill);
    float liquid = SfxFill(flaskD + 0.05) * step(w.y, level) * alive;
    float meniscus = SfxStroke(w.y - level, 0.02) * SfxFill(flaskD + 0.05) * alive;
    float flask = SfxStroke(flaskD, 0.04) * draw * alive;

    float2 d = SfxRot(w, 0.785398);
    float2 dq = SfxFoldSector(d, 4.0, 0.0);
    float fly = SfxEaseOut(burst);
    float shard = SfxFill(SfxSdRhombus(dq - float2(0.6 + 2.8 * fly, 0.0), float2(0.4, 0.12) * (1.0 - burst))) * step(0.43, t);

    float rings = 0.0;
    float k1 = SfxEaseOut(SfxPhase(t, 0.42, 0.8));
    float fk1 = 1.0 - SfxPhase(t, 0.8 - 0.15, 0.8);
    float k2 = SfxEaseOut(SfxPhase(t, 0.48, 0.88));
    float fk2 = 1.0 - SfxPhase(t, 0.88 - 0.15, 0.88);
    float k3 = SfxEaseOut(SfxPhase(t, 0.54, 0.96));
    float fk3 = 1.0 - SfxPhase(t, 0.96 - 0.15, 0.96);
    float dash = lerp(1.0, step(0.5, frac((d.x + d.y) * 2.0)), SfxPhase(t, 0.7, 0.85));
    rings = max(rings, SfxStroke(SfxSdBox(d, float2(0.7 + 1.0 * k1, 0.7 + 1.0 * k1)), 0.07 * (1.0 - k1) + 0.02) * fk1 * step(0.42, t));
    rings = max(rings, SfxStroke(SfxSdBox(d, float2(0.7 + 1.8 * k2, 0.7 + 1.8 * k2)), 0.07 * (1.0 - k2) + 0.02) * fk2 * step(0.48, t));
    rings = max(rings, SfxStroke(SfxSdBox(d, float2(0.7 + 2.6 * k3, 0.7 + 2.6 * k3)), 0.07 * (1.0 - k3) + 0.02) * fk3 * step(0.54, t));
    rings = rings * dash;

    float hot = max(max(meniscus, shard), max(rings * 0.6, SfxFill(flaskD) * peak));
    return SfxCompose(max(max(flask, liquid * 0.75), rings), hot, SfxStroke(flaskD - 0.07, 0.02) * draw * alive, 0.0, colA, colB);
}

// =====================================================================================
//  2011 솔라 · 여명의 반격  —  "Dawn Break"   QUAD 10 x 10  OFFSET (0, 0)  View   (SSR)
//  시작: 지평선 라인이 좌우로 그어짐 / 전개: 태양 원반 + 분절 회전 링 + 16개 뾰족 광선 성장
//  정점: 굵은 충격 링이 반경 4.8까지 폭발 확장 + 화이트 프레임 / 소멸: 광선이 중심으로 회수, 링 세그먼트 소멸
// =====================================================================================
float4 FX_2011(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(10.0, 10.0);
    float horizon = SfxEaseOut(SfxPhase(t, 0.0, 0.18));
    float rise = SfxEaseOutBack(SfxPhase(t, 0.12, 0.34));
    float rays = SfxEaseOut(SfxPhase(t, 0.2, 0.42));
    float blast = SfxEaseOut(SfxPhase(t, 0.38, 0.75));
    float peak = SfxPulse(t, 0.4, 0.05);
    float back = SfxEaseIn(SfxPhase(t, 0.55, 1.0));
    float2 pol = SfxToPolar(w);

    float hz = SfxFill(SfxSdBox(w, float2(3.2 * horizon, 0.018 * (1.0 - back) + 0.004))) * (1.0 - SfxPhase(t, 0.7, 1.0));
    float sunD = SfxSdCircle(w, 0.55 * rise);
    float sun = (SfxFill(sunD) * 0.55 + SfxStroke(sunD, 0.03)) * step(0.12, t) * (1.0 - back);
    float segR = SfxStroke(SfxSdCircle(w, 0.82 * rise), 0.02) * step(0.5, frac(pol.y * 16.0 + t * 1.5)) * (1.0 - back);

    float rayLen = (0.9 + 1.6 * rays) * (1.0 - back * 0.85);
    float rayD = SfxSdRays(w, 16.0, 0.16 * (1.0 - back * 0.7), rayLen, t * 0.6);
    float ray = SfxFill(rayD) * step(0.2, t) * step(0.9, length(w) + 0.25);
    float rayRim = SfxStroke(rayD - 0.05, 0.02) * step(0.2, t) * step(0.9, length(w) + 0.25);

    float R = 0.6 + 4.2 * blast;
    float seg = floor(pol.y * 12.0);
    float alive = SfxSegmentAlive(seg, SfxPhase(t, 0.6, 0.95), 4.0);
    float ringD = SfxSdCircle(w, R);
    float ring = SfxFill(ringD) * (1.0 - SfxFill(ringD + 0.4 * (1.0 - blast) + 0.06)) * step(0.38, t) * alive * (1.0 - SfxPhase(t, 0.85, 1.0));
    float ring2 = SfxStroke(SfxSdCircle(w, R * 0.82), 0.012) * step(0.42, t) * (1.0 - blast);

    float hot = max(max(hz, ray * 0.55), max(ring, sun * peak + segR * 0.5));
    return SfxCompose(max(max(sun, segR), max(ray, ring2)), hot, max(rayRim, SfxStroke(ringD - 0.08, 0.025) * step(0.38, t) * alive * (1.0 - blast)), 0.0, colA, colB);
}

// =====================================================================================
//  2012 글라시온 · 혹한의 낙인  —  "Frost Brand"   QUAD 2.4 x 2.4  OFFSET (0, 0.15)  View  (적마다)
//  시작: 4개 코너 브래킷이 바깥에서 조여듦(락온) / 전개: 마름모 룬이 스케일 1.4→1 로 찍힘
//  정점: 룬 플래시 + 브래킷 소거 / 소멸: 대각 그리드 셀 단위로 결빙 파편이 랜덤 소멸 + 밖으로 이탈
// =====================================================================================
float4 FX_2012(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(2.4, 2.4) + float2(0.0, 0.15);
    float2 c = w - float2(0.0, 0.15);
    float lockK = SfxEaseOut(SfxPhase(t, 0.0, 0.24));
    float stamp = SfxEaseOut(SfxPhase(t, 0.22, 0.36));
    float peak = SfxPulse(t, 0.34, 0.05);
    float shatter = SfxPhase(t, 0.5, 1.0);

    float B = lerp(1.05, 0.62, lockK);
    float2 a = abs(c) - float2(B, B);
    float bracket = max(SfxFill(SfxSdBox(a + float2(0.12, 0.0), float2(0.12, 0.016))), SfxFill(SfxSdBox(a + float2(0.0, 0.12), float2(0.016, 0.12))));
    bracket = bracket * step(0.001, lockK) * (1.0 - SfxPhase(t, 0.32, 0.42));

    float2 d = SfxRot(c, 0.785398);
    float2 cell = floor(d * 3.2);
    float cid = cell.x * 7.0 + cell.y * 13.0;
    float cellAlive = SfxSegmentAlive(cid, shatter, 6.0);
    float2 drift = normalize(cell + 0.5) * shatter * 0.25;
    float2 sd = SfxRot(c - SfxRot(drift, -0.785398), 0.785398);
    float s = lerp(1.4, 1.0, stamp);
    float runeD = SfxSdBox(sd, float2(0.42, 0.42) * s);
    float rune = SfxStroke(runeD, 0.03) * step(0.22, t) * cellAlive;
    float xD = min(SfxSdBox(sd, float2(0.3, 0.014) * s), SfxSdBox(sd, float2(0.014, 0.3) * s));
    float xbar = SfxFill(xD) * step(0.22, t) * cellAlive;
    float coreD = SfxSdRhombus(c, float2(0.1, 0.1) * s);
    float core = SfxFill(coreD) * step(0.22, t) * (1.0 - shatter);
    float face = SfxFill(runeD) * (0.18 + 0.5 * peak) * step(0.22, t) * cellAlive;
    float crack = SfxStroke(frac(d.x * 3.2) - 0.5, 0.01) * SfxFill(runeD) * SfxPhase(t, 0.45, 0.55) * cellAlive;

    float hot = max(max(bracket, core), max(xbar * 0.7, rune * peak + crack));
    return SfxCompose(max(rune, face), hot, SfxStroke(runeD - 0.08, 0.02) * step(0.22, t) * cellAlive, 0.0, colA, colB);
}

// =====================================================================================
//  2013 이그니스 · 용염 가르기  —  "Dragon X-Cleave"   QUAD 3.6 x 3.0  OFFSET (1.6, 0)  Local  (SSR)
//  시작: 대상 지점에 X 가이드 틱 / 전개: 대각 베기 1 → 반대 대각 베기 2 (가늘고 긴 마름모 칼날, 길이 방향 와이프)
//  정점: 교차점 플래시 + 칼선을 따라 톱니형 기하학 화염 분출(UV 왜곡으로 위로 흐름) / 소멸: 화염이 위에서부터 계단식 침식
// =====================================================================================
float SfxCleaveCut(float2 m, float ang, float k)
{
    float2 q = SfxRot(m, -ang);
    float L = 1.35;
    float head = lerp(-L, L, SfxEaseOut(k));
    float d = SfxSdRhombus(q, float2(L, 0.09));
    return SfxFill(d) * step(q.x, head);
}

float SfxCleaveRim(float2 m, float ang, float k)
{
    float2 q = SfxRot(m, -ang);
    float head = lerp(-1.35, 1.35, SfxEaseOut(k));
    return SfxStroke(SfxSdRhombus(q, float2(1.35, 0.09)) - 0.05, 0.016) * step(q.x, head);
}

float SfxFlameLine(float2 m, float ang, float h, float t)
{
    float2 q = SfxRot(m, -ang);
    float along = q.x * 4.0 + sin(q.y * 7.0 - t * 20.0) * 0.15;
    float tooth = abs(frac(along) - 0.5) * 2.0;
    float height = h * (0.35 + 0.65 * tooth) * saturate(1.0 - abs(q.x) / 1.3);
    return SfxFill(abs(q.y) - height) * step(abs(q.x), 1.3);
}

float4 FX_2013(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.6, 3.0) + float2(1.6, 0.0);
    float2 m = w - float2(1.75, 0.0);
    float k1 = SfxPhase(t, 0.06, 0.2);
    float k2 = SfxPhase(t, 0.18, 0.32);
    float erupt = SfxEaseOut(SfxPhase(t, 0.32, 0.5));
    float burn = SfxPhase(t, 0.5, 1.0);
    float peak = SfxPulse(t, 0.34, 0.05);

    float guide = (SfxFill(SfxSdBox(SfxRot(m, 0.785398), float2(0.18, 0.01))) + SfxFill(SfxSdBox(SfxRot(m, -0.785398), float2(0.18, 0.01)))) * (1.0 - SfxPhase(t, 0.0, 0.2));
    float cutFade = 1.0 - SfxPhase(t, 0.4, 0.75);
    float cut1 = SfxCleaveCut(m, -0.785398, k1) * step(0.06, t) * cutFade;
    float cut2 = SfxCleaveCut(m, 0.785398, k2) * step(0.18, t) * cutFade;
    float cuts = max(cut1, cut2);
    float cutRim = max(SfxCleaveRim(m, -0.785398, k1) * step(0.06, t), SfxCleaveRim(m, 0.785398, k2) * step(0.18, t)) * cutFade;

    float h = 0.42 * erupt * (1.0 - 0.6 * SfxEaseIn(burn));
    float2 fm = m - float2(0.0, burn * 0.25);
    float flames = max(SfxFlameLine(fm, 0.785398, h, t), SfxFlameLine(fm, -0.785398, h, t)) * step(0.32, t);
    float erode = step(burn * 1.05, 1.0 - saturate((floor(w.y * 7.0) / 7.0 + 1.0) / 2.4));
    flames = flames * erode;
    float inner = max(SfxFlameLine(fm, 0.785398, h * 0.45, t), SfxFlameLine(fm, -0.785398, h * 0.45, t)) * step(0.32, t) * erode;
    float ember = SfxFill(SfxSdRhombus(m, float2(0.2, 0.2) * (0.5 + peak))) * peak;

    float hot = max(max(cuts, inner), ember);
    return SfxCompose(max(flames, guide), hot, cutRim, 0.0, colA, colB);
}

// =====================================================================================
//  2014 라이덴 · 연쇄 낙뢰  —  "Chain Thunderbolt"   QUAD 1.6 x 5.0  OFFSET (0, 2.1)  View  (튈 때마다)
//  시작: 발밑 조준 링 + 위에서 내려오는 가이드 라인 / 전개: 지그재그 번개가 위→아래로 내리꽂힘
//  정점: 바닥 타원 충격 링 + X자 스파크 + 계단식 깜빡임 / 소멸: 번개 마디 단위 랜덤 소멸
// =====================================================================================
float SfxBoltDist(float2 w, float seed)
{
    float segH = 0.42;
    float i = floor(w.y / segH);
    float x0 = (SfxHash11(i + seed) - 0.5) * 0.5 * step(0.5, i);
    float x1 = (SfxHash11(i + 1.0 + seed) - 0.5) * 0.5 * step(-0.5, i);
    return SfxSdSegment(w, float2(x0, i * segH), float2(x1, (i + 1.0) * segH));
}

float4 FX_2014(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(1.6, 5.0) + float2(0.0, 2.1);
    float aim = SfxEaseOut(SfxPhase(t, 0.0, 0.12));
    float strike = SfxEaseIn(SfxPhase(t, 0.08, 0.2));
    float imp = SfxEaseOut(SfxPhase(t, 0.2, 0.55));
    float dis = SfxPhase(t, 0.4, 0.95);
    float flick = lerp(1.0, step(0.35, frac(t * 14.0)), SfxPhase(t, 0.24, 0.3) * (1.0 - SfxPhase(t, 0.42, 0.45)));

    float top = 4.5;
    float front = lerp(top, 0.0, strike);
    float segId = floor(w.y / 0.42);
    float alive = SfxSegmentAlive(segId, dis, 8.0);
    float bd = SfxBoltDist(w, 3.0);
    float shown = step(front, w.y) * step(w.y, top) * step(0.08, t) * alive * flick;
    float bolt = SfxStroke(bd, 0.022) * shown;
    float boltBody = SfxStroke(bd, 0.065) * shown;
    float fork = SfxStroke(SfxBoltDist(SfxRot(w - float2(0.0, 2.6), 0.5) * float2(1.0, 1.0) + float2(0.0, 2.6), 9.0), 0.012) * shown * step(1.6, w.y) * step(w.y, 2.9);
    float guide = SfxStroke(w.x, 0.005) * step(0.0, w.y) * step(w.y, top) * aim * (1.0 - SfxPhase(t, 0.1, 0.2));

    float2 e = float2(w.x, w.y * 2.6);
    float ringD = SfxSdCircle(e, 0.25 + 0.75 * imp);
    float ring = SfxStroke(ringD, 0.05 * (1.0 - imp) + 0.01) * step(0.2, t) * (1.0 - imp);
    float aimRing = SfxStroke(SfxSdCircle(e, lerp(0.7, 0.3, aim)), 0.012) * aim * (1.0 - SfxPhase(t, 0.15, 0.22));
    float2 xq = SfxRot(float2(w.x, w.y * 1.6), 0.785398);
    float sparkLen = 0.15 + 0.4 * imp;
    float spark = max(SfxFill(SfxSdBox(xq, float2(sparkLen, 0.012))), SfxFill(SfxSdBox(xq, float2(0.012, sparkLen)))) * step(0.2, t) * (1.0 - imp) * (1.0 - SfxFill(SfxSdCircle(xq, 0.12 * imp + 0.05)));
    float flash = SfxFill(SfxSdCircle(e, 0.25)) * SfxPulse(t, 0.21, 0.035);

    float hot = max(max(bolt, fork), max(spark, flash));
    return SfxCompose(max(max(boltBody * 0.7, guide), max(ring, aimRing)), hot, SfxStroke(bd, 0.11) * shown * 0.6, 0.0, colA, colB);
}

// =====================================================================================
//  2015 루나 · 월식 집속탄  —  "Eclipse Focus"   QUAD 5.4 x 5.4  OFFSET (0, 0)  View  (대상 위치, SSR)
//  시작: 120° 3방향 집속선이 중심으로 수렴 / 전개: 밝은 원반 위로 어두운 원반이 미끄러져 개기일식
//  정점: 코로나 링 + 다이아몬드 링 섬광 + 반경 2.5 외곽 링 / 소멸: 코로나가 호 세그먼트 단위로 회전하며 끊김
// =====================================================================================
float4 FX_2015(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(5.4, 5.4);
    float focus = SfxEaseIn(SfxPhase(t, 0.0, 0.24));
    float slide = SfxEaseOut(SfxPhase(t, 0.18, 0.46));
    float peak = SfxPulse(t, 0.47, 0.05);
    float outer = SfxEaseOut(SfxPhase(t, 0.45, 0.8));
    float dis = SfxPhase(t, 0.58, 1.0);

    float2 fq = SfxFoldSector(w, 3.0, 1.5707963);
    float head = lerp(2.5, 0.5, focus);
    float lineM = SfxStroke(fq.y, 0.01) * step(head, fq.x) * step(fq.x, 2.5) * step(0.001, focus) * (1.0 - SfxPhase(t, 0.22, 0.3));
    float chev = SfxStroke(SfxSdChevron(float2(-fq.x, fq.y), float2(-head, 0.0), 0.16, 0.12), 0.018) * step(0.001, focus) * (1.0 - SfxPhase(t, 0.22, 0.3));

    float R = 0.5;
    float sunD = SfxSdCircle(w, R);
    float moonD = SfxSdCircle(w - float2(lerp(-1.1, 0.0, slide), lerp(0.25, 0.0, slide)), R * 0.98);
    float sunVis = step(0.18, t) * (1.0 - dis);
    float disk = SfxFill(sunD) * (1.0 - SfxFill(moonD)) * sunVis;
    float dark = SfxFill(moonD) * SfxFill(sunD + 0.25) * sunVis;

    float2 pol = SfxToPolar(w);
    float seg = floor(frac(pol.y + t * 0.3) * 10.0);
    float alive = SfxSegmentAlive(seg, dis, 12.0);
    float corona = SfxStroke(sunD - 0.06, 0.018) * slide * alive * step(0.18, t);
    float spikes = SfxFill(SfxSdRays(w, 24.0, 0.035, 0.62 + 0.3 * slide, t)) * (1.0 - SfxFill(sunD + 0.02)) * slide * slide * alive;
    float diamond = SfxFill(SfxSdRhombus(w - float2(0.4, 0.38), float2(0.06, 0.3) * peak)) + SfxFill(SfxSdRhombus(w - float2(0.4, 0.38), float2(0.3, 0.06) * peak));
    float ring = SfxStroke(SfxSdCircle(w, 0.6 + 1.9 * outer), 0.05 * (1.0 - outer) + 0.012) * step(0.45, t) * (1.0 - outer);

    float hot = max(max(lineM, chev), max(corona, max(diamond * step(0.4, t), ring)));
    return SfxCompose(max(disk, spikes), hot, SfxStroke(sunD - 0.13, 0.012) * slide * alive * step(0.18, t), dark, colA, colB);
}

// =====================================================================================
//  2016 아스트라 · 별의 계시  —  "Star Revelation"   QUAD 8.0 x 8.0  OFFSET (0, 0)  View  (SSR)
//  시작: 성좌 링(8개 별점)이 각도 순서대로 점등 + 팔각 현(弦) 연결 / 전개: 8각 별이 45° 회전하며 펼쳐짐
//  정점: 8방향 광선이 반경 3.8(버프 범위) + 외곽 링 / 소멸: 별이 한 점의 4각 반짝임으로 수렴하며 사라짐
// =====================================================================================
// n-각 별 SDF (Inigo Quilez sdStar). r = 바깥 반지름, m = 뾰족함(2=가장 뾰족, n=정다각형)
float SfxSdStar(float2 p, float n, float r, float m, float rot)
{
    float an = SFX_PI / n;
    float en = SFX_PI / m;
    float2 acs = float2(cos(an), sin(an));
    float2 ecs = float2(cos(en), sin(en));
    float2 q = SfxFoldSector(p, n, rot + an);
    q = float2(q.x, abs(q.y)) - r * acs;
    q = q + ecs * clamp(-dot(q, ecs), 0.0, r * acs.y / ecs.y);
    return length(q) * sign(q.x);
}

float4 FX_2016(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(8.0, 8.0);
    float light = SfxPhase(t, 0.0, 0.22);
    float unfold = SfxEaseOutBack(SfxPhase(t, 0.15, 0.45));
    float burst = SfxEaseOut(SfxPhase(t, 0.45, 0.72));
    float peak = SfxPulse(t, 0.47, 0.05);
    float shrink = SfxEaseIn(SfxPhase(t, 0.62, 0.92));
    float2 pol = SfxToPolar(SfxRot(w, -1.5707963));
    float aCW = frac(1.5 - pol.y);

    float2 nq = SfxFoldSector(w, 8.0, 0.0);
    float dotId = floor(frac(aCW + 1.0 / 16.0) * 8.0);
    float lit = step(dotId / 8.0, light * 1.05);
    float dotAlive = SfxSegmentAlive(dotId, SfxPhase(t, 0.6, 0.9), 7.0);
    float dots = SfxFill(SfxSdRhombus(nq - float2(1.35, 0.0), float2(0.12, 0.12))) * lit * dotAlive;
    float2 cq = SfxFoldSector(w, 8.0, 0.3926991);
    float chord = SfxStroke(cq.x - 1.35 * 0.9238795, 0.008) * step(abs(cq.y), 0.52) * SfxSweep(aCW, light) * dotAlive;

    float sc = unfold * (1.0 - shrink);
    float rot = (1.0 - unfold) * 0.785398 + t * 0.4;
    float starD = SfxSdStar(w, 8.0, 1.15 * sc + 0.001, 3.0, rot);
    float star = SfxStroke(starD, 0.025) * step(0.15, t) * step(0.01, sc);
    float starFill = SfxFill(starD) * (0.22 + 0.6 * peak) * step(0.15, t) * step(0.01, sc);
    float inner = SfxStroke(SfxSdStar(w, 4.0, 0.55 * sc + 0.001, 2.3, -rot), 0.015) * step(0.15, t) * step(0.01, sc);

    float rayLen = 1.2 + 2.6 * burst;
    float rays = SfxFill(SfxSdRays(w, 8.0, 0.05 * (1.0 - burst) + 0.006, rayLen, 0.0)) * step(0.45, t) * (1.0 - SfxPhase(t, 0.6, 0.85)) * step(1.1, length(w));
    float ring = SfxStroke(SfxSdCircle(w, 3.8), 0.025 + 0.03 * peak) * step(0.45, t) * burst * (1.0 - SfxPhase(t, 0.75, 1.0)) * step(0.5, frac(pol.y * 48.0));

    float tw = SfxPhase(t, 0.85, 1.0);
    float twinkle = SfxFill(SfxSdStar(w, 4.0, 0.7 * (1.0 - tw) + 0.001, 2.15, 0.0)) * step(0.85, t);

    float hot = max(max(star * max(peak, 0.5), inner), max(max(rays, twinkle), dots));
    return SfxCompose(max(max(starFill, star), max(chord, ring)), hot, SfxStroke(starD - 0.08, 0.02) * step(0.15, t) * step(0.01, sc), 0.0, colA, colB);
}

// =====================================================================================
//  2017 코퍼 · 깊은 찌르기  —  "Deep Drill"   QUAD 3.6 x 1.6  OFFSET (1.4, 0)  Local
//  시작: 대상 지점에 마름모 터널 레티클 / 전개: 꼬인 사선 줄무늬(UV 왜곡 스크롤)의 원뿔 드릴이 전진
//  정점: 터널 링들이 중심으로 순차 수축(깊이 관통) + 플래시 / 소멸: 줄무늬 단위로 드릴이 끊겨 사라짐
// =====================================================================================
float4 FX_2017(float2 uv, float t, float4 colA, float4 colB)
{
    float2 w = (uv - 0.5) * float2(3.6, 1.6) + float2(1.4, 0.0);
    float aim = SfxEaseOut(SfxPhase(t, 0.0, 0.16));
    float drive = SfxEaseOut(SfxPhase(t, 0.12, 0.32));
    float deep = SfxPhase(t, 0.3, 0.62);
    float dis = SfxPhase(t, 0.5, 0.95);
    float peak = SfxPulse(t, 0.33, 0.05);
    float tx = 2.15;
    float2 m = w - float2(tx, 0.0);

    float tip = lerp(0.3, 2.45, drive);
    float baseX = 0.15;
    float drillD = SfxSdSpike(w, float2(baseX, 0.0), float2(tip, 0.0), 0.22);
    float stripeU = w.x * 3.0 + w.y * 6.0 * (1.0 + 0.5 * (w.x - baseX)) - t * 18.0;
    float stripeId = floor(stripeU);
    float stripe = step(0.5, frac(stripeU));
    float alive = SfxSegmentAlive(stripeId, dis, 21.0);
    float drillVis = step(0.12, t) * alive;
    float drill = SfxFill(drillD) * lerp(0.45, 1.0, stripe) * drillVis;
    float drillEdge = SfxStroke(drillD, 0.014) * drillVis;
    float rim = SfxStroke(drillD - 0.05, 0.016) * drillVis;

    float tunnel = 0.0;
    float sh1 = lerp(0.55, 0.02, saturate(deep * 1.6));
    float sh2 = lerp(0.42, 0.02, saturate(deep * 1.6 - 0.25));
    float sh3 = lerp(0.29, 0.02, saturate(deep * 1.6 - 0.5));
    tunnel = max(tunnel, SfxStroke(SfxSdRhombus(m, float2(sh1, sh1)), 0.014));
    tunnel = max(tunnel, SfxStroke(SfxSdRhombus(m, float2(sh2, sh2)), 0.012));
    tunnel = max(tunnel, SfxStroke(SfxSdRhombus(m, float2(sh3, sh3)), 0.01));
    tunnel = tunnel * aim * (1.0 - SfxPhase(t, 0.6, 0.8));
    float core = SfxFill(SfxSdRhombus(m, float2(0.12, 0.12) * (0.4 + peak))) * peak;

    float hot = max(max(drillEdge, core), drill * stripe * peak);
    return SfxCompose(max(drill, tunnel), hot, rim, 0.0, colA, colB);
}

// =====================================================================================
//  Shader Graph Custom Function 진입점 (File 모드, 이름: SkillFX_XXXX)
// =====================================================================================
#define SKILLFX_ENTRY(ID) \
void SkillFX_##ID##_float(float4 UV, float4 ColorA, float4 ColorB, float Intensity, float ManualProgress, out float3 Color, out float Alpha) \
{ \
    float t = ManualProgress >= 0.0 ? saturate(ManualProgress) : saturate(UV.z); \
    float4 r = FX_##ID(UV.xy, t, ColorA, ColorB); \
    Color = r.rgb * Intensity; \
    Alpha = saturate(r.a) * saturate((1.0 - t) * 12.0); \
} \
void SkillFX_##ID##_half(half4 UV, half4 ColorA, half4 ColorB, half Intensity, half ManualProgress, out half3 Color, out half Alpha) \
{ \
    float t = ManualProgress >= 0.0 ? saturate(ManualProgress) : saturate(UV.z); \
    float4 r = FX_##ID(UV.xy, t, ColorA, ColorB); \
    Color = (half3)(r.rgb * Intensity); \
    Alpha = (half)(saturate(r.a) * saturate((1.0 - t) * 12.0)); \
}

SKILLFX_ENTRY(2001)
SKILLFX_ENTRY(2002)
SKILLFX_ENTRY(2003)
SKILLFX_ENTRY(2004)
SKILLFX_ENTRY(2005)
SKILLFX_ENTRY(2006)
SKILLFX_ENTRY(2007)
SKILLFX_ENTRY(2008)
SKILLFX_ENTRY(2009)
SKILLFX_ENTRY(2010)
SKILLFX_ENTRY(2011)
SKILLFX_ENTRY(2012)
SKILLFX_ENTRY(2013)
SKILLFX_ENTRY(2014)
SKILLFX_ENTRY(2015)
SKILLFX_ENTRY(2016)
SKILLFX_ENTRY(2017)

#endif // KTH_SKILLFX_LIBRARY_INCLUDED

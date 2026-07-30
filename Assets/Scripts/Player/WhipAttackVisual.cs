using System;
using System.Collections;
using UnityEngine;

namespace Adbagture.Player
{
    // 채찍 공격의 시각 연출 전용 컴포넌트. 실제 피해 판정(부채꼴 범위)은 PlayerAttack이 담당하고,
    // 여기서는 스프라이트/프리팹 없이 LineRenderer만으로 "휘두르는" 느낌의 연출만 그림.
    // 반대S(준비) -> S(파동 전달) -> 파동 전진(가속) -> 반대C(임팩트) 4단계 키프레임을 시간에
    // 따라 블렌딩해서 그리는 방식. Frame3는 새로운 굽음 방향이 아니라 Frame2(S)의 파동 봉우리가
    // 채찍 끝 쪽으로 더 흘러간 상태라, 방향이 여러 번 뒤바뀌지 않고 한 번에 스냅하는 채찍 느낌을 냄.
    // 반동(잔여 파동) 프레임 없이 임팩트 직후 곧바로 사라짐.
    // 또한 파동 봉우리 하나가 손잡이에서 채찍 끝까지 가속 구간 전체를 가로질러 계속 이동해,
    // 진짜 채찍처럼 "파동이 끝까지 도달하는 순간 임팩트가 터지는" 흐름을 표현함.
    [RequireComponent(typeof(LineRenderer))]
    public class WhipAttackVisual : MonoBehaviour
    {
        [Serializable]
        public class ShapeKeyframe
        {
            [Tooltip("세그먼트 위치(가로축 0=손잡이 ~ 1=채찍 끝)별 휘어짐 배율(세로축 -1~1) - 이 커브의 모양 자체가 반대S/S/반대C 등의 실루엣이 됨")]
            public AnimationCurve BendCurve;
            [Tooltip("이 프레임에서의 길이 배율(1보다 크면 임팩트 순간 확 늘어나는 스트레치 연출)")]
            public float LengthMultiplier = 1f;
            [Tooltip("이 프레임에서의 두께 배율(임팩트 순간 두껍게 하면 타격감이 강조됨)")]
            public float WidthMultiplier = 1f;

            public ShapeKeyframe() { }

            public ShapeKeyframe(AnimationCurve bendCurve, float lengthMultiplier = 1f, float widthMultiplier = 1f)
            {
                BendCurve = bendCurve;
                LengthMultiplier = lengthMultiplier;
                WidthMultiplier = widthMultiplier;
            }
        }

        [SerializeField, Tooltip("채찍 라인이 그려지는 기본 길이(월드 유닛) - Play()의 lengthMultiplier(예: 축구공 버프의 사거리 배율)가 곱해짐")]
        private float _length = 3f;
        [SerializeField] private int _segmentCount = 10;
        [SerializeField, Tooltip("ShapeKeyframe.BendCurve 값에 곱해지는 전체 각도 스케일(도) - 값을 키울수록 채찍이 더 크게 휘어짐")]
        private float _trailBend = 50f;
        [SerializeField, Tooltip("체크하면 모든 굽음(BendCurve + 파동)의 방향을 통째로 반대로 뒤집음 - 특정 공격 방향에서 C/반대C가 반대로 보이면 이 체크박스로 즉시 뒤집어서 확인 가능(코드 재수정/재빌드 불필요)")]
        private bool _invertCurlDirection = false;
        [SerializeField, Tooltip("채찍 스윙 전체(준비 자세~임팩트까지 모든 각도)를 오른쪽(시계 방향)으로 추가 회전시키는 각도(도) - 시각 연출 전용이라 PlayerAttack의 실제 피해 판정 방향(마우스 조준)에는 영향 없음")]
        private float _swingDirectionOffset = 15f;

        [Header("형태(Shape) 4단계 키프레임")]
        [SerializeField, Tooltip("1) 준비 - 반대 S자: 힘을 모으는 예비 동작")]
        private ShapeKeyframe _frame1ReverseS = new ShapeKeyframe(CreateCurve((0f, -1f), (0.5f, 0.6f), (1f, 0f)));
        [SerializeField, Tooltip("2) 파동 전달 - S자: 손잡이에서 채찍 끝으로 힘이 이동")]
        private ShapeKeyframe _frame2S = new ShapeKeyframe(CreateCurve((0f, 1f), (0.5f, -0.6f), (1f, 0f)));
        [SerializeField, Tooltip("3) 가속 - 파동 전진: 새로운 굽음 방향이 아니라, Frame2(S)에서 손잡이 쪽에 있던 봉우리가 채찍 끝 쪽으로 더 이동한 상태(같은 파동이 계속 흘러가는 중간 스냅샷)")]
        private ShapeKeyframe _frame3WaveAdvance = new ShapeKeyframe(CreateCurve((0f, 0.3f), (0.65f, 1f), (1f, 0f)));
        [SerializeField, Tooltip("4) 타격/임팩트 - 반대C(역C): S자와 반대 방향으로 확 꺾이며 순간 임팩트. 봉우리를 손잡이(반지름 0이라 안 보임)가 아닌 중간 지점(t≈0.35)에 둬서 방향이 눈에 띄게 함 (늘어나는 스트레치 + 두꺼워지는 연출 포함)")]
        private ShapeKeyframe _frame4ReverseC = new ShapeKeyframe(CreateCurve((0f, 0.4f), (0.35f, 1.3f), (1f, 0f)), lengthMultiplier: 1.15f, widthMultiplier: 1.4f);

        [Header("타이밍 & 스페이싱(Timing & Spacing)")]
        [SerializeField, Tooltip("Frame1(반대S) 자세를 유지하며 힘을 모으는 홀드 시간(초)")]
        private float _windUpHoldDuration = 0.05f;
        [SerializeField, Tooltip("Frame1 -> 2 -> 3 -> 4로 휘두르며 가속하는 시간(초)")]
        private float _forwardSwingDuration = 0.10f;
        [SerializeField, Range(0f, 1f), Tooltip("가속 구간(_forwardSwingDuration) 진행도 중 Frame2(S자)에 도달하는 시점")]
        private float _frame2ArrivalRatio = 0.35f;
        [SerializeField, Range(0f, 1f), Tooltip("가속 구간 진행도 중 Frame3(파동 전진)에 도달하는 시점 - 이 시점 이후로는 Frame3에서 Frame4(반대C, 임팩트)로 블렌딩됨")]
        private float _frame3ArrivalRatio = 0.7f;
        [SerializeField, Tooltip("가속 구간의 이징 커브 - 기본값은 초반엔 느리게 시작해 후반에 빠르게 몰아붙이는 형태")]
        private AnimationCurve _accelerationCurve = CreateCurve((0f, 0f), (0.4f, 0.1f), (1f, 1f));
        [SerializeField, Tooltip("Frame4(반대C, 임팩트) 모양을 강하게 유지하는 시간(초) - 1~2프레임 정도로 짧고 강하게. 이 시간이 끝나면 곧바로 페이드아웃 시작(반동 프레임 없음)")]
        private float _impactHoldDuration = 0.03f;

        [Header("파동 전달 - 튀어나온 파동이 가속 구간 내내 손잡이에서 채찍 끝으로 이동")]
        [SerializeField, Tooltip("파동 봉우리가 출발하는 세그먼트 위치(0=손잡이, 1=채찍 끝). 0보다 살짝 작게 잡으면 봉우리가 손잡이 바깥에서 스며들듯 자연스럽게 나타남")]
        private float _waveStartPos = -0.15f;
        [SerializeField, Tooltip("파동 봉우리가 도착하는 세그먼트 위치. 1보다 살짝 크게 잡으면 채찍 끝을 넘어가며 자연스럽게 빠져나감(임팩트 시점에 파동이 막 끝에 도달하는 타이밍)")]
        private float _waveEndPos = 1.15f;
        [SerializeField, Tooltip("파동 봉우리의 폭(세그먼트 좌표 기준) - 값이 작을수록 뾰족하고 날카로운 파동, 클수록 완만하고 넓은 파동")]
        private float _waveWidth = 0.28f;
        [SerializeField, Tooltip("파동 봉우리의 세기 배율(_trailBend에 곱해짐) - 기본 곡선 위에 얹어지는 추가 휘어짐")]
        private float _waveAmplitude = 1.1f;

        [Header("사라짐(Fade Out)")]
        [SerializeField, Tooltip("스윙이 끝난 뒤 라인이 즉시 지워지지 않고 서서히 사라지는 시간(초)")]
        private float _fadeOutDuration = 0.15f;
        [SerializeField, Tooltip("사라짐 진행도(0~1)에 따른 알파 배율 커브 - 기본은 1(완전 불투명)에서 0(투명)으로 감소")]
        private AnimationCurve _fadeOutCurve = CreateCurve((0f, 1f), (1f, 0f));

        private LineRenderer _lineRenderer;
        private Coroutine _swingCoroutine;
        private Gradient _baseGradient;
        private bool _isPaused;
        private float _lengthMultiplier = 1f;

        private static AnimationCurve CreateCurve(params (float time, float value)[] points)
        {
            var curve = new AnimationCurve();
            foreach ((float time, float value) in points)
            {
                curve.AddKey(time, value);
            }

            for (int i = 0; i < curve.length; i++)
            {
                curve.SmoothTangents(i, 0f);
            }

            return curve;
        }

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.positionCount = 0;
            _baseGradient = _lineRenderer.colorGradient;
        }

        // onImpact: Frame4(반대C, 타격 순간)에 진입하는 시점에 정확히 한 번 호출됨(PlayerAttack이
        // 실제 피해 판정을 클릭 즉시가 아니라 채찍이 다 휘둘러진 임팩트 타이밍에 맞추기 위해 사용).
        // lengthMultiplier: 축구공(AttackRangeBuffItemData) 버프 등으로 실제 사거리(PlayerAttack._attackRange)가
        // 늘어난 만큼 시각적 채찍 길이(_length)에도 곱해져, 판정 범위와 눈에 보이는 길이가 항상 일치하게 함.
        public void Play(Vector3 origin, Vector2 direction, float angle, float lengthMultiplier = 1f, Action onImpact = null)
        {
            if (_swingCoroutine != null)
            {
                StopCoroutine(_swingCoroutine);
            }

            _isPaused = false;
            _lengthMultiplier = lengthMultiplier;
            ApplyAlpha(1f);
            _swingCoroutine = StartCoroutine(SwingRoutine(origin, direction, angle, onImpact));
        }

        // 테스트/툴링용: 외부(에디터 스크립트, 임시 입력 등)에서 재생을 멈추거나 이어갈 때 사용
        public void Pause() => _isPaused = true;

        public void Resume() => _isPaused = false;

        public void Stop()
        {
            if (_swingCoroutine != null)
            {
                StopCoroutine(_swingCoroutine);
                _swingCoroutine = null;
            }

            _lineRenderer.positionCount = 0;
            _lineRenderer.widthMultiplier = 1f;
            ApplyAlpha(1f);
        }

        [ContextMenu("Test Swing (정면 방향으로 테스트 재생)")]
        private void TestSwing()
        {
            Play(transform.position, transform.right, 90f);
        }

        // 부채꼴의 한쪽 끝에서 반대쪽 끝까지 채찍 끝이 훑고 지나가는 것처럼 라인을 스윕시키면서,
        // 동시에 형태(Shape)도 반대S -> S -> 파동 전진 -> 반대C 순서로 블렌딩함(반동 프레임 없이 임팩트 직후 페이드아웃)
        private IEnumerator SwingRoutine(Vector3 origin, Vector2 direction, float angle, Action onImpact)
        {
            // _swingDirectionOffset만큼 시계 방향(오른쪽)으로 스윙 전체를 회전 - 시각 연출 전용 각도라
            // PlayerAttack이 실제 사용하는 마우스 조준 방향(direction)에는 영향 없음
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - _swingDirectionOffset;
            float halfAngle = angle * 0.5f;
            float startAngle = baseAngle - halfAngle;
            float endAngle = baseAngle + halfAngle;

            float windUpEnd = _windUpHoldDuration;
            float forwardEnd = windUpEnd + _forwardSwingDuration;
            float impactEnd = forwardEnd + _impactHoldDuration;

            _lineRenderer.positionCount = _segmentCount + 1;
            float elapsed = 0f;
            bool impactTriggered = false;

            while (elapsed < impactEnd)
            {
                if (_isPaused)
                {
                    yield return null;
                    continue;
                }

                elapsed += Time.deltaTime;

                float tipAngle;
                ShapeKeyframe fromFrame;
                ShapeKeyframe toFrame;
                float blend;
                float wavePos = float.NaN;

                if (elapsed <= windUpEnd)
                {
                    // Frame1(반대S) 유지 - 힘을 모으는 홀드 구간
                    tipAngle = startAngle;
                    fromFrame = toFrame = _frame1ReverseS;
                    blend = 0f;
                }
                else if (elapsed <= forwardEnd)
                {
                    // Frame1 -> 2 -> 3 -> 4로 가속하며 스윙 각도도 함께 진행. 파동 봉우리(wavePos)는
                    // 이 구간 전체(paced 0~1)에 걸쳐 손잡이->채찍 끝으로 계속 이동해, 파동이 끝에
                    // 도달하는 시점(paced=1)이 곧 Frame4(반대C) 임팩트 시작 시점과 맞물리게 함
                    float localT = Mathf.Clamp01((elapsed - windUpEnd) / _forwardSwingDuration);
                    float paced = _accelerationCurve.Evaluate(localT);
                    tipAngle = Mathf.Lerp(startAngle, endAngle, paced);
                    wavePos = Mathf.Lerp(_waveStartPos, _waveEndPos, paced);

                    if (paced <= _frame2ArrivalRatio)
                    {
                        fromFrame = _frame1ReverseS;
                        toFrame = _frame2S;
                        blend = Mathf.InverseLerp(0f, _frame2ArrivalRatio, paced);
                    }
                    else if (paced <= _frame3ArrivalRatio)
                    {
                        // 새로운 굽음 방향이 아니라, S의 파동 봉우리가 손잡이 쪽에서 채찍 끝 쪽으로 더 흘러간 상태
                        fromFrame = _frame2S;
                        toFrame = _frame3WaveAdvance;
                        blend = Mathf.InverseLerp(_frame2ArrivalRatio, _frame3ArrivalRatio, paced);
                    }
                    else
                    {
                        fromFrame = _frame3WaveAdvance;
                        toFrame = _frame4ReverseC;
                        blend = Mathf.InverseLerp(_frame3ArrivalRatio, 1f, paced);
                    }
                }
                else
                {
                    // Frame4(반대C) 유지 - 가장 강한 임팩트 순간, 짧고 강하게. 이후 곧바로 FadeOutRoutine
                    tipAngle = endAngle;
                    fromFrame = toFrame = _frame4ReverseC;
                    blend = 0f;

                    // 스윙(가속 구간)이 막 끝나고 임팩트 홀드로 넘어오는 첫 프레임에만 정확히 한 번 호출
                    if (!impactTriggered)
                    {
                        impactTriggered = true;
                        onImpact?.Invoke();
                    }
                }

                DrawWhip(origin, tipAngle, fromFrame, toFrame, blend, wavePos);
                yield return null;
            }

            // _impactHoldDuration이 0으로 설정된 경우 등, 루프 안에서 임팩트 프레임을 한 번도 못 그리고
            // 끝날 수 있어 안전망으로 한 번 더 확인(중복 호출은 impactTriggered로 방지됨).
            if (!impactTriggered)
            {
                onImpact?.Invoke();
            }

            yield return FadeOutRoutine();
        }

        // 스윙(Frame4 반대C 임팩트)이 끝난 뒤 라인을 즉시 지우지 않고, 마지막으로 그려진 모양/위치는 그대로 둔 채
        // 알파값만 _fadeOutDuration 동안 서서히 낮춰 사라지게 함
        private IEnumerator FadeOutRoutine()
        {
            float fadeElapsed = 0f;

            while (fadeElapsed < _fadeOutDuration)
            {
                if (_isPaused)
                {
                    yield return null;
                    continue;
                }

                fadeElapsed += Time.deltaTime;
                float alpha = _fadeOutCurve.Evaluate(Mathf.Clamp01(fadeElapsed / _fadeOutDuration));
                ApplyAlpha(alpha);
                yield return null;
            }

            _lineRenderer.positionCount = 0;
            _lineRenderer.widthMultiplier = 1f;
            ApplyAlpha(1f);
        }

        // LineRenderer의 원래 colorGradient(색상)는 유지한 채 알파 키값에만 배율을 곱해 페이드 연출
        private void ApplyAlpha(float alphaMultiplier)
        {
            GradientAlphaKey[] baseAlphaKeys = _baseGradient.alphaKeys;
            var alphaKeys = new GradientAlphaKey[baseAlphaKeys.Length];

            for (int i = 0; i < baseAlphaKeys.Length; i++)
            {
                alphaKeys[i] = new GradientAlphaKey(baseAlphaKeys[i].alpha * alphaMultiplier, baseAlphaKeys[i].time);
            }

            var gradient = new Gradient();
            gradient.SetKeys(_baseGradient.colorKeys, alphaKeys);
            _lineRenderer.colorGradient = gradient;
        }

        // 끝(tip)은 항상 현재 스윙 각도를 그대로 따라가고, 밑동에 가까울수록 두 키프레임을 블렌딩한
        // BendCurve 값만큼 처지게 그려 채찍이 휘어지며 딸려오는 것처럼 보이게 함.
        // wavePos가 NaN이 아니면(가속 구간 전체), 그 위치를 중심으로 한 가우시안 봉우리를 얹어
        // "파동이 튀어나와 손잡이->채찍 끝으로 흘러가는" 움직임을 추가로 표현함
        private void DrawWhip(Vector3 origin, float tipAngleDegrees, ShapeKeyframe from, ShapeKeyframe to, float blend, float wavePos = float.NaN)
        {
            float length = _length * _lengthMultiplier * Mathf.Lerp(from.LengthMultiplier, to.LengthMultiplier, blend);
            _lineRenderer.widthMultiplier = Mathf.Lerp(from.WidthMultiplier, to.WidthMultiplier, blend);

            for (int i = 0; i <= _segmentCount; i++)
            {
                float segmentT = (float)i / _segmentCount;
                float bendMultiplier = Mathf.Lerp(from.BendCurve.Evaluate(segmentT), to.BendCurve.Evaluate(segmentT), blend);

                if (!float.IsNaN(wavePos))
                {
                    float waveOffset = (segmentT - wavePos) / _waveWidth;
                    bendMultiplier += Mathf.Exp(-waveOffset * waveOffset) * _waveAmplitude;
                }

                float bend = bendMultiplier * _trailBend;

                if (_invertCurlDirection)
                {
                    bend = -bend;
                }

                float segmentAngle = (tipAngleDegrees - bend) * Mathf.Deg2Rad;
                Vector3 point = origin + new Vector3(Mathf.Cos(segmentAngle), Mathf.Sin(segmentAngle), 0f) * (segmentT * length);
                _lineRenderer.SetPosition(i, point);
            }
        }
    }
}

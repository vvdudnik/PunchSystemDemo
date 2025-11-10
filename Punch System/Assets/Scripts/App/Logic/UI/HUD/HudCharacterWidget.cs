using System.Diagnostics;
using System.Threading;
using App.Infrastructure.Extension;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace App.Logic.UI.HUD
{
public class HudCharacterWidget : MonoBehaviour
    {
        private const float AnimationTimeFadeShow = 0.1f;
        private const float AnimationTimeFadeHide = 0.5f;
        private const float ImageGlowAnimationTime = 1f;
        private const float SleepFadeTime = 2000f;
        private const float AlphaMaxValue = 0.75f;

        // [SerializeField] private CanvasGroup _canvas;
        [SerializeField] private Transform _root;
        [SerializeField] private Image _imageHealth;
        [SerializeField] private Image _imageGlowHealth;


        protected CharacterBehaviour _character;

        private float _healthRatio = 1f;
        private bool _isShowing;
        private readonly Stopwatch _timerFade = new Stopwatch();
        private CancellationTokenSource _ctsFade;
        private float _healthGlowTarget;


        public void Setup(CharacterBehaviour character)
        {
            Debug.LogError("progress bar setup");
            _character = character;
            Hide(true);
        }

        private void OnEnable()
        {
            if (_character != null)
            {
                var health = _character.Health.CurrentHealth;
                var maxHealth = _character.Health.MaxHealth;
                var currentHealthRatio = (float)health / maxHealth;
                _imageHealth.fillAmount = currentHealthRatio;
                _imageGlowHealth.fillAmount = currentHealthRatio;
            }
            else
            {
                _imageHealth.fillAmount = 1f;
                _imageGlowHealth.fillAmount = 1f;
            }

        }

        private void OnDisable()
        {
            ReCreate();
            SynchronizeHealthBars();
        }


        public void LateUpdate()
        {
            if (_character != null)
            {
                UpdateFade();
                UpdateHealth();
            }
        }

        private void UpdateHealth()
        {
            var health = _character.Health.CurrentHealth;
            var maxHealth = _character.Health.MaxHealth;
            var currentHealthRatio = (float)health / maxHealth;
            if (currentHealthRatio.IsApproximatelyEqual(_healthRatio))
            {
                return;
            }

            _imageHealth.fillAmount = currentHealthRatio;

            _imageGlowHealth.DOKill();
            _imageGlowHealth.DOFillAmount(currentHealthRatio, ImageGlowAnimationTime)
                .SetEase(Ease.OutQuad).WithCancellation(_ctsFade.Token);

            _healthRatio = currentHealthRatio;
        }


        private void UpdateFade()
        {
            var isHpNotFull = _character.Health.CurrentHealth < _character.Health.MaxHealth;
            var isHpNotEmpty = _character.Health.CurrentHealth > 0;
            var isFadeSleep = _timerFade.IsRunning && _timerFade.ElapsedMilliseconds < SleepFadeTime;
            var isHero = _character.IsHero;
            var shouldBeShown = ((isHpNotFull || isFadeSleep) && isHpNotEmpty || isHero);
            if (isHpNotFull)
            {
                _timerFade.Restart();
            }

            if (shouldBeShown != _isShowing)
            {
                if (shouldBeShown)
                {
                    Show();
                }
                else
                {
                    Hide(false);
                }
            }
        }

        private void Show()
        {
            ReCreate();
            _isShowing = true;
            Fade(AlphaMaxValue, AnimationTimeFadeShow, _ctsFade.Token).Forget();
        }

        private void Hide(bool instantly)
        {
            ReCreate();
            _isShowing = false;
            Fade(0.0f, instantly ? 0.0f : AnimationTimeFadeHide, _ctsFade.Token).Forget();
        }

        private async UniTask Fade(float v, float time, CancellationToken ct)
        {
            _root.DOScale(Vector3.one * v, time).SetEase(Ease.InOutSine).WithCancellation(ct);
            // _canvas.DOFade(v, time).SetEase(Ease.InOutSine).WithCancellation(ct);
        }

        private void ReCreate()
        {
            _ctsFade?.Cancel();
            _ctsFade?.Dispose();
            _ctsFade = new CancellationTokenSource();
        }

        private void SynchronizeHealthBars()
        {
            _imageGlowHealth.fillAmount = _imageHealth.fillAmount;
        }
    }
}
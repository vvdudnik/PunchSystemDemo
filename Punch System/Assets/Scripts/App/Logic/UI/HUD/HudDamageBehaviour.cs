using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace App.Logic.UI.HUD
{
public class HudDamageBehaviour : MonoBehaviour
    {
        private CancellationTokenSource _ctsDamage;
        private CharacterBehaviour _character;

        private const float ShowTime = 1f;
        private const float FadeTime = 0.1f;
        private const float MoveTime = 2f;
        private const float MaxFadeValue = 1f;

        [SerializeField] private GameObject _labelPrefab;

        [SerializeField] private Transform _container;
        private readonly List<LabelSlot> _labelSlots = new List<LabelSlot>();
        private readonly List<TextMeshProUGUI> _cachedLabel = new List<TextMeshProUGUI>();
        private Color _textColor;


        public void Setup(CharacterBehaviour character)
        {
            _character = character;
            RecreateCancellationToken();
            SetTextColor();
            _character.Health.OnDamage += OnDamageEvent;

        }

        private void SetTextColor()
        {
            if (_character.IsHero)
            {
                _textColor = HexToColor("#D72E16");
            }
            else
            {
                _textColor = HexToColor("#FFFFFF");
            }
        }

        private Color HexToColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }

            return Color.white;
        }

        private void OnEnable()
        {
            if (_character != null)
            {
                _character.Health.OnDamage += OnDamageEvent;
                RecreateCancellationToken();
            }
        }

        private void OnDisable()
        {
            if (_character != null)
            {
                _character.Health.OnDamage -= OnDamageEvent;
            }

            _ctsDamage?.Cancel();
        }

        public void ShowFirstDamage(CharacterBehaviour character, float damage)
        {
            OnDamageEvent(character, damage);
        }

        private void OnDamageEvent(CharacterBehaviour character, float damage)
        {
            if (!_container.gameObject.activeSelf)
            {
                _container.gameObject.SetActive(true);
            }
            ProcessDamageEventAsync(damage).SuppressCancellationThrow().Forget();
        }

        private async UniTask ProcessDamageEventAsync(float damage)
        {
            var slot = GetLabelSlot(damage);
            await AnimateSlotAsync(slot);
            ReleaseSlot(slot);
        }

        private void ReleaseSlot(LabelSlot slot)
        {
            slot.IsBusy = false;
            _cachedLabel.Add(slot.Label);
            slot.Label = null;
        }

        private LabelSlot GetLabelSlot(float damage)
        {
            var intDamage = Math.Max(1, (int)damage);
            
            var slot = new LabelSlot();
            var isSlotFound = false;
            for (int i = 0; i < _labelSlots.Count; i++)
            {
                if (_labelSlots[i].IsBusy)
                {
                    continue;
                }

                slot = _labelSlots[i];
                isSlotFound = true;
                break;
            }

            if (!isSlotFound)
            {
                slot = new LabelSlot()
                {
                    IsBusy = true,
                    Label = GetLabel(intDamage),
                    FinalPositionShift = new Vector2(Random.Range(-1, 2)*3f, Random.Range(1, 3))*3f
                };
                _labelSlots.Add(slot);
            }
            else
            {
                slot.IsBusy = true;
                slot.Label = GetLabel(intDamage);
            }

            return slot;
        }

        private async UniTask AnimateSlotAsync(LabelSlot slot)
        {
            var label = slot.Label;
            Color startColor = label.color;
            startColor.a = 0;
            label.color = startColor;

            RectTransform rectTransform = label.rectTransform;
            rectTransform.localPosition = Vector2.zero; //start animation point

            Vector2 targetPosition = rectTransform.anchoredPosition + slot.FinalPositionShift;

            var moveTween = rectTransform.DOAnchorPos(targetPosition, MoveTime).SetEase(Ease.OutQuad)
                .WithCancellation(_ctsDamage.Token).SuppressCancellationThrow();
            var showFadeTween = label.DOFade(MaxFadeValue, FadeTime).WithCancellation(_ctsDamage.Token)
                .SuppressCancellationThrow();

            await UniTask.WhenAll(
                moveTween,
                showFadeTween
            );

            await UniTask.Delay((int)(ShowTime * 1000), cancellationToken: _ctsDamage.Token);

            var hideFadeTween = label.DOFade(0f, FadeTime).WithCancellation(_ctsDamage.Token)
                .SuppressCancellationThrow();
            await hideFadeTween;
        }


        private TextMeshProUGUI GetLabel(int value)
        {
            TextMeshProUGUI result = null;
            for (int i = 0; i < _cachedLabel.Count; i++)
            {
                if (_cachedLabel[i].text == $"{value}")
                {
                    result = _cachedLabel[i];
                    break;
                }
            }

            if (result != null)
            {
                _cachedLabel.Remove(result);
            }
            else
            {
                var labelGameObject =
                    Instantiate(_labelPrefab, Vector3.zero, Quaternion.Euler(0, 180f, 0), _container.transform);
                result = labelGameObject.GetComponent<TextMeshProUGUI>();
                result.text = $"{value}";
                result.color = _textColor;
            }

            return result;
        }

        private void HideDamageLabel()
        {
            _container.gameObject.SetActive(false);
        }


        private void RecreateCancellationToken()
        {
            HideDamageLabel();
            _ctsDamage?.Cancel();
            _ctsDamage?.Dispose();
            _ctsDamage = new CancellationTokenSource();
        }
    }
}
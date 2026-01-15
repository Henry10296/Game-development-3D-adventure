using System.Collections;
using UnityEngine;

namespace Mechanics
{
    public class PressurePlate : MonoBehaviour
    {
        [Header("Plate Movement")]
        [SerializeField] private Transform plateTransform;
        [SerializeField] private Vector3 pressedLocalOffset = new Vector3(0f, -0.05f, 0f);
        [SerializeField] private float pressDuration = 0.1f;
        [SerializeField] private float releaseDuration = 0.1f;

        [Header("Trigger Filter")]
        [SerializeField] private string requiredTag = "Player";

        [Header("Lift Target")]
        [SerializeField] private Transform liftTarget;
        [SerializeField] private Vector3 liftedLocalOffset = new Vector3(0f, 0.5f, 0f);
        [SerializeField] private float liftDuration = 1.5f;
        [SerializeField] private float lowerDuration = 0.2f;
        [SerializeField] private bool liftOnce = true;

        private Vector3 _initialLocalPos;
        private Coroutine _moveRoutine;
        private Vector3 _liftInitialLocalPos;
        private Coroutine _liftRoutine;
        private int _pressCount;
        private bool _hasLifted;

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            plateTransform = transform;
        }

        private void Awake()
        {
            if (plateTransform == null)
            {
                plateTransform = transform;
            }

            _initialLocalPos = plateTransform.localPosition;
            if (liftTarget != null)
            {
                _liftInitialLocalPos = liftTarget.localPosition;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsValidTrigger(other))
            {
                return;
            }

            _pressCount++;
            if (_pressCount == 1)
            {
                MovePlate(_initialLocalPos + pressedLocalOffset, pressDuration);
                if (!liftOnce || !_hasLifted)
                {
                    MoveLiftTarget(_liftInitialLocalPos + liftedLocalOffset, liftDuration);
                    _hasLifted = true;
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsValidTrigger(other))
            {
                return;
            }

            _pressCount = Mathf.Max(0, _pressCount - 1);
            if (_pressCount == 0)
            {
                MovePlate(_initialLocalPos, releaseDuration);
                if (!liftOnce)
                {
                    MoveLiftTarget(_liftInitialLocalPos, lowerDuration);
                }
            }
        }

        private bool IsValidTrigger(Collider other)
        {
            return string.IsNullOrEmpty(requiredTag) || other.CompareTag(requiredTag);
        }

        private void MovePlate(Vector3 targetLocalPos, float duration)
        {
            if (_moveRoutine != null)
            {
                StopCoroutine(_moveRoutine);
            }

            _moveRoutine = StartCoroutine(MovePlateRoutine(targetLocalPos, duration));
        }

        private IEnumerator MovePlateRoutine(Vector3 targetLocalPos, float duration)
        {
            Vector3 start = plateTransform.localPosition;
            if (duration <= 0f)
            {
                plateTransform.localPosition = targetLocalPos;
                yield break;
            }

            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                plateTransform.localPosition = Vector3.Lerp(start, targetLocalPos, t);
                yield return null;
            }

            plateTransform.localPosition = targetLocalPos;
        }

        private void MoveLiftTarget(Vector3 targetLocalPos, float duration)
        {
            if (liftTarget == null)
            {
                return;
            }

            if (_liftRoutine != null)
            {
                StopCoroutine(_liftRoutine);
            }

            _liftRoutine = StartCoroutine(MoveLiftRoutine(targetLocalPos, duration));
        }

        private IEnumerator MoveLiftRoutine(Vector3 targetLocalPos, float duration)
        {
            Vector3 start = liftTarget.localPosition;
            if (duration <= 0f)
            {
                liftTarget.localPosition = targetLocalPos;
                yield break;
            }

            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                liftTarget.localPosition = Vector3.Lerp(start, targetLocalPos, t);
                yield return null;
            }

            liftTarget.localPosition = targetLocalPos;
        }
    }
}

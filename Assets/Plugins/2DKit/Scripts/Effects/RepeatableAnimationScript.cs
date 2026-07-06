using System.Collections;
using UnityEngine;

namespace Kit.Effects
{
	[RequireComponent(typeof(Animator))]
	public class RepeatableAnimationScript : MonoBehaviour
	{
		[SerializeField]
		private bool _disableWhenAnimationEnds = true;
		[SerializeField]
		private bool _setOnTopOfEverything = true;

		private Animator _animator;

		private bool _isPlaying;
		public bool IsPlaying => _isPlaying;

		private Coroutine _finishCoroutine;

		private void Awake()
		{
			_animator = GetComponent<Animator>();
		}

		private void Start()
		{
			if (_animator.runtimeAnimatorController == null ||
			    _animator.runtimeAnimatorController.animationClips == null ||
			    _animator.runtimeAnimatorController.animationClips.Length == 0)
			{
				Debug.LogError("No animation clips found in animator controller");
			}

			if (_isPlaying == false)
			{
				gameObject.SetActive(false);
			}
		}

		public void Play()
		{
			PlayWithSpeed(1f);
		}

		public void PlayWithDuration(float duration)
		{
			if (_animator is null)
			{
				_animator = GetComponent<Animator>();
			}

			AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
			AnimationClip clip = clips[Random.Range(0, clips.Length)];

			ExecuteAnimation(clip, clip.length / duration);
		}

		public void PlayWithSpeed(float speed)
		{
			if (_animator is null)
			{
				_animator = GetComponent<Animator>();
			}

			AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
			AnimationClip clip = clips[Random.Range(0, clips.Length)];

			ExecuteAnimation(clip, speed);
		}

		private void ExecuteAnimation(AnimationClip clip, float speed)
		{
			if (_finishCoroutine != null)
			{
				StopCoroutine(_finishCoroutine);
				_finishCoroutine = null;
			}

			if (gameObject.activeSelf == false)
			{
				gameObject.SetActive(true);
			}

			_animator.enabled = true;
			_animator.speed = speed;

			_animator.Play(clip.name, 0, 0f);
			_animator.Update(0f);

			_finishCoroutine = StartCoroutine(AnimationFinishCoroutine(clip.length / speed));

			_isPlaying = true;
		}

		private IEnumerator AnimationFinishCoroutine(float timeBeforeFinish)
		{
			yield return new WaitForSeconds(timeBeforeFinish);

			if (_disableWhenAnimationEnds)
			{
				gameObject.SetActive(false);
			}

			_isPlaying = false;
			_finishCoroutine = null;
		}

		public void ResetAnimation()
		{
			if (_finishCoroutine != null)
			{
				StopCoroutine(_finishCoroutine);
				_finishCoroutine = null;
			}

			_isPlaying = false;

			if (_animator != null && _animator.isActiveAndEnabled)
			{
				AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
				_animator.Play(stateInfo.shortNameHash, 0, 0f);
				_animator.speed = 0f;
				_animator.Update(0f);
			}

			if (_disableWhenAnimationEnds)
			{
				gameObject.SetActive(false);
			}
		}

		private void OnDisable()
		{
			if (_finishCoroutine != null)
			{
				StopCoroutine(_finishCoroutine);
				_finishCoroutine = null;
			}

			_isPlaying = false;
		}

		private void LateUpdate()
		{
			if (_setOnTopOfEverything)
			{
				transform.SetAsLastSibling();
			}
		}
	}
}

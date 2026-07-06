using Kit.Camera;
using UnityEngine;

public class FollowingPlayerObjectScript : MonoBehaviour
{
    private GameObject _player;

    private void Start()
    {
        _player = PlayerScript.Instance.gameObject;
    }

    private void LateUpdate()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.SpyingThroughKeyhole)
        {
            transform.position = new Vector3(CameraScript.Main.transform.position.x,
                CameraScript.Main.transform.position.y,
                _player.transform.position.z);
        }

        transform.position = _player.transform.position;
    }
}

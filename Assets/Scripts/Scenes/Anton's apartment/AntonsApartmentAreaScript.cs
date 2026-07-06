using System.Collections;
using Kit.Camera;
using UnityEngine;

public class AntonsApartmentAreaScript : LevelAreaScript
{
    public override void WillNotLoadSave()
    {
        StartCoroutine(WakingUpCoroutine());
    }

    private IEnumerator WakingUpCoroutine()
    {
        PlayerScript.Instance.WipeAllTemporaryActions();

        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Sleeping, PlayerScript.Instance.gameObject.transform.position, 5f, Direction.Right, "", true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, PlayerScript.Instance.gameObject.transform.position, 2f, Direction.Right, "", true));
        CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.gameObject.transform.position.x, PlayerScript.Instance.Position().y + 1f));
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        yield return new WaitForSeconds(7f);

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }
}

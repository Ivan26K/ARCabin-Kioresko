using UnityEngine;
using UnityEngine.UI;

/// Режим «перед камерою»: вибраний об'єкт плавно рухається за камерою з offset.
/// Повторне натискання повертає його на площину (у точку індикатора або на попереднє місце).
public class FollowCameraMode : MonoBehaviour
{
    [SerializeField] SelectionManager selection;
    [SerializeField] PlacementIndicator indicator;
    [SerializeField] Transform arCamera;
    [SerializeField] Vector3 offset = new Vector3(0f, -0.25f, 1.0f);
    [SerializeField] float smoothing = 5f;
    [SerializeField] Text buttonLabel;

    PlacedObject follower;
    Pose returnPose;

    public void Toggle()
    {
        if (follower) ReturnToPlane();
        else if (selection.Selected) StartFollowing(selection.Selected);
    }

    void StartFollowing(PlacedObject target)
    {
        follower = target;
        returnPose = new Pose(target.transform.position, target.transform.rotation);
        follower.IsFollowingCamera = true;
        buttonLabel.text = "На площину";
    }

    void ReturnToPlane()
    {
        var position = indicator.IsValid ? indicator.CurrentPose.position : returnPose.position;
        follower.transform.SetPositionAndRotation(position, returnPose.rotation);
        follower.IsFollowingCamera = false;
        follower = null;
        buttonLabel.text = "Перед камерою";
    }

    void LateUpdate()
    {
        if (!follower) return;
        var target = arCamera.position + arCamera.rotation * offset;
        var t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        follower.transform.position = Vector3.Lerp(follower.transform.position, target, t);
        var toCamera = arCamera.position - follower.transform.position;
        toCamera.y = 0;
        if (toCamera.sqrMagnitude > 0.001f)
            follower.transform.rotation = Quaternion.Slerp(follower.transform.rotation, Quaternion.LookRotation(toCamera), t);
    }
}

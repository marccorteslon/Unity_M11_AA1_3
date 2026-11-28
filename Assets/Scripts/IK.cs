using UnityEngine;

public class IK : MonoBehaviour
{

    Animator anim;
    public float lookWeight = 1.0f;
    public float rightHandWeight = 1.0f;
    public Transform look;
    public Transform rightHand;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        anim.SetLookAtWeight(lookWeight, lookWeight, lookWeight);
        anim.SetLookAtPosition(look.position);

        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, rightHandWeight);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, rightHandWeight);
        anim.SetIKPosition(AvatarIKGoal.RightHand, rightHand.position);
        anim.SetIKRotation(AvatarIKGoal.RightHand, rightHand.rotation);
    }
}

using UnityEngine;

public class openScript : MonoBehaviour
{
    public Animator anim;

    public void openClose()
    {
        anim.SetBool("open", !anim.GetBool("open"));
    }

}

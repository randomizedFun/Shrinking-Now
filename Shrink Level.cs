using System.Collections;
using UnityEngine;
public class ShrinkLevel : MonoBehaviour
{
    [SerializeField] private float leftShrink; // Amount to shrink the left wall
    [SerializeField] private float rightShrink; // Amount to shrink the right wall
    [SerializeField] private float upShrink; // Amount to shrink the top
    [SerializeField] private float downShrink; // Amount to shrink the ground
    [SerializeField] private float shrinkWait; // Time to wait between each shrink

    public GameObject Ground;
    public GameObject leftWall;
    public GameObject rightWall;
    public GameObject top;
    public GameObject ExtraGround;
    public GameObject ExtraleftWall;
    public GameObject ExtrarightWall;
    public GameObject Extratop;

    void Start()
    {
        StartCoroutine(Shrink());
    }

    private IEnumerator Shrink()
    {
        yield return new WaitForSeconds(shrinkWait);
        // Shrink ground vertically (Y axis)
        Vector3 groundScale = Ground.transform.localScale;
        Ground.transform.localScale = new Vector3(
            groundScale.x,
            Mathf.Max(0.01f, groundScale.y + downShrink),
            groundScale.z
        );
        yield return new WaitForSeconds(shrinkWait);
        // Shrink ground vertically (Y axis)
        Vector3 ExtragroundScale = ExtraGround.transform.localScale;
        ExtraGround.transform.localScale = new Vector3(
            ExtragroundScale.x,
            Mathf.Max(0.01f, ExtragroundScale.y + downShrink),
            ExtragroundScale.z
        );

        yield return new WaitForSeconds(shrinkWait);
        Vector3 ExtraLeftWallScale = ExtraleftWall.transform.localScale;
        ExtraleftWall.transform.localScale = new Vector3(
            ExtraLeftWallScale.x,
            Mathf.Max(0.01f, ExtraLeftWallScale.y + leftShrink),
            ExtraLeftWallScale.z
        );
        yield return new WaitForSeconds(shrinkWait);
        Vector3 ExtraRightWallScale = ExtrarightWall.transform.localScale;
        ExtrarightWall.transform.localScale = new Vector3(
            ExtraRightWallScale.x,
            Mathf.Max(0.01f, ExtraRightWallScale.y + rightShrink),
            ExtraRightWallScale.z
        );

        yield return new WaitForSeconds(shrinkWait);
        Vector3 ExtraTopScale = Extratop.transform.localScale;
        Extratop.transform.localScale = new Vector3(
            ExtraTopScale.x,
            Mathf.Max(0.01f, ExtraTopScale.y + upShrink),
            ExtraTopScale.z
        );

        yield return new WaitForSeconds(shrinkWait);
        // Scale left wall vertically (Y axis)
        Vector3 leftWallScale = leftWall.transform.localScale;
        leftWall.transform.localScale = new Vector3(
            leftWallScale.x,
            Mathf.Max(0.01f, leftWallScale.y + leftShrink),
            leftWallScale.z
        );

        yield return new WaitForSeconds(shrinkWait);
        // Scale right wall vertically (Y axis)
        Vector3 rightWallScale = rightWall.transform.localScale;
        rightWall.transform.localScale = new Vector3(
            rightWallScale.x,
            Mathf.Max(0.01f, rightWallScale.y + rightShrink),
            rightWallScale.z
        );

        yield return new WaitForSeconds(shrinkWait);
        // Shrink top vertically (Y axis)
        Vector3 topScale = top.transform.localScale;
        top.transform.localScale = new Vector3(
            topScale.x,
            Mathf.Max(0.01f, topScale.y + upShrink),
            topScale.z
        );

        yield return new WaitForSeconds(3);
        StartCoroutine(Shrink());
    }
}
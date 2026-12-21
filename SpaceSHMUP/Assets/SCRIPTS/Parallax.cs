using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform playerTrans;
    public Transform[] panels;

    public float scrollSpeed = -30f;
    public float motionMult = 0.25f;

    private float panelHeight;
    private float depth;
    private float scrollOffset;

    void Start()
    {
        panelHeight = panels[0].localScale.y;
        depth = panels[0].position.z;
    }

    void Update()
    {
        scrollOffset += scrollSpeed * Time.deltaTime;

        float tY = Mathf.Repeat(
            scrollOffset + panelHeight * 0.5f,
            panelHeight
        ) - panelHeight * 0.5f;

        float tX = 0f;

        if (playerTrans != null)
        {
            tX = -playerTrans.position.x * motionMult;
        }

        float centerY = transform.position.y;

        panels[0].position =
            new Vector3(tX, centerY + tY, depth);

        if (tY >= 0)
        {
            panels[1].position =
                new Vector3(tX, centerY + tY - panelHeight, depth);
        }
        else
        {
            panels[1].position =
                new Vector3(tX, centerY + tY + panelHeight, depth);
        }
    }
}
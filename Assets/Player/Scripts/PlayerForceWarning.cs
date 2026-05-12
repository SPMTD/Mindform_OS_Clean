using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerForceWarning : MonoBehaviour
{
    ///Assignables
        //Velocity warning sprites
    public SpriteRenderer velocityWarningRenderer;
    public Image WarningTopRight;
    public Image WarningTop;
    public Image WarningTopLeft;
    public Image WarningLeft;
    public Image WarningBottomLeft;
    public Image WarningBottom;
    public Image WarningBottomRight;
    public Image WarningRight;

        //Scripts
    public PlayerMove playerMove;

    //Private
    private Color tmp;
    private Vector2 direction;
    private float fadeInTime = 20f;
    private float fadeOutTime = 5f;
    private float newAlphaColor;

    private void Awake()
    {
        tmp = velocityWarningRenderer.GetComponent<Image>().color;
        tmp.a = 0f;

        velocityWarningRenderer.GetComponent<Image>().color = tmp;

        WarningTopRight.GetComponent<Image>().color = tmp;
        WarningTop.GetComponent<Image>().color = tmp;
        WarningTopLeft.GetComponent<Image>().color = tmp;
        WarningLeft.GetComponent<Image>().color = tmp;
        WarningBottomLeft.GetComponent<Image>().color = tmp;
        WarningBottom.GetComponent<Image>().color = tmp;
        WarningBottomRight.GetComponent<Image>().color = tmp;
        WarningRight.GetComponent<Image>().color = tmp;
    }

    public void Warning(float v)
    {
        newAlphaColor = v / 255;

        if(playerMove.readyToJump)
        {
            Color _tmpColor = velocityWarningRenderer.GetComponent<Image>().color;

            direction = playerMove.FindVelRelativeToLook();            

            //Right
            if (direction.x > 1 && direction.y < 1 && direction.y > -1) 
            {
                WarningRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }                
            else
            {
                WarningRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningRight.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Left
            if (direction.x < -1 && direction.y < 1 && direction.y > -1)
            {
                WarningLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningLeft.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Forwards
            if (direction.y > 1 && direction.x < 1 && direction.x > -1)
            {
                WarningTop.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningTop.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningTop.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Backwards
            if (direction.y < -1 && direction.x < 1 && direction.x > -1)
            {
                WarningBottom.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningBottom.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningBottom.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Forwards Diagonal Right
            if (direction.x > 1 && direction.y > 1)
            {
                WarningTopRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningTopRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningTopRight.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Forwards Diagonal Left
            if (direction.x < -1 && direction.y > 1)
            {
                WarningTopLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningTopLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningTopLeft.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Backwards Diagonal Right
            if (direction.x > 1 && direction.y < -1)
            {
                WarningBottomRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningBottomRight.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningBottomRight.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }

            //Backwards Diagonal Left
            if (direction.x < -1 && direction.y < -1)
            {
                WarningBottomLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(tmp.a, newAlphaColor, Time.deltaTime * fadeInTime)); //startAlpha = 0 <-- value is in tmp.a
            }
            else
            {
                WarningBottomLeft.GetComponent<Image>().color = new Color(_tmpColor.r, _tmpColor.g, _tmpColor.b, Mathf.Lerp(WarningBottomLeft.GetComponent<Image>().color.a, tmp.a, Time.deltaTime * fadeOutTime));
            }
        }
    }
}
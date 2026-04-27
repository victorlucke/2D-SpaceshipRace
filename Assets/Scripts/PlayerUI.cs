using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUI : MonoBehaviour
{
    public GameObject player;
    public GameObject shieldBar;
    public float yDistance;
    private float standardScreenWidth = 1920;
    private float standardScreenHeight = 1080;
    private float shieldBarStandardWidth = 100;
    private float shieldBarStandardHeight = 20;

    void Awake()
    {

    }

    // Update is called once per frame
    void Update()
    {
        ChengeShieldBarSize();
        if (player != null)
        {
            Vector3 healthBarDistance = new Vector3(0, yDistance, 0);
            Vector3 playerScreenLocation = Camera.main.WorldToScreenPoint(player.transform.position);
            Vector3 healthBarPosition = playerScreenLocation + healthBarDistance;

            transform.position = healthBarPosition;
        }
    }

    void ChengeShieldBarSize()
    {
        float newSizeWidth;
        float newSizeHeight;
        float percentageWidth;
        float percentageHeight;

        //change the width of shieldBar based on screensize
        if (Screen.width != standardScreenWidth)
        {
            if (Screen.width > standardScreenWidth)
            {
                percentageWidth = standardScreenWidth / Screen.width;
                newSizeWidth = shieldBarStandardWidth + shieldBarStandardWidth * percentageWidth;
            }
            else
            {
                percentageWidth = (standardScreenWidth - Screen.width) / standardScreenWidth;
                newSizeWidth = shieldBarStandardWidth - shieldBarStandardWidth * percentageWidth;
            }

            if (newSizeWidth < 50)
                newSizeWidth = 50;

            shieldBar.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newSizeWidth);
        }
        else
        {
            shieldBar.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, shieldBarStandardWidth);
        }

        //change the height of shieldBar based on screensize
        if (Screen.height != standardScreenHeight)
        {
            if (Screen.height > standardScreenHeight)
            {
                percentageHeight = standardScreenHeight / Screen.height;
                newSizeHeight = shieldBarStandardHeight + shieldBarStandardHeight * percentageHeight;
            }
            else
            {
                percentageHeight = (standardScreenHeight - Screen.height) / standardScreenHeight;
                newSizeHeight = shieldBarStandardHeight - shieldBarStandardHeight * percentageHeight;
            }

            if (newSizeHeight < 15)
                newSizeHeight = 15;

            shieldBar.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newSizeHeight);
        }
        else
        {
            shieldBar.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, shieldBarStandardHeight);
        }
    }
}

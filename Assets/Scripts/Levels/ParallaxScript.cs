using UnityEngine;

internal enum ParallaxMode
{
    Horizontal,
    Vertical,
    Both
}

[DefaultExecutionOrder(200)]
public class ParallaxScript : MonoBehaviour
{
    [SerializeField]
    private ParallaxMode parallaxMode = ParallaxMode.Horizontal;

    public float parallaxEffect;
    public new GameObject camera;

    [SerializeField]
    private bool _noHopping;

    private float startPosX, startPosY, lengthX, lengthY;

    private void Start()
    {
        if (camera == null)
            camera = Camera.main.gameObject;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (parallaxMode == ParallaxMode.Horizontal || parallaxMode == ParallaxMode.Both)
        {
            startPosX = transform.position.x;
            lengthX = sr.bounds.size.x;
        }

        if (parallaxMode == ParallaxMode.Vertical || parallaxMode == ParallaxMode.Both)
        {
            startPosY = transform.position.y;
            lengthY = sr.bounds.size.y;
        }
    }

    private void LateUpdate()
    {
        Vector3 cameraPos = camera.transform.position;
        Vector3 newPos = transform.position;

        if (parallaxMode == ParallaxMode.Horizontal || parallaxMode == ParallaxMode.Both)
        {
            float distX = cameraPos.x * parallaxEffect;
            newPos.x = startPosX + distX;

            if (!_noHopping)
            {
                float tempX = cameraPos.x * (1 - parallaxEffect);
                if (tempX > startPosX + lengthX)
                {
                    startPosX += lengthX;
                }
                else if (tempX < startPosX - lengthX)
                {
                    startPosX -= lengthX;
                }
            }
        }

        if (parallaxMode == ParallaxMode.Vertical || parallaxMode == ParallaxMode.Both)
        {
            float distY = cameraPos.y * parallaxEffect;
            newPos.y = startPosY + distY;

            if (!_noHopping)
            {
                float tempY = cameraPos.y * (1 - parallaxEffect);
                if (tempY > startPosY + lengthY)
                {
                    startPosY += lengthY;
                }
                else if (tempY < startPosY - lengthY)
                {
                    startPosY -= lengthY;
                }
            }
        }

        transform.position = newPos;
    }
}

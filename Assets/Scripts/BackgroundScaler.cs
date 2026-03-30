using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{

    [Header("The SpriteRenderer will stretched the entire screen")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [Header("Tag this Camera as 'MainCamera' in the scene")]
    [SerializeField] private Camera mainCam;

    public int lastWidth;
    public int lastHeight;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        
        

        mainCam = Camera.main; // Aseta default camera

        ScaleBackground();




    }

    void Update()
    {
        Debug.Log($"Screen width: {Screen.width}");


        //Kun Screen width on pienempi kuin:

        if (Screen.width != lastWidth || Screen.height != lastHeight)

        {

            ScaleBackground(); // Ajetaan funktio

            Debug.Log("Screen.width < " + Screen.width + ". Adjusted BG-image!");


        }


    }
    private void ScaleBackground()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

       
        //palautetaan kuvakoko alkutilaansa
        transform.localScale = Vector3.one; // sama kuin = new(1,1,1,)

        float width = _spriteRenderer.sprite.bounds.size.x;
        float height = _spriteRenderer.sprite.bounds.size.y;

        float worldSCreenHeight = mainCam.orthographicSize * 2.0f;
        // orthographicSize on pelimaailman kesipisteest� yl�osan.
        //2* tarkoittaa koko pelialueen korkeutta. Ei siis Screenin.
        float worldScreenWidth = (worldSCreenHeight / lastHeight) * lastWidth;

        float scaleX = worldScreenWidth / width;
        float scaleY = worldSCreenHeight / height;

        float finalScale = Mathf.Max(scaleX, scaleY, 1);
        //maksimiarvot kahdesta tai useammasta arvosta

        transform.localScale = new(finalScale, finalScale, 1);
        transform.position = new(mainCam.transform.position.x, mainCam.transform.position.y, 1);



        Debug.Log("WorldScreenHeight " + worldSCreenHeight);
        Debug.Log("WorldSCreenWidth " + worldScreenWidth);
    }
}

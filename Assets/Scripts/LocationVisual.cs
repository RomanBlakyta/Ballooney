using UnityEngine;

public class LocationVisual : MonoBehaviour
{
    [SerializeField] private GameObject unknownSprite;

    private SpriteRenderer spriteRenderer;
    private BaseLocation baseLocation;
    private Animator animator;
    float time = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseLocation = GetComponent<BaseLocation>();
        animator = unknownSprite.GetComponent<Animator>();
    }

    private void Start()
    {
        baseLocation.OnOpeningLocation += BaseLocation_OnOpeningLocation;
        animator.SetBool("isOpening", false);
    }

    private void BaseLocation_OnOpeningLocation(object sender, System.EventArgs e)
    {
        animator.SetBool("isOpening", true);
    }

    private void Update()
    {
        
    }

    public void DeleteUnknown()
    {
        unknownSprite.SetActive(false);
    }
}

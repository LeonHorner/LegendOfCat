using UnityEngine;

// A keepsake in the level. The visual is a generated placeholder until the artwork is made;
// gameplay (touch zone, states) does not depend on the artwork.
public sealed class KeepsakePickup : MonoBehaviour
{
    public enum PickupState { Available, FoundThisRun, Saved }
    public KeepsakeDefinition Definition { get; private set; }
    public PickupState State { get; private set; }
    SpriteRenderer visual;
    CircleCollider2D touchZone;
    Vector2 home;
    float clock;
    static Texture2D placeholder;
    static Sprite placeholderSprite;

    public static Sprite PlaceholderSprite
    {
        get {
            if (placeholderSprite) return placeholderSprite;
            placeholder = CreatePlaceholder();
            placeholderSprite = Sprite.Create(placeholder, new Rect(0, 0, placeholder.width, placeholder.height),
                Vector2.one * .5f, placeholder.width);
            placeholderSprite.hideFlags = HideFlags.HideAndDontSave;
            return placeholderSprite;
        }
    }

    public static Texture2D PlaceholderTexture { get { var _ = PlaceholderSprite; return placeholder; } }

    public static KeepsakePickup Create(Transform course, KeepsakeDefinition definition)
    {
        var item = new GameObject("Keepsake " + definition.Id);
        item.transform.SetParent(course, false);
        item.transform.localPosition = definition.Position;
        var pickup = item.AddComponent<KeepsakePickup>();
        pickup.Definition = definition;
        pickup.home = definition.Position;
        pickup.visual = item.AddComponent<SpriteRenderer>();
        pickup.visual.sprite = PlaceholderSprite;
        pickup.visual.sortingOrder = 20;
        item.transform.localScale = Vector3.one * .7f;
        pickup.touchZone = item.AddComponent<CircleCollider2D>();
        pickup.touchZone.isTrigger = true;
        pickup.touchZone.radius = .5f;
        return pickup;
    }

    public bool Touches(Collider2D cat)
    {
        if (State != PickupState.Available || !touchZone) return false;
        var contact = touchZone.Distance(cat);
        return contact.isValid && (contact.isOverlapped || contact.distance <= .01f);
    }

    // Found this run: hidden until a retry or restart offers it again. Saved: a faint outline
    // shows the spot was already collected; it cannot be awarded again.
    public void SetState(PickupState state)
    {
        State = state;
        visual.enabled = state != PickupState.FoundThisRun;
        visual.color = state == PickupState.Saved ? new Color(1, 1, 1, .3f) : Color.white;
    }

    void Update()
    {
        if (State == PickupState.FoundThisRun) return;
        clock += Time.deltaTime;
        transform.localPosition = home + Vector2.up * Mathf.Sin(clock * 2.2f) * .08f;
    }

    // A warm diamond with a dark outline and a light core; readable in grayscale and at small sizes.
    static Texture2D CreatePlaceholder()
    {
        const int size = 48;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
            hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        float center = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++) {
                float d = (Mathf.Abs(x - center) * 1.25f + Mathf.Abs(y - center)) / center;
                Color color = d > 1 ? Color.clear : d > .82f ? new Color(.16f, .1f, .08f) :
                    d > .35f ? new Color(.98f, .72f, .26f) : new Color(1, .95f, .78f);
                pixels[y * size + x] = color;
            }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return texture;
    }
}

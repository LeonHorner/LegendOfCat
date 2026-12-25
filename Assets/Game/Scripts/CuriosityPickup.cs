using System.Collections.Generic;
using UnityEngine;

// A curiosity in the level. Its artwork is Resources/Curiosities/<id>.png; a curiosity without artwork
// shows a generated placeholder. Gameplay (touch zone, states) does not depend on the artwork.
public sealed class CuriosityPickup : MonoBehaviour
{
    public enum PickupState { Available, FoundThisRun, Saved }
    // World size of the curiosity's square canvas: a small find next to Mika.
    const float WorldSize = .75f;
    public CuriosityDefinition Definition { get; private set; }
    public PickupState State { get; private set; }
    SpriteRenderer visual;
    CircleCollider2D touchZone;
    Vector2 home;
    float clock;
    static Texture2D placeholder;
    static Sprite placeholderSprite;
    static readonly Dictionary<string, Sprite> artwork = new Dictionary<string, Sprite>();

    // The curiosity's artwork, or the placeholder when none is imported. The collection page uses the same texture.
    public static Texture2D TextureFor(string id) => SpriteFor(id).texture;

    public static Sprite SpriteFor(string id)
    {
        if (artwork.TryGetValue(id, out var sprite) && sprite) return sprite;
        var texture = Resources.Load<Texture2D>("Curiosities/" + id);
        if (!texture) return PlaceholderSprite;
        sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * .5f, texture.width);
        sprite.name = "Curiosity " + id;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        artwork[id] = sprite;
        return sprite;
    }

    public static Sprite PlaceholderSprite
    {
        get
        {
            if (placeholderSprite) return placeholderSprite;
            placeholder = CreatePlaceholder();
            placeholderSprite = Sprite.Create(placeholder, new Rect(0, 0, placeholder.width, placeholder.height),
                Vector2.one * .5f, placeholder.width);
            placeholderSprite.hideFlags = HideFlags.HideAndDontSave;
            return placeholderSprite;
        }
    }

    public static CuriosityPickup Create(Transform course, CuriosityDefinition definition)
    {
        var item = new GameObject("Curiosity " + definition.Id);
        item.transform.SetParent(course, false);
        item.transform.localPosition = definition.Position;
        var pickup = item.AddComponent<CuriosityPickup>();
        pickup.Definition = definition;
        pickup.home = definition.Position;
        pickup.visual = item.AddComponent<SpriteRenderer>();
        pickup.visual.sprite = SpriteFor(definition.Id);
        pickup.visual.sortingOrder = 20;
        item.transform.localScale = Vector3.one * WorldSize;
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

    void Update() => Advance(Time.deltaTime);

    // The touch zone floats with the drawing, so tests pass the fixed time step.
    public void Advance(float seconds)
    {
        if (State == PickupState.FoundThisRun) return;
        clock += seconds;
        transform.localPosition = home + Vector2.up * Mathf.Sin(clock * 2.2f) * .08f;
    }

    // Fallback for a curiosity without artwork: a warm diamond with a dark outline and a light core.
    static Texture2D CreatePlaceholder()
    {
        const int size = 48;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        float center = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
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

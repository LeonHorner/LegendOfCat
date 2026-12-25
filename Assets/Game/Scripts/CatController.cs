using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class CatController : MonoBehaviour
{
    // Optional placement frame for the course's fall boundary; motor units stay world-space.
    public Transform fallReference;
    public System.Func<Vector2, Vector2, bool> RecoveryBoundary;
    Vector2 previousLocalPosition;
    bool hasPreviousPosition;
    public readonly CatMotion Motion = new CatMotion();
    public bool Grounded { get; private set; }
    public Vector2 PresentationVelocity => body ? body.linearVelocity - supportVelocity : Vector2.zero;
    public string Pose => Grounded ? (Mathf.Abs(PresentationVelocity.x) > 0.1f ? "Run" : "Idle")
        : body.linearVelocity.y > 0 ? "Jump" : "Fall";
    Rigidbody2D body;
    BoxCollider2D shape;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    readonly ContactPoint2D[] sideContacts = new ContactPoint2D[8];
    int leaveGroundSteps;
    Vector2 supportVelocity;
    Vector2 spawn;
    PhysicsMaterial2D material;
    public event System.Action ReturnedToStart;
    public event System.Action FellOutOfBounds;
    public bool Paused { get; private set; }
    public bool Recovering { get; private set; }
    // Developer tools only: no water recovery or combat damage, and free flight.
    public bool Invulnerable { get; set; }
    public bool Flying { get; set; }
    public bool FlyCollision { get; set; } = true;
    public Vector2 FlyDirection { get; set; }
    public bool FlyFast { get; set; }
    public const float FlySpeed = 9, FastFlySpeed = 24;
    bool wasFlying;

    public void SetRecovering(bool value)
    {
        Recovering = value;
        Motion.Reset();
        Grounded = false;
        body.linearVelocity = Vector2.zero;
        body.simulated = !Paused && !Recovering;
    }

    public void PressJump()
    {
        if (Recovering || Flying) return;
        Motion.PressJump();
        // Give the current render frame the takeoff state, without advancing physics.
        // Airborne requests keep the existing coyote/buffer rules in FixedUpdate.
        if (Paused || !Grounded || !Motion.StartBufferedJump(true, body.linearVelocity - supportVelocity)) return;
        supportVelocity = Vector2.zero;
        body.linearVelocity = Motion.Velocity;
        Grounded = false;
        leaveGroundSteps = 2;
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        shape = GetComponent<BoxCollider2D>();
        spawn = body.position;
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        material = new PhysicsMaterial2D("Cat frictionless contact") { friction = 0, bounciness = 0 };
        shape.sharedMaterial = material;
    }
    void FixedUpdate()
    {
        if (Paused || Recovering) return;
        if (Flying) { FlyStep(); return; }
        if (wasFlying) LeaveFlight();
        Vector2 localPosition = fallReference ? (Vector2)fallReference.InverseTransformPoint(body.position) : body.position;
        Vector2 previous = hasPreviousPosition ? previousLocalPosition : localPosition;
        var water = GetComponent<WaterRecovery>();
        bool waterFloor = false;
        // An invulnerable cat stands on the river only where the river is: never over the cave below it.
        if (water && Invulnerable) waterFloor = (water.RiverContact == null || water.RiverContact(previous, localPosition)) && StandOnWater();
        else if (water && water.TryEnterAt(previous, localPosition)) return;
        Grounded = waterFloor;
        var filter = new ContactFilter2D { useTriggers = false };
        var count = shape.Cast(Vector2.down, filter, hits, 0.04f);
        Vector2 nextSupportVelocity = Vector2.zero;
        Vector2 groundNormal = Vector2.up; bool staticSlope = false, staticGround = false;
        if (leaveGroundSteps == 0)
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.normal.y <= 0.7f) continue;
                var moving = hit.collider.GetComponent<MovingSupport>();
                Vector2 candidateVelocity = moving ? moving.Velocity : Vector2.zero;
                // A newly landed rider can rise in world space while resting on an ascending lift.
                var contactVelocity = body.linearVelocity - candidateVelocity;
                bool slope = moving == null && hit.normal.y < .999999f;
                if (contactVelocity.y > 0.1f && (!slope || Mathf.Abs(Vector2.Dot(contactVelocity, hit.normal)) > .15f)) continue;
                // Casts do not apply one-way collision rules. An overlapping underside is not ground.
                if (hit.collider.usedByEffector && shape.bounds.min.y < hit.collider.bounds.max.y - 0.07f) continue;
                Grounded = true;
                nextSupportVelocity = candidateVelocity;
                groundNormal = hit.normal; staticSlope = slope; staticGround = moving == null;
                break;
            }
        if (leaveGroundSteps > 0) leaveGroundSteps--;
        if (Grounded && staticGround && Mathf.Abs(body.linearVelocity.x) > .05f)
        {
            var bounds = shape.bounds;
            var origin = new Vector2(bounds.center.x + Mathf.Sign(body.linearVelocity.x) * (bounds.extents.x + .05f), bounds.min.y + .18f);
            var ahead = gameObject.scene.GetPhysicsScene2D().Raycast(origin, Vector2.down, .3f);
            if (ahead.collider && !ahead.collider.isTrigger && ahead.distance > .001f && ahead.normal.y > .7f && ahead.normal.y < .999999f &&
                ahead.collider.GetComponent<MovingSupport>() == null &&
                // Driving downward before the trailing foot leaves a flat crest pins a box against the lip.
                (staticSlope || ahead.normal.x * body.linearVelocity.x < 0)) { groundNormal = ahead.normal; staticSlope = true; }
        }
        var relativeVelocity = body.linearVelocity - (Grounded ? nextSupportVelocity : supportVelocity);
        body.linearVelocity = Motion.Step(Time.fixedDeltaTime, Grounded, relativeVelocity);
        supportVelocity = Grounded && !Motion.Jumped ? nextSupportVelocity : Vector2.zero;
        body.linearVelocity += supportVelocity;
        // Follow a static incline tangentially; do not inject gravity drift while standing.
        if (Grounded && staticSlope && !Motion.Jumped)
            body.linearVelocity = new Vector2(body.linearVelocity.x, -groundNormal.x / groundNormal.y * body.linearVelocity.x);
        if (!Grounded && relativeVelocity.y <= 0.1f)
        {
            int contacts = shape.GetContacts(filter, sideContacts);
            for (int i = 0; i < contacts; i++)
            {
                var contact = sideContacts[i];
                // Driving into a steep foot-level bevel must not counteract gravity indefinitely.
                if (contact.normal.y > 0.01f && contact.normal.y < 0.7f &&
                    contact.point.y <= shape.bounds.min.y + 0.12f &&
                    contact.normal.x * body.linearVelocity.x < 0)
                {
                    body.linearVelocity = new Vector2(0, body.linearVelocity.y);
                    break;
                }
            }
        }
        if (Motion.Jumped) { Grounded = false; leaveGroundSteps = 2; }
        bool recover = RecoveryBoundary != null ? RecoveryBoundary(hasPreviousPosition ? previousLocalPosition : localPosition, localPosition) : localPosition.y < -7;
        previousLocalPosition = localPosition; hasPreviousPosition = true;
        if (recover)
        {
            if (FellOutOfBounds != null) FellOutOfBounds();
            else ReturnToStart();
        }
    }
    void FlyStep()
    {
        wasFlying = true;
        shape.isTrigger = !FlyCollision;
        Grounded = false;
        supportVelocity = Vector2.zero;
        leaveGroundSteps = 0;
        var direction = Vector2.ClampMagnitude(FlyDirection, 1);
        body.linearVelocity = direction * (FlyFast ? FastFlySpeed : FlySpeed);
    }

    void LeaveFlight()
    {
        wasFlying = false;
        // Like a respawn: the flight path is not a fall, so river and boundary checks start afresh.
        hasPreviousPosition = false;
        shape.isTrigger = false;
        body.linearVelocity = Vector2.zero;
    }

    // An invulnerable cat treats the water surface as ground instead of starting a recovery.
    bool StandOnWater()
    {
        float surface = fallReference ? fallReference.TransformPoint(new Vector3(0, WaterRecovery.SurfaceY)).y : WaterRecovery.SurfaceY;
        float sole = shape.bounds.min.y;
        if (sole > surface + .02f || body.linearVelocity.y > .1f) return false;
        if (sole < surface)
        {
            body.position += Vector2.up * (surface - sole);
            transform.position = body.position;
        }
        return true;
    }

    public void Launch(Vector2 velocity)
    {
        supportVelocity = Vector2.zero;
        body.linearVelocity = Motion.Launch(velocity);
        Grounded = false;
        leaveGroundSteps = 2;
    }

    public void ReturnToStart() => RespawnAt(spawn);

    // The course chooses the spawn; the controller always resets motor and physics.
    public void RespawnAt(Vector2 position)
    {
        hasPreviousPosition = false;
        SetRecovering(false);
        SetPaused(false);
        Motion.Reset();
        supportVelocity = Vector2.zero;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0;
        body.position = position;
        transform.position = position;
        Grounded = false;
        leaveGroundSteps = 0;
        ReturnedToStart?.Invoke();
    }

    public void SetPaused(bool value)
    {
        if (Paused == value) return;
        Paused = value;
        // Freeze motor timers and preserve held input along with physics momentum.
        // Respawn and focus loss still clear input explicitly.
        body.simulated = !value && !Recovering;
        GetComponent<WaterRecovery>()?.SynchronizePause();
    }
    void OnDisable()
    {
        if (shape) shape.isTrigger = false;
        wasFlying = false;
        Motion.Reset();
        supportVelocity = Vector2.zero;
        if (body) { body.linearVelocity = Vector2.zero; body.simulated = true; }
        Paused = false;
        Recovering = false;
    }
    void OnDestroy()
    {
        if (!material) return;
        if (Application.isPlaying) Destroy(material);
        else DestroyImmediate(material);
    }
}

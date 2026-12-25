using UnityEngine;

// Cosmetic child only: never move the controller or change its collision geometry.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class MikaSpritePresentation : MonoBehaviour
{
    public CatController controller;
    public Sprite[] frames;
    public readonly MikaAnimation Animation = new MikaAnimation();
    // The long cave ramps allow a full paw stance on one continuous rock plane.
    public Collider2D RiverbankTerrain { private get; set; }
    SpriteRenderer target;
    float gradeAngle, gradeOffset, heldFor;
    Vector3 previousPosition;
    BoxCollider2D shape;
    readonly RaycastHit2D[] contacts = new RaycastHit2D[8];
    float groundCorrection;
    const float MaximumCorrection = 0.04f;
    // Running over a crest or a bend in a cave slope lifts Mika off the rock for a few physics
    // steps, or stops her for one. Slower than a jump, and within this gap below her paws or this
    // time, she is still drawn running on the rock.
    const float SlopeLiftReach = 0.3f, BriefLift = 0.12f, BriefStall = 0.06f, LaunchSpeed = 6f;
    bool jumpedOffRock, onRock, onCaveRock;
    int seenJumps;
    // The rock under the back and front paws, cast once per drawn frame and shared by the stance
    // and the run drawing; nothing is cast away from the cave's rock.
    float? rockBack, rockFront;
    bool rockSampled;
    bool SampleRock(float floor, out float? back, out float? front)
    {
        if (!rockSampled)
        {
            rockSampled = true;
            rockBack = rockFront = null;
            var near = shape.bounds; near.Expand(2.6f);
            if (RiverbankTerrain && RiverbankTerrain.bounds.Intersects(near))
            {
                float center = shape.bounds.center.x, span = shape.bounds.extents.x * .8f;
                rockBack = GroundAt(center - span, floor); rockFront = GroundAt(center + span, floor);
            }
        }
        back = rockBack; front = rockFront;
        return back.HasValue || front.HasValue;
    }
    float liftedFor, stalledFor, strideVelocity;

    void OnEnable()
    {
        target = GetComponent<SpriteRenderer>();
        if (!controller) controller = GetComponentInParent<CatController>();
        if (controller)
        {
            shape = controller.GetComponent<BoxCollider2D>();
            controller.ReturnedToStart += ResetPose;
            ResetPose();
        }
    }

    void ResetPose()
    {
        Animation.Reset();
        previousPosition = controller.transform.position;
        groundCorrection = 0;
        gradeAngle = gradeOffset = 0;
        jumpedOffRock = onRock = onCaveRock = false;
        seenJumps = controller.Motion.JumpStarts;
        liftedFor = stalledFor = strideVelocity = 0;
        ApplyFrame();
        AlignPaws(0, true);
    }

    void AlignPaws(float deltaTime, bool snap = false)
    {
        if (!shape) return;
        float floor = shape.transform.TransformPoint(shape.offset - Vector2.up * shape.size.y * 0.5f).y;
        float correction = 0;
        float angle = 0, centerOffset = 0;
        if (controller.Grounded)
        {
            int count = shape.Cast(Vector2.down, new ContactFilter2D { useTriggers = false }, contacts, MaximumCorrection);
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                // A box cast may report a distant slope corner or platform side.
                // Only correct contact skin near the actual collider sole.
                float offset = contacts[i].point.y - floor;
                if (contacts[i].normal.y > 0.7f && Mathf.Abs(offset) <= MaximumCorrection
                    && contacts[i].distance < nearest)
                {
                    nearest = contacts[i].distance;
                    correction = offset;
                }
            }

        }
        // On cave rock, tilt the stance to the rock under the front and back paws. Two short rays
        // follow curved ramps and bumps without waiting for the grounded flag, which flickers on
        // ramps. Where the slope changes, a frame without a clean reading holds the last stance
        // for a moment instead of snapping flat, and the stance eases rather than steps.
        // In a jump, even a short one that stays within reach of the rock, she is drawn level and
        // exactly where she is: no stance follows the rock below her.
        bool jumping = jumpedOffRock && !controller.Grounded;
        bool measured = false;
        if (snap) rockSampled = false;
        if (!jumping && RiverbankTerrain && SampleRock(floor, out var back, out var front))
        {
            float span = shape.bounds.extents.x * .8f;
            if (back.HasValue && front.HasValue)
            {
                float grade = (front.Value - back.Value) / (2 * span);
                float mid = (front.Value + back.Value) * .5f;
                // A ledge lip or step under one paw keeps the neutral stance; so does a fall.
                if (Mathf.Abs(grade) < .84f && mid > floor - shape.bounds.extents.x * Mathf.Abs(grade) - .4f)
                {
                    measured = true;
                    angle = Mathf.Atan(grade) * Mathf.Rad2Deg;
                    centerOffset = Mathf.Min(0, mid - floor - correction);
                }
            }
        }
        onCaveRock = measured;
        if (measured) heldFor = 0;
        else if (!jumping && RiverbankTerrain && (onRock || (heldFor += Mathf.Max(0, deltaTime)) < .2f))
        {
            angle = gradeAngle; centerOffset = gradeOffset;
        }
        groundCorrection = snap ? correction : Mathf.MoveTowards(groundCorrection, correction,
            0.4f * Mathf.Max(0, deltaTime));
        bool immediate = snap || deltaTime <= 0;
        float ease = 1 - Mathf.Exp(-14 * Mathf.Max(0, deltaTime));
        gradeAngle = immediate ? angle : Mathf.Lerp(gradeAngle, angle, ease);
        gradeOffset = immediate ? centerOffset : Mathf.Lerp(gradeOffset, centerOffset, ease);
        if (RiverbankTerrain) transform.localRotation = Quaternion.Euler(0, 0, gradeAngle);
        var position = transform.position;
        position.y = floor + groundCorrection + gradeOffset;
        transform.position = position;
    }

    // The controller's grounded flag drops for a step or a few where a cave slope bends under a
    // running cat. Drawing those steps as jumps flickers between the jump, landing and run drawings,
    // so the drawing treats her as on the rock while she stays close above it, or has only just left
    // it, and has not jumped. Running down a steep slope can briefly fall faster than the rock drops.
    bool DrawnOnRock(float deltaTime)
    {
        // Any jump that started since the last frame counts, however low it is (a short jump rises
        // at only 4.4); a fast launch off something else counts too.
        bool jumped = controller.Motion.JumpStarts != seenJumps;
        seenJumps = controller.Motion.JumpStarts;
        if (controller.Grounded) { jumpedOffRock = jumped; liftedFor = 0; return false; }
        liftedFor += Mathf.Max(0, deltaTime);
        float rise = controller.Motion.Velocity.y;
        if (jumped || rise > LaunchSpeed) jumpedOffRock = true;
        if (jumpedOffRock || !RiverbankTerrain || !shape) return false;
        float floor = shape.transform.TransformPoint(shape.offset - Vector2.up * shape.size.y * 0.5f).y;
        if (!SampleRock(floor, out var back, out var front)) return false;
        float ground = Mathf.Max(back ?? float.NegativeInfinity, front ?? float.NegativeInfinity);
        return floor - ground < SlopeLiftReach || liftedFor < BriefLift;
    }

    // Triggers (water, checkpoints) and Mika's own box can fill a small buffer before the rock.
    readonly RaycastHit2D[] rays = new RaycastHit2D[12];
    float? GroundAt(float x, float floor)
    {
        var physics = controller.gameObject.scene.GetPhysicsScene2D();
        int count = physics.Raycast(new Vector2(x, floor + .5f), Vector2.down, 1.3f,
            new ContactFilter2D { useTriggers = false }, rays);
        for (int i = 0; i < count; i++)
            if (rays[i].collider == RiverbankTerrain && rays[i].normal.y > .5f) return rays[i].point.y;
        return null;
    }

    void LateUpdate() => RenderPose(Time.deltaTime);

    public void RenderPose(float deltaTime)
    {
        if (!controller || controller.Paused) return;
        Vector3 position = controller.transform.position;
        Animation.LandingSoon = false;
        rockSampled = false;
        onRock = DrawnOnRock(deltaTime);
        bool grounded = controller.Grounded || onRock;
        if (shape && !grounded && controller.Motion.Velocity.y < 0)
        {
            int count = shape.Cast(Vector2.down, new ContactFilter2D { useTriggers = false }, contacts, 0.45f);
            for (int i = 0; i < count; i++)
                if (contacts[i].normal.y > 0.7f) Animation.LandingSoon = true;
        }
        var velocity = controller.PresentationVelocity;
        if (Mathf.Abs(velocity.x) > 0.1f) { strideVelocity = velocity.x; stalledFor = 0; }
        else if (grounded && onCaveRock && (stalledFor += Mathf.Max(0, deltaTime)) < BriefStall) velocity.x = strideVelocity;
        Animation.Step(deltaTime, grounded, velocity,
            position.x - previousPosition.x);
        previousPosition = position;
        ApplyFrame();
        AlignPaws(deltaTime);
    }

    void ApplyFrame()
    {
        if (frames != null && frames.Length == MikaAnimation.FrameCount) target.sprite = frames[Animation.Frame];
        target.flipX = Animation.Facing < 0;
    }

    public void SetFinishIdlePose(int facing = 1)
    {
        if (!target) target = GetComponent<SpriteRenderer>();
        Animation.Reset();
        if (frames != null && frames.Length == MikaAnimation.FrameCount) target.sprite = frames[0];
        if (target) target.flipX = facing < 0;
        if (controller) previousPosition = controller.transform.position;
        AlignPaws(0, true);
    }

    void OnDisable()
    {
        if (controller) controller.ReturnedToStart -= ResetPose;
        Animation.Reset();
    }
}

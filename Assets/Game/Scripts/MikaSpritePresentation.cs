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
    float gradeAngle, gradeOffset;
    Vector3 previousPosition;
    BoxCollider2D shape;
    readonly RaycastHit2D[] contacts = new RaycastHit2D[8];
    float groundCorrection;
    const float MaximumCorrection = 0.04f;

    void OnEnable()
    {
        target = GetComponent<SpriteRenderer>();
        if (!controller) controller = GetComponentInParent<CatController>();
        if (controller) {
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
        gradeAngle=gradeOffset=0;
        ApplyFrame();
        AlignPaws(0, true);
    }

    void AlignPaws(float deltaTime, bool snap = false)
    {
        if (!shape) return;
        float floor = shape.transform.TransformPoint(shape.offset - Vector2.up * shape.size.y * 0.5f).y;
        float correction = 0;
        float angle=0, centerOffset=0;
        if (controller.Grounded) {
            int count = shape.Cast(Vector2.down, new ContactFilter2D { useTriggers = false }, contacts, MaximumCorrection);
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++) {
                // A box cast may report a distant slope corner or platform side.
                // Only correct contact skin near the actual collider sole.
                float offset = contacts[i].point.y - floor;
                if (contacts[i].normal.y > 0.7f && Mathf.Abs(offset) <= MaximumCorrection
                    && contacts[i].distance < nearest) {
                    nearest = contacts[i].distance;
                    correction = offset;
                }
            }

        }
        // On cave rock, tilt the stance to the ground under the front and back paws. Two short
        // rays follow curved ramps and bumps. They do not wait for the grounded flag, which
        // flickers while walking down a ramp, but only count rock just under the paws.
        if (RiverbankTerrain && (controller.Grounded || controller.Motion.Velocity.y <= 0)) {
            float center=shape.bounds.center.x,span=shape.bounds.extents.x*.8f;
            float? back=GroundAt(center-span,floor),front=GroundAt(center+span,floor);
            if (back.HasValue && front.HasValue) {
                float grade=(front.Value-back.Value)/(2*span);
                float mid=(front.Value+back.Value)*.5f;
                // A ledge lip or step under one paw keeps the neutral stance.
                // Walking downhill Mika skips a little above the rock, so allow some air under her.
                if (Mathf.Abs(grade)<.84f && mid>floor-shape.bounds.extents.x*Mathf.Abs(grade)-.4f) {
                    angle=Mathf.Atan(grade)*Mathf.Rad2Deg;
                    if (controller.Grounded) centerOffset=mid-floor-correction;
                }
            }
        }
        groundCorrection = snap ? correction : Mathf.MoveTowards(groundCorrection, correction,
            0.4f * Mathf.Max(0, deltaTime));
        var position = transform.position;
        bool immediate=snap || deltaTime<=0;
        gradeAngle=immediate?angle:Mathf.MoveTowards(gradeAngle,angle,140f*deltaTime);
        gradeOffset=immediate?centerOffset:Mathf.MoveTowards(gradeOffset,centerOffset,5f*deltaTime);
        if (RiverbankTerrain) transform.localRotation=Quaternion.Euler(0,0,gradeAngle);
        position.y = floor + groundCorrection + gradeOffset;
        transform.position = position;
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
        if (!controller) return;
        Vector3 position = controller.transform.position;
        Animation.LandingSoon = false;
        if (shape && !controller.Grounded && controller.Motion.Velocity.y < 0) {
            int count = shape.Cast(Vector2.down, new ContactFilter2D { useTriggers = false }, contacts, 0.45f);
            for (int i = 0; i < count; i++)
                if (contacts[i].normal.y > 0.7f) Animation.LandingSoon = true;
        }
        Animation.Step(deltaTime, controller.Grounded, controller.PresentationVelocity,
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

    void OnDisable()
    {
        if (controller) controller.ReturnedToStart -= ResetPose;
        Animation.Reset();
    }
}

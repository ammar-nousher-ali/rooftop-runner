# Run cycle update

Historical sheet: runner-run-v2.png (removed after replacement). Generated with the built-in image-generation tool using runner-clean.png as a character/style reference. Original sheet retained for jumping. Runtime cell boundaries and pivots are reviewed in Editor/RunAnimationSetup.cs, using stable torso and ground references rather than separately trimmed silhouette bounds.

Prompt: Create production 2D game sprite sheet: exactly eight sequential full-body frames of one smooth running cycle, 4 columns by 2 rows, transparent background. Same young adult man, black hair, teal jacket, white shirt, charcoal pants, ivory sneakers and orange scarf, facing right. Consistent proportions and scale. Sequential contact, recoil, passing and push-off phases for each leg, arms counter-swinging. Common ground baseline and pelvis position, clear margins, no floor, shadows, text or grid lines. Reference is character identity and painted style only, not poses/layout.

This remains a generated sprite animation, not a hand-rigged character. Inspect on the target phone for any remaining pose discontinuity. Eight frames are driven by world speed divided by stride length; holding charge continues this cycle with eased compression. Landing uses brief eased compression rather than a frozen pose. Existing airborne poses are retained.

## Arm/hand refinement — 28 November 2026

Active sheet: runner-run-v3.png. Created with the built-in image-generation tool as a targeted edit of v2. The reviewed result replaces alternating abrupt arm poses with progressive back-to-forward and return poses and more consistent closed hands. Cell boundaries, ground origins and animation timing are unchanged.

Prompt: Edit the existing eight-frame sheet only to correct arms and hands. Preserve 1536 × 1024, all character positions, leg poses, head, torso, scarf, scale and alpha. Foreground arm phases: furthest back, less back, middle, moving forward, furthest forward, less forward, middle, moving back. Counter-swing the background arm; keep shoulders attached, elbows naturally bent, wrists straight and relaxed fists consistent in size. No extra limbs, detached wrists, text, shadows or background.

This is a frame-art refinement, not skeletal interpolation; remaining animation feel should be judged in motion on the target device.

## Grounded arm rig (0.3.1)

RunningArmRig renders the legs from the eight-frame cycle. The upper body uses runner-upper-body.png and the sleeve, forearm and hand pieces from runner-rig.png. The shoulder, elbow and wrist rotate with the continuous run phase. Arm Swing Degrees on RunnerAnimator controls shoulder travel. Airborne poses use the jump artwork. Validation/rigged-arm-loop.gif shows 32 phase samples rendered in Unity at reduced playback speed.

Upper body artwork was made with the built-in image-generation tool using runner-run-v3.png as the reference. Prompt follows.

Unity cutout rig part. Draw exactly ONE armless upper body consisting of the head, hair, neck, orange scarf flowing left, teal open jacket and white shirt of this exact character in the reference. From belt line up. Clean right-facing side profile, athletic forward lean as in reference. Both arms AND sleeves completely omitted, from shoulder to hands: continuous smooth jacket side panel where shoulder joint will overlay. No visible shoulder socket or cross-section. No legs, pants, arms or hands in the image. Taper the lower shirt and jacket to the waist with a natural curved hem, no belt. Preserve character facial likeness, jacket colors, painted cartoon linework, flying scarf. Full scarf and hair contained in image. Compact framing centered. Transparent background with sharp clean opaque silhouette, no background, drop shadow, mist, halo, floor, text, gradients outside silhouette. This is a SINGLE separate animation cutout not a sheet of multiple poses.

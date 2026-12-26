#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace RooftopRunner
{
    // Opt-in batch validation only; excluded entirely from Android players.
    public sealed class SmokeChecks : MonoBehaviour
    {
        const string Flag = "RooftopRunner.Smoke";
        int oldBest;
        bool hadBest, hadSound, hadHaptics, hadCharacter;
        int oldSound, oldHaptics, oldCharacter;
        const string CoinPreference = "RooftopRunner.TotalCoins";
        bool capturedCoinPreference, hadCoinPreference;
        int oldTotalCoins;
        public static void Run()
        {
            SessionState.SetBool(Flag, true);
            EditorSceneManager.OpenScene("Assets/RooftopRunner/Scenes/RooftopRunner.unity");
            EditorApplication.isPlaying = true;
        }
        public static void RenderPreview()
        {
            SessionState.SetBool("RooftopRunner.PreviewOnly", true); Run();
        }
        [InitializeOnLoadMethod]
        static void Register() { EditorApplication.playModeStateChanged += OnPlay; }
        static void OnPlay(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Flag, false))
            {
                SessionState.SetBool(Flag, false);
                new GameObject("Smoke checks").AddComponent<SmokeChecks>();
            }
        }
        void Check(bool condition, string message)
        {
            if (!condition) { Debug.LogError("SMOKE_FAIL: " + message); RestoreBest(); EditorApplication.Exit(1); throw new System.Exception(message); }
            Debug.Log("SMOKE_PASS: " + message);
        }
        IEnumerator Start()
        {
            hadCoinPreference = PlayerPrefs.HasKey(CoinPreference);
            oldTotalCoins = PlayerPrefs.GetInt(CoinPreference, 0);
            capturedCoinPreference = true;
            hadBest = PlayerPrefs.HasKey("RooftopRunner.BestDistance"); oldBest = PlayerPrefs.GetInt("RooftopRunner.BestDistance", 0);
            hadSound = PlayerPrefs.HasKey("RooftopRunner.Sound"); oldSound = PlayerPrefs.GetInt("RooftopRunner.Sound", 1);
            hadHaptics = PlayerPrefs.HasKey("RooftopRunner.Haptics"); oldHaptics = PlayerPrefs.GetInt("RooftopRunner.Haptics", 1);
            hadCharacter = PlayerPrefs.HasKey(CharacterCatalog.SelectionKey); oldCharacter = PlayerPrefs.GetInt(CharacterCatalog.SelectionKey, 0);
            yield return null;
            var game = FindFirstObjectByType<GameController>();
            Check(game && game.State == GameController.RunState.Start, "Start screen");
            Check(game.ui.home && game.ui.home.gameObject.activeSelf && !game.ui.safeArea.gameObject.activeSelf, "Home visible and gameplay HUD hidden");
            Check(game.TotalCoins == Mathf.Max(0, oldTotalCoins) && game.Coins == 0 && !game.TryCollectCoin(),
                "Home loads the local coin balance and blocks pickups");
            var home = game.ui.home;
            var roofMenu = home.GetComponent<MyRoof>();
            home.safeContent.Find("My Roof").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Check(roofMenu && roofMenu.IsOpen, "My Roof opens from Home");
            CheckRoofPurchases();
            roofMenu.Close();
            var characterMenu = home.GetComponent<CharacterSelect>();
            var runnerAnimator = game.runner.GetComponent<RunnerAnimator>();
            home.safeContent.Find("Characters").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Check(characterMenu && characterMenu.IsOpen, "Select Character opens from Home");
            characterMenu.Select(1);
            CharacterCatalog.Reload();
            Check(CharacterCatalog.Selected == 1 && runnerAnimator.ActiveCharacterId == 1, "Selecting Chai Courier updates runner and persists");
            var chaiRun = Resources.Load<Texture2D>("Characters/ChaiCourier_Run");
            var chaiUb = Resources.Load<Texture2D>("Characters/ChaiCourier_UpperBody");
            var chaiJump = Resources.Load<Texture2D>("Characters/ChaiCourier_Jump");
            Check(chaiRun && chaiRun.width == 1536 && chaiRun.height == 1024 && chaiUb && chaiUb.width == 1536 && chaiUb.height == 1024 && chaiJump && chaiJump.width == 298 && chaiJump.height == 312,
                "Chai Courier textures keep exact NPOT pixel dimensions");
            characterMenu.Select(2);
            CharacterCatalog.Reload();
            Check(CharacterCatalog.Selected == 2 && runnerAnimator.ActiveCharacterId == 2, "Selecting Night Watch updates runner and persists");
            var nwRun = Resources.Load<Texture2D>("Characters/NightWatch_Run");
            var nwUb = Resources.Load<Texture2D>("Characters/NightWatch_UpperBody");
            var nwJump = Resources.Load<Texture2D>("Characters/NightWatch_Jump");
            Check(nwRun && nwRun.width == 1536 && nwRun.height == 1024 && nwUb && nwUb.width == 1536 && nwUb.height == 1024 && nwJump && nwJump.width == 298 && nwJump.height == 312,
                "Night Watch textures keep exact NPOT pixel dimensions");
            characterMenu.Select(3);
            CharacterCatalog.Reload();
            Check(CharacterCatalog.Selected == 3 && runnerAnimator.ActiveCharacterId == 3, "Selecting Shadow Shinobi updates runner and persists");
            var ninjaRun = Resources.Load<Texture2D>("Characters/ShadowShinobi_Run");
            var ninjaUb = Resources.Load<Texture2D>("Characters/ShadowShinobi_UpperBody");
            var ninjaJump = Resources.Load<Texture2D>("Characters/ShadowShinobi_Jump");
            Check(ninjaRun && ninjaRun.width == 1536 && ninjaRun.height == 1024 && ninjaUb && ninjaUb.width == 1536 && ninjaUb.height == 1024 && ninjaJump && ninjaJump.width == 298 && ninjaJump.height == 312,
                "Shadow Shinobi textures keep exact NPOT pixel dimensions");
            Check(Resources.Load<Texture2D>("Characters/SunsetRunner_Portrait") && Resources.Load<Texture2D>("Characters/ChaiCourier_Portrait")
                && Resources.Load<Texture2D>("Characters/NightWatch_Portrait") && Resources.Load<Texture2D>("Characters/ShadowShinobi_Portrait"),
                "All four full-body character portraits loaded");
            characterMenu.Select(0);
            characterMenu.Close();
            Check(!characterMenu.IsOpen, "Select Character closes cleanly");
            var feedback = game.feedback;
            Check(feedback && feedback.running && feedback.jumpGrunt && feedback.landing && feedback.charge, "All sound clips assigned");
            feedback.SetSound(true); feedback.SetHaptics(true);
            home.soundSetting.onClick.Invoke(); home.hapticsSetting.onClick.Invoke();
            Check(!feedback.SoundEnabled && !feedback.HapticsEnabled && PlayerPrefs.GetInt("RooftopRunner.Sound") == 0 && PlayerPrefs.GetInt("RooftopRunner.Haptics") == 0, "Sound and vibration toggles persist independently");
            home.soundSetting.onClick.Invoke(); home.hapticsSetting.onClick.Invoke();
            Check(!home.chaseRun.interactable, "Chase Run is Coming Soon and disabled");
            home.settings.onClick.Invoke();
            Check(home.settingsPanel.activeSelf, "Settings opens");
            float oldCharge = game.runner.chargeSeconds;
            home.chargeSetting.onClick.Invoke();
            Check(game.runner.chargeSeconds != oldCharge, "Charge setting updates gameplay");
            home.chargeSetting.onClick.Invoke(); home.chargeSetting.onClick.Invoke();
            bool oldMotion = game.followCamera.reducedMotion;
            home.motionSetting.onClick.Invoke();
            Check(game.followCamera.reducedMotion != oldMotion, "Reduced motion setting updates camera");
            home.motionSetting.onClick.Invoke();
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                yield return Capture(game, "/tmp/rooftop-settings.png");
            home.closeSettings.onClick.Invoke();
            Check(!home.settingsPanel.activeSelf, "Settings closes");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                yield return Capture(game, "/tmp/rooftop-menu.png");
            }
            game.ui.home.freeRun.onClick.Invoke(); yield return new WaitForSeconds(0.2f);
            Check(game.runner.Grounded, "Runner lands on initial roof");
            yield return null;
            var animation = game.runner.GetComponent<RunnerAnimator>();
            Check(animation && animation.art && animation.illustration.sprite, "Animated runner artwork is assigned and rendered");
            var backdrop = FindFirstObjectByType<CityBackdrop>();
            Check(backdrop && backdrop.transform.Find("Painted sunset sky") && !backdrop.transform.Find("Distant city") && !backdrop.transform.Find("Near city"),
                "Sunset sky active without mosque/minaret skyline layers");
            var firstRoof = game.rooftops.transform.GetChild(0);
            var facadeRoot = firstRoof.Find("Painted facade");
            Check(firstRoof.GetComponent<RooftopDress>() && facadeRoot && facadeRoot.childCount > 0, "Painted rooftops instantiated without rooftop props");
            foreach (Transform child in facadeRoot)
                Check(!child.name.StartsWith("Prop "), "No miscellaneous rooftop props placed on roofs");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                yield return Capture(game, "/tmp/rooftop-game.png");
            }
            if (SessionState.GetBool("RooftopRunner.PreviewOnly", false))
            {
                SessionState.SetBool("RooftopRunner.PreviewOnly", false);
                game.StartRun(); game.runner.Freeze(); RestoreBest();
                Debug.Log("ROOFTOP_PREVIEW_OK"); EditorApplication.Exit(0); yield break;
            }
            Check(feedback.FootstepCount > 0, "Grounded running emits footsteps");
            Check(game.Distance > 0, "Automatic running and distance score");
            game.BeginCharge(); yield return new WaitForSeconds(0.1f); game.ReleaseCharge();
            yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
            float shortSpeed = game.runner.GetComponent<Rigidbody2D>().linearVelocity.y;
            Check(shortSpeed > 3, "Short charge produces upward velocity");
            Check(feedback.JumpCount == 1 && !feedback.RunningPlaying, "Actual takeoff plays one grunt and pauses running audio");
            game.BeginCharge(); game.ReleaseCharge(); yield return null;
            Check(!game.runner.Charging && feedback.JumpCount == 1, "Airborne input does not play another grunt");
            game.StartRun(); yield return new WaitForSeconds(0.2f);
            game.BeginCharge(); yield return new WaitForSeconds(.08f);
            Check(animation.art.RunFrames.Length == 8, "Eight-frame running cycle loaded");
            float phaseBeforeCharge = animation.RunPhase;
            float windBeforeCharge = animation.ScarfWindTime;
            int frameBeforeCharge = animation.CurrentRunFrame;
            yield return new WaitForSeconds(.09f);
            Check(animation.CurrentRunFrame != frameBeforeCharge, "Legs keep cycling while charging");
            Check(animation.ScarfWindTime > windBeforeCharge, "Scarf wind animation advances while running");
            float phaseBeforeSpeed = animation.RunPhase;
            float originalSpeed = game.runner.speed;
            game.runner.speed *= .5f;
            yield return new WaitForSeconds(.05f);
            Check(animation.RunPhase != phaseBeforeSpeed, "Run phase responds to movement");
            game.runner.speed = originalSpeed;
            float lowPitch = feedback.ChargePitch;
            Check(feedback.ChargePlaying, "Charge tone starts while held");
            yield return new WaitForSeconds(game.runner.chargeSeconds + 0.15f);
            Check(feedback.ChargePitch > lowPitch, "Charge tone pitch rises with power");
            Check(Mathf.Approximately(game.runner.Charge, 1), "Charge clamps at maximum");
            game.ReleaseCharge(); yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
            Check(game.runner.GetComponent<Rigidbody2D>().linearVelocity.y > shortSpeed + 2, "Longer hold increases jump strength");
            yield return null;
            Check(!feedback.ChargePlaying, "Release stops charge tone");
            game.Pause(); Vector2 pausedPosition = game.runner.GetComponent<Rigidbody2D>().position;
            float pausedWind = animation.ScarfWindTime;
            yield return new WaitForSecondsRealtime(0.15f);
            Check(game.State == GameController.RunState.Paused && game.runner.GetComponent<Rigidbody2D>().position == pausedPosition && Time.timeScale == 0, "Pause freezes simulation");
            Check(Mathf.Approximately(animation.ScarfWindTime, pausedWind), "Pause freezes scarf wind animation");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                yield return Capture(game, "/tmp/rooftop-pause-wide.png", 1600, 720, true);
            game.ui.homeButton.onClick.Invoke();
            Check(game.State == GameController.RunState.Start && home.gameObject.activeSelf && Time.timeScale == 1 && !game.runner.Active, "Home from pause resets time and freezes runner");
            home.freeRun.onClick.Invoke(); game.Pause();
            game.Resume(); Check(Time.timeScale == 1 && game.State == GameController.RunState.Running, "Resume restores play");
            game.StartRun(); yield return new WaitForSeconds(0.2f);
            game.BeginCharge(); game.Pause(); Check(!game.runner.Charging, "Pause cancels held charge"); game.Resume();
            game.runner.transform.position = new Vector3(25, -10, 0);
            game.runner.GetComponent<Rigidbody2D>().position = new Vector2(25, -10);
            yield return null; yield return null;
            Check(game.State == GameController.RunState.GameOver, "Falling ends run");
            Check(!game.TryCollectCoin(), "Game over blocks coin pickups");
            int failures = feedback.FailureCount;
            yield return null; yield return null;
            Check(failures > 0 && failures == feedback.FailureCount && !feedback.ChargePlaying, "Failure feedback fires once and stops charge audio");
            Check(PlayerPrefs.GetInt("RooftopRunner.BestDistance") >= game.Distance, "Best score persisted locally");
            game.StartRun(); yield return new WaitForSeconds(0.1f);
            Check(game.Distance < 3 && game.State == GameController.RunState.Running && game.rooftops.RoofCount < 12, "Restart resets score and route");
            // Reproduce the phone report using real physics: run off a roof into the next wall.
            game.rooftops.enabled = false;
            foreach (Transform roof in game.rooftops.transform) roof.gameObject.SetActive(false);
            var takeoff = new GameObject("Regression takeoff"); takeoff.layer = 6;
            takeoff.transform.position = new Vector3(0, -9, 0);
            takeoff.AddComponent<BoxCollider2D>().size = new Vector2(12, 18);
            var wall = new GameObject("Regression landing wall"); wall.layer = 6;
            wall.transform.position = new Vector3(14, -9, 0);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(12, 18);
            game.runner.ResetRunner(new Vector2(5, 0.7f)); game.runner.Active = true;
            float failDeadline = Time.time + 1.5f;
            while (game.State == GameController.RunState.Running && Time.time < failDeadline) yield return new WaitForFixedUpdate();
            Debug.Log("WALL_REGRESSION: state=" + game.State + " position=" + game.runner.GetComponent<Rigidbody2D>().position);
            Check(game.State == GameController.RunState.GameOver && game.ui.overlay.activeSelf && game.ui.title.text == "GAME OVER", "Missed gap hitting a building side shows GAME OVER promptly");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                yield return Capture(game, "/tmp/rooftop-fall-gameover.png", 1600, 720, true);
            takeoff.SetActive(false); wall.SetActive(false); Destroy(takeoff); Destroy(wall);
            game.rooftops.enabled = true;
            game.ui.primaryButton.onClick.Invoke(); yield return new WaitForSeconds(0.2f);
            Check(game.State == GameController.RunState.Running && game.runner.Grounded && !game.ui.overlay.activeSelf, "TRY AGAIN after a wall miss resets the runner and hides GAME OVER");
            yield return CheckCoinPickups(game);
            // Audit actual generated roof geometry over a long route, including recycling.
            game.runner.Active = false;
            game.runner.GetComponent<Rigidbody2D>().simulated = false;
            for (int step = 0; step < 100; step++)
            {
                game.runner.transform.position = new Vector3(step * 25, 1, 0);
                yield return null; yield return null;
                float previousEdge = float.NaN, previousTop = 0;
                foreach (Transform roof in game.rooftops.transform)
                {
                    float left = roof.position.x - roof.localScale.x / 2;
                    float top = roof.position.y + roof.localScale.y / 2;
                    if (!float.IsNaN(previousEdge))
                    {
                        float reach = RooftopGenerator.Reach(game.runner.speed, game.runner.maximumJump, game.runner.gravity, top - previousTop);
                        if (left - previousEdge > reach - 2.09f) Check(false, "Generated gap exceeds safe reach");
                    }
                    previousEdge = roof.position.x + roof.localScale.x / 2; previousTop = top;
                }
                if (game.rooftops.RoofCount > 15) Check(false, "Roof recycling bound exceeded");
            }
            Check(true, "2.5 km of generated roofs satisfy reach margin and bounded object count");
            game.StartRun();
            Time.timeScale = 5;
            float deadline = Time.time + 75;
            int jumps = 0;
            int lastCoinCount = game.Coins;
            bool collectedInFlight = false;
            bool actionCaptured = false;
            while (game.Distance < 300 && Time.time < deadline && game.State == GameController.RunState.Running)
            {
                yield return new WaitForFixedUpdate();
                if (!game.runner.Grounded && game.Coins > lastCoinCount) collectedInFlight = true;
                lastCoinCount = game.Coins;
                if (!actionCaptured && game.Distance > 15 && !game.runner.Grounded && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    yield return Capture(game, "/tmp/rooftop-sunset-action.png"); actionCaptured = true;
                }
                if (!game.runner.Grounded) continue;
                float x = game.runner.GetComponent<Rigidbody2D>().position.x;
                foreach (Transform roof in game.rooftops.transform)
                {
                    float left = roof.position.x - roof.localScale.x / 2;
                    float right = roof.position.x + roof.localScale.x / 2;
                    if (x < left || x > right) continue;
                    float remaining = right - x;
                    if (!game.runner.Charging && remaining <= game.runner.speed * (game.runner.chargeSeconds + 0.22f) + 1)
                        game.BeginCharge();
                    if (game.runner.Charging && remaining <= 1.1f) { game.ReleaseCharge(); jumps++; }
                    break;
                }
            }
            Check(game.Distance >= 300 && jumps >= 10, "Physics-driven runner traverses 300 m with at least ten charged jumps");
            Check(collectedInFlight, "An airborne runner reaches a generated jump-path coin during normal traversal");
            Check(feedback.LandingCount >= 10, "Repeated real jumps emit landing feedback");
            Check(animation.Dust && animation.Dust.BurstCount >= 10, "Repeated real jumps trigger landing dust puffs around shoes");
            game.StartRun(); game.runner.Freeze();
            Check(animation.Dust.ActivePuffs == 0, "Restart clears active landing dust puffs");
            Check(game.atmosphere && game.atmosphere.NightAmount == 0, "Restart resets atmosphere to sunset");
            game.runner.transform.position = new Vector3(450, .8f, 0); game.followCamera.Snap();
            yield return null; yield return null;
            Check(game.atmosphere.NightAmount > .4f && game.atmosphere.NightAmount < .6f, "Mid-run atmosphere reaches dusk");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                yield return Capture(game, "/tmp/rooftop-dusk.png");
            game.runner.transform.position = new Vector3(800, .8f, 0); game.followCamera.Snap();
            yield return null; yield return null;
            Check(Mathf.Approximately(game.atmosphere.NightAmount, 1), "Long run reaches full night");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                yield return Capture(game, "/tmp/rooftop-night.png");
            game.Pause(); float night = game.atmosphere.NightAmount;
            yield return new WaitForSecondsRealtime(.1f);
            Check(game.atmosphere.NightAmount == night, "Pause preserves atmosphere");
            game.ReturnHome();
            Check(game.atmosphere.NightAmount == 0, "Home resets atmosphere");
            game.StartRun(); game.runner.Freeze(); RestoreBest();
            Debug.Log("ROOFTOP_SMOKE_OK"); EditorApplication.Exit(0);
        }
        void CheckRoofPurchases()
        {
            string saved = PlayerPrefs.GetString(RoofInventory.Key, "");
            try
            {
                var inventory = new RoofInventory();
                Check(!inventory.Apply(0, 2) && !inventory.Owns(0), "Insufficient coins cannot purchase a lantern");
                Check(inventory.Apply(0, 15) && inventory.Balance(15) == 12 && inventory.Placed(0), "Purchase debits once and places the item");
                inventory = RoofInventory.Load();
                Check(inventory.Owns(0) && inventory.Placed(0) && inventory.Balance(15) == 12, "Roof and balance reload together");
                Check(inventory.Apply(1, 15) && inventory.Balance(15) == 0 && !inventory.Placed(0), "Replacing a lantern uses one lighting slot");
                Check(inventory.Apply(0, 15) && inventory.Placed(0) && !inventory.Placed(1) && inventory.Balance(15) == 0, "Re-equipping an owned item is free");
                Check(inventory.Apply(0, 15) && !inventory.Placed(0) && inventory.Owns(0), "Removing a decoration keeps ownership");
                int earned=15;
                for(int id=8;id<RoofInventory.Catalog.Length;id++)
                {
                    earned+=RoofInventory.Catalog[id].price;
                    Check(Resources.Load<Sprite>("MyRoof/"+RoofInventory.Catalog[id].name) && inventory.Apply(id,earned),"Buy "+RoofInventory.Catalog[id].name);
                }
                inventory=RoofInventory.Load();
                for(int id=8;id<RoofInventory.Catalog.Length;id++)
                    Check(inventory.Placed(id),"Saved placement for "+RoofInventory.Catalog[id].name);
                PlayerPrefs.SetString(RoofInventory.Key,"{\"spent\":3,\"owned\":1,\"placed\":1}");
                inventory=RoofInventory.Load();
                Check(inventory.Placed(0) && inventory.Balance(3)==0,"Legacy finish and debit load");
                for(int id=0;id<RoofInventory.Catalog.Length;id++)
                    for(int f=1;f<RoofInventory.FinishCount;f++)
                    {
                        Check(!inventory.Apply(id,3,f),"Reject unaffordable finish");
                        Check(inventory.Apply(id,9999,f),"Buy "+RoofInventory.FinishName(id,f));
                        inventory=RoofInventory.Load();
                        Check(inventory.Owns(id,f) && inventory.Placed(id,f) && !inventory.Placed(id,f-1),"Finish survives reload and replaces previous placement");
                    }
            }
            finally
            {
                if (saved.Length == 0) PlayerPrefs.DeleteKey(RoofInventory.Key);
                else PlayerPrefs.SetString(RoofInventory.Key, saved);
                PlayerPrefs.Save();
            }
        }
        IEnumerator CheckCoinPickups(GameController game)
        {
            game.StartRun();
            int previousTotal = game.TotalCoins;
            CoinPickup first = null;
            foreach (var coin in game.rooftops.GetComponentsInChildren<CoinPickup>())
            {
                if (coin.transform.position.x <= 0) continue;
                if (!first || coin.transform.position.x < first.transform.position.x) first = coin;
            }
            Check(first && first.GetComponent<CircleCollider2D>().isTrigger, "Generated first coin has a non-blocking pickup trigger");

            float deadline = Time.time + 2f;
            while (first.gameObject.activeSelf && Time.time < deadline)
                yield return new WaitForFixedUpdate();
            Check(!first.gameObject.activeSelf && game.Coins == 1 && game.runner.Grounded,
                "Running through the first coin collects it without jumping");
            yield return new WaitForFixedUpdate();
            Check(game.Coins == 1, "The same pickup cannot award a second coin");

            game.Pause();
            int expectedTotal = previousTotal < int.MaxValue ? previousTotal + 1 : previousTotal;
            Check(!game.TryCollectCoin() && game.Coins == 1 && game.TotalCoins == expectedTotal &&
                PlayerPrefs.GetInt(CoinPreference, -1) == expectedTotal, "Pause banks the collected coin and blocks further pickups");
            game.StartRun();
            Check(game.Coins == 0 && game.TotalCoins == expectedTotal, "Restart clears the run count and keeps the wallet");
            // Let deferred destruction of the old roofs finish before the geometry audit.
            yield return null;
        }
        IEnumerator Capture(GameController game, string path, int width = 1280, int height = 720, bool checkMenu = false)
        {
            var camera = game.followCamera.GetComponent<Camera>();
            var canvas = game.ui.GetComponent<Canvas>();
            var target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            int oldOrder = canvas.sortingOrder;
            canvas.sortingOrder = 100;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera; canvas.planeDistance = 1;
            yield return null;
            Canvas.ForceUpdateCanvases();
            FindFirstObjectByType<CityBackdrop>().SendMessage("LateUpdate");
            if (checkMenu)
            {
                var safe = game.ui.safeArea;
                var corners = new Vector3[4];
                ((RectTransform)game.ui.homeButton.transform).GetWorldCorners(corners);
                foreach (var corner in corners)
                {
                    Vector3 local = safe.InverseTransformPoint(corner);
                    Check(safe.rect.Contains(new Vector2(local.x, local.y)), "Home button corner inside safe area at " + width + "x" + height);
                }
            }
            camera.Render();
            var previous = RenderTexture.active; RenderTexture.active = target;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0); texture.Apply();
            try { System.IO.File.WriteAllBytes(path, texture.EncodeToPNG()); }
            catch (System.IO.IOException error) { Debug.LogWarning("Preview write skipped: " + error.Message); }
            RenderTexture.active = previous; camera.targetTexture = null;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = oldOrder;
            Destroy(texture); target.Release(); Destroy(target);
        }
        void RestoreBest()
        {
            if (hadBest) PlayerPrefs.SetInt("RooftopRunner.BestDistance", oldBest); else PlayerPrefs.DeleteKey("RooftopRunner.BestDistance");
            if (hadSound) PlayerPrefs.SetInt("RooftopRunner.Sound", oldSound); else PlayerPrefs.DeleteKey("RooftopRunner.Sound");
            if (hadHaptics) PlayerPrefs.SetInt("RooftopRunner.Haptics", oldHaptics); else PlayerPrefs.DeleteKey("RooftopRunner.Haptics");
            if (hadCharacter) PlayerPrefs.SetInt(CharacterCatalog.SelectionKey, oldCharacter); else PlayerPrefs.DeleteKey(CharacterCatalog.SelectionKey);
            CharacterCatalog.Reload();
            RestoreCoinPreference();
            PlayerPrefs.Save();
        }
        void RestoreCoinPreference()
        {
            if (!capturedCoinPreference) return;
            if (hadCoinPreference) PlayerPrefs.SetInt(CoinPreference, oldTotalCoins);
            else PlayerPrefs.DeleteKey(CoinPreference);
            capturedCoinPreference = false;
        }
        void OnDestroy()
        {
            if (!capturedCoinPreference) return;
            RestoreCoinPreference();
            PlayerPrefs.Save();
        }
    }
}
#endif
